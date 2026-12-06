using UnityEngine;
using UnityEngine.UI;

public class GameSettingTagsCtrl : HotBehaviour
{
	public Toggle BtnToggle;

	public GameObject Light;

	public GameObject Hide;

	private CallBackBool _onChange;

	private void Start()
	{
		BtnToggle.onValueChanged.AddListener(OnValueChange);
	}

	private void OnDestroy()
	{
		BtnToggle.onValueChanged.RemoveAllListeners();
	}

	public void Init(CallBackBool onChange)
	{
		_onChange = onChange;
	}

	public void OnValueChange(bool isOn)
	{
		Light.SetActive(isOn);
		Hide.SetActive(!isOn);
		if (_onChange != null)
		{
			_onChange(isOn);
		}
	}
}
