using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FirstLayerPanelCtrl : HotBehaviour
{
	public RawImage MainProgressBg;

	public Text MainProgressName;

	public Text StrengthTxt;

	public Text MaxStrengthTxt;

	public GameObject TroopsRedPoint;

	public GameObject StrengthPanelRedPoint;

	public MainSceneNoticeUICtrl ArmyLayerNotice;

	public ActivityNoticeUICtrl ActivityNotice;

	public RawImage SpecialActivityIcon;

	public GameObject SpecialActivityBtn;

	private MainScene _mainScene;

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshStrength;
	}

	private void OnDisable()
	{
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnStrengthChanged -= RefreshStrength;
		}
	}

	public static FirstLayerPanelCtrl Show(Transform parent)
	{
		FirstLayerPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/FirstLayerPanel.prefab", -1, string.Empty).GetHotComponent<FirstLayerPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(MainScene mainScene)
	{
		_mainScene = mainScene;
		RefreshStrength(LocalPlayer.inst.model.asyn_strength, LocalPlayer.inst.model.max_strength);
		RedPoint.Show(TroopsRedPoint.transform);
		TroopsRedPoint.SetActive(value: false);
		RedPoint.Show(StrengthPanelRedPoint.transform);
		StrengthPanelRedPoint.SetActive(value: false);
		string text = LogicCache.DicMapInfos.get_Item(LocalPlayer.inst.model.mainline_progress).get_Item("chapterId");
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicChapterConfig.get_Item(1.ToString());
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			if (item.get_Item("chapterId") == text)
			{
				MainProgressName.text = item.get_Item("chapterName");
				string text2 = item.get_Item("main_scene_img");
				WMResourcesHelper.LoadTextureToRawImage(MainProgressBg, "Textures/MainScene/" + text2 + ".png");
			}
		}
		ArmyLayerNotice.StartShow(MainSceneNoticeUICtrl.ShowType.MainSceneRight, _mainScene.CheckGotoDrawCardScene);
		ActivityNotice.Init(ShowSpecialActivityBnt);
	}

	private void ShowSpecialActivityBnt(int activeId)
	{
		WMClientLanguage.SetLanguageTexture(SpecialActivityIcon, "Textures/ActivityScene/ui-sy-hd-yjll-an.png");
		SpecialActivityBtn.SetActive(ActivitySceneCtrl.CheckActivityNoticeIsOpen(16) && !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter));
	}

	public void Refresh(Dictionary<string, object> rstDic)
	{
		CheckRedPoint(rstDic);
	}

	private void CheckRedPoint(Dictionary<string, object> rstDic)
	{
		int num = int.Parse(rstDic.get_Item("hadPowerAward").ToString());
		StrengthPanelRedPoint.SetActive(num > 0);
		int num2 = int.Parse(rstDic.get_Item("cardPromote").ToString());
		int num3 = int.Parse(Cookie.GetPrivate("cardPromoteCount", "0"));
		bool active = num2 > num3;
		Cookie.SetPrivate("cardPromoteCount", num2.ToString());
		TroopsRedPoint.SetActive(active);
		_mainScene.FirstFloorRedPoint.SetActive(active);
		Dictionary<string, object> redPointDic = rstDic.get_Item("ActivityRedPoint") as Dictionary<string, object>;
		ActivityNotice.Refresh(redPointDic);
	}

	private void RefreshStrength(int strength, int maxStrength)
	{
		StrengthTxt.text = strength.ToString();
		MaxStrengthTxt.text = maxStrength.ToString();
	}

	public void OnClickStrength()
	{
		StrengthPanelContral item = StrengthPanelContral.GetItem();
		item.Show(null, (int count) =>
		{
			StrengthPanelRedPoint.SetActive(count > 0);
		});
	}

	public void OnClickMainChapter()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.ChapterScene);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterSelectChapter);
	}

	public void OnClickTeam()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardBook, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.CardBookScene);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterCardBookBtn);
		}
	}

	public void OnClickSpecialAvtivity()
	{
		WMSceneManager.inst.Forward(Scenes.RainyTrainingCamp);
	}
}
