using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ActivitySceneCtrl : WMBaseScene
{
	public Transform ActivityParent;

	public ToggleGroup ActivityBtnItemParent;

	public CanvasGroup SceneSelf;

	public GameObject WaiteBG;

	public GameObject ActivityBtnMask;

	private MapType _type = MapType.Activity;

	private int _topId = -1;

	private int _curActivityId = -1;

	private Dictionary<int, GameObject> _activityPanelDic = new Dictionary<int, GameObject>();

	public Dictionary<int, bool> ActivityRedDic { get; private set; } = new Dictionary<int, bool>();

	public Dictionary<int, ActivityItemBtnCtrl> ActivityItemDic { get; private set; } = new Dictionary<int, ActivityItemBtnCtrl>();

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			string s = sceneData.objParam.ToString();
			if (int.TryParse(s, out var result))
			{
				_topId = result;
			}
		}
		InitScene();
	}

	private void InitScene()
	{
		RpcClient.inst.RpcWait("main.logic_activity.on_get_activity_open", null, (object rst) =>
		{
			LocalPlayer.inst.model.RefreshActivityTime(rst);
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			if (dictionary.ContainsKey("guideCanSignId"))
			{
				string canSignRoundStr = "3_" + LogicCache.DicGuideSignInConfig.get_Item(int.Parse(dictionary.get_Item("guideCanSignId").ToString())).get_Item("rounds");
				SevenDaysSignPanelCtrl.CanSignRoundStr = canSignRoundStr;
			}
			Dictionary<int, long> activation_activity_ids = LocalPlayer.inst.model.activation_activity_ids;
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicActivityOpenTimeConfig = LogicCache.DicActivityOpenTimeConfig;
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, long> item2 in activation_activity_ids)
			{
				list.Add(item2.Key);
			}
			if (FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter))
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (OpenNeedActivityUnlock(list.get_Item(i)))
					{
						list.Remove(list.get_Item(i));
						i--;
					}
				}
			}
			list.Sort(SortByActivtiyOrder);
			Dictionary<string, object> dictionary2 = dictionary.get_Item("activity_mission_award") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item3 in dictionary2)
			{
				ActivityRedDic.Add(int.Parse(item3.Key), bool.Parse(item3.Value.ToString()));
			}
			foreach (int item4 in list)
			{
				if ((item4 != 10 || TrialChapterPanelCtrl.CheckTrialChapterisOpen()) && item4 != 1 && item4 != 2 && (item4 != 25 || !FeatureUnlockManager.FeatureLocked(FeatureType.BossChallengeChapter)) && (LocalPlayer.inst.model.return_activity_ids == null || !LocalPlayer.inst.model.return_activity_ids.Contains(item4)) && CheckActivityIsOpen(item4))
				{
					ActivityItemBtnCtrl item = ActivityItemBtnCtrl.GetItem(ActivityBtnItemParent.transform);
					item.Init(item4, ActivityBtnItemParent, OnSelectActivity);
					ActivityItemDic.Add(item4, item);
					if (ActivityRedDic.ContainsKey(item4))
					{
						item.ChangeLight(ActivityRedDic.get_Item(item4));
					}
					item.ChangeNew(bool.Parse(Cookie.GetPrivate("ActivityNewUnLockChapter" + item4, "true")));
				}
			}
			if (ActivityItemDic.ContainsKey(_topId))
			{
				ActivityItemDic.get_Item(_topId).ToggleItem.isOn = true;
				return;
			}
			using Dictionary<int, ActivityItemBtnCtrl>.ValueCollection.Enumerator enumerator4 = ActivityItemDic.Values.GetEnumerator();
			if (enumerator4.MoveNext())
			{
				ActivityItemBtnCtrl current3 = enumerator4.Current;
				current3.ToggleItem.isOn = true;
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnSelectActivity(int activityId)
	{
		if (_curActivityId == activityId)
		{
			return;
		}
		if (bool.Parse(Cookie.GetPrivate("ActivityNewUnLockChapter" + activityId, "true")))
		{
			Cookie.SetPrivate("ActivityNewUnLockChapter" + activityId, "false");
			ActivityItemDic.get_Item(activityId).ChangeNew(isNew: false);
		}
		if (ActivityItemDic.get_Item(activityId).RedParent.gameObject.activeSelf)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("activityId", (object)activityId);
			RpcClient.inst.RpcWithoutBack("main.logic_activity.on_cancelActivityRedPoint", dictionary);
			HideActivityLight(activityId);
		}
		string value = "click_act_" + ReturnNeteaseLogNumber(activityId);
		try
		{
			LogPlayerActionType type = (LogPlayerActionType)Enum.Parse(typeof(LogPlayerActionType), value);
			NeteaseLog.SendPlayerActionLog(type);
		}
		catch (Exception)
		{
		}
		int lastActivityId = _curActivityId;
		_curActivityId = activityId;
		if (_activityPanelDic.ContainsKey(lastActivityId))
		{
			ActivityBtnMask.SetActive(value: true);
			WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(_activityPanelDic.get_Item(lastActivityId), () =>
			{
				ActivityBtnMask.SetActive(value: false);
				_activityPanelDic.get_Item(lastActivityId).SetActive(value: false);
			});
		}
		if (_activityPanelDic.ContainsKey(activityId))
		{
			_activityPanelDic.get_Item(activityId).SetActive(value: true);
		}
		else if (activityId == 25)
		{
			ChallengePanelCtrl item = ChallengePanelCtrl.GetItem(ActivityParent.gameObject);
			item.Init(11, () =>
			{
				WMSceneManager.inst.Forward(Scenes.SelectBossChapterScene);
			});
			_activityPanelDic.Add(activityId, item.gameObject);
		}
		else
		{
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicActivityOpenTimeConfig = LogicCache.DicActivityOpenTimeConfig;
			ActivityBaseCtrl panel = ActivityBaseCtrl.GetPanel(ActivityParent, activityId);
			panel.Init(activityId, this);
			_activityPanelDic.Add(activityId, panel.gameObject);
		}
		GameAudioManger.Inst.PlayBGM();
		sceneData.objParam = (int)_type + "_" + activityId;
	}

	public void EnterActivity(int storyId)
	{
		WaiteBG.SetActive(value: true);
		SceneSelf.DOFade(0f, 0.4f).OnComplete(() =>
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + _curActivityId + "_" + storyId);
		});
	}

	public void HideActivityLight(int id)
	{
		ActivityItemDic.get_Item(id).ChangeLight(isNew: false);
	}

	public void CompleteActivityDelete(int id)
	{
		HotBehaviour.Destroy(ActivityItemDic.get_Item(id).gameObject);
		ActivityItemDic.Remove(id);
		if (_activityPanelDic.ContainsKey(id))
		{
			HotBehaviour.Destroy(_activityPanelDic.get_Item(id));
			_activityPanelDic.Remove(id);
		}
		using Dictionary<int, ActivityItemBtnCtrl>.Enumerator enumerator = ActivityItemDic.GetEnumerator();
		if (enumerator.MoveNext())
		{
			enumerator.Current.Value.ToggleItem.isOn = true;
		}
	}

	private int SortByActivtiyOrder(int id1, int id2)
	{
		int num = int.Parse(LogicCache.DicActivityOpenTimeConfig.get_Item(id1).get_Item("order"));
		int num2 = int.Parse(LogicCache.DicActivityOpenTimeConfig.get_Item(id2).get_Item("order"));
		if (num >= num2)
		{
			return 1;
		}
		return -1;
	}

	private int ReturnNeteaseLogNumber(int chapterId)
	{
		switch (chapterId)
		{
		case 0:
			return 3;
		case 1:
			return 4;
		case 4:
			return 2;
		case 5:
			return 5;
		case 2:
			return 6;
		case 3:
		case 8:
		case 10:
			return 7;
		default:
			return 0;
		}
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public static bool CheckActivityIsOpen(int activityId)
	{
		if (!LocalPlayer.inst.model.activation_close_activity_ids.ContainsKey(activityId) || !LocalPlayer.inst.model.activation_activity_ids.ContainsKey(activityId))
		{
			return false;
		}
		long serverTime = RpcClient.inst.ServerTime;
		long num = LocalPlayer.inst.model.activation_close_activity_ids.get_Item(activityId);
		long num2 = LocalPlayer.inst.model.activation_activity_ids.get_Item(activityId);
		return serverTime >= num2 && serverTime <= num;
	}

	public static bool CheckActivityNoticeIsOpen(int activityId)
	{
		if (!LocalPlayer.inst.model.notice_activity_open.ContainsKey(activityId) || !LocalPlayer.inst.model.notice_activity_close.ContainsKey(activityId))
		{
			return false;
		}
		long serverTime = RpcClient.inst.ServerTime;
		long num = LocalPlayer.inst.model.notice_activity_close.get_Item(activityId);
		long num2 = LocalPlayer.inst.model.notice_activity_open.get_Item(activityId);
		return serverTime >= num2 && serverTime <= num;
	}

	public static bool OpenNeedActivityUnlock(int activityId)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicActivityOpenTimeConfig = LogicCache.DicActivityOpenTimeConfig;
		return dicActivityOpenTimeConfig.get_Item(activityId).get_Item("active_on_create") != "1";
	}

	public static List<int> CheakDoubleActivityTimes(int type)
	{
		List<int> list = new List<int>();
		Dictionary<int, int> double_activity_times = LocalPlayer.inst.model.double_activity_times;
		foreach (KeyValuePair<int, int> item in double_activity_times)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(item.Key);
			int num = int.Parse(readOnlyDictionary.get_Item("custom_param").Split(';')[0]);
			if (num == type)
			{
				list.Add(item.Value);
				list.Add(int.Parse(readOnlyDictionary.get_Item("custom_param").Split(';')[1]));
			}
		}
		return list;
	}
}
