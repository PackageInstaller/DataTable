using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class NodeListItemCtrl : HotBehaviour
{
	public GameObject UnLock;

	public GameObject Lock;

	public Image ArrowParent;

	public Text NodeName;

	public RectTransform Line;

	public RectTransform BG;

	public VerticalLayoutGroup MapChosePanel;

	public RectTransform PanelTransForm;

	public Toggle NodeToggle;

	public GameObject Red;

	public GameObject LockMask;

	public float MapWaiteSecond = 0.01f;

	public GameObject ClearImage;

	public GameObject CompleteImage;

	private ScrollRect _scroll;

	private string _lastMapId;

	private Dictionary<string, MapItemCtrl> _mapDic = new Dictionary<string, MapItemCtrl>();

	private Dictionary<string, MapItemCtrl> _ordinaryMapDic = new Dictionary<string, MapItemCtrl>();

	private Dictionary<string, MapItemCtrl> _eliteMapDic = new Dictionary<string, MapItemCtrl>();

	private Dictionary<string, MapItemCtrl> _nowMapDIc;

	private CallBackDicStringString _callback;

	private CallbackVoid _callbackClose;

	private bool _isLock;

	private float _parentSize;

	private float _scrollSize;

	private bool _hideInElite;

	private Coroutine _coroutine;

	private float _nodeBeforeHeight = 70f;

	private bool _lockElite;

	private string _nodeName;

	private Dictionary<string, NodeCompleteType> _completeDic = new Dictionary<string, NodeCompleteType>();

	private Dictionary<string, NodeCompleteType> _eliteCompleteDic = new Dictionary<string, NodeCompleteType>();

	private float _panelSize;

	private Coroutine _mapsShow;

	private Sequence _tweener;

	public int _nodeId { get; protected set; }

	public CallBackInt _callbackNode { get; set; }

	public static NodeListItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/NodeListItem.prefab", -1, string.Empty).GetHotComponent<NodeListItemCtrl>();
	}

	public void Show(Dictionary<string, MapRecord> dic, List<string> allDic, int type, int chapterId, int nodeId, ScrollRect scroll, bool isLock, ToggleGroup group, CallBackDicStringString callback, CallBackInt callbackNode, CallbackVoid callbackClose)
	{
		_nodeId = nodeId;
		_scroll = scroll;
		_isLock = isLock;
		Red.SetActive(value: false);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(_nodeId);
		_nodeName = readOnlyDictionary.get_Item("name");
		if (_isLock)
		{
			LockItemSelf(needlock: true);
			return;
		}
		LockItemSelf(needlock: false);
		_callback = callback;
		_callbackClose = callbackClose;
		_callbackNode = callbackNode;
		_scrollSize = _scroll.GetComponent<RectTransform>().rect.size.y;
		NodeToggle.group = group;
		NodeToggle.onValueChanged.AddListener(ToggleChange);
		_mapDic.Clear();
		_eliteMapDic.Clear();
		_ordinaryMapDic.Clear();
		_completeDic.Clear();
		_eliteCompleteDic.Clear();
		CompleteImage.SetActive(value: false);
		ClearImage.SetActive(value: false);
		_lastMapId = string.Empty;
		Common.ClearChilds(MapChosePanel.transform);
		for (int i = 0; i < allDic.Count; i++)
		{
			string text = allDic.get_Item(i);
			MapData mapData = new MapData(text);
			MapItemCtrl item = MapItemCtrl.GetItem(MapChosePanel.gameObject);
			if (dic.ContainsKey(text))
			{
				item.Show(_scroll, mapData, dic.get_Item(text), isLock: false, (bool isShow, object id) =>
				{
					string text2 = id.ToString();
					if (_lastMapId != text2 && _mapDic.ContainsKey(_lastMapId))
					{
						_mapDic.get_Item(_lastMapId).HideItem();
					}
					_lastMapId = text2;
					Dictionary<string, string> dic2 = new Dictionary<string, string>
					{
						["_nodeId"] = _nodeId.ToString(),
						["id"] = text2,
						["isShow"] = isShow.ToString()
					};
					if (_callback != null)
					{
						_callback(dic2);
					}
					if (isShow)
					{
						if (_tweener.IsPlaying())
						{
							_tweener.AppendInterval(0.15f);
							_tweener.OnComplete(() =>
							{
								MoveParentPanel();
							});
						}
						else
						{
							MoveParentPanel();
						}
					}
				});
				_ordinaryMapDic.Add(text, item);
			}
			else
			{
				item.Show(_scroll, mapData, null, isLock: true, null);
				_ordinaryMapDic.Add(text, item);
			}
			item.gameObject.SetActive(value: false);
			_mapDic.Add(text, item);
			_completeDic.Add(text, item.GetCompleteType());
		}
		foreach (KeyValuePair<string, MapRecord> item3 in dic)
		{
			if (!item3.Value.IsElite)
			{
				continue;
			}
			string mapId = item3.Value.MapId;
			IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapId);
			if (mapsDicByKey.Count == 0)
			{
				continue;
			}
			MapData mapData2 = new MapData(mapId);
			MapItemCtrl item2 = MapItemCtrl.GetItem(MapChosePanel.gameObject);
			item2.Show(_scroll, mapData2, dic.get_Item(mapId), isLock: false, (bool isShow, object id) =>
			{
				string text2 = id.ToString();
				if (_lastMapId != text2 && _mapDic.ContainsKey(_lastMapId))
				{
					_mapDic.get_Item(_lastMapId).HideItem();
				}
				_lastMapId = text2;
				Dictionary<string, string> dic2 = new Dictionary<string, string>
				{
					["_nodeId"] = _nodeId.ToString(),
					["id"] = text2,
					["isShow"] = isShow.ToString()
				};
				if (_callback != null)
				{
					_callback(dic2);
				}
				if (isShow)
				{
					if (_tweener.IsPlaying())
					{
						_tweener.AppendInterval(0.15f);
						_tweener.OnComplete(() =>
						{
							MoveParentPanel();
						});
					}
					else
					{
						MoveParentPanel();
					}
				}
			});
			_eliteMapDic.Add(mapId, item2);
			_mapDic.Add(mapId, item2);
			_eliteCompleteDic.Add(mapId, item2.GetCompleteType());
		}
		if (_eliteMapDic.Count > 0)
		{
			List<IReadOnlyDictionary<string, string>> nodeConfigByChapterIdNodeId = LogicCache.GetNodeConfigByChapterIdNodeId(type, chapterId.ToString(), _nodeId.ToString());
			if (nodeConfigByChapterIdNodeId.Count > 0)
			{
				foreach (IReadOnlyDictionary<string, string> item4 in nodeConfigByChapterIdNodeId)
				{
					string key = item4.get_Item("map_id");
					if (!_eliteCompleteDic.ContainsKey(key))
					{
						_eliteCompleteDic.Add(key, NodeCompleteType.None);
					}
				}
			}
		}
		_lockElite = _eliteMapDic.Count == 0;
		_hideInElite = false;
	}

	private void LockItemSelf(bool needlock)
	{
		if (needlock)
		{
			NodeName.color = new Color(NodeName.color.r, NodeName.color.g, NodeName.color.b, 0.5f);
			NodeName.text = "<color=#908f8a>" + _nodeName + "</color>";
			Lock.SetActive(value: true);
			LockMask.SetActive(value: true);
		}
		else
		{
			NodeName.color = Color.white;
			NodeName.text = "<color=#FAF7EF>" + _nodeName + "</color>";
			Lock.SetActive(value: false);
			LockMask.SetActive(value: false);
		}
	}

	public void LockTime(long unLockTime)
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_coroutine = StartCoroutine(LockCD(unLockTime));
	}

	private IEnumerator LockCD(long unLockTime)
	{
		if (unLockTime >= RpcClient.inst.ServerTime)
		{
			LockItemSelf(needlock: true);
		}
		while (unLockTime >= RpcClient.inst.ServerTime)
		{
			yield return new WaitForSeconds(1f);
			if (unLockTime < RpcClient.inst.ServerTime)
			{
				LockItemSelf(needlock: false);
			}
		}
	}

	public void ShowOrdinary(bool isJump = false)
	{
		NodeToggle.isOn = false;
		_nowMapDIc = _ordinaryMapDic;
		Red.SetActive(value: false);
		foreach (KeyValuePair<string, MapItemCtrl> item in _eliteMapDic)
		{
			if (!isJump)
			{
				item.Value.HideItemAndCallback();
			}
			item.Value.gameObject.SetActive(value: false);
		}
		foreach (KeyValuePair<string, MapItemCtrl> item2 in _ordinaryMapDic)
		{
			if (!isJump)
			{
				item2.Value.HideItemAndCallback();
			}
			item2.Value.gameObject.SetActive(value: true);
		}
		_lastMapId = string.Empty;
		if (_hideInElite)
		{
			gameObject.SetActive(value: true);
		}
		ChangeSize(_ordinaryMapDic.Count);
		if (!_isLock && _lockElite)
		{
			LockItemSelf(needlock: false);
		}
		CheckComplete(isElite: false);
	}

	public void ShowElite(bool isJump = false)
	{
		NodeToggle.isOn = false;
		_nowMapDIc = _eliteMapDic;
		Red.SetActive(value: false);
		foreach (KeyValuePair<string, MapItemCtrl> item in _ordinaryMapDic)
		{
			if (!isJump)
			{
				item.Value.HideItemAndCallback();
			}
			item.Value.gameObject.SetActive(value: false);
		}
		foreach (KeyValuePair<string, MapItemCtrl> item2 in _eliteMapDic)
		{
			if (!isJump)
			{
				item2.Value.HideItemAndCallback();
			}
			item2.Value.gameObject.SetActive(value: true);
			if (!item2.Value.GetIsNew())
			{
				LightRed();
			}
		}
		_lastMapId = string.Empty;
		if (_hideInElite)
		{
			gameObject.SetActive(value: false);
		}
		ChangeSize(_eliteMapDic.Count);
		if (_lockElite)
		{
			LockItemSelf(needlock: true);
		}
		CheckComplete(isElite: true);
	}

	public void CheckComplete(bool isElite)
	{
		Dictionary<string, NodeCompleteType> dictionary = ((!isElite) ? _completeDic : _eliteCompleteDic);
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, NodeCompleteType> item in dictionary)
		{
			if (item.Value == NodeCompleteType.None)
			{
				num++;
				break;
			}
			if (item.Value == NodeCompleteType.Complete)
			{
				num2++;
			}
		}
		if (num != 0 || dictionary.Count == 0)
		{
			CompleteImage.SetActive(value: false);
			ClearImage.SetActive(value: false);
		}
		else if (num2 == dictionary.Count)
		{
			CompleteImage.SetActive(value: true);
			ClearImage.SetActive(value: false);
		}
		else
		{
			CompleteImage.SetActive(value: false);
			ClearImage.SetActive(value: true);
		}
	}

	private void ChangeSize(int count)
	{
		_panelSize = count * 74 + 84;
	}

	public void ToggleChange(bool isChange)
	{
		if (isChange)
		{
			OnClickNode();
		}
		else
		{
			HideSelect();
		}
		_callbackNode?.Invoke(_nodeId);
	}

	public void OnClickNode()
	{
		if (_tweener != null)
		{
			_tweener.Kill();
		}
		_tweener = DOTween.Sequence();
		_tweener.Append(PanelTransForm.DOSizeDelta(new Vector2(PanelTransForm.sizeDelta.x, _panelSize), 0.15f));
		WMResourcesHelper.LoadSpriteToImage(ArrowParent, "ChapterStoryLine", "ui-zy-ddt-gkan-sxb-2");
		ArrowParent.SetNativeSize();
		Line.gameObject.SetActive(value: true);
		if (_mapsShow != null)
		{
			StopCoroutine(_mapsShow);
			_mapsShow = null;
		}
		foreach (KeyValuePair<string, MapItemCtrl> item in _nowMapDIc)
		{
			item.Value.gameObject.SetActive(value: false);
		}
		_mapsShow = StartCoroutine(ShowMapsAnimation());
	}

	private IEnumerator ShowMapsAnimation()
	{
		foreach (KeyValuePair<string, MapItemCtrl> item in _nowMapDIc)
		{
			yield return new WaitForSeconds(MapWaiteSecond);
			item.Value.gameObject.SetActive(value: true);
		}
		yield return 0;
	}

	private void MoveParentPanel()
	{
		if (string.IsNullOrEmpty(_lastMapId) || !_mapDic.ContainsKey(_lastMapId))
		{
			return;
		}
		_parentSize = transform.parent.GetComponent<RectTransform>().rect.size.y;
		float num = transform.parent.localPosition.y - _parentSize / 2f;
		float num2 = UIRootCtrl.inst.uiCamera.WorldToScreenPoint(_mapDic.get_Item(_lastMapId).transform.position).y - UIRootCtrl.inst.uiCamera.WorldToScreenPoint(_scroll.transform.position).y;
		float num3 = transform.parent.localPosition.y - num2;
		float num4 = _scrollSize / 2f;
		float num5 = _parentSize - _scrollSize / 2f;
		if (!(num5 <= num4))
		{
			if (num3 > num5)
			{
				num3 = num5;
			}
			else
			{
				num3 = ((!(num3 < num4)) ? num3 : num4);
			}
			transform.parent.transform.DOLocalMoveY(num3, 0.15f);
		}
	}

	public void HideSelect()
	{
		if (_tweener != null)
		{
			_tweener.Kill();
		}
		_tweener = DOTween.Sequence();
		_tweener.Append(PanelTransForm.DOSizeDelta(new Vector2(PanelTransForm.sizeDelta.x, _nodeBeforeHeight), 0.15f));
		WMResourcesHelper.LoadSpriteToImage(ArrowParent, "ChapterStoryLine", "ui-zy-ddt-gkan-sxb-3");
		ArrowParent.SetNativeSize();
		Line.gameObject.SetActive(value: false);
		HideMapItem();
	}

	public void Jump(bool isOrdinary, string mapId)
	{
		_lastMapId = mapId;
		if (_tweener != null && _tweener.IsPlaying())
		{
			_tweener.AppendInterval(0.15f);
			_tweener.OnComplete(() =>
			{
				MoveParentPanel();
			});
		}
		else
		{
			MoveParentPanel();
		}
	}

	public void HideMapItem()
	{
		if (_mapDic.ContainsKey(_lastMapId))
		{
			_mapDic.get_Item(_lastMapId).HideItemAndCallback();
		}
	}

	public void LightRed(bool isLight = true)
	{
		if (!Red.activeSelf || !isLight)
		{
			Red.SetActive(isLight);
		}
	}

	public void HideInElite()
	{
		_hideInElite = true;
	}

	public void HideStoryNew(string mapId)
	{
		if (_mapDic.ContainsKey(mapId))
		{
			_mapDic.get_Item(mapId).HideNew();
		}
	}

	private MapItemCtrl CreateItem()
	{
		return MapItemCtrl.GetItem(MapChosePanel.gameObject);
	}

	private void HideItem(MapItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}
}
