using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
	public static AudioManager Instance;

	[Header("Audio Mixer")]
	[SerializeField] private AudioMixer audioMixer;

	[Header("Audio Sources")]
	[SerializeField] private AudioSource bgmSource;
	[SerializeField] private AudioSource sfxSource;

	[Header("Button Sounds")]
	[SerializeField] private AudioClip buttonHover;
	[SerializeField] private AudioClip buttonClick;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);

		LoadVolume();
	}

	public void PlayBGM(AudioClip clip)
	{
		if (clip == null) return;

		if (bgmSource.clip == clip && bgmSource.isPlaying)
			return;

		bgmSource.clip = clip;
		bgmSource.loop = true;
		bgmSource.Play();
	}

	public void PlayHover()
	{
		if (buttonHover != null)
			sfxSource.PlayOneShot(buttonHover);
	}

	public void PlayClick()
	{
		if (buttonClick != null)
			sfxSource.PlayOneShot(buttonClick);
	}

	public void SetBGMVolume(float value)
	{
		audioMixer.SetFloat(
			"BGMVolume",
			Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20
		);

		PlayerPrefs.SetFloat("BGMVolume", value);
	}

	public void SetSFXVolume(float value)
	{
		audioMixer.SetFloat(
			"SFXVolume",
			Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20
		);

		PlayerPrefs.SetFloat("SFXVolume", value);
	}

	private void LoadVolume()
	{
		float bgm = PlayerPrefs.GetFloat("BGMVolume", 1f);
		float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);

		SetBGMVolume(bgm);
		SetSFXVolume(sfx);
	}


	public bool IsBGMPlaying()
	{
		return bgmSource != null && bgmSource.isPlaying;
	}

	public void PlaySFX(AudioClip clip)
	{
		if (clip != null && sfxSource != null)
			sfxSource.PlayOneShot(clip);
	}
}
