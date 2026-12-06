using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleItemCtrl : HotBehaviour
{
	public GameObject Lock;

	public GameObject Choose;

	public Text TitleText;

	public Text TitleDescribe;

	private CallBackInt _onClick;

	private int _titleId;

	private bool _isLock;

	private bool _isUse;

	public static TitleItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/PersonalInfo/TitleItem.prefab", -1, string.Empty).GetHotComponent<TitleItemCtrl>();
	}

	public void Show(IReadOnlyDictionary<string, string> titleInfo, bool isLock, bool isUse, CallBackInt onClick)
	{
		_onClick = onClick;
		_isLock = isLock;
		_isUse = isUse;
		TitleText.text = titleInfo.get_Item("title").ToString();
		TitleDescribe.text = titleInfo.get_Item("title_describe").ToString();
		_titleId = int.Parse(titleInfo.get_Item("id").ToString());
		if (!isLock)
		{
			Lock.SetActive(value: false);
			if (isUse)
			{
				Choose.SetActive(value: true);
			}
			gameObject.GetComponent<Toggle>().onValueChanged.AddListener(OnClickUse);
			OnClickUse(gameObject.GetComponent<Toggle>().isOn);
		}
	}

	private void OnClickUse(bool isOn)
	{
		if (isOn)
		{
			Choose.SetActive(value: true);
			CallBack();
		}
		else
		{
			Choose.SetActive(value: false);
		}
	}

	public void CallBack()
	{
		if ((!_isLock || !_isUse) && _onClick != null)
		{
			_onClick(_titleId);
		}
	}
}
