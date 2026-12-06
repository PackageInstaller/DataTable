using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityMainSceneItemCtrl : HotBehaviour
{
	public GameObject ActivityBtn;

	public GameObject AdvMonCardBtn;

	public GameObject ReturnTeamBtn;

	public GameObject ActivityRedPoint;

	public GameObject AdvMonthCardRedPoint;

	public RawImage AdvMonCardBtnImg;

	public RawImage AdvMonCardBtnImg2;

	public GameObject ReturnTeamRedPoint;

	public static ActivityMainSceneItemCtrl Show(Transform parent)
	{
		ActivityMainSceneItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/ActivityMainSceneItem.prefab", -1, string.Empty).GetHotComponent<ActivityMainSceneItemCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init()
	{
		RedPoint.Show(ActivityRedPoint.transform);
		RedPoint.Show(AdvMonthCardRedPoint.transform);
		ActivityRedPoint.SetActive(value: false);
		AdvMonthCardRedPoint.SetActive(value: false);
	}

	public void Refresh(Dictionary<string, object> rstDic)
	{
		CheckRedPointShow(rstDic);
	}

	private void CheckRedPointShow(Dictionary<string, object> rstDic)
	{
		ActivityRedPoint.SetActive(value: false);
		AdvMonthCardRedPoint.SetActive(value: false);
		ReturnTeamRedPoint.SetActive(value: false);
		string text = rstDic.get_Item("curOpenAMCId").ToString();
		bool flag = !string.IsNullOrEmpty(text);
		AdvMonCardBtn.SetActive(flag);
		ReturnTeamBtn.SetActive(LocalPlayer.inst.model.return_team_openTime < RpcClient.inst.ServerTime && LocalPlayer.inst.model.return_team_closeTime > RpcClient.inst.ServerTime && !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter));
		if (flag)
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(text, LogicCache.DicAdvMonthCardBaseConfig);
			WMResourcesHelper.LoadTextureToRawImage(AdvMonCardBtnImg, "Textures/MainScene/" + dicByKey.get_Item("main_scene_enter_btn_texture"));
			WMResourcesHelper.LoadTextureToRawImage(AdvMonCardBtnImg2, "Textures/MainScene/" + dicByKey.get_Item("main_scene_enter_btn_texture"));
			bool flag2 = bool.Parse(rstDic.get_Item("haveLvAwards").ToString());
			AdvMonthCardSceneCtrl.OperateRPCookieOfNormalMission(text);
			Dictionary<string, object> dictionary = rstDic.get_Item("canGetAwardsAMCMissionIds") as Dictionary<string, object>;
			List<object> netIdObjList = dictionary.get_Item("daily") as List<object>;
			bool flag3 = AdvMonthCardSceneCtrl.NeedShowMissionRP(MissionType.AdvMonCardDaily, netIdObjList);
			List<object> netIdObjList2 = dictionary.get_Item("weekly") as List<object>;
			bool flag4 = AdvMonthCardSceneCtrl.NeedShowMissionRP(MissionType.AdvMonCardWeekly, netIdObjList2);
			List<object> netIdObjList3 = dictionary.get_Item("normal") as List<object>;
			bool flag5 = AdvMonthCardSceneCtrl.NeedShowMissionRP(MissionType.AdvMonCardNormal, netIdObjList3);
			bool flag6 = bool.Parse(rstDic.get_Item("reachMaxLvOrWeeklyExpLimit").ToString());
			AdvMonthCardRedPoint.SetActive(flag2 || (!flag6 && (flag3 || flag4 || flag5)));
		}
		Dictionary<string, object> dictionary2 = rstDic.get_Item("ActivityRedPoint") as Dictionary<string, object>;
		Dictionary<int, long> activation_activity_ids = LocalPlayer.inst.model.activation_activity_ids;
		List<int> list = new List<int>();
		if (FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter))
		{
			foreach (int key in activation_activity_ids.Keys)
			{
				if (activation_activity_ids.get_Item(key) != 0 && !ActivitySceneCtrl.OpenNeedActivityUnlock(key))
				{
					list.Add(key);
				}
			}
		}
		else
		{
			foreach (int key2 in activation_activity_ids.Keys)
			{
				if (activation_activity_ids.get_Item(key2) != 0 && !LocalPlayer.inst.model.return_activity_ids.Contains(key2))
				{
					list.Add(key2);
				}
			}
		}
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicActivityOpenTimeConfig = LogicCache.DicActivityOpenTimeConfig;
		foreach (int item in list)
		{
			string text2 = item.ToString();
			if (text2 == "1" || text2 == "2")
			{
				continue;
			}
			if (bool.Parse(Cookie.GetPrivate("ActivityNewUnLockChapter" + text2, "true")))
			{
				if ((!(text2 == "3") || LocalPlayer.inst.model.need_guide_sign_in) && (!(text2 == "0") || LocalPlayer.inst.model.train_last_mission_time == 0 || RpcClient.inst.ServerTime <= LocalPlayer.inst.model.train_last_mission_time) && ((!(text2 == "4") && !(text2 == "13")) || activation_activity_ids.get_Item(item) != 0) && (int.Parse(dicActivityOpenTimeConfig.get_Item(item).get_Item("activity_type")) != 7 || activation_activity_ids.get_Item(item) != 0) && (!(text2 == "25") || !FeatureUnlockManager.FeatureLocked(FeatureType.BossChallengeChapter)))
				{
					ActivityRedPoint.SetActive(value: true);
					break;
				}
			}
			else if (dictionary2.ContainsKey(text2) && bool.Parse(dictionary2.get_Item(text2).ToString()))
			{
				ActivityRedPoint.SetActive(value: true);
				break;
			}
		}
	}

	public void OnClickActivity()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.ActivityScene);
	}

	public void OnClickAdvMonCard()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.AdvancedMonthlyCardScene);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_bp);
	}

	public void OnClickReturnTeam()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.ReturnTeamScene);
	}
}
