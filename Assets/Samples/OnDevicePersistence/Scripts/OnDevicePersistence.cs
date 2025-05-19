// Copyright 2022-2025 Niantic.

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System;
using UnityEngine.Rendering.PostProcessing;
public class OnDevicePersistence : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField]
    private Mapper _mapper;
    
    [SerializeField]
    private Tracker _tracker;
    
    [Header("UX - Status")]
    [SerializeField]
    private Text _statusText;

    [Header("UX - Create/Load")]
    [SerializeField] 
    private GameObject _createLoadPanel;
    
    [SerializeField]
    private Button _createMapButton;
    
    [SerializeField]
    private Button _loadMapButton;
    
    [Header("UX - Scan Map")]
    [SerializeField] 
    private GameObject _scanMapPanel;
    
    [SerializeField]
    private Button _startScanning;
    
    [SerializeField]
    private Button _exitScanMapButton;

    [Header("UX - Scanning Animation")] 
    [SerializeField]
    private GameObject _scanningAnimationPanel;
    
    [Header("UX - In Game")]
    [SerializeField] 
    private GameObject _inGamePanel;
    
    [SerializeField]
    private Button _placeCubeButton;
    
    [SerializeField]
    private Button _deleteCubesButton;
    
    [SerializeField]
    private Button _exitInGameButton;

    [Header("Prefab to spawn")]
    public GameObject prefabTest;
    GameObject heldObject = null;
    bool spawned = false;
    bool scanFinished = false;
    bool placementConfirmed = false;

    [Header("UX - Music Player")]
    [SerializeField] 
    private GameObject _musicPlayerPanel;

    [SerializeField] 
    private GameObject _miniPlayerPanel;

    [SerializeField] 
    private GameObject _fullPlayerPanel;

    [Header("UX - Mini Player")]
    [SerializeField]
    private Text _songInfoName;
    
    [SerializeField]
    private Button _prevSongButton;
    
    [SerializeField]
    private Button _playSongButton;

    [SerializeField]
    private Button _pauseSongButton;

    [SerializeField]
    private Button _nextSongButton;

    [Header("UX - Full Player")]
    [SerializeField]
    private Button _fullPlayerDropdownButton;

    [SerializeField]
    private GameObject _progressBarPanel;

    GameObject guitarrist;
    GameObject pianist;
    GameObject bassist;
    GameObject drummer;

    Animator guitarristAnimator;
    Animator pianistAnimator;
    Animator bassistAnimator;
    Animator drummerAnimator;

    //files to save to
    public static string k_mapFileName = "ADHocMapFile";
    public static string k_objectsFileName = "ADHocObjectsFile";
    
    /// <summary>
    /// Set up to main menu on start
    /// </summary>
    void Start()
    {   
        SetUp_ScanMenu();
    }

    void Update() {
        if (scanFinished && !placementConfirmed) CreateAndPlaceCube(Vector3.zero);
    }
    
    /// <summary>
    /// Exit to main menu
    /// </summary>
    private void Exit()
    {
        _statusText.text = "";
        
        //make sure all menu are destroyed
        Teardown_InGameMenu();
        Teardown_LocalizeMenu();
        Teardown_ScanningMenu();
        Teardown_CreateMenu();
        
        //tracking if running needs to be stopped on exit.
        StartCoroutine(ClearTrackingAndMappingState());


        //go back to the main menu
        SetUp_CreateMenu();
        
    }
    
    private IEnumerator ClearTrackingAndMappingState()
    {
        // Both ARPersistentAnchorManager and 
        // need to be diabled before calling ClearDeviceMap()

        _mapper.ClearAllState();
        yield return null;

        _tracker.ClearAllState();
        yield return null;
    }
    
    /// <summary>
    /// Create Map / Load map functions
    /// </summary>
    private bool CheckForSavedMap(string MapFileName)
    {
        var path = Path.Combine(Application.persistentDataPath, MapFileName);
        if (System.IO.File.Exists(path))
        {
            return true;
        }
        return false;
    }
    
    private void SetUp_CreateMenu()
    {
        //hide other menus
        Teardown_InGameMenu();
        Teardown_ScanningMenu();
        Teardown_LocalizeMenu();
        
        _createLoadPanel.SetActive(true);
        
        _createMapButton.onClick.AddListener(SetUp_ScanMenu);
        _loadMapButton.onClick.AddListener(SetUp_LocalizeMenu);
        
        _createMapButton.interactable=true;

        //if there is a saved map enable the load button.
        if(CheckForSavedMap(k_mapFileName))
        {
            _loadMapButton.interactable=true;
        }
        else
        {
            _loadMapButton.interactable=false;
        }
    }
    
    private void Teardown_CreateMenu()
    {
        _createLoadPanel.gameObject.SetActive(false);   
        _createMapButton.onClick.RemoveAllListeners();
        _loadMapButton.onClick.RemoveAllListeners();
    }
    
    /// <summary>
    /// Scan Map functions
    /// </summary>
    private void SetUp_ScanMenu()
    {
        Teardown_CreateMenu();
        _exitScanMapButton.enabled = false;

        _scanMapPanel.SetActive(true);
        _startScanning.onClick.AddListener(StartScanning);
        //_exitScanMapButton.onClick.AddListener(Exit);
        
        _startScanning.interactable=true;
        //_exitScanMapButton.interactable=true;
    }
    
    private void Teardown_ScanningMenu()
    {
        _startScanning.onClick.RemoveAllListeners();
        _exitScanMapButton.onClick.RemoveAllListeners();
        _scanMapPanel.gameObject.SetActive(false);
        _mapper._onMappingComplete -= MappingComplete;
        _mapper.StopMapping();
    }
    
    private void StartScanning()
    {
        _startScanning.interactable = false;
        _statusText.text = "Look Around to create map";
        _mapper._onMappingComplete += MappingComplete;
        float time = 5.0f;
        _mapper.RunMappingFor(time);
        
        _scanningAnimationPanel.SetActive(true);
    }
    
    private void MappingComplete(bool success)
    {
        if (success)
        {
            //clear out any cubes
            DeleteCubes();
            _scanningAnimationPanel.SetActive(false);
            
            //jump to localizing.
            SetUp_LocalizeMenu();
        }
        else
        {
            //failed to make a map try again.
            _startScanning.interactable = true;
            _statusText.text = "Map Creation Failed Try Again";
        }
        _mapper._onMappingComplete -= MappingComplete;
    }

    /// <summary>
    /// Localization to Map functions
    /// </summary>
    private void SetUp_LocalizeMenu()
    {
        Teardown_CreateMenu();
        Teardown_ScanningMenu();
        //go to tracking and localise to the map.
        _statusText.text = "Move Phone around to localize to map";
        _tracker._tracking += Localized;
        _tracker.StartTracking();
        
        _scanningAnimationPanel.SetActive(true);
    }
    
    private void Teardown_LocalizeMenu()
    {
        _tracker._tracking -= Localized;
        _scanningAnimationPanel.SetActive(false);
    }
    
    private void Localized(bool localized)
    {
        //once we are localised we can open the main menu.
        if (localized == true)
        {
            _statusText.text = "";
            _tracker._tracking -= Localized;
            SetUp_InGameMenu();
            LoadCubes();
            _scanningAnimationPanel.SetActive(false);
        }
        else
        {
            //failed exit out.
            Exit();
        }
    }
    /// <summary>
    /// In game functions
    /// </summary>
    private void SetUp_InGameMenu()
    {
        scanFinished = true;
        Teardown_LocalizeMenu();
        Teardown_ScanningMenu();
        
        _deleteCubesButton.enabled = false;
        _exitInGameButton.enabled = false;

        _inGamePanel.SetActive(true);
        _placeCubeButton.onClick.AddListener(ConfirmPlacement);
        //_deleteCubesButton.onClick.AddListener(DeleteCubes);
        //_exitInGameButton.onClick.AddListener(Exit);
        
        _placeCubeButton.interactable=true;
        //_exitInGameButton.interactable=true;
    }

    private void ConfirmPlacement()
    {
        if (placementConfirmed) return;

        _placeCubeButton.interactable = false;
        placementConfirmed = true;
        GameObject sizing = heldObject.transform.Find("Sizing").gameObject;
        GameObject ring = sizing.transform.Find("SummonRing").gameObject;
        GameObject stage = sizing.transform.Find("ActualStage").gameObject;

        GameObject band = stage.transform.Find("Band").gameObject;

        GameObject guitarristOuter = band.transform.Find("Guitarrist").gameObject;
        GameObject bassistOuter = band.transform.Find("Bassist").gameObject;
        GameObject pianistOuter = band.transform.Find("Pianist").gameObject;
        GameObject drummerOuter = band.transform.Find("Drummer").gameObject;

        guitarrist = guitarristOuter.transform.Find("Guitarrist").gameObject;
        bassist = bassistOuter.transform.Find("Bassist").gameObject;
        pianist = pianistOuter.transform.Find("Pianist").gameObject;
        drummer = drummerOuter.transform.Find("Drummer").gameObject;

        guitarristAnimator = guitarrist.GetComponent<Animator>();
        bassistAnimator = bassist.GetComponent<Animator>();
        pianistAnimator = pianist.GetComponent<Animator>();
        drummerAnimator = drummer.GetComponent<Animator>();

        StartCoroutine(CoroutineSpawnStage(stage, ring));
    }

    private IEnumerator CoroutineSpawnStage(GameObject stage, GameObject ring) {
        const float DISTANCE = 1.5f;
        const float SPEED = 1f;

        GameObject audioVisualizer = stage.transform.Find("AudioVisualizer").gameObject;
        AudioSource clappingSfx = audioVisualizer.transform.Find("EntranceSfx").gameObject.GetComponent<AudioSource>();

        Vector3 targetRotation = Camera.main.transform.position;
        targetRotation.y = stage.transform.position.y;
        stage.transform.LookAt(targetRotation);
        stage.transform.rotation *= Quaternion.Euler(0, 45, 0);

        Vector3 originalPosition = stage.transform.position;
        stage.transform.position -= Vector3.up * DISTANCE;
        stage.SetActive(true);

        clappingSfx.Play();

        float elapsed = 0f;
        while (elapsed < DISTANCE) {
            stage.transform.position += Vector3.up * SPEED * Time.deltaTime;
            elapsed += SPEED * Time.deltaTime;
            yield return null;
        }

        stage.transform.position = originalPosition;
        ring.SetActive(false);

        yield return new WaitForSeconds(4.25f);

        _inGamePanel.SetActive(false);
        _musicPlayerPanel.SetActive(true);

        StartCoroutine(CoroutinePlaySongs(audioVisualizer));
    }

    public int currentSongIndex = 0;
    int songListSize = -1;
    public AudioSource currentSong = null;
    public bool isSongPaused = false;
    public bool isPlayingPending = false;

    private IEnumerator CoroutinePlaySongs(GameObject audioVisualizer) {
        GameObject audioPeerGameObject = audioVisualizer.transform.Find("AudioPeer").gameObject;
        AudioPeer audioPeer = audioPeerGameObject.GetComponent<AudioPeer>();

        _prevSongButton.onClick.AddListener(HandlePrevSong);
        _nextSongButton.onClick.AddListener(HandleNextSong);
        _playSongButton.onClick.AddListener(HandlePlaySong);
        _pauseSongButton.onClick.AddListener(HandlePauseSong);
        
        Button miniPlayerButton = _miniPlayerPanel.GetComponent<Button>();
        miniPlayerButton.onClick.AddListener(OpenFullPlayer);
        _fullPlayerDropdownButton.onClick.AddListener(HandleFullPlayerDropdown);

        songListSize = audioPeer.audioSources.Count;
        for (currentSongIndex = 0; currentSongIndex < audioPeer.audioSources.Count; currentSongIndex++) {
            currentSong = audioPeer.audioSources[currentSongIndex];
            HandlePlaySong();
            _songInfoName.text = currentSong.gameObject.name;
            while (currentSong.isPlaying || isSongPaused) {
                HandleProgressBar();
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            isPlayingPending = false;
        }
    }

    private void HandleProgressBar() {
        float currentTime = currentSong.time;
        float totalTime = currentSong.clip.length;
        float progress = currentTime / totalTime;
        _progressBarPanel.transform.localScale = new Vector3(progress, 1, 1);
    }

    private void StopCharacterAnimations() {
        const float FADE = 0.25f;
        guitarristAnimator.CrossFadeInFixedTime("Idle", FADE);
        bassistAnimator.CrossFadeInFixedTime("Idle", FADE);
        pianistAnimator.CrossFadeInFixedTime("Idle", FADE);
        drummerAnimator.CrossFadeInFixedTime("Idle", FADE);
        
        // root motion stuff
        guitarrist.transform.localPosition = Vector3.zero;
        guitarrist.transform.localRotation = Quaternion.identity;

        bassist.transform.localPosition = Vector3.zero;
        bassist.transform.localRotation = Quaternion.identity;
    }

    private void StartCharacterAnimations() {
        const float FADE = 0.25f;
        guitarristAnimator.CrossFadeInFixedTime("Playing", FADE);
        bassistAnimator.CrossFadeInFixedTime("Playing", FADE);
        pianistAnimator.CrossFadeInFixedTime("Playing", FADE);
        drummerAnimator.CrossFadeInFixedTime("Playing", FADE);
    }

    bool isFullPlayerOpened = false;
    bool isFullPlayerMoving = false;

    private void OpenFullPlayer() {
        if (isFullPlayerMoving) {
            return;
        }
        StartCoroutine(CoroutineFullPlayerAnimation(!isFullPlayerOpened));
    }

    private void HandleFullPlayerDropdown() {
        if (isFullPlayerMoving) {
            return;
        }
        StartCoroutine(CoroutineFullPlayerAnimation(false));
    }

    private IEnumerator CoroutineFullPlayerAnimation(bool openingPlayer) {
        isFullPlayerMoving = true;

        if (openingPlayer)
            _fullPlayerPanel.SetActive(true);

        Vector3 startPos, endPos;

        if (openingPlayer)
        {
            startPos = new Vector3(0, -2280f, 0);
            endPos = new Vector3(0, 210f, 0);
        }
        else
        {
            startPos = new Vector3(0, 210f, 0);
            endPos = new Vector3(0, -2280f, 0);
        }

        float duration = 0.375f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            // SmoothStep easing (ease-in-out sigmoid-ish)
            float easedT = t * t * (3f - 2f * t);

            _fullPlayerPanel.transform.localPosition = Vector3.Lerp(startPos, endPos, easedT);

            elapsed += Time.deltaTime;
            yield return null;
        }

        _fullPlayerPanel.transform.localPosition = endPos;

        isFullPlayerMoving = false;
        isFullPlayerOpened = openingPlayer;

        if (!openingPlayer)
            _fullPlayerPanel.SetActive(false);
    }


    private void HandlePrevSong() {
        if (currentSong == null) return;
        isSongPaused = false;
        // if early on in the song, actually go to prev song
        if (currentSong.time < 2f) {
            currentSongIndex -= 2; // -2 because the for loop is doing ++
            isPlayingPending = true;
            currentSongIndex = Mathf.Max(currentSongIndex, -1); // force it to not underflow
            currentSong.Stop();
            return;
        }
        // if late into the song, reset it instead
        currentSong.Stop();
        currentSongIndex--; // -- to cancel the for loop ++
        isPlayingPending = true;
    }

    private void HandleNextSong() {
        if (currentSong == null) return;
        isSongPaused = false;
        if (currentSongIndex + 1 == songListSize) return; // do nothing if on last song
        currentSong.Stop(); // dont increment index because for loop is doing ++
        isPlayingPending = true;
    }

    private void HandlePlaySong() {
        if (currentSong == null) return;
        isSongPaused = false;
        currentSong.Play();
        StartCharacterAnimations();
        _playSongButton.gameObject.SetActive(false);
        _pauseSongButton.gameObject.SetActive(true);
    }

    private void HandlePauseSong() {
        if (currentSong == null) return;
        isSongPaused = true;
        currentSong.Pause();
        StopCharacterAnimations();
        _pauseSongButton.gameObject.SetActive(false);
        _playSongButton.gameObject.SetActive(true);
    }
    
    private void Teardown_InGameMenu()
    {
        _placeCubeButton.onClick.RemoveAllListeners();
        _exitInGameButton.onClick.RemoveAllListeners();
        _deleteCubesButton.onClick.RemoveAllListeners();
        _inGamePanel.gameObject.SetActive(false);
    }

    /// <summary>
    /// Manging the cude placement/storage and anchoring to map function
    /// </summary>
    private GameObject CreateAndPlaceCube(Vector3 localPos) {
        RaycastHit? hitOption = null;
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        float rayDistance = 1000f;

        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, rayDirection, rayDistance);

        foreach (RaycastHit rHit in hits) {
            if (heldObject) {
                GameObject testThing = heldObject.transform.Find("Stage").gameObject;
                if (rHit.collider.gameObject == testThing) {
                    continue;
                }
            }
            hitOption = rHit;
            break;
        }

        if (hitOption.HasValue) {
            Debug.DrawRay(rayOrigin, rayDirection * hitOption.Value.distance, Color.green);
        }
        else {
            Debug.DrawRay(rayOrigin, rayDirection * rayDistance, Color.red);
            return null;
        }
        RaycastHit hit = hitOption.Value;

        localPos = hit.point;

        GameObject go;
        if (!spawned) {
            go = Instantiate(prefabTest, localPos, Quaternion.identity);
            heldObject = go;
            spawned = true;
            _tracker.AddObjectToAnchor(go);
            go.transform.position = localPos;
        }
        else {
            go = heldObject;
            heldObject.transform.position = localPos;
        }

        GameObject thing = go.transform.Find("Stage").gameObject;

        Rigidbody rb = thing.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        thing.transform.rotation = Quaternion.identity;

        heldObject.transform.position = hit.point;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        return go;
    }

    private void PlaceCube()
    {
        //place a cube 2m in front of the camera.
        var pos = Camera.main.transform.position + (Camera.main.transform.forward*2.0f);
        var go = CreateAndPlaceCube(_tracker.GetAnchorRelativePosition(pos));
        var fileName = OnDevicePersistence.k_objectsFileName;
        var path = Path.Combine(Application.persistentDataPath, fileName);
      
        using (StreamWriter sw = File.AppendText(path))
        {
            if (go) sw.WriteLine(go.transform.localPosition);
        }
    }

    private void LoadCubes()
    {
        var fileName = OnDevicePersistence.k_objectsFileName;
        var path = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(path))
        {
            using (StreamReader sr = new StreamReader(path))
            {
                while (sr.Peek() >= 0)
                {
                    var pos = sr.ReadLine();
                    var split1 = pos.Split("(");
                    var split2 = split1[1].Split(")");
                    var parts = split2[0].Split(",");
                    Vector3 localPos = new Vector3(
                        System.Convert.ToSingle(parts[0]),
                        System.Convert.ToSingle(parts[1]),
                        System.Convert.ToSingle(parts[2])
                    );

                    CreateAndPlaceCube(localPos);
                }
            }
        }
    }
    
    private void DeleteCubes()
    {
        //delete from the file.
        var fileName = OnDevicePersistence.k_objectsFileName;
        var path = Path.Combine(Application.persistentDataPath, fileName);
        File.Delete(path);
        
        //delete from in game.
        if (_tracker.Anchor)
        {
            for (int i = 0; i < _tracker.Anchor.transform.childCount; i++)
                Destroy(_tracker.Anchor.transform.GetChild(i).gameObject);
        }
    }
}
