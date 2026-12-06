using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrainTypeCtrl : HotBehaviour
{
	public Text SelectTextName;

	public Text UnSelectTextName;

	public Image Bg;

	public Image UnSelectBgImg;

	public GameObject SelectBg;

	public GameObject UnSelectBg;

	public GameObject Lock;

	private CallBackVoid _onClick;

	private bool _isLock;

	private bool _isChoose;

	private string _chapterId;

	public static TrainTypeCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/NewSoldierTrain/TrainType.prefab", -1, string.Empty).GetHotComponent<TrainTypeCtrl>();
	}

	public void GetTrainType(IReadOnlyDictionary<string, string> courseInfo, bool isLock, CallBackVoid onClick)
	{
		_isLock = isLock;
		Lock.SetActive(_isLock);
		_chapterId = courseInfo.get_Item("chapterId").ToString();
		UnSelectTextName.text = courseInfo.get_Item("chapterName").ToString();
		SelectTextName.text = courseInfo.get_Item("chapterName").ToString();
		WMResourcesHelper.LoadSpriteToImage(Bg, "CommonAtlas", courseInfo.get_Item("bg").ToString());
		Bg.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(UnSelectBgImg, "CommonAtlas", courseInfo.get_Item("bg").ToString());
		UnSelectBgImg.SetNativeSize();
		if (!_isLock)
		{
			_onClick = onClick;
			gameObject.GetComponent<WmCommonToggle>().onValueChanged.AddListener(OnClick);
		}
		Hide();
	}

	public void OnClick(bool ison)
	{
		if (_isChoose == ison)
		{
			return;
		}
		_isChoose = ison;
		if (ison)
		{
			Show();
			if (_onClick != null)
			{
				_onClick();
			}
		}
		else
		{
			Hide();
		}
	}

	public void Show()
	{
		SelectBg.SetActive(value: true);
		UnSelectBg.SetActive(value: false);
	}

	public void Hide()
	{
		SelectBg.SetActive(value: false);
		UnSelectBg.SetActive(value: true);
	}
}
