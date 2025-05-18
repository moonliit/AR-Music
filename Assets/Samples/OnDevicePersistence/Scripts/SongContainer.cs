using UnityEngine;
using UnityEngine.UI;

public class SongContainer : MonoBehaviour
{
    public string _name = "Track 1";
    public string artist = "Vertex Studio";
    public string duration = "1:23";
    public int id = 0;
    public OnDevicePersistence persistence;
    Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject songInfo = transform.Find("SongInfo").gameObject;
        Text songName = songInfo.transform.Find("SongName").gameObject.GetComponent<Text>();
        Text songArtist = songInfo.transform.Find("SongArtist").gameObject.GetComponent<Text>();
        Text songDuration = transform.Find("SongDuration").gameObject.GetComponent<Text>();
        image = GetComponent<Image>();

        songName.text = _name;
        songArtist.text = artist;
        songDuration.text = duration;
    
        Button button = GetComponent<Button>();
        button.onClick.AddListener(HandleClick);
    }

    private void HandleClick() {
        if (persistence.currentSong == null) return;
        if (persistence.currentSongIndex == id) return;
        persistence.isSongPaused = false;
        persistence.currentSongIndex = id - 1; // -1 because the for loop will be doing ++
        persistence.currentSong.Stop(); // dont increment index because for loop is doing ++
        persistence.isPlayingPending = true;
    }

    // Update is called once per frame
    void Update() {
        if (persistence.isPlayingPending) return;
        if (persistence.currentSongIndex == id) {
            image.color = Color.gray;
        }
        else {
            image.color = Color.white;
        }
    }
}
