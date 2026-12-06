using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LastStarFireActivitySceneCtrl : WMBaseScene
{
	public GameObject[] LockImg;

	public GameObject[] Bg;

	private long _unlockEliteChapterTime;

	public RawImage TitleImg;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "MainScene/ui_zhdxh_logo_bg2.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		InitTimeAndObj();
	}

	private void InitTimeAndObj()
	{
		string dateStr = LogicCache.DicExtendChapterStoryLineConfig.get_Item(5 + "_" + 16).get_Item("unlock_time");
		_unlockEliteChapterTime = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicStarFireBgConfig = LogicCache.DicStarFireBgConfig;
		int num = 1;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicStarFireBgConfig)
		{
			if (!FeatureUnlockManager.FeatureLocked((FeatureType)int.Parse(item.Value.get_Item("feature_unlock").ToString())))
			{
				num = int.Parse(item.Key.ToString());
				continue;
			}
			break;
		}
		Bg[num - 1].SetActive(value: true);
		GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Play");
		GameAudioManger.Inst.PlayBGM("story_bgm_017");
		if (!CheckAfterBattleTimeUnLock())
		{
			LockImg[0].SetActive(value: true);
			LockImg[4].SetActive(value: true);
		}
		else if (FeatureUnlockManager.FeatureLocked(FeatureType.FengShou))
		{
			LockImg[0].SetActive(value: true);
		}
		if (FeatureUnlockManager.FeatureLocked(FeatureType.LastStarKitchen))
		{
			LockImg[1].SetActive(value: true);
		}
		if (FeatureUnlockManager.FeatureLocked(FeatureType.LastStarBossChapter))
		{
			LockImg[2].SetActive(value: true);
		}
		if (FeatureUnlockManager.FeatureLocked(FeatureType.LastStarBingqi))
		{
			LockImg[3].SetActive(value: true);
		}
	}

	public void OnClickEnterLastStarPeopleUpper()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 5 + "_" + 10);
		GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
	}

	public void OnClickEnterSoldierShow()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.LastStarBingqi, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.LastStarFireBingQiEnterScene);
			GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
		}
	}

	public void OnClickEnterWarCooking()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.LastStarKitchen, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.LastStarPersonShopScene, 4 + "_" + 26);
			GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
		}
	}

	public void OnClickEnterLastStarPeopleDown()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			string arg = LogicCache.DicExtendChapterStoryLineConfig.get_Item(5 + "_" + 16).get_Item("unlock_time");
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), arg));
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.FengShou, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 5 + "_" + 16);
			GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
		}
	}

	public void OnClickEnterBossChallenge()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.LastStarBossChapter, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.LastBossChapterSceneEnterScene);
			GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
		}
	}

	public void OnClickUnionAttack()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			string arg = LogicCache.DicExtendChapterStoryLineConfig.get_Item(5 + "_" + 16).get_Item("unlock_time");
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), arg));
			return;
		}
		WMSceneManager.inst.Forward(Scenes.MultiRaidScene, 12 + "_" + 3 + "_" + 5);
		GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
	}

	private IEnumerator FengShouTimeTwo()
	{
		while (!CheckAfterBattleTimeUnLock())
		{
			yield return new WaitForSeconds(1f);
		}
		StopCoroutine(FengShouTimeTwo());
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.FengShou, showTips: true))
		{
			LockImg[0].SetActive(value: false);
		}
		LockImg[4].SetActive(value: false);
	}

	private bool CheckAfterBattleTimeUnLock()
	{
		int num = (int)(_unlockEliteChapterTime - RpcClient.inst.ServerTime);
		return num <= 0;
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
		GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
			GameAudioManger.Inst.PlayAudioByName("g_ui_guidaoxingshi_Stop");
		}
	}
}
