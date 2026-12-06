using UnityEngine;

public class BattleSettingBtnCtrl : HotBehaviour
{
	public GameObject SelectIcon1;

	public GameObject SelectIcon2;

	public bool UseOneIcon;

	private bool _selected;

	private CallBackBool _onClick;

	public void Init(bool selected)
	{
		_selected = selected;
		if (UseOneIcon)
		{
			SelectIcon1.SetActive(_selected);
			return;
		}
		SelectIcon1.SetActive(_selected);
		SelectIcon2.SetActive(!_selected);
	}

	public void OnClick()
	{
		_selected = !_selected;
		if (UseOneIcon)
		{
			OneIcon();
		}
		else
		{
			TwoIcon();
		}
	}

	private void OneIcon()
	{
		SelectIcon1.SetActive(_selected);
		if (_onClick != null)
		{
			_onClick(_selected);
		}
	}

	private void TwoIcon()
	{
		SelectIcon1.SetActive(_selected);
		SelectIcon2.SetActive(!_selected);
		if (_onClick != null)
		{
			_onClick(_selected);
		}
	}

	public void SetClickCallBack(CallBackBool onClick)
	{
		_onClick = onClick;
	}
}
