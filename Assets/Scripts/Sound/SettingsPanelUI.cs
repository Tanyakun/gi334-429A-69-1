
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
	[Header("Volume Sliders")]
	[SerializeField] private Slider bgmSlider;
	[SerializeField] private Slider sfxSlider;

	private void OnEnable()
	{
		if (AudioManager.Instance == null)
		{
			Debug.LogWarning("AudioManager not found!");
			return;
		}

		// โหลดค่าที่บันทึกไว้มาแสดงบน Slider
		bgmSlider.SetValueWithoutNotify(
			PlayerPrefs.GetFloat("BGMVolume", 0.75f)
		);

		sfxSlider.SetValueWithoutNotify(
			PlayerPrefs.GetFloat("SFXVolume", 0.75f)
		);

		// เชื่อม Slider กับ AudioManager
		bgmSlider.onValueChanged.RemoveListener(
			AudioManager.Instance.SetBGMVolume
		);

		sfxSlider.onValueChanged.RemoveListener(
			AudioManager.Instance.SetSFXVolume
		);

		bgmSlider.onValueChanged.AddListener(
			AudioManager.Instance.SetBGMVolume
		);

		sfxSlider.onValueChanged.AddListener(
			AudioManager.Instance.SetSFXVolume
		);
	}
}
