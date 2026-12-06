using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SummerTrainingCampActivitySceneCtrl : WMBaseScene
{
	public RawImage Bg;

	public RawImage TitleImg;

	public Text FrontDefenseTimeTwo;

	public Text TargetEscortTimeOne;

	public Text TargetEscortTimeTwo;

	public Text ActivityOpenTimeText;

	public GameObject[] TimeObject;

	public GameObject[] LockObject;

	public GameObject redPointLeft;

	public GameObject redPointRight;

	private string _frontDefenseTimeTwoTipStr;

	private string _targetEscortTimeOneTipStr;

	private string _targetEscortTimeTwoTipStr;

	private long _frontDefenseTimeTwoTime;

	private long _targetEscortTimeOneTime;

	private long _targetEscortTimeTwoTime;

	private int _activityId = 16;

	private void Awake()
	{
		if (LocalPlayer.inst.model.sex == 1)
		{
			WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/SummerTrainingCampActivity/ui-xrtxy-bg_f.png", (Texture tex) =>
			{
				Bg.SetNativeSize();
			});
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/SummerTrainingCampActivity/ui-xrtxy-bg.png", (Texture tex) =>
			{
				Bg.SetNativeSize();
			});
		}
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/SummerTrainingCampActivity/ui-xrtxy-title.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		InitTimeAndObj();
	}

	private void InitTimeAndObj()
	{
		Dictionary<int, bool> redPointDic = new Dictionary<int, bool>();
		RpcClient.inst.RpcWait(NetDef.RPC_GET_ONE_DAY_SUMMER_REDPOINT, null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("activity_mission_award") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				redPointDic.Add(int.Parse(item.Key), bool.Parse(item.Value.ToString()));
				if (redPointDic != null && redPointDic.ContainsKey(1))
				{
					RedPoint.Show(redPointLeft.transform).SetActive(bool.Parse(redPointDic.get_Item(1).ToString()));
				}
				if (redPointDic != null && redPointDic.ContainsKey(2))
				{
					RedPoint.Show(redPointRight.transform).SetActive(bool.Parse(redPointDic.get_Item(2).ToString()));
				}
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		string[] array = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("open_time").Split('-', ' ', ':');
		string[] array2 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("close_time").Split('-', ' ', ':');
		ActivityOpenTimeText.text = string.Format(HotBehaviour.LANG("2012"), array[1], array[2]) + " ~ " + string.Format(HotBehaviour.LANG("2065"), array2[1], array2[2], array2[3]);
		string[] array3 = LogicCache.DicSummerTrainRoundConfig.get_Item(2).get_Item("time").Split('-', ' ', ':');
		_frontDefenseTimeTwoTipStr = HotBehaviour.LANG("2066") + string.Format(HotBehaviour.LANG("2065"), array3[1], array3[2], array3[3]);
		FrontDefenseTimeTwo.text = _frontDefenseTimeTwoTipStr;
		_frontDefenseTimeTwoTime = LogicUtils.DateTimeToUnixTimeStamp(LogicCache.DicSummerTrainRoundConfig.get_Item(2).get_Item("time"));
		string[] array4 = LogicCache.DicSummerTrainRoundConfig.get_Item(3).get_Item("time").Split('-', ' ', ':');
		_targetEscortTimeOneTipStr = HotBehaviour.LANG("2066") + string.Format(HotBehaviour.LANG("2065"), array4[1], array4[2], array4[3]);
		_targetEscortTimeOneTime = LogicUtils.DateTimeToUnixTimeStamp(LogicCache.DicSummerTrainRoundConfig.get_Item(3).get_Item("time"));
		TargetEscortTimeOne.text = _targetEscortTimeOneTipStr;
		string[] array5 = LogicCache.DicSummerTrainRoundConfig.get_Item(4).get_Item("time").Split('-', ' ', ':');
		_targetEscortTimeTwoTipStr = HotBehaviour.LANG("2066") + string.Format(HotBehaviour.LANG("2065"), array5[1], array5[2], array5[3]);
		_targetEscortTimeTwoTime = LogicUtils.DateTimeToUnixTimeStamp(LogicCache.DicSummerTrainRoundConfig.get_Item(4).get_Item("time"));
		TargetEscortTimeTwo.text = _targetEscortTimeTwoTipStr;
		if (FeatureUnlockManager.FeatureLocked(FeatureType.FrontDefenseTwo))
		{
			LockObject[0].SetActive(value: true);
			if (CheckFrontDefenseTimeTwo())
			{
				TimeObject[0].SetActive(value: false);
			}
			else
			{
				StartCoroutine(TickFrontDefenseTimeTwo());
			}
		}
		else if (!CheckFrontDefenseTimeTwo())
		{
			LockObject[0].SetActive(value: true);
			StartCoroutine(TickFrontDefenseTimeTwo());
		}
		else
		{
			TimeObject[0].SetActive(value: false);
			LockObject[0].SetActive(value: false);
		}
		if (!CheckTargetEscortTimeOne())
		{
			LockObject[1].SetActive(value: true);
			LockObject[3].SetActive(value: true);
			StartCoroutine(TickTargetEscortTimeOne());
		}
		else
		{
			LockObject[1].SetActive(value: false);
			LockObject[3].SetActive(value: false);
			TimeObject[1].SetActive(value: false);
		}
		if (FeatureUnlockManager.FeatureLocked(FeatureType.argetEscortTimeTwo))
		{
			LockObject[2].SetActive(value: true);
			if (CheckTargetEscortTimeTwo())
			{
				TimeObject[1].SetActive(value: false);
			}
			else
			{
				StartCoroutine(TickTargetEscortTimeTwo());
			}
		}
		else if (!CheckTargetEscortTimeTwo())
		{
			LockObject[2].SetActive(value: true);
			StartCoroutine(TickTargetEscortTimeTwo());
		}
		else
		{
			TimeObject[2].SetActive(value: false);
			LockObject[2].SetActive(value: false);
		}
	}

	private IEnumerator TickFrontDefenseTimeTwo()
	{
		while (!CheckFrontDefenseTimeTwo())
		{
			yield return new WaitForSeconds(1f);
		}
		StopCoroutine(TickFrontDefenseTimeTwo());
		LockObject[0].SetActive(value: false);
		TimeObject[0].SetActive(value: false);
	}

	private IEnumerator TickTargetEscortTimeOne()
	{
		while (!CheckTargetEscortTimeOne())
		{
			yield return new WaitForSeconds(1f);
		}
		StopCoroutine(TickTargetEscortTimeOne());
		LockObject[1].SetActive(value: false);
		LockObject[3].SetActive(value: false);
		TimeObject[1].SetActive(value: false);
	}

	private IEnumerator TickTargetEscortTimeTwo()
	{
		while (!CheckTargetEscortTimeTwo())
		{
			yield return new WaitForSeconds(1f);
		}
		StopCoroutine(TickTargetEscortTimeTwo());
		LockObject[2].SetActive(value: false);
		TimeObject[2].SetActive(value: false);
	}

	private bool CheckFrontDefenseTimeTwo()
	{
		int num = (int)(_frontDefenseTimeTwoTime - RpcClient.inst.ServerTime);
		return num <= 0;
	}

	private bool CheckTargetEscortTimeOne()
	{
		int num = (int)(_targetEscortTimeOneTime - RpcClient.inst.ServerTime);
		return num <= 0;
	}

	private bool CheckTargetEscortTimeTwo()
	{
		int num = (int)(_targetEscortTimeTwoTime - RpcClient.inst.ServerTime);
		return num <= 0;
	}

	public void OnClickEnterFrontDefenseOne()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 16 + "_" + 1);
	}

	public void OnClickEnterFrontDefenseTwo()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.FrontDefenseTwo, showTips: true))
		{
			if (!CheckFrontDefenseTimeTwo())
			{
				AlertManager.ShowMini(_frontDefenseTimeTwoTipStr);
				return;
			}
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 16 + "_" + 3);
		}
	}

	public void OnClickEnterTargetEscortTimeOne()
	{
		if (!CheckTargetEscortTimeOne())
		{
			AlertManager.ShowMini(_targetEscortTimeOneTipStr);
			return;
		}
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 16 + "_" + 2);
	}

	public void OnClickEnterTargetEscortTimeTwo()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.argetEscortTimeTwo, showTips: true))
		{
			if (!CheckTargetEscortTimeTwo())
			{
				AlertManager.ShowMini(_targetEscortTimeTwoTipStr);
				return;
			}
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 16 + "_" + 4);
		}
	}

	public void OnClickEnterFrontDefenseReward()
	{
		ActivityMissionPanelCtrl.Show(1);
		redPointLeft.SetActive(value: false);
	}

	public void OnClickEnterTargetEscortReward()
	{
		if (!CheckTargetEscortTimeOne())
		{
			AlertManager.ShowMini(_targetEscortTimeOneTipStr);
			return;
		}
		ActivityMissionPanelCtrl.Show(2);
		redPointRight.SetActive(value: false);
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
