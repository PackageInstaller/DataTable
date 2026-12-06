using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainSceneNoticeUICtrl : HotBehaviour
{
	public enum ShowType
	{
		MainSceneLeft,
		MainSceneRight
	}

	public Transform NoticeImagesGroup;

	public Transform NoticeTips;

	public int RotationTime = 60;

	private List<int> _typeList = new List<int>();

	private IReadOnlyDictionary<string, string> _drawCardConfig;

	private int _count;

	private int _tipsCount;

	private CallBackString _callBack;

	private Dictionary<int, GameObject> _nowShowCardPool;

	private List<GameObject> _nowCardPoolPoint;

	private Transform _lightTip;

	private int _nowShowPool;

	private float time;

	private bool _isStopAnimation;

	private float _moveX;

	public void StartShow(ShowType showType, CallBackString callBack)
	{
		_nowShowCardPool = new Dictionary<int, GameObject>();
		_drawCardConfig = LogicCache.GetDicByKey(0, LogicCache.DicDrawCardConfig);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardPoolConfig = LogicCache.DicCardPoolConfig;
		string[] array = _drawCardConfig.get_Item("draw_card_mainscene_poster").Split(';');
		_typeList.Clear();
		string[] array2 = array;
		foreach (string s in array2)
		{
			int num = int.Parse(s);
			if ((LocalPlayer.inst.model.had_new_player_draw || num != 1) && (!LocalPlayer.inst.model.drawCardStartTimeDic.ContainsKey(num) || CheckDrawCardPool(num)) && (!LocalPlayer.inst.model.target_pool_left_count.ContainsKey(num) || LocalPlayer.inst.model.target_pool_left_count.get_Item(num) > 0))
			{
				_typeList.Add(num);
			}
		}
		_lightTip = null;
		if (showType != ShowType.MainSceneRight)
		{
			return;
		}
		_nowCardPoolPoint = new List<GameObject>();
		_callBack = callBack;
		foreach (int type in _typeList)
		{
			NoticeImgItem2Ctrl item = NoticeImgItem2Ctrl.GetItem(NoticeImagesGroup, type);
			item.Show(dicCardPoolConfig.get_Item(type).get_Item("main_scene_right_img"), callBack, type < 30);
			GameObject gameObject = LogicUtils.AddGameObjectChild(NoticeTips, "ScenePrefabs/MainScene/NoticeImgTipItem.prefab", -1, string.Empty);
			if (type == _typeList.get_Item(0))
			{
				WMResourcesHelper.LoadSpriteToImage(gameObject.GetComponent<Image>(), "MainScene", "sy-ggd2");
				gameObject.GetComponent<Image>().SetNativeSize();
				_lightTip = gameObject.transform;
				_nowShowPool = type;
			}
			_nowCardPoolPoint.Add(gameObject);
			_nowShowCardPool.Add(type, item.gameObject);
		}
	}

	public void StopLoop(int poolId)
	{
		_isStopAnimation = true;
		string n = poolId.ToString();
		if (_lightTip != null)
		{
			_lightTip.SetAsLastSibling();
		}
		NoticeImagesGroup.Find(n).gameObject.transform.SetAsFirstSibling();
		_nowShowPool = poolId;
	}

	private void DestoryCardPool(int poolId)
	{
		if (_typeList.Contains(poolId))
		{
			if (_nowShowPool == poolId)
			{
				int num = _typeList.IndexOf(poolId);
				_nowShowPool = ((num != _typeList.Count - 1) ? _typeList.get_Item(num + 1) : _typeList.get_Item(num - 1));
			}
			_typeList.Remove(poolId);
		}
		if (!_nowShowCardPool.ContainsKey(poolId))
		{
			return;
		}
		HotBehaviour.Destroy(_nowShowCardPool.get_Item(poolId));
		_nowShowCardPool.Remove(poolId);
		if (_nowCardPoolPoint != null && _nowCardPoolPoint.Count > 0)
		{
			if (_nowCardPoolPoint.Count > 1)
			{
				HotBehaviour.Destroy(_nowCardPoolPoint.get_Item(1));
			}
			else
			{
				HotBehaviour.Destroy(_nowCardPoolPoint.get_Item(0));
			}
		}
	}

	public override void Update()
	{
		if (!_isStopAnimation)
		{
			time += Time.deltaTime;
			if (time > (float)RotationTime)
			{
				ShowGetCard(isNext: true);
			}
		}
	}

	public void ShowGetCard(bool isNext)
	{
		time = 0f;
		_count = NoticeImagesGroup.childCount;
		_tipsCount = NoticeTips.childCount;
		if (_count <= 1)
		{
			return;
		}
		if (isNext)
		{
			if (_tipsCount != 0)
			{
				NoticeTips.GetChild(_tipsCount - 1).gameObject.transform.SetAsFirstSibling();
			}
			if (_count != 0)
			{
				int num = _typeList.IndexOf(_nowShowPool);
				if (num == -1)
				{
					NoticeImagesGroup.GetChild(0).gameObject.transform.SetAsLastSibling();
				}
				else if (num == _count - 1)
				{
					_nowShowPool = _typeList.get_Item(0);
					_nowShowCardPool.get_Item(_nowShowPool).transform.SetAsFirstSibling();
				}
				else
				{
					_nowShowPool = _typeList.get_Item(num + 1);
					_nowShowCardPool.get_Item(_nowShowPool).transform.SetAsFirstSibling();
				}
			}
			return;
		}
		if (_tipsCount != 0)
		{
			NoticeTips.GetChild(0).gameObject.transform.SetAsLastSibling();
		}
		if (_count != 0)
		{
			int num2 = _typeList.IndexOf(_nowShowPool);
			switch (num2)
			{
			case -1:
				NoticeImagesGroup.GetChild(_count - 1).gameObject.transform.SetAsFirstSibling();
				break;
			case 0:
				_nowShowPool = _typeList.get_Item(_count - 1);
				_nowShowCardPool.get_Item(_nowShowPool).transform.SetAsFirstSibling();
				break;
			default:
				_nowShowPool = _typeList.get_Item(num2 - 1);
				_nowShowCardPool.get_Item(_nowShowPool).transform.SetAsFirstSibling();
				break;
			}
		}
	}

	private void OnDrag(PointerEventData eventData)
	{
		_moveX = eventData.delta.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (_moveX < 0f)
			{
				ShowGetCard(isNext: true);
			}
			else if (_moveX > 0f)
			{
				ShowGetCard(isNext: false);
			}
		}
	}

	public void OnClick()
	{
		if (NoticeImagesGroup.childCount != 0)
		{
			string name = NoticeImagesGroup.GetChild(0).name;
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_img);
			if (_callBack != null)
			{
				_callBack(name);
			}
		}
	}

	public static bool CheckDrawCardPool(int sceneType)
	{
		long serverTime = RpcClient.inst.ServerTime;
		if (!LocalPlayer.inst.model.drawCardStartTimeDic.ContainsKey(sceneType) || !LocalPlayer.inst.model.drawCardEndTimeDic.ContainsKey(sceneType))
		{
			Debug.LogError("playerdata不存在该卡池：" + sceneType);
			return false;
		}
		return LocalPlayer.inst.model.drawCardStartTimeDic.get_Item(sceneType) <= serverTime && LocalPlayer.inst.model.drawCardEndTimeDic.get_Item(sceneType) >= serverTime;
	}

	public static bool CheckHotFoxChapter()
	{
		long serverTime = RpcClient.inst.ServerTime;
		return LocalPlayer.inst.model.hotFox_chapter_openTime <= serverTime && LocalPlayer.inst.model.hotFox_chapter_endTime >= serverTime;
	}
}
