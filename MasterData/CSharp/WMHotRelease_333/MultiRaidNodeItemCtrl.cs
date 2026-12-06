using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MultiRaidNodeItemCtrl : HotBehaviour
{
	public Image SelectBG;

	public GameObject Lock;

	public Text NodeName;

	public Text MapStarsCount;

	public Text MaxStarsCount;

	public Text Star;

	private int _nodeId;

	private CallBackInt _callbackNode;

	private CallbackVoid _callback;

	private bool _isLock;

	private ScrollRect _scroll;

	private Color _hideColor;

	private Color _hideColor2;

	private Color _selectColor;

	private Color _selectColor2;

	private bool _isShow;

	public static MultiRaidNodeItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/MultiRaidNodeItem.prefab", -1, string.Empty).GetHotComponent<MultiRaidNodeItemCtrl>();
	}

	public void Show(Dictionary<string, MapRecord> dic, List<string> allDic, int nodeId, bool isLock, ScrollRect scroll, CallBackInt callbackNode, CallbackVoid callback)
	{
		_isLock = isLock;
		_callbackNode = callbackNode;
		_callback = callback;
		_nodeId = nodeId;
		_scroll = scroll;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(_nodeId);
		Lock.SetActive(_isLock);
		NodeName.text = readOnlyDictionary.get_Item("name");
		ColorUtility.TryParseHtmlString("#d7cdb9", out _hideColor);
		ColorUtility.TryParseHtmlString("#faf7ef", out _selectColor);
		ColorUtility.TryParseHtmlString("#9a958a", out _hideColor2);
		ColorUtility.TryParseHtmlString("#d79d7e", out _selectColor2);
		ChangeTextColor(isSelect: false);
		WMResourcesHelper.LoadSpriteToImage(SelectBG, "ChapterStoryLine", "ui-xzy-btn-2");
		MaxStarsCount.text = "/" + allDic.Count * 3;
		if (isLock)
		{
			MapStarsCount.text = "0";
			return;
		}
		int num = 0;
		foreach (KeyValuePair<string, MapRecord> item in dic)
		{
			MapRecord value = item.Value;
			num += value.Stars;
		}
		MapStarsCount.text = num.ToString();
	}

	public void OnClickChanged()
	{
		if (!_isLock)
		{
			if (!_isShow)
			{
				SelectItem();
			}
			else
			{
				HideItemAndCallback();
			}
		}
	}

	public void SelectItem()
	{
		if (!_isLock)
		{
			ChangeTextColor(isSelect: true);
			WMResourcesHelper.LoadSpriteToImage(SelectBG, "ChapterStoryLine", "ui-xzy-btn-1");
			_isShow = true;
			if (_callbackNode != null)
			{
				_callbackNode(_nodeId);
			}
		}
	}

	public void HideItemAndCallback()
	{
		HideItem();
		if (_callback != null)
		{
			_callback();
		}
	}

	public void HideItem()
	{
		if (!_isLock && _isShow)
		{
			_isShow = false;
			ChangeTextColor(isSelect: false);
			WMResourcesHelper.LoadSpriteToImage(SelectBG, "ChapterStoryLine", "ui-xzy-btn-2");
		}
	}

	private void ChangeTextColor(bool isSelect)
	{
		NodeName.color = ((!isSelect) ? _hideColor : Color.white);
		MapStarsCount.color = ((!isSelect) ? _hideColor : _selectColor);
		MaxStarsCount.color = ((!isSelect) ? _hideColor2 : _selectColor2);
		Star.color = ((!isSelect) ? _hideColor : _selectColor);
	}

	public void ShowNew()
	{
	}

	public void OnBeginDragCard(PointerEventData eventData)
	{
		_scroll.OnBeginDrag(eventData);
	}

	public void OnDragCard(PointerEventData eventData)
	{
		_scroll.OnDrag(eventData);
	}

	public void OnEndDragCard(PointerEventData eventData)
	{
		_scroll.OnEndDrag(eventData);
	}
}
