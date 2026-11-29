using UnityEngine;

public class MainMenuAudioController : MonoBehaviour
{
	[Header("Main Menu Background Music")]
	[SerializeField] private AudioClip mainMenuBGM;

	private void Start()
	{
		if (AudioManager.Instance != null)
		{
			AudioManager.Instance.PlayBGM(mainMenuBGM);
		}
	}
}
