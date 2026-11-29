using UnityEngine;

public class SelectNationAudioController : MonoBehaviour
{
	[Header("Select Nation Music")]
	[SerializeField] private AudioClip selectNationBGM;

	[Header("Story Music")]
	[SerializeField] private AudioClip storyBGM;

	private void Start()
	{
		PlaySelectNationMusic();
	}

	public void PlaySelectNationMusic()
	{
		if (AudioManager.Instance != null)
			AudioManager.Instance.PlayBGM(selectNationBGM);
	}

	public void PlayStoryMusic()
	{
		if (AudioManager.Instance != null)
			AudioManager.Instance.PlayBGM(storyBGM);
	}
}
