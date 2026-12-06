using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AchievementItemCtrl : HotBehaviour
{
	public GameObject Mask;

	public Text Name;

	public Text Desc;

	public GameObject ResGroup;

	public WmCommonButton GetAward;

	public GameObject Got;

	public WmCommonButton Jump;

	public Text ProgressCount;

	public Text NYR;

	public Text SF;

	private CallBackBool _callback;

	private string _type;

	private int _id;

	private long _progress;

	private bool _getAward;

	private bool _complete;

	private ScrollRect _scroll;

	private AchievementConditionType conditionType;

	private RectTransform _rect;

	private List<MissionResItemCtrl> _resList = new List<MissionResItemCtrl>();

	private UIItemPoolComponent<MissionResItemCtrl> _resPool;

	private int _nextCondition = -1;

	private string _param;

	private GotoType _gotoType;

	private bool _beginDrag;

	private bool _horizontalDrag;

	public static AchievementItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Achievement/AchievementItem", -1, string.Empty).GetHotComponent<AchievementItemCtrl>();
	}

	private void Awake()
	{
		_resPool = new UIItemPoolComponent<MissionResItemCtrl>();
		_resPool.Init(CreateItem, HideItem);
		GetAward.onClick.AddListener(GetResAward);
		Jump.onClick.AddListener(OnClickJump);
	}

	public void Init(int id, Dictionary<string, object> info, ScrollRect scroll, CallBackBool callback)
	{
		_callback = callback;
		_id = id;
		_rect = gameObject.GetComponent<RectTransform>();
		_scroll = scroll;
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_id, LogicCache.DicAchievementConfig);
		_type = dicByKey.get_Item("achievement_type");
		string text = dicByKey.get_Item("achievement_name");
		Name.text = text;
		conditionType = (AchievementConditionType)int.Parse(dicByKey.get_Item("condition_type"));
		_nextCondition = int.Parse(dicByKey.get_Item("unlock_conditions"));
		string text2 = dicByKey.get_Item("finish_way");
		_gotoType = (GotoType)int.Parse(dicByKey.get_Item("way"));
		_param = dicByKey.get_Item("goto_param");
		Desc.text = text2;
		_progress = 0L;
		if (info != null)
		{
			_getAward = bool.Parse(info.get_Item("getAward").ToString());
			_complete = bool.Parse(info.get_Item("complete").ToString());
			List<object> list = info.get_Item("progress") as List<object>;
			if (list.Count == 1)
			{
				_progress = long.Parse(list.get_Item(0).ToString());
			}
			else if (conditionType == AchievementConditionType.StageBattleWinCount)
			{
				foreach (object item in list)
				{
					_progress += int.Parse(item.ToString());
				}
			}
			else
			{
				_progress = list.Count;
			}
		}
		string[] array = dicByKey.get_Item("param").Split(';');
		int num = int.Parse(array[array.Length - 1]);
		if (conditionType == AchievementConditionType.SpecialCardsCount)
		{
			num = array.Length;
		}
		else if (conditionType == AchievementConditionType.Pass3StarStoryLine)
		{
			num = 1;
		}
		else if (conditionType == AchievementConditionType.StageBattleWinCount)
		{
			string[] array2 = dicByKey.get_Item("param").Split('#');
			num = 0;
			string[] array3 = array2;
			foreach (string text3 in array3)
			{
				string[] array4 = text3.Split(';');
				num += int.Parse(array4[2]);
			}
		}
		else if (num == 0)
		{
			num = 1;
		}
		if (_progress >= num)
		{
			_progress = num;
			ProgressCount.text = "<color=#DC9321>" + Mathf.Round(_progress * 100 / num) + "%</color>";
		}
		else
		{
			ProgressCount.text = "<color=#908f8a>" + Mathf.Round(_progress * 100 / num) + "%</color>";
		}
		if (num == 0)
		{
			Debug.LogError(conditionType);
		}
		string[] array5 = dicByKey.get_Item("award").Split(';');
		string[] array6 = dicByKey.get_Item("award").Split(';');
		for (int j = 0; j < _resList.Count; j++)
		{
			_resPool.HideObject(_resList.get_Item(j));
		}
		_resList.Clear();
		Got.SetActive(value: false);
		GetAward.gameObject.SetActive(value: false);
		Jump.gameObject.SetActive(value: false);
		NYR.gameObject.SetActive(value: false);
		SF.gameObject.SetActive(value: false);
		Mask.SetActive(_getAward);
		for (int k = 0; k < array6.Length; k++)
		{
			string[] array7 = array6[k].Split('-');
			MissionResItemCtrl missionResItemCtrl = _resPool.GetObject();
			missionResItemCtrl.ShowResUIInMission(int.Parse(array7[1]), array7[2], _scroll);
			missionResItemCtrl.gameObject.SetActive(value: true);
			_resList.Add(missionResItemCtrl);
		}
		if (_getAward)
		{
			Got.SetActive(value: true);
			DateTime dateTime = GetDateTime(int.Parse(info.get_Item("completeTime").ToString()));
			NYR.text = dateTime.ToString("yyyy-MM-dd");
			SF.text = dateTime.ToString("HH:mm");
			NYR.gameObject.SetActive(value: true);
		}
		else if (_complete)
		{
			GetAward.gameObject.SetActive(value: true);
		}
		else
		{
			Jump.gameObject.SetActive(value: true);
		}
	}

	public void HideSelf()
	{
		gameObject.SetActive(value: false);
	}

	public void GetResHide()
	{
		Got.SetActive(value: true);
		GetAward.gameObject.SetActive(value: false);
		_getAward = true;
		transform.SetAsLastSibling();
	}

	public void ShowSelf()
	{
		gameObject.SetActive(value: true);
	}

	public void OnClickJump()
	{
		GotoManager.CheckGotoCondition(_gotoType, _param, (bool back) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		});
	}

	public void GetResAward()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("achievementType", (object)_type);
		dictionary.set_Item("achievementId", (object)_id);
		RpcClient.inst.Rpc("main.logic_achievement.on_getAchievementAward", dictionary, (object rst) =>
		{
			ResFinalData resFinalData = new ResFinalData();
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			resFinalData.ResList = dictionary2.get_Item("rstList") as List<object>;
			CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resFinalData, (bool isAward) =>
			{
			}, isDrawCard: false);
			if (_callback != null)
			{
				_callback(value: false);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnBeginDragCard(PointerEventData eventData)
	{
		_beginDrag = true;
		_scroll.OnBeginDrag(eventData);
	}

	public void OnDragCard(PointerEventData eventData)
	{
		if (_beginDrag)
		{
			_beginDrag = false;
		}
		_scroll.OnDrag(eventData);
	}

	public void OnEndDragCard(PointerEventData eventData)
	{
		_scroll.OnEndDrag(eventData);
	}

	private MissionResItemCtrl CreateItem()
	{
		return MissionResItemCtrl.GetItem(ResGroup, null);
	}

	private void HideItem(MissionResItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		_resPool.Clear();
		GetAward.onClick.RemoveAllListeners();
		Jump.onClick.RemoveAllListeners();
	}

	private DateTime GetDateTime(int timeStamp)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		long ticks = (long)timeStamp * 10000000L;
		TimeSpan value = new TimeSpan(ticks);
		return dateTime.Add(value);
	}
}
