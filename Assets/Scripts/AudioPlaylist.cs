using UnityEngine;

// AUDIO PLAYLIST: plays the clips one after another, forever.
// Each time a clip ends, a DIFFERENT one starts (never the same twice in a row).
// Put this on an object with an AudioSource and drag the 4 clips into "Clips".
[RequireComponent(typeof(AudioSource))]
public class AudioPlaylist : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips = new AudioClip[4];
    [Tooltip("On: random order. Off: plays in list order (1, 2, 3, 4, 1...).")]
    [SerializeField] private bool shuffle = true;

    private AudioSource source;
    private int current = -1;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = false;          // we handle the looping ourselves
        source.playOnAwake = false;
    }

    private void Start()
    {
        PlayNext();
    }

    private void Update()
    {
        // When the current clip is finished, start the next one.
        // (Skipped while audio is globally paused, so it doesn't skip tracks.)
        if (!source.isPlaying && !AudioListener.pause) PlayNext();
    }

    private void PlayNext()
    {
        if (clips == null || clips.Length == 0) return;

        if (clips.Length == 1) current = 0;
        else if (shuffle)
        {
            // Pick any clip except the one that just played.
            int next = Random.Range(0, clips.Length - 1);
            if (next >= current && current >= 0) next++;
            current = next;
        }
        else current = (current + 1) % clips.Length;

        if (clips[current] == null) return;   // empty slot: try another next frame

        source.clip = clips[current];
        source.Play();
    }
}