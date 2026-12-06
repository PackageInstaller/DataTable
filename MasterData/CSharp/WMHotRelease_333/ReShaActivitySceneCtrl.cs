using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReShaActivitySceneCtrl : WMBaseScene
{
	public RawImage TitleLogo;

	public Text CoffeeNum;

	public Text EggNum;

	public GameObject MissionRed;

	public GameObject KitchenRed;

	public GameObject JiangJunRed;

	public GameObject AfterBattleRed;

	public GameObject[] NeedFinishAllBattleShowObjArr;

	public GameObject[] NeedFinishAllBattleHideObjArr;

	public GameObject KitChenNew;

	public GameObject DecisionNew;

	public GameObject AfterBattleNew;

	public Text ConditionText;

	private MapType _type = MapType.Gainden;

	private int _selectChapterIndex;

	private int _storyId;

	private int _activityId = 5;

	private bool _finishAllReShaBattle;

	private long _unlockAfterBattleTime;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "Chapter/ui-zy-rshy-logo.png");
	}

	private void Start()
	{
		GameAudioManger.Inst.PlayBGM(ChapterDialogBGM.GetValue("4_1"));
		_unlockAfterBattleTime = LogicUtils.DateTimeToUnixTimeStamp(LogicCache.DicCommonConfig.get_Item("resha_afterbattle_opentime").get_Item("value"));
		RedPoint.Show(MissionRed.transform);
		RedPoint.Show(KitchenRed.transform).SetActive(value: false);
		RedPoint.Show(JiangJunRed.transform).SetActive(value: false);
		RedPoint.Show(AfterBattleRed.transform);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getExtendSceneInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("extendRedPoint") && bool.Parse(dictionary2.get_Item("extendRedPoint").ToString()))
			{
				Cookie.SetPrivate("ReShaActivityRedPoint", "true");
			}
			MissionRed.SetActive(bool.Parse(Cookie.GetPrivate("ReShaActivityRedPoint", "false")));
			if (dictionary2.ContainsKey("haveFoodAwardCanGet") && bool.Parse(dictionary2.get_Item("haveFoodAwardCanGet").ToString()))
			{
				Cookie.SetPrivate("ReShaFoodAwardRedPoint", "true");
			}
			AfterBattleRed.SetActive(bool.Parse(Cookie.GetPrivate("ReShaFoodAwardRedPoint", "false")));
			if (dictionary2.ContainsKey("finishAllReShaBattle"))
			{
				_finishAllReShaBattle = bool.Parse(dictionary2.get_Item("finishAllReShaBattle").ToString());
			}
			ShowNeedCheckBattleFinishBtn();
			if (dictionary2.ContainsKey("firstActiveAfter") && CheckAfterBattleTimeUnLock())
			{
				if (bool.Parse(dictionary2.get_Item("firstActiveAfter").ToString()))
				{
					Cookie.SetPrivate("KitChenNew", "true");
					Cookie.SetPrivate("DecisionNew", "true");
					Cookie.SetPrivate("AfterBattleNew", "true");
				}
				KitChenNew.SetActive(bool.Parse(Cookie.GetPrivate("KitChenNew", "false")));
				DecisionNew.SetActive(bool.Parse(Cookie.GetPrivate("DecisionNew", "false")));
				AfterBattleNew.SetActive(bool.Parse(Cookie.GetPrivate("AfterBattleNew", "false")));
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		_selectChapterIndex = int.Parse(readOnlyDictionary.get_Item("extend_chapterId"));
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + _selectChapterIndex);
		_storyId = int.Parse(readOnlyDictionary2.get_Item("storyLineId").Split(';')[0]);
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		CoffeeNum.text = "X" + LogicUtils.ConvertResNumToString(resourceContainer.GetResById(4007).r_num);
		EggNum.text = "X" + LogicUtils.ConvertResNumToString(resourceContainer.GetResById(4009).r_num);
		ConditionText.text = ((!CheckAfterBattleTimeUnLock()) ? HotBehaviour.LANG("2059") : HotBehaviour.LANG("1836"));
	}

	public void ShowNeedCheckBattleFinishBtn()
	{
		GameObject[] needFinishAllBattleShowObjArr = NeedFinishAllBattleShowObjArr;
		foreach (GameObject gameObject in needFinishAllBattleShowObjArr)
		{
			gameObject.SetActive(_finishAllReShaBattle && CheckAfterBattleTimeUnLock());
		}
		GameObject[] needFinishAllBattleHideObjArr = NeedFinishAllBattleHideObjArr;
		foreach (GameObject gameObject2 in needFinishAllBattleHideObjArr)
		{
			gameObject2.SetActive(!_finishAllReShaBattle || !CheckAfterBattleTimeUnLock());
		}
	}

	public void OnClickEnterMaps()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, (int)_type + "_" + _selectChapterIndex + "_" + _storyId);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_hotfox_chapter);
	}

	public void EnterExtraChapterShop()
	{
		WMSceneManager.inst.Forward(Scenes.ExtraChapterShopScene, (int)_type + "_" + _activityId);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_hotfox_shop);
	}

	public void EnterExtraChapterMission()
	{
		WMSceneManager.inst.Forward(Scenes.ExtraChapterMissionScene, (int)_type + "_" + _activityId);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_hotfox_mission);
	}

	public void EnterReShaAfterBattleScene()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2059"));
			return;
		}
		if (!_finishAllReShaBattle)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1836"));
			return;
		}
		Cookie.SetPrivate("AfterBattleNew", "false");
		WMSceneManager.inst.Forward(Scenes.ReShaAfterBattleScene);
	}

	public void EnterReShaKitchen()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2059"));
			return;
		}
		if (!_finishAllReShaBattle)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1836"));
			return;
		}
		Cookie.SetPrivate("KitChenNew", "false");
		WMSceneManager.inst.Forward(Scenes.RaShaKitchenScene);
	}

	public void EnterJiangJun()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2059"));
			return;
		}
		if (!_finishAllReShaBattle)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1836"));
			return;
		}
		Cookie.SetPrivate("DecisionNew", "false");
		WMSceneManager.inst.Forward(Scenes.ReShaJiangJunDecisionScene);
	}

	private bool CheckAfterBattleTimeUnLock()
	{
		int num = (int)(_unlockAfterBattleTime - RpcClient.inst.ServerTime);
		return num <= 0;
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
}
