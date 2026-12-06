using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainSceneNoticeLeftUICtrl : HotBehaviour
{
	public Transform NoticeImagesGroup;

	public Transform NoticeTips;

	public int RotationTime = 60;

	private List<int> TypeList = new List<int>();

	private IReadOnlyDictionary<string, string> _noticeRoundConfig;

	private int _count;

	private int _tipsCount;

	private CallBackStringInt _callBack;

	private Dictionary<int, GameObject> _nowShowCardPool;

	private List<GameObject> _nowCardPoolPoint;

	private Transform _lightTip;

	private int _nowShowPool;

	private Dictionary<string, int> _goodsNotice = new Dictionary<string, int>();

	private float time;

	private bool _isInAnimation;

	private int tipIndex;

	private float _moveX;

	private void Awake()
	{
	}

	public void StartShow(CallBackStringInt callBack)
	{
		_nowShowCardPool = new Dictionary<int, GameObject>();
		_noticeRoundConfig = LogicCache.GetDicByKey(0, LogicCache.DicMainLeftNoticeRoundConfig);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicMainLeftNoticeConfig = LogicCache.DicMainLeftNoticeConfig;
		string[] array = _noticeRoundConfig.get_Item("notice_round").Split(';');
		TypeList.Clear();
		_goodsNotice.Clear();
		string[] array2 = array;
		foreach (string s in array2)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = dicMainLeftNoticeConfig.get_Item(int.Parse(s));
			LeftNoticeType leftNoticeType = (LeftNoticeType)int.Parse(readOnlyDictionary.get_Item("type"));
			switch (leftNoticeType)
			{
			case LeftNoticeType.Train:
			case LeftNoticeType.Activity:
			case LeftNoticeType.Extra:
				if (!ActivitySceneCtrl.CheckActivityIsOpen(int.Parse(readOnlyDictionary.get_Item("activity_id"))))
				{
					continue;
				}
				break;
			case LeftNoticeType.BigMonth:
				if (!AdvMonthCardSceneCtrl.CheckAdvMonthIsOpen())
				{
					continue;
				}
				break;
			}
			if ((leftNoticeType != LeftNoticeType.Train || !FeatureUnlockManager.FeatureLocked(FeatureType.NewSoldierTraining)) && (leftNoticeType != LeftNoticeType.Activity || !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter)) && (leftNoticeType != LeftNoticeType.Extra || !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter)))
			{
				TypeList.Add(int.Parse(s));
				if (leftNoticeType == LeftNoticeType.Goods)
				{
					_goodsNotice.Add(readOnlyDictionary.get_Item("goods_id"), int.Parse(s));
				}
			}
		}
		CheckPool();
		_lightTip = null;
		_nowCardPoolPoint = new List<GameObject>();
		_callBack = callBack;
		foreach (int type in TypeList)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = dicMainLeftNoticeConfig.get_Item(type);
			NoticeImgItemCtrl item = NoticeImgItemCtrl.GetItem(NoticeImagesGroup, type);
			item.Show(readOnlyDictionary2.get_Item("path"), readOnlyDictionary2.get_Item("name"), callBack);
			GameObject gameObject = LogicUtils.AddGameObjectChild(NoticeTips, "ScenePrefabs/MainScene/NoticeImgTipItem.prefab", -1, string.Empty);
			if (type == TypeList.get_Item(0))
			{
				WMResourcesHelper.LoadSpriteToImage(gameObject.GetComponent<Image>(), "MainScene", "sy-ggd2");
				gameObject.GetComponent<Image>().SetNativeSize();
				_nowShowPool = type;
			}
			_nowCardPoolPoint.Add(gameObject);
			_nowShowCardPool.Add(type, item.gameObject);
		}
	}

	public void CheckPool()
	{
		List<int> list = new List<int>();
		list.AddRange(TypeList);
		foreach (int item in list)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMainLeftNoticeConfig.get_Item(item);
			switch ((LeftNoticeType)int.Parse(readOnlyDictionary.get_Item("type")))
			{
			case LeftNoticeType.Train:
			case LeftNoticeType.Activity:
			case LeftNoticeType.Extra:
				if (!ActivitySceneCtrl.CheckActivityIsOpen(int.Parse(readOnlyDictionary.get_Item("activity_id"))))
				{
					DestoryCardPool(item);
				}
				break;
			case LeftNoticeType.BigMonth:
				if (!AdvMonthCardSceneCtrl.CheckAdvMonthIsOpen())
				{
					DestoryCardPool(item);
				}
				break;
			}
		}
		_count = NoticeImagesGroup.childCount;
		_tipsCount = NoticeTips.childCount;
	}

	public void CheckGoodsNotice(List<object> goodsList)
	{
		if (goodsList == null || goodsList.Count == 0)
		{
			return;
		}
		foreach (object goods in goodsList)
		{
			string key = goods.ToString();
			if (_goodsNotice.ContainsKey(key) && TypeList.Contains(_goodsNotice.get_Item(key)))
			{
				DestoryCardPool(_goodsNotice.get_Item(key));
				_goodsNotice.Remove(key);
			}
		}
	}

	private void DestoryCardPool(int type)
	{
		if (TypeList.Contains(type))
		{
			if (_nowShowPool == type)
			{
				int num = TypeList.IndexOf(type);
				_nowShowPool = ((num != TypeList.Count - 1) ? TypeList.get_Item(num + 1) : TypeList.get_Item(num - 1));
			}
			TypeList.Remove(type);
		}
		if (!_nowShowCardPool.ContainsKey(type))
		{
			return;
		}
		HotBehaviour.Destroy(_nowShowCardPool.get_Item(type));
		_nowShowCardPool.Remove(type);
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
		if (!_isInAnimation)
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
				int num = TypeList.IndexOf(_nowShowPool);
				if (num == -1)
				{
					NoticeImagesGroup.GetChild(0).gameObject.transform.SetAsLastSibling();
				}
				else if (num == _count - 1)
				{
					_nowShowPool = TypeList.get_Item(0);
					_nowShowCardPool.get_Item(_nowShowPool).transform.SetAsFirstSibling();
				}
				else
				{
					_nowShowPool = TypeList.get_Item(num + 1);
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
			int num2 = TypeList.IndexOf(_nowShowPool);
			switch (num2)
			{
			case -1:
				NoticeImagesGroup.GetChild(_count - 1).gameObject.transform.SetAsFirstSibling();
				break;
			case 0:
				_nowShowPool = TypeList.get_Item(_count - 1);
				_nowShowCardPool.get_Item(_nowShowPool).transform.SetAsFirstSibling();
				break;
			default:
				_nowShowPool = TypeList.get_Item(num2 - 1);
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
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMainLeftNoticeConfig.get_Item(int.Parse(name));
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_img);
			if (_callBack != null)
			{
				_callBack(readOnlyDictionary.get_Item("param"), int.Parse(readOnlyDictionary.get_Item("way")));
			}
		}
	}
}
