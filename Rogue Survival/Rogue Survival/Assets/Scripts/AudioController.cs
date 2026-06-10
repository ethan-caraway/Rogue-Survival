using UnityEngine;

public class AudioController : MonoBehaviour
{
	// The singleton instance of the audio manager
	public static AudioController Instance;

	// The AudioSource component for playing sound effects
	[SerializeField]
	private AudioSource sfx;

	// Awake is called once at the start of the MonoBehaviour lifecycle
	private void Awake ( )
	{
		// Check if a singleton instance has been assigned
		if ( Instance == null )
		{
			// Store this game object as the singleton instance
			Instance = this;
		}
		else
		{
			// Destroy the non-singleton instance so that only one music controller exists
			Destroy ( gameObject );
		}
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	private void Start ( )
	{
		// Ensure that this instance persists from scene to scene
		DontDestroyOnLoad ( gameObject );
	}

	// PlaySFX is called for playing various sound effects
	public void PlaySFX ( AudioClip clip )
	{
		// Set audio clip
		sfx.clip = clip;

		// Play sound effect
		sfx.Play ( );
	}
}
