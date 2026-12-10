Project Purpose
-------------------
The app is a low-cost visual field test (perimetry) that runs on a standalone Meta Quest 3S. 
It's meant for screening in remote communities where a clinical perimeter such as the Humphrey Field Analyzer isn't available.

During a test, the patient looks at a central fixation target while small light spots (stimuli) flash at set positions in their peripheral vision. 
The patient presses the controller trigger whenever they see one. Spots they miss show areas of reduced vision, which can indicate conditions like glaucoma.

Requirements
--------------
	Unity 6
	Android Build Support module
	OpenXR with meta Quest features
	meta quest headset
	usb type c that carries data

current scene structure
---------------------
	main camera
	-Stimulus rig
		FixationTarget
		Stimulus

The main camera is the patients eyes, with background set to black or gray
-StimulusRig is a container that's a child of the camera. 
-FixationTarget is the small dot straight ahead that the patient keeps looking at.
Stimulus is the spot that the script moves, resizes, shows and hides.

Rendering settings:
		Post-processing is off.
		Materials are Unlit.
		HDR is off.
		
Scripts:
----------
    PatternLibrary.cs
  A static class that holds the test patterns. It isn't attached to any object; other scripts call it by name.
    -RowGrid(rowY, halfWidth, spacing, extras) is the general pattern builder. 
    Perimetry grids are rows of points symmetric above and below the horizontal, so a pattern is described by:
    the row heights, how far each row extends left and right, the spacing between points, any extra individual points.
    It returns the list of points in degrees from fixation, for the right eye.
    
    -P24_2() returns the standard 24-2 pattern: 54 points on a 6° grid within about 24° of fixation, offset 3° from the midlines.
    It includes two nasal step points at −27°, which help detect glaucoma.
    
    -P30_2() returns the 30-2 pattern: 76 points extending to about 30°.

    -ForEye(points, rightEye) returns the points for the eye being tested. 
    The left eye is a mirror image of the right, so its x values are flipped.
    To add a new pattern, write a new method that calls RowGrid with that pattern's rows.
  
  TestPattern.cs
  A ScriptableObject, a settings file stored as an asset in the project. 
  Each asset describes one test configuration, and it's created through Create -> Perimetry -> Test Pattern.
  Fields: pattern name, source (24-2 preset, 30-2 preset, or a custom list of points), stimulus size in degrees (0.43° is Goldmann size III, the clinical standard).
  -GetPoints(rightEye) returns the point list for the chosen source and eye.

-----------------------------StimulusController.cs---------------------------------------------
-----------------------------------------------------------------------------------------------

Runs the stimulus presentation sequence. It's attached to StimulusRig, which is a child of the main camera. 
Everything the script places is a child of the rig, so all positions are head-locked: they move with the head,
and each stimulus lands at the same angle in the patient's vision regardless of head movement.

-Settings
-----------
    Fixation	            [Reference to the fixation target object]
    Stimulus	            [Reference to the stimulus object (a sphere, child of StimulusRig)]
    Pattern	              [The TestPattern asset to run]
    Distance	            [How far in front of the eye objects are drawn (3 m). Any distance works, because sizes are calculated as angles]
    Fixation Size Deg	    [Angular size of the fixation target (default 0.5°)]
    Duration Frames	      [Number of display frames each stimulus is shown. 200 ms = 14 frames at 72 Hz, 18 at 90 Hz, 24 at 120 Hz]
    Min / Max Gap Seconds	[Range for the random pause between stimuli (default 0.8–1.4 s), so the timing can't be predicted]
    Right Eye	            [Selects the right-eye layout when ticked, the left-eye (mirrored) layout when unticked]
    Show Debug Grid	      [When ticked, displays all test points at once instead of running the test, for checking the layout]
    Pattern	              [The TestPattern asset that supplies the test points and stimulus size. Must be assigned]
-Properties and functions
    sizeDeg: a read-only property that returns the stimulus size from the assigned pattern asset (pattern.stimulusSizeDeg). 
            It's re-read every time it's used, so a size change on the pattern asset applies immediately.
    GetTestPoints(): returns the list of test points for the selected eye from the assigned pattern asset. 
                  Despite the name, it returns whatever pattern is assigned (e.g. 30-2 or custom), not only the 24-2.
    DirFromField(deg): converts a test location in degrees (x = horizontal, y = vertical, relative to fixation) into a 3D unit direction from the eye. 
                      It calculates eccentricity (angular distance from fixation) and meridian (direction around fixation), 
                      so a point at, for example, (9°, 15°) appears 17.5° from fixation in the correct direction.
    Diameter(): returns the physical diameter a stimulus needs at the set distance to cover sizeDeg degrees, 
              using 2 × distance × tan(sizeDeg / 2).
    Place(t, deg): moves an object to the position for a test location (direction × distance) and sets its size using Diameter().
    Shuffle(list): randomizes the order of the test points with a Fisher–Yates shuffle, 
                so the patient can't anticipate where the next stimulus will appear.
    ShowGrid(pts): debug function. Creates a copy of the stimulus at every test point so the full layout can be checked visually.
    Start(): runs once when the scene starts. It: 
            1.Places the fixation target straight ahead at the set distance and sizes it to fixationSizeDeg.
            2.Gets the test points from the pattern and logs the point count to the Console (54 for the 24-2).
            3.Hides the stimulus.
            4.If Show Debug Grid is ticked, draws all points and stops.
            5.Otherwise, shuffles the points, and for each point:
                                                places the stimulus,
                                                shows it for durationFrames frames,
                                                hides it,
                                                waits a random gap.
            6.Logs "Test sequence complete" at the end.

Current Limitations
--------------------
    Patient responses aren't recorded yet. The sequence runs the same whether or not the patient responds.
    Results aren't saved.
    Stimuli are shown to both eyes.
    Stimulus brightness is fixed by the stimulus material.
    durationFrames must be set by hand to match the headset's refresh rate.
    
