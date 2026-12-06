using UnityEngine;
using UnityEngine.UI;

public class GameSettingPictureBtnCtrl : HotBehaviour
{
	public Toggle Btn;

	public GameObject SelectIcon;

	private CallBackVoid _selectCallBack;

	private CallBackVoid _deselectCallBack;

	public void Init(CallBackVoid selectCallBack, CallBackVoid deselectCallBack, bool select)
	{
		Btn.onValueChanged.AddListener(OnClick);
		_selectCallBack = selectCallBack;
		_deselectCallBack = deselectCallBack;
		Btn.isOn = select;
		OnClick(select);
	}

	public void OnClick(bool isSelect)
	{
		if (isSelect)
		{
			if (_selectCallBack != null)
			{
				_selectCallBack();
			}
			SelectIcon.SetActive(value: true);
		}
		else
		{
			if (_deselectCallBack != null)
			{
				_deselectCallBack();
			}
			SelectIcon.SetActive(value: false);
		}
	}
}
