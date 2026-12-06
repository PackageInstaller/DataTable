using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkyRiderActivitySceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public Text ActivityOpenTimeText;

	private int _activityId = 19;

	public GameObject[] LockImg;

	private bool _finishAllSkyBattle;

	private bool _skySwordDownTimeOpen;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/ActivityScene/ui_tkqs_zy_logo.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Init();
	}

	private void InitTimeAndObj()
	{
		string[] array = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("open_time").Split('-', ' ', ':');
		string[] array2 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("close_time").Split('-', ' ', ':');
		ActivityOpenTimeText.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("2012"), array[1], array[2]) + " ~ " + string.Format(HotBehaviour.LANG("2065"), array2[1], array2[2], array2[3]);
		GameAudioManger.Inst.PlayBGM("activity2_op");
	}

	private void Init()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getExtendSceneInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("finishAllSkyBattle"))
			{
				_finishAllSkyBattle = bool.Parse(dictionary2.get_Item("finishAllSkyBattle").ToString());
			}
			LockImg[4].SetActive(!_finishAllSkyBattle);
			string text = LogicCache.DicExtendChapterStoryLineConfig.get_Item(2 + "_" + 7).get_Item("unlock_time");
			if (text != "-1")
			{
				long num = LogicUtils.DateTimeToUnixTimeStamp(text);
				_skySwordDownTimeOpen = RpcClient.inst.ServerTime - num >= 0;
			}
			else
			{
				_skySwordDownTimeOpen = true;
			}
			LockImg[3].SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.SkyKnightStory2) || !_skySwordDownTimeOpen);
			LockImg[5].SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.SkyKnightStory2) || !_skySwordDownTimeOpen);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		InitTimeAndObj();
	}

	public void OnClickEnterWechselstube()
	{
		WMSceneManager.inst.Forward(Scenes.SkyDrawAwardScene, _activityId);
	}

	public void OnClickEnterSupportStation()
	{
		WMSceneManager.inst.Forward(Scenes.SkyKnightTechnicalSupportScene);
	}

	public void OnClickEnterFrontDefenseOne()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.SkyKnightStory2) || !_skySwordDownTimeOpen)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2205"));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.SkyBingQiEnterScene);
		}
	}

	public void OnClickEnterQueenBossChallage()
	{
		if (!_finishAllSkyBattle)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2156"));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 52 + "_" + 0);
		}
	}

	public void OnClickEnterSkySwordUpper()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 2 + "_" + 3);
	}

	public void OnClickEnterSkySwordDown()
	{
		if (!_skySwordDownTimeOpen)
		{
			string arg = LogicCache.DicExtendChapterStoryLineConfig.get_Item(2 + "_" + 7).get_Item("unlock_time");
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), arg));
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.SkyKnightStory2, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 2 + "_" + 7);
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
}
