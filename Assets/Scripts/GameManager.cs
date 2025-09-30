using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject gameCam;
    public GameObject roadPrefab;  // Drag your Road prefab here
    public GameObject potholePrefab; // Drag your Pothole prefab here
    public GameObject playerCar;   // Drag your car GameObject here
    public GameObject drivingUI;   // Drag your DrivingUI GameObject here
    public GameObject gameOverUI;  // Drag your GameOver UI GameObject here
    public GameObject menuUI;      // Drag your Menu UI GameObject here
    public Text speedText;         // Drag your Speed Text UI element here
    public Slider healthSlider;    // Drag your Health Slider UI element here
    public Text scoreText;         // Drag your Score Text UI element here
    public Text highScoreText;     // Drag your High Score Text UI element here
    
    [Header("Road Settings")]
    public float roadSpacing = 19.12997f;  // Distance between road segments (14.25 - (-4.87997) = 19.12997)
    public float roadSpawnDistance = 80f;  // How far ahead to spawn roads (increased for reaction time)
    public float roadDeleteDistance = 30f; // How far behind to delete roads
    
    [Header("Car Movement")]
    public float carSpeed = 15f;  // Starting speed of the car
    public float laneChangeDuration = 0.5f;  // Time to change lanes (for smooth movement)
    public float speedIncreaseInterval = 10f;  // Time between speed increases (seconds)
    public float speedIncreaseAmount = 1f;  // How much speed increases each time
    
    [Header("Lane Settings")]
    public float leftLaneX = 6.49f;   // X position for left lane
    public float rightLaneX = 14f;    // X position for right lane
    
    [Header("Camera Effects")]
    public float bobIntensity = 0.1f;  // How much the camera bobs
    public float bobSpeed = 5f;  // Speed of camera bobbing
    public float shakeIntensity = 0.2f;  // Camera shake intensity during lane change
    public float shakeDuration = 0.3f;  // How long camera shakes during lane change
    
    [Header("Camera Swerve Settings")]
    public float swerveIntensity = 2f;  // How much the camera swerves during lane changes
    public float swerveDuration = 0.4f;  // How long the swerve effect lasts
    public AnimationCurve swerveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);  // Curve for swerve animation
    
    [Header("Health System")]
    public float maxHealth = 100f;  // Maximum health of the car
    public float testDamageInterval = 5f;  // Time between test damage (for testing purposes)
    
    [Header("Building System")]
    public GameObject[] buildingPrefabs;  // Drag your building prefabs here - will be randomly selected
    public float buildingSpawnChance = 0.8f;  // 80% chance to spawn buildings on each road segment
    public bool spawnBuildingsOnBothSides = true;  // Spawn buildings on both left and right sides
    public float leftBuildingX = -14.26042f;   // X offset for left side buildings
    public float rightBuildingX = 14.26042f;   // X offset for right side buildings (mirrored)
    public float buildingY = 0f;               // Y offset for buildings
    public float buildingZ = 0.07999992f;      // Z offset for buildings
    public Vector3 buildingRandomnessRange = new Vector3(1.5f, 0f, 2f); // Random offset range for buildings (X, Y, Z)
    
    [Header("Ground Objects System")]
    public GameObject[] groundObjectPrefabs;  // Drag your ground object prefabs here - will be randomly selected
    public float groundObjectSpawnChance = 0.7f;  // 70% chance to spawn ground objects on each road segment
    public bool spawnGroundObjectsOnBothSides = true;  // Spawn ground objects on both left and right sides
    public float leftGroundObjectX = -16.12832f;   // X offset for left side ground objects
    public float rightGroundObjectX = 16.12832f;   // X offset for right side ground objects (mirrored)
    public float groundObjectY = -0.3039995f;      // Y offset for ground objects
    public float groundObjectZ = 0.8842001f;       // Z offset for ground objects
    public Vector3 groundObjectRandomnessRange = new Vector3(2f, 0.2f, 3f); // Random offset range for ground objects (X, Y, Z)
    
    [Header("Pothole System")]
    public float basePotholeSpawnChance = 0.2f;  // Base 20% chance to spawn pothole on each road segment
    public float maxPotholeSpawnChance = 0.8f;   // Maximum 80% chance at high scores
    public float difficultyIncreaseRate = 0.01f; // How much spawn chance increases per point (1% per point)
    public int scoreThresholdForIncrease = 10;   // Score threshold before difficulty starts increasing
    public float potholeDamage = 20f;  // Damage dealt by hitting a pothole
    public float leftLanePotholeX = -3.191818f;   // X offset for left lane pothole
    public float rightLanePotholeX = 3.191818f;   // X offset for right lane pothole (mirrored)
    public float potholeY = -0.05229943f;         // Y offset for pothole
    public float potholeZ = 2.0233f;              // Z offset for pothole
    
    [Header("Game Over Settings")]
    public float gameOverDisplayTime = 15f;  // How long to show game over screen
    
    [Header("Day-Night Cycle System")]
    public Light directionalLight;  // Drag your main directional light here
    public GameObject[] nightLights;  // Drag your night light GameObjects here (streetlights, building lights, etc.)
    public float middayRotation = 50f;  // X rotation for midday (bright sun)
    public float afternoonRotation = 180f;  // X rotation for late afternoon
    public float nightRotation = 200f;  // X rotation for night
    public float dawnRotation = 365f;  // X rotation for dawn (cycle restart)
    public int scoreForDay = 25;       // Score needed to reach afternoon
    public int scoreForAfternoon = 50; // Score needed to reach night  
    public int scoreForNight = 75;     // Score needed to reach dawn
    public int scoreForDawn = 100;     // Score needed to complete cycle (restart to day)
    
    [Header("Scoring System")]
    public float scoreInterval = 5f;  // Time interval to award points (5 seconds)
    public int pointsPerInterval = 2; // Points awarded every interval
    
    private bool gameStarted = false;
    private float lastRoadZ = 14.25f;  // Z position of the last spawned road
    private Vector3 initialRoadPosition = new Vector3(10.66042f, -4.768372e-07f, -4.87997f);
    private System.Collections.Generic.List<GameObject> roadSegments = new System.Collections.Generic.List<GameObject>();
    private System.Collections.Generic.List<GameObject> potholeList = new System.Collections.Generic.List<GameObject>();
    private System.Collections.Generic.List<GameObject> buildingList = new System.Collections.Generic.List<GameObject>(); // Track spawned buildings
    private System.Collections.Generic.List<GameObject> groundObjectList = new System.Collections.Generic.List<GameObject>(); // Track spawned ground objects
    
    // Lane switching variables
    private bool isChangingLanes = false;
    private bool isInLeftLane = true;  // Start in left lane
    private Vector3 targetPosition;
    private Vector3 startPosition;
    private float laneChangeTimer = 0f;
    
    // Speed system variables
    private float speedTimer = 0f;
    private float currentSpeed;
    
    // Health system variables
    private float currentHealth;
    private float damageTimer = 0f;
    
    // Scoring system variables
    private int currentScore = 0;
    private int highScore = 0;
    private float scoreTimer = 0f;
    private const string HIGH_SCORE_KEY = "HighScore"; // PlayerPrefs key for high score
    
    // Day-Night cycle variables
    private enum TimeOfDay { Day, Afternoon, Night, Dawn }
    private TimeOfDay currentTimeOfDay = TimeOfDay.Day;
    private bool nightLightsActive = false;
    
    // Camera effects variables
    private Vector3 originalCameraPosition;
    private float bobTimer = 0f;
    private bool isShaking = false;
    private float shakeTimer = 0f;
    
    // Camera swerve variables
    private bool isSwerving = false;
    private float swerveTimer = 0f;
    private float swerveDirection = 0f; // -1 for left swerve, 1 for right swerve
    
    // Initial positions for reset
    private Vector3 initialCarPosition;
    private Vector3 initialCameraPosition;
    
    void Start()
    {
        InitializeGame();
        
        // Initialize the swerve curve if it's not set
        if (swerveCurve.keys.Length == 0)
        {
            swerveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        }
    }
    
    void InitializeGame()
    {
        currentSpeed = carSpeed;  // Initialize current speed
        currentHealth = maxHealth; // Initialize health to maximum
        speedTimer = 0f;
        damageTimer = 0f;
        
        // Initialize scoring system
        currentScore = 0;
        scoreTimer = 0f;
        LoadHighScore(); // Load high score from PlayerPrefs
        
        // Store initial positions for reset
        if (playerCar != null)
        {
            initialCarPosition = playerCar.transform.position;
        }
        
        // Store original camera position for effects
        if (gameCam != null)
        {
            originalCameraPosition = gameCam.transform.localPosition;
            initialCameraPosition = gameCam.transform.position;
        }
        
        // Initialize UI elements
        UpdateHealthSlider();
        UpdateScoreDisplay();
        UpdateHighScoreDisplay();
        
        // Reset lane variables
        isInLeftLane = true;
        isChangingLanes = false;
        
        // Reset camera swerve variables
        isSwerving = false;
        swerveTimer = 0f;
        swerveDirection = 0f;
        
        // Initialize day-night cycle
        InitializeDayNightCycle();
        
        // Clear any existing road segments, potholes, buildings, and ground objects
        ClearAllRoadSegments();
        ClearAllPotholes();
        ClearAllBuildings();
        ClearAllGroundObjects();
        lastRoadZ = 14.25f;
        
        // Make sure correct UI is active
        if (drivingUI != null) drivingUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (menuUI != null) menuUI.SetActive(true);
    }

    void Update()
    {
        if (gameStarted)
        {
            // Update speed over time
            UpdateSpeed();
            
            // Handle input for lane switching
            HandleLaneSwitching();
            
            // Move the car forward
            if (playerCar != null)
            {
                playerCar.transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
            }
            
            // Handle lane changing movement
            HandleLaneMovement();
            
            // Handle camera effects
            HandleCameraEffects();
            
            // Update speed display
            UpdateSpeedDisplay();
            
            // Update health slider
            UpdateHealthSlider();
            
            // Update scoring system
            UpdateScoring();
            
            // Update day-night cycle based on score
            UpdateDayNightCycle();
            
            // Test damage system (remove this in final version)
            HandleTestDamage();
            
            // Check if we need to spawn more road segments
            if (playerCar != null && playerCar.transform.position.z > (lastRoadZ - roadSpawnDistance))
            {
                SpawnRoadSegment();
            }
            
            // Delete road segments that are too far behind
            DeleteOldRoadSegments();
            
            // Delete old potholes that are too far behind
            DeleteOldPotholes();
            
            // Delete old buildings that are too far behind
            DeleteOldBuildings();
            
            // Delete old ground objects that are too far behind
            DeleteOldGroundObjects();
            
            // Check for pothole collisions manually (backup method)
            CheckPotholeCollisions();
        }
    }
    
    // Scoring system methods
    private void UpdateScoring()
    {
        // Increment score timer
        scoreTimer += Time.deltaTime;
        
        // Award points every scoreInterval seconds
        if (scoreTimer >= scoreInterval)
        {
            currentScore += pointsPerInterval;
            scoreTimer = 0f; // Reset timer
            
            // Update score display
            UpdateScoreDisplay();
            
            Debug.Log($"Score updated! Current score: {currentScore}. Pothole spawn chance: {CalculatePotholeSpawnChance() * 100:F1}%");
        }
    }
    
    private void LoadHighScore()
    {
        // Load high score from PlayerPrefs (default to 0 if doesn't exist)
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        Debug.Log($"Loaded high score: {highScore}");
    }
    
    private void SaveHighScore()
    {
        // Save high score to PlayerPrefs
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save(); // Force save to disk
        Debug.Log($"Saved new high score: {highScore}");
    }
    
    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
    }
    
    private void UpdateHighScoreDisplay()
    {
        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + highScore.ToString();
        }
    }
    
    private void CheckAndUpdateHighScore()
    {
        // Check if current score beats high score
        if (currentScore > highScore)
        {
            highScore = currentScore;
            SaveHighScore(); // Save to PlayerPrefs
            UpdateHighScoreDisplay(); // Update UI
            
            Debug.Log($"NEW HIGH SCORE! {highScore}");
            
            // Optional: Add visual feedback for new high score
            // You could trigger particle effects, sound effects, etc. here
        }
    }
    
    // Calculate dynamic pothole spawn chance based on current score
    private float CalculatePotholeSpawnChance()
    {
        // If score is below threshold, use base spawn chance
        if (currentScore < scoreThresholdForIncrease)
        {
            return basePotholeSpawnChance;
        }
        
        // Calculate how many points above the threshold
        int pointsAboveThreshold = currentScore - scoreThresholdForIncrease;
        
        // Calculate increased spawn chance
        float increasedChance = basePotholeSpawnChance + (pointsAboveThreshold * difficultyIncreaseRate);
        
        // Clamp to maximum spawn chance
        float finalChance = Mathf.Clamp(increasedChance, basePotholeSpawnChance, maxPotholeSpawnChance);
        
        return finalChance;
    }
    
    // Day-Night Cycle System methods
    private void UpdateDayNightCycle()
    {
        // Determine what time of day it should be based on score
        TimeOfDay targetTimeOfDay = CalculateTimeOfDay();
        
        // Only update if time of day has changed
        if (targetTimeOfDay != currentTimeOfDay)
        {
            currentTimeOfDay = targetTimeOfDay;
            SetLightRotationForTimeOfDay(currentTimeOfDay);
            UpdateNightLights();
            
            Debug.Log($"Time of day changed to: {currentTimeOfDay}. Current score: {currentScore}");
        }
    }

    private TimeOfDay CalculateTimeOfDay()
    {
        // Calculate cycle progress (0-1 within the full cycle)
        int cycleScore = currentScore % scoreForDawn;
        
        if (cycleScore >= scoreForNight)
        {
            return TimeOfDay.Dawn;
        }
        else if (cycleScore >= scoreForAfternoon)
        {
            return TimeOfDay.Night;
        }
        else if (cycleScore >= scoreForDay)
        {
            return TimeOfDay.Afternoon;
        }
        else
        {
            return TimeOfDay.Day;
        }
    }

    private void SetLightRotationForTimeOfDay(TimeOfDay timeOfDay)
    {
        if (directionalLight == null) return;
        
        float targetRotation;
        
        switch (timeOfDay)
        {
            case TimeOfDay.Day:
                targetRotation = middayRotation;
                break;
            case TimeOfDay.Afternoon:
                targetRotation = afternoonRotation;
                break;
            case TimeOfDay.Night:
                targetRotation = nightRotation;
                break;
            case TimeOfDay.Dawn:
                targetRotation = dawnRotation;
                break;
            default:
                targetRotation = middayRotation;
                break;
        }
        
        // Set the rotation immediately to the fixed point
        directionalLight.transform.rotation = Quaternion.Euler(
            targetRotation, 
            directionalLight.transform.eulerAngles.y, 
            directionalLight.transform.eulerAngles.z
        );
        
        Debug.Log($"Set light rotation to {targetRotation}° for {timeOfDay}");
    }

    private void UpdateNightLights()
    {
        // Night lights should be active during Night and Dawn phases
        bool shouldNightLightsBeActive = (currentTimeOfDay == TimeOfDay.Night || currentTimeOfDay == TimeOfDay.Dawn);
        
        if (shouldNightLightsBeActive != nightLightsActive)
        {
            nightLightsActive = shouldNightLightsBeActive;
            ToggleNightLights(nightLightsActive);
        }
    }

    private void ToggleNightLights(bool activate)
    {
        if (nightLights != null)
        {
            foreach (GameObject lightObject in nightLights)
            {
                if (lightObject != null)
                {
                    lightObject.SetActive(activate);
                }
            }
            
            Debug.Log($"Night lights {(activate ? "activated" : "deactivated")} during {currentTimeOfDay}");
        }
    }

    // Initialize day-night cycle
    private void InitializeDayNightCycle()
    {
        currentTimeOfDay = TimeOfDay.Day;
        nightLightsActive = false;
        SetLightRotationForTimeOfDay(currentTimeOfDay);
        ToggleNightLights(false);
    }
    
    // Get current time of day as a string (for UI display)
    public string GetCurrentTimeOfDay()
    {
        return currentTimeOfDay.ToString();
    }

    // Get progress within current cycle (0-100%)
    public float GetCycleProgress()
    {
        int cycleScore = currentScore % scoreForDawn;
        return ((float)cycleScore / scoreForDawn) * 100f;
    }
    
    public float GetCurrentDifficultyPercentage()
    {
        float currentChance = CalculatePotholeSpawnChance();
        float difficultyRange = maxPotholeSpawnChance - basePotholeSpawnChance;
        float currentDifficulty = currentChance - basePotholeSpawnChance;
        return (currentDifficulty / difficultyRange) * 100f;
    }
    
    // Backup collision detection method using distance checking
    private void CheckPotholeCollisions()
    {
        if (playerCar == null || potholeList.Count == 0) return;
        
        Vector3 carPosition = playerCar.transform.position;
        
        for (int i = potholeList.Count - 1; i >= 0; i--)
        {
            if (potholeList[i] != null)
            {
                Vector3 potholePosition = potholeList[i].transform.position;
                float distance = Vector3.Distance(carPosition, potholePosition);
                
                // Check if car is close enough to pothole (collision distance)
                if (distance < 3.0f) // Adjust this distance as needed
                {
                    PotholeCollision potholeScript = potholeList[i].GetComponent<PotholeCollision>();
                    if (potholeScript != null && !potholeScript.hasDealtDamage)
                    {
                        // Deal damage
                        DealDamage(potholeDamage);
                        potholeScript.hasDealtDamage = true;
                        
                        Debug.Log($"Manual collision detection: Car hit pothole! Distance: {distance}, Dealt {potholeDamage} damage.");
                        
                        // Optional: Add visual feedback
                        // StartCameraShake();
                    }
                }
            }
        }
    }
    
    // Function to attach to the play button
    public void StartGame()
    {
        if (gameCam != null && IsGameCamMoving())
        {
            gameStarted = true;
            
            // Activate driving UI
            ActivateDrivingUI();
            
            // Deactivate menu UI
            if (menuUI != null) menuUI.SetActive(false);
            
            // Spawn the first road segment in front
            SpawnRoadSegment();
        }
    }
    
    // Function to activate driving UI - can be linked to play button
    public void ActivateDrivingUI()
    {
        if (drivingUI != null)
        {
            drivingUI.SetActive(true);
        }
    }
    
    private bool IsGameCamMoving()
    {
        // Simple check - you might want to modify this based on how your camera moves
        // This checks if the camera's velocity is greater than a small threshold
        Rigidbody camRb = gameCam.GetComponent<Rigidbody>();
        if (camRb != null)
        {
            return camRb.linearVelocity.magnitude > 0.1f;
        }
        
        // Alternative: check if position changed from last frame
        // You'd need to store lastCameraPosition as a class variable
        return true; // For now, always return true - modify as needed
    }
    
    private void SpawnRoadSegment()
    {
        if (roadPrefab != null)
        {
            // Calculate next road position
            Vector3 newRoadPosition = new Vector3(
                initialRoadPosition.x,  // x = 10.66042
                initialRoadPosition.y,  // y = -4.768372e-07
                lastRoadZ + roadSpacing // z = previous + spacing
            );
            
            // Instantiate new road segment
            GameObject newRoad = Instantiate(roadPrefab, newRoadPosition, Quaternion.identity);
            
            // Add to our list for tracking
            roadSegments.Add(newRoad);
            
            // Update last road Z position
            lastRoadZ = newRoadPosition.z;
            
            // Try to spawn a pothole on this road segment
            TrySpawnPothole(newRoadPosition);
            
            // Try to spawn buildings alongside this road segment
            TrySpawnBuildings(newRoadPosition);
            
            // Try to spawn ground objects alongside this road segment
            TrySpawnGroundObjects(newRoadPosition);
        }
    }
    
    private void DeleteOldRoadSegments()
    {
        if (playerCar == null) return;
        
        // Loop through road segments and remove ones that are too far behind
        for (int i = roadSegments.Count - 1; i >= 0; i--)
        {
            if (roadSegments[i] != null)
            {
                float distanceBehind = playerCar.transform.position.z - roadSegments[i].transform.position.z;
                
                if (distanceBehind > roadDeleteDistance)
                {
                    // Destroy the road GameObject
                    Destroy(roadSegments[i]);
                    // Remove from list
                    roadSegments.RemoveAt(i);
                }
            }
            else
            {
                // Remove null entries
                roadSegments.RemoveAt(i);
            }
        }
    }
    
    private void ClearAllRoadSegments()
    {
        // Clear all existing road segments
        foreach (GameObject road in roadSegments)
        {
            if (road != null)
            {
                Destroy(road);
            }
        }
        roadSegments.Clear();
    }
    
    private void ClearAllPotholes()
    {
        // Clear all existing potholes
        foreach (GameObject pothole in potholeList)
        {
            if (pothole != null)
            {
                Destroy(pothole);
            }
        }
        potholeList.Clear();
    }
    
    private void ClearAllBuildings()
    {
        // Clear all existing buildings
        foreach (GameObject building in buildingList)
        {
            if (building != null)
            {
                Destroy(building);
            }
        }
        buildingList.Clear();
    }
    
    private void ClearAllGroundObjects()
    {
        // Clear all existing ground objects
        foreach (GameObject groundObject in groundObjectList)
        {
            if (groundObject != null)
            {
                Destroy(groundObject);
            }
        }
        groundObjectList.Clear();
    }
    
    private void TrySpawnGroundObjects(Vector3 roadPosition)
    {
        // Check if we have any ground object prefabs to spawn
        if (groundObjectPrefabs == null || groundObjectPrefabs.Length == 0) return;
        
        // Random chance to spawn ground objects
        if (Random.Range(0f, 1f) <= groundObjectSpawnChance)
        {
            // Spawn ground object on left side
            SpawnGroundObjectOnSide(roadPosition, true);
            
            // Spawn ground object on right side if enabled
            if (spawnGroundObjectsOnBothSides)
            {
                SpawnGroundObjectOnSide(roadPosition, false);
            }
        }
    }
    
    private void SpawnGroundObjectOnSide(Vector3 roadPosition, bool isLeftSide)
    {
        // Randomly select a ground object prefab
        GameObject selectedGroundObjectPrefab = groundObjectPrefabs[Random.Range(0, groundObjectPrefabs.Length)];
        
        if (selectedGroundObjectPrefab == null) return;
        
        // Calculate ground object position relative to road
        float groundObjectXOffset = isLeftSide ? leftGroundObjectX : rightGroundObjectX;
        
        // Add randomness to the position
        Vector3 randomOffset = new Vector3(
            Random.Range(-groundObjectRandomnessRange.x, groundObjectRandomnessRange.x),
            Random.Range(-groundObjectRandomnessRange.y, groundObjectRandomnessRange.y),
            Random.Range(-groundObjectRandomnessRange.z, groundObjectRandomnessRange.z)
        );
        
        Vector3 groundObjectPosition = new Vector3(
            roadPosition.x + groundObjectXOffset + randomOffset.x,  // Road X + ground object side offset + random X
            roadPosition.y + groundObjectY + randomOffset.y,        // Road Y + ground object Y offset + random Y
            roadPosition.z + groundObjectZ + randomOffset.z         // Road Z + ground object Z offset + random Z
        );
        
        // Instantiate ground object
        GameObject newGroundObject = Instantiate(selectedGroundObjectPrefab, groundObjectPosition, Quaternion.identity);
        
        // Add to ground object list for cleanup
        groundObjectList.Add(newGroundObject);
        
        Debug.Log($"Spawned ground object '{selectedGroundObjectPrefab.name}' on {(isLeftSide ? "left" : "right")} side at position: {groundObjectPosition}");
    }
    
    private void DeleteOldGroundObjects()
    {
        if (playerCar == null) return;
        
        // Loop through ground objects and remove ones that are too far behind
        for (int i = groundObjectList.Count - 1; i >= 0; i--)
        {
            if (groundObjectList[i] != null)
            {
                float distanceBehind = playerCar.transform.position.z - groundObjectList[i].transform.position.z;
                
                if (distanceBehind > roadDeleteDistance)
                {
                    // Destroy the ground object GameObject
                    Destroy(groundObjectList[i]);
                    // Remove from list
                    groundObjectList.RemoveAt(i);
                }
            }
            else
            {
                // Remove null entries
                groundObjectList.RemoveAt(i);
            }
        }
    }
    
    private void TrySpawnBuildings(Vector3 roadPosition)
    {
        // Check if we have any building prefabs to spawn
        if (buildingPrefabs == null || buildingPrefabs.Length == 0) return;
        
        // Random chance to spawn buildings
        if (Random.Range(0f, 1f) <= buildingSpawnChance)
        {
            // Spawn building on left side
            SpawnBuildingOnSide(roadPosition, true);
            
            // Spawn building on right side if enabled
            if (spawnBuildingsOnBothSides)
            {
                SpawnBuildingOnSide(roadPosition, false);
            }
        }
    }
    
    private void SpawnBuildingOnSide(Vector3 roadPosition, bool isLeftSide)
    {
        // Randomly select a building prefab
        GameObject selectedBuildingPrefab = buildingPrefabs[Random.Range(0, buildingPrefabs.Length)];
        
        if (selectedBuildingPrefab == null) return;
        
        // Calculate building position relative to road
        float buildingXOffset = isLeftSide ? leftBuildingX : rightBuildingX;
        
        // Add randomness to the position
        Vector3 randomOffset = new Vector3(
            Random.Range(-buildingRandomnessRange.x, buildingRandomnessRange.x),
            Random.Range(-buildingRandomnessRange.y, buildingRandomnessRange.y),
            Random.Range(-buildingRandomnessRange.z, buildingRandomnessRange.z)
        );
        
        Vector3 buildingPosition = new Vector3(
            roadPosition.x + buildingXOffset + randomOffset.x,  // Road X + building side offset + random X
            roadPosition.y + buildingY + randomOffset.y,        // Road Y + building Y offset + random Y
            roadPosition.z + buildingZ + randomOffset.z         // Road Z + building Z offset + random Z
        );
        
        // Instantiate building
        GameObject newBuilding = Instantiate(selectedBuildingPrefab, buildingPosition, Quaternion.identity);
        
        // Add to building list for cleanup
        buildingList.Add(newBuilding);
        
        Debug.Log($"Spawned building '{selectedBuildingPrefab.name}' on {(isLeftSide ? "left" : "right")} side at position: {buildingPosition}");
    }
    
    private void DeleteOldBuildings()
    {
        if (playerCar == null) return;
        
        // Loop through buildings and remove ones that are too far behind
        for (int i = buildingList.Count - 1; i >= 0; i--)
        {
            if (buildingList[i] != null)
            {
                float distanceBehind = playerCar.transform.position.z - buildingList[i].transform.position.z;
                
                if (distanceBehind > roadDeleteDistance)
                {
                    // Destroy the building GameObject
                    Destroy(buildingList[i]);
                    // Remove from list
                    buildingList.RemoveAt(i);
                }
            }
            else
            {
                // Remove null entries
                buildingList.RemoveAt(i);
            }
        }
    }
    
    private void TrySpawnPothole(Vector3 roadPosition)
    {
        if (potholePrefab == null) return;
        
        // Calculate dynamic pothole spawn chance based on current score
        float currentSpawnChance = CalculatePotholeSpawnChance();
        
        // Random chance to spawn a pothole using dynamic chance
        if (Random.Range(0f, 1f) <= currentSpawnChance)
        {
            // Randomly choose left or right lane
            bool spawnInLeftLane = Random.Range(0f, 1f) <= 0.5f;
            
            // Calculate pothole position relative to road
            float potholeXOffset = spawnInLeftLane ? leftLanePotholeX : rightLanePotholeX;
            
            Vector3 potholePosition = new Vector3(
                roadPosition.x + potholeXOffset,  // Road X + lane offset
                roadPosition.y + potholeY,        // Road Y + pothole Y offset
                roadPosition.z + potholeZ         // Road Z + pothole Z offset
            );
            
            // Instantiate pothole
            GameObject newPothole = Instantiate(potholePrefab, potholePosition, Quaternion.identity);
            
            // Add a large trigger collider for better detection
            SphereCollider triggerCollider = newPothole.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 3.0f; // Large radius for easier detection
            
            // Add the collision script
            PotholeCollision potholeScript = newPothole.AddComponent<PotholeCollision>();
            potholeScript.gameManager = this;
            potholeScript.damage = potholeDamage;
            
            // Add to pothole list for cleanup
            potholeList.Add(newPothole);
            
            Debug.Log($"Spawned pothole in {(spawnInLeftLane ? "left" : "right")} lane at position: {potholePosition}. Current spawn chance: {currentSpawnChance:F2} ({currentSpawnChance * 100:F1}%)");
        }
    }
    
    private void DeleteOldPotholes()
    {
        if (playerCar == null) return;
        
        // Loop through potholes and remove ones that are too far behind
        for (int i = potholeList.Count - 1; i >= 0; i--)
        {
            if (potholeList[i] != null)
            {
                float distanceBehind = playerCar.transform.position.z - potholeList[i].transform.position.z;
                
                if (distanceBehind > roadDeleteDistance)
                {
                    // Destroy the pothole GameObject
                    Destroy(potholeList[i]);
                    // Remove from list
                    potholeList.RemoveAt(i);
                }
            }
            else
            {
                // Remove null entries
                potholeList.RemoveAt(i);
            }
        }
    }
    
    // Optional: Function to stop the game
    public void StopGame()
    {
        gameStarted = false;
    }
    
    private void HandleLaneSwitching()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (isChangingLanes)
            {
                // FIXED: Immediate lane change cancellation
                // If currently moving to right lane and A is pressed, cancel and go to left lane
                if (keyboard.aKey.wasPressedThisFrame && !isInLeftLane)
                {
                    StartLaneChange(leftLaneX, true);
                }
                // If currently moving to left lane and D is pressed, cancel and go to right lane
                else if (keyboard.dKey.wasPressedThisFrame && isInLeftLane)
                {
                    StartLaneChange(rightLaneX, false);
                }
            }
            else
            {
                // Normal lane switching when not currently changing lanes
                if (keyboard.aKey.wasPressedThisFrame && !isInLeftLane)
                {
                    // Switch to left lane
                    StartLaneChange(leftLaneX, true);
                }
                else if (keyboard.dKey.wasPressedThisFrame && isInLeftLane)
                {
                    // Switch to right lane
                    StartLaneChange(rightLaneX, false);
                }
            }
        }
    }
    
    private void StartLaneChange(float targetX, bool targetIsLeft)
    {
        if (playerCar != null)
        {
            isChangingLanes = true;
            bool wasInLeftLane = isInLeftLane; // Store where we were coming from
            isInLeftLane = targetIsLeft;
            startPosition = playerCar.transform.position;
            targetPosition = new Vector3(targetX, playerCar.transform.position.y, playerCar.transform.position.z);
            laneChangeTimer = 0f;
            
            // Start camera effects
            StartCameraShake();
            StartCameraSwerve(targetIsLeft, wasInLeftLane);
        }
    }
    
    private void StartCameraSwerve(bool movingToLeft, bool wasInLeft)
    {
        isSwerving = true;
        swerveTimer = 0f;
        
        // Determine swerve direction based on movement
        // When moving to left lane, camera should swerve right (positive)
        // When moving to right lane, camera should swerve left (negative)
        if (movingToLeft)
        {
            swerveDirection = 1f; // Camera swerves right when car goes left
        }
        else
        {
            swerveDirection = -1f; // Camera swerves left when car goes right
        }
        
        Debug.Log($"Starting camera swerve: Moving to {(movingToLeft ? "left" : "right")} lane, camera swerving {(swerveDirection > 0 ? "right" : "left")}");
    }
    
    private void HandleLaneMovement()
    {
        if (isChangingLanes && playerCar != null)
        {
            laneChangeTimer += Time.deltaTime;
            float progress = laneChangeTimer / laneChangeDuration;
            
            if (progress >= 1f)
            {
                // Lane change complete
                progress = 1f;
                isChangingLanes = false;
            }
            
            // Smooth interpolation between start and target position
            Vector3 currentPos = playerCar.transform.position;
            float newX = Mathf.Lerp(startPosition.x, targetPosition.x, progress);
            playerCar.transform.position = new Vector3(newX, currentPos.y, currentPos.z);
        }
    }
    
    private void UpdateSpeed()
    {
        speedTimer += Time.deltaTime;
        
        if (speedTimer >= speedIncreaseInterval)
        {
            currentSpeed += speedIncreaseAmount;
            speedTimer = 0f;
        }
    }
    
    private void HandleCameraEffects()
    {
        if (gameCam != null)
        {
            Vector3 cameraPos = originalCameraPosition;
            
            // Camera bobbing based on speed
            bobTimer += Time.deltaTime * bobSpeed * (currentSpeed / carSpeed);
            float bobOffset = Mathf.Sin(bobTimer) * bobIntensity * (currentSpeed / carSpeed);
            cameraPos.y += bobOffset;
            
            // Camera swerve during lane changes
            if (isSwerving)
            {
                swerveTimer += Time.deltaTime;
                float swerveProgress = swerveTimer / swerveDuration;
                
                if (swerveProgress >= 1f)
                {
                    isSwerving = false;
                    swerveTimer = 0f;
                }
                else
                {
                    // Apply swerve using animation curve for smooth motion
                    float curveValue = swerveCurve.Evaluate(swerveProgress);
                    // Create a smooth swerve that goes out and comes back
                    float swerveAmount = Mathf.Sin(swerveProgress * Mathf.PI) * swerveIntensity * swerveDirection;
                    cameraPos.x += swerveAmount;
                    
                    // Optional: Add slight rotation for more realistic swerve
                    if (gameCam.transform.parent == null)
                    {
                        float rotationAmount = swerveAmount * 2f; // Adjust multiplier for desired rotation
                        gameCam.transform.localRotation = Quaternion.Euler(0, 0, -rotationAmount);
                    }
                }
            }
            else
            {
                // Reset rotation when not swerving
                if (gameCam.transform.parent == null)
                {
                    gameCam.transform.localRotation = Quaternion.identity;
                }
            }
            
            // Camera shake during lane changes (existing shake system)
            if (isShaking)
            {
                shakeTimer += Time.deltaTime;
                if (shakeTimer < shakeDuration)
                {
                    float shakeX = Random.Range(-shakeIntensity, shakeIntensity);
                    float shakeY = Random.Range(-shakeIntensity, shakeIntensity);
                    cameraPos.x += shakeX;
                    cameraPos.y += shakeY;
                }
                else
                {
                    isShaking = false;
                    shakeTimer = 0f;
                }
            }
            
            gameCam.transform.localPosition = cameraPos;
        }
    }
    
    private void StartCameraShake()
    {
        isShaking = true;
        shakeTimer = 0f;
    }
    
    private void UpdateSpeedDisplay()
    {
        if (speedText != null)
        {
            // Display speed rounded to nearest integer with "km/h" unit
            speedText.text = Mathf.RoundToInt(currentSpeed).ToString() + " km/h";
        }
    }
    
    private void UpdateHealthSlider()
    {
        if (healthSlider != null)
        {
            // Make sure the slider's max value is set correctly
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            
            // Alternative method if you prefer using normalized values (0-1)
            // healthSlider.value = currentHealth / maxHealth;
        }
    }
    
    // Function to deal damage to the car - call this from other scripts/objects
    public void DealDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        
        // Clamp health between 0 and maxHealth
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        // Update the health slider
        UpdateHealthSlider();
        
        // Check if car is destroyed
        if (currentHealth <= 0f)
        {
            HandleCarDestroyed();
        }
    }
    
    // Function to heal the car (optional)
    public void HealCar(float healAmount)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthSlider();
    }
    
    private void HandleTestDamage()
    {
        // Test damage system - commented out since we now have pothole damage
        /*
        damageTimer += Time.deltaTime;
        
        if (damageTimer >= testDamageInterval)
        {
            DealDamage(10f); // Deal 10 damage every 5 seconds for testing
            damageTimer = 0f;
        }
        */
    }
    
    private void HandleCarDestroyed()
    {
        // Handle what happens when the car is destroyed (health reaches 0)
        Debug.Log("Car destroyed! Game Over!");
        
        // Check and update high score before stopping the game
        CheckAndUpdateHighScore();
        
        // Stop the game immediately
        StopGame();
        
        // Start the game over sequence
        StartCoroutine(GameOverSequence());
    }
    
    private IEnumerator GameOverSequence()
    {
        // Hide driving UI
        if (drivingUI != null) drivingUI.SetActive(false);
        
        // Show game over screen
        if (gameOverUI != null) gameOverUI.SetActive(true);
        
        // Wait for the specified time
        yield return new WaitForSeconds(gameOverDisplayTime);
        
        // Hide game over screen
        if (gameOverUI != null) gameOverUI.SetActive(false);
        
        // Reset everything and show menu
        ResetGame();
    }
    
    private void ResetGame()
    {
        // Reset car position
        if (playerCar != null)
        {
            playerCar.transform.position = initialCarPosition;
        }
        
        // Reset camera position
        if (gameCam != null)
        {
            gameCam.transform.position = initialCameraPosition;
            gameCam.transform.localPosition = originalCameraPosition;
            gameCam.transform.localRotation = Quaternion.identity; // Reset rotation
        }
        
        // Initialize all game variables
        InitializeGame();
        
        Debug.Log("Game has been reset!");
    }
    
    // Public function to manually reset game (can be called by UI buttons)
    public void ResetGameManually()
    {
        StopAllCoroutines(); // Stop any running game over sequence
        if (gameOverUI != null) gameOverUI.SetActive(false);
        ResetGame();
    }
}