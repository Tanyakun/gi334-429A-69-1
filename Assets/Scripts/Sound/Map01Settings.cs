using UnityEngine;
using UnityEngine.InputSystem;

public class Map01Settings : MonoBehaviour
{
	[SerializeField] private GameObject settingPanel;

	private void Update()
	{
		if (Keyboard.current != null &&
			Keyboard.current.escapeKey.wasPressedThisFrame)
		{
			settingPanel.SetActive(!settingPanel.activeSelf);
		}
	}

	public void CloseSettings()
	{
		settingPanel.SetActive(false);
	}
}
