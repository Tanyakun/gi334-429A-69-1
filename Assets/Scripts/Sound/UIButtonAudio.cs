using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler
{
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (AudioManager.Instance != null)
			AudioManager.Instance.PlayHover();
	}

	public void PlayClickSound()
	{
		if (AudioManager.Instance != null)
			AudioManager.Instance.PlayClick();
	}

	private void Start()
	{
		Button button = GetComponent<Button>();

		if (button != null)
		{
			button.onClick.AddListener(PlayClickSound);
		}
	}
}
