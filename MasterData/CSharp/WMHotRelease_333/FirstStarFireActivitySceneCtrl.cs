using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FirstStarFireActivitySceneCtrl : WMBaseScene
{
	public GameObject[] LockImg;

	public RawImage Bg;

	private long _unlockEliteChapterTime;

	public RawImage TitleImg;

	public static Dictionary<FirstStarFireUnLockType, bool> FirstStarFireFeatureUnLockDic = new Dictionary<FirstStarFireUnLockType, bool>();

	private Dictionary<FirstStarFireUnLockType, string> _featureUnLockDicString = new Dictionary<FirstStarFireUnLockType, string>
	{
		{
			FirstStarFireUnLockType.XingHuoShanYao,
			"4;10;4050403"
		},
		{
			FirstStarFireUnLockType.WenHuaYe2,
			"4;10;4050301"
		},
		{
			FirstStarFireUnLockType.QiHei,
			"4;10;4050203"
		},
		{
			FirstStarFireUnLockType.AnYing,
			"4;10;4050103"
		},
		{
			FirstStarFireUnLockType.DiGuo,
			"4;10;4050602"
		},
		{
			FirstStarFireUnLockType.FuChou,
			"4;10;4050403"
		},
		{
			FirstStarFireUnLockType.XingHuoQiBing,
			"4;10;4050801"
		},
		{
			FirstStarFireUnLockType.BG2,
			"4;10;4050103"
		},
		{
			FirstStarFireUnLockType.BG3,
			"4;10;4050203"
		},
		{
			FirstStarFireUnLockType.BG4,
			"4;10;4050303"
		},
		{
			FirstStarFireUnLockType.BG5,
			"4;10;4050801"
		}
	};

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "FirstStarFire/ui-hd-zcdxh-bt.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (KeyValuePair<FirstStarFireUnLockType, string> item in _featureUnLockDicString)
		{
			dictionary2.Add((int)item.Key, item.Value);
		}
		dictionary.set_Item("unLockDic", (object)dictionary2);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getActivityUnLockTypeInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary3 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("returnUnLock") as Dictionary<string, object>;
			FirstStarFireFeatureUnLockDic.Clear();
			foreach (KeyValuePair<string, object> item2 in dictionary4)
			{
				FirstStarFireFeatureUnLockDic.Add((FirstStarFireUnLockType)int.Parse(item2.Key), bool.Parse(item2.Value.ToString()));
			}
			InitTimeAndObj();
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void InitTimeAndObj()
	{
		string text = LogicCache.DicExtendChapterStoryLineConfig.get_Item(10 + "_" + 22).get_Item("unlock_time");
		_unlockEliteChapterTime = ((!(text == "-1")) ? LogicUtils.DateTimeToUnixTimeStamp(text) : 0);
		int num = 1;
		if (!FeatureLocked(FirstStarFireUnLockType.BG5, showMini: false, string.Empty))
		{
			num = 5;
		}
		else if (!FeatureLocked(FirstStarFireUnLockType.BG4, showMini: false, string.Empty))
		{
			num = 4;
		}
		else if (!FeatureLocked(FirstStarFireUnLockType.BG3, showMini: false, string.Empty))
		{
			num = 3;
		}
		else if (!FeatureLocked(FirstStarFireUnLockType.BG2, showMini: false, string.Empty))
		{
			num = 2;
		}
		WMResourcesHelper.LoadTextureToRawImage(path: "Textures/FirstStarFire/" + ((LocalPlayer.inst.model.sex != 1 || num == 1) ? ("ui-hd-zcdxh-bj" + num) : ("ui-hd-zcdxh-bj" + num + "-f")) + ".png", rawImage: Bg);
		GameAudioManger.Inst.PlayBGM("story_bgm_005");
		if (!CheckAfterBattleTimeUnLock())
		{
			LockImg[0].SetActive(value: true);
			LockImg[1].SetActive(value: true);
		}
		else if (FeatureLocked(FirstStarFireUnLockType.XingHuoShanYao, showMini: false, string.Empty))
		{
			LockImg[0].SetActive(value: true);
		}
	}

	public void OnClickEnterMimi()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 10 + "_" + 21);
	}

	public void OnClickEnterXingHuoShanYao()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			string arg = LogicCache.DicExtendChapterStoryLineConfig.get_Item(10 + "_" + 22).get_Item("unlock_time");
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), arg));
		}
		else if (!FeatureLocked(FirstStarFireUnLockType.XingHuoShanYao, showMini: true, "2278"))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 10 + "_" + 22);
		}
	}

	public void OnClickEnterSoldierShow()
	{
		WMSceneManager.inst.Forward(Scenes.FirstStarFireBingQiEnterScene);
	}

	public void OnClickEnterShop()
	{
		WMSceneManager.inst.Forward(Scenes.FirstStarFireShopScene, 4 + "_" + 42);
	}

	public void OnClickEnterBossChallenge()
	{
		WMSceneManager.inst.Forward(Scenes.FirstStarFireWarBossScene);
	}

	public void OnClickUnionAttack()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			string arg = LogicCache.DicExtendChapterStoryLineConfig.get_Item(10 + "_" + 22).get_Item("unlock_time");
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), arg));
			return;
		}
		WMSceneManager.inst.Forward(Scenes.MultiRaidScene, 12 + "_" + 4 + "_" + 6);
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
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public static bool FeatureLocked(FirstStarFireUnLockType featureKey, bool showMini = false, string tip = "")
	{
		if (!FirstStarFireFeatureUnLockDic.ContainsKey(featureKey))
		{
			return false;
		}
		if (FirstStarFireFeatureUnLockDic.get_Item(featureKey) && showMini)
		{
			AlertManager.ShowMini(HotBehaviour.LANG(tip));
		}
		return FirstStarFireFeatureUnLockDic.get_Item(featureKey);
	}
}
