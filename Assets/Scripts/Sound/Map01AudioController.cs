
using UnityEngine;
using System.Collections;

public class Map01AudioController : MonoBehaviour
{
	[Header("Gameplay Music (Random)")]
	[SerializeField] private AudioClip[] gameplayBGM;

	[Header("Panel Music")]
	[SerializeField] private AudioClip townPanelBGM;
	[SerializeField] private AudioClip shipPanelBGM;
	[SerializeField] private AudioClip fightPanelBGM;

	[Header("Gameplay SFX")]
	[SerializeField] private AudioClip woodcuttingSFX;
	[SerializeField] private AudioClip constructionSFX;

	private Coroutine gameplayCoroutine;
	private bool isPanelMusicPlaying = false;
	private AudioClip lastPlayedClip;

	private void Start()
	{
		PlayGameplayMusic();
	}

	public void PlayGameplayMusic()
	{
		isPanelMusicPlaying = false;

		if (gameplayCoroutine != null)
			StopCoroutine(gameplayCoroutine);

		gameplayCoroutine = StartCoroutine(RandomGameplayMusic());
	}

	private IEnumerator RandomGameplayMusic()
	{
		while (!isPanelMusicPlaying)
		{
			AudioClip nextClip = GetRandomGameplayClip();

			if (nextClip == null || AudioManager.Instance == null)
				yield break;

			lastPlayedClip = nextClip;
			AudioManager.Instance.PlayBGM(nextClip);

			yield return new WaitUntil(() =>
				!isPanelMusicPlaying &&
				AudioManager.Instance != null &&
				!AudioManager.Instance.IsBGMPlaying()
			);
		}
	}

	private AudioClip GetRandomGameplayClip()
	{
		if (gameplayBGM == null || gameplayBGM.Length == 0)
			return null;

		if (gameplayBGM.Length == 1)
			return gameplayBGM[0];

		AudioClip nextClip;

		do
		{
			nextClip = gameplayBGM[Random.Range(0, gameplayBGM.Length)];
		}
		while (nextClip == lastPlayedClip);

		return nextClip;
	}

	public void PlayTownPanelMusic()
	{
		PlayPanelMusic(townPanelBGM);
	}

	public void PlayShipPanelMusic()
	{
		PlayPanelMusic(shipPanelBGM);
	}

	public void PlayFightPanelMusic()
	{
		PlayPanelMusic(fightPanelBGM);
	}

	private void PlayPanelMusic(AudioClip clip)
	{
		isPanelMusicPlaying = true;

		if (gameplayCoroutine != null)
		{
			StopCoroutine(gameplayCoroutine);
			gameplayCoroutine = null;
		}

		if (AudioManager.Instance != null)
			AudioManager.Instance.PlayBGM(clip);
	}

	public void PlayWoodcuttingSFX()
	{
		AudioManager.Instance.PlaySFX(woodcuttingSFX);
	}

	public void PlayConstructionSFX()
	{
		AudioManager.Instance.PlaySFX(constructionSFX);
	}
}
