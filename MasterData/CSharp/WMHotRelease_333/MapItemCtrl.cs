using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapItemCtrl : HotBehaviour
{
	public RectTransform SelectBG;

	public GameObject Lock;

	public Text MapNumber;

	public GameObject New;

	public GameObject StarsParent;

	public Image[] Stars;

	public Image WZImage;

	private string _mapId;

	private CallBackBoolobject _callback;

	private MapRecord _mapRecored;

	private MapData _mapData;

	private bool _isLock;

	private ScrollRect _scroll;

	private NodeCompleteType _completeType;

	private bool _isShow;

	private bool _isMove;

	public static MapItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/MapItem.prefab", -1, string.Empty).GetHotComponent<MapItemCtrl>();
	}

	public void Show(ScrollRect scroll, MapData mapData, MapRecord serverData, bool isLock, CallBackBoolobject callback)
	{
		_isLock = isLock;
		_callback = callback;
		_mapData = mapData;
		_mapId = mapData.id;
		_scroll = scroll;
		IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(_mapId);
		Lock.SetActive(_isLock);
		_completeType = NodeCompleteType.None;
		if (_isLock)
		{
			MapNumber.color = new Color(MapNumber.color.r, MapNumber.color.g, MapNumber.color.b, 0.5f);
			MapNumber.text = "<color=#908f8a>" + mapsDicByKey.get_Item("mapName") + "</color>";
			New.SetActive(value: false);
			StarsParent.SetActive(value: false);
			return;
		}
		_mapRecored = serverData;
		MapNumber.color = Color.white;
		MapNumber.text = "<color=#e2dcc6>" + mapsDicByKey.get_Item("mapName") + "</color>";
		if (serverData.LastTime == "0" && Cookie.GetPrivate(_mapId, "0") == "0")
		{
			New.SetActive(value: true);
			StarsParent.SetActive(value: false);
			Cookie.SetPrivate(_mapId, "0");
			return;
		}
		New.SetActive(value: false);
		if (_mapData.isOnlyStory)
		{
			_completeType = ((serverData.Stars >= 3) ? NodeCompleteType.Complete : NodeCompleteType.None);
			return;
		}
		if (serverData.HaveWin)
		{
			_completeType = NodeCompleteType.Clear;
		}
		StarsParent.SetActive(value: true);
		for (int i = 0; i < Stars.Length; i++)
		{
			if (serverData.Stars > i)
			{
				WMResourcesHelper.LoadSpriteToImage(Stars[i], "ChapterStoryLine", "ui-zy-gk-lb-x-1");
			}
			else
			{
				WMResourcesHelper.LoadSpriteToImage(Stars[i], "ChapterStoryLine", "ui-zy-xx");
			}
			Stars[i].SetNativeSize();
		}
		string text = mapsDicByKey.get_Item("wzd_winReward");
		if (text == string.Empty)
		{
			WZImage.gameObject.SetActive(value: false);
			_completeType = ((serverData.Stars < 3) ? _completeType : NodeCompleteType.Complete);
			return;
		}
		WZImage.gameObject.SetActive(value: true);
		string[] array = text.Split(';');
		int num = array.Length;
		if (serverData.wzdGetRecord.Count < num)
		{
			WZImage.color = new Color(0f, 0f, 0f, 0.5f);
			_completeType = ((serverData.Stars >= 3) ? NodeCompleteType.Clear : _completeType);
		}
		else
		{
			WZImage.color = Color.white;
			_completeType = ((serverData.Stars < 3) ? _completeType : NodeCompleteType.Complete);
		}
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
			SelectBG.gameObject.SetActive(value: true);
			if (_mapRecored.LastTime == "0")
			{
			}
			_isShow = true;
			if (_callback != null)
			{
				_callback(value: true, _mapId);
			}
		}
	}

	public void HideItemAndCallback()
	{
		if (!_isLock && _isShow)
		{
			HideItem();
			if (_callback != null)
			{
				_callback(value: false, _mapId);
			}
		}
	}

	public void HideItem()
	{
		if (!_isLock)
		{
			_isShow = false;
			SelectBG.gameObject.SetActive(value: false);
		}
	}

	public bool GetIsNew()
	{
		return _mapRecored.HaveWin;
	}

	public void HideNew()
	{
		New.SetActive(value: false);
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

	public NodeCompleteType GetCompleteType()
	{
		return _completeType;
	}
}
