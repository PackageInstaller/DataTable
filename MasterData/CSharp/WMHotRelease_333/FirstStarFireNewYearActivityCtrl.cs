using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FirstStarFireNewYearActivityCtrl : WMBaseScene
{
	public RawImage Bg;

	public Text ActivityNameText;

	public GameObject[] EnterBtnObjs;

	public Text ActivityLastTime;

	private int _activityId = 31;

	private Dictionary<string, long> _moduleStartTimeDic = new Dictionary<string, long>();

	private Dictionary<string, string> _moduleStartDataDic = new Dictionary<string, string>();

	private bool _nomalFinish;

	private string[] _enterBtnNames = new string[5] { "txcg", "txjy", "lstz", "sxtz", "jdxmp" };

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		GameAudioManger.Inst.PlayBGM("story_bgm_005");
		StartCoroutine(LastTimeCoroutine());
		string[] array = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("custom_param").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length != 2)
			{
				Debug.LogError("活动" + _activityId + "的custom_param配置错误，请检查！");
				return;
			}
			_moduleStartTimeDic.Add(array2[0], LogicUtils.DateTimeToUnixTimeStamp(array2[1]));
			_moduleStartDataDic.Add(array2[0], array2[1]);
		}
		if (_enterBtnNames.Length != EnterBtnObjs.Length)
		{
			Debug.LogError("按钮和时间数量配置不一致，请检查！");
		}
		for (int j = 0; j < EnterBtnObjs.Length; j++)
		{
			GameObject gameObject = EnterBtnObjs[j].transform.GetChild(3).gameObject;
			if (gameObject != null)
			{
				gameObject.SetActive(!_moduleStartTimeDic.ContainsKey(_enterBtnNames[j]) || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item(_enterBtnNames[j]));
			}
		}
		ActivityNameText.text = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("activity_name");
		LoadBg();
		RpcClient.inst.RpcWait("main.logic_chapter.on_getXinChunActivitySceneInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			if (dictionary.ContainsKey("finishNomal"))
			{
				_nomalFinish = bool.Parse(dictionary.get_Item("finishNomal").ToString());
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void LoadBg()
	{
		if (!_moduleStartTimeDic.ContainsKey("bg1") || !_moduleStartTimeDic.ContainsKey("bg2") || !_moduleStartTimeDic.ContainsKey("bg3"))
		{
			Debug.LogError("活动" + _activityId + "的custom_param配置错误，请检查！");
		}
		else
		{
			long serverTime = RpcClient.inst.ServerTime;
			WMResourcesHelper.LoadTextureToRawImage(path: "Textures/FirstStarFireNewYear/" + ((serverTime < _moduleStartTimeDic.get_Item("bg1")) ? "newyear2025_1" : ((serverTime > _moduleStartTimeDic.get_Item("bg3")) ? ((LocalPlayer.inst.model.sex != 1) ? "newyear2025_3_1" : "newyear2025_3_1_f") : ((LocalPlayer.inst.model.sex != 1) ? "newyear2025_2_1" : "newyear2025_2_1_f"))) + ".jpg", rawImage: Bg);
		}
	}

	private IEnumerator LastTimeCoroutine()
	{
		long endTime = LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId);
		for (int lastTime = (int)(endTime - RpcClient.inst.ServerTime); lastTime >= 0; lastTime--)
		{
			ActivityBaseCtrl.ShowCdText(lastTime, ActivityLastTime);
			yield return new WaitForSeconds(1f);
		}
		ActivityLastTime.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("1681"), 0, 0);
	}

	public void OnClickEnterNormal()
	{
		if (!_moduleStartTimeDic.ContainsKey("txcg") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("txcg"))
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("txcg")));
			return;
		}
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 20 + "_" + 5);
	}

	public void OnClickEnterElite()
	{
		if (!_moduleStartTimeDic.ContainsKey("txjy") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("txjy"))
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("txjy")));
			return;
		}
		if (!_nomalFinish)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2256"));
			return;
		}
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 20 + "_" + 6);
	}

	public void OnClickEnterBoss()
	{
		if (!_moduleStartTimeDic.ContainsKey("lstz") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("lstz"))
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("lstz")));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 55 + "_" + 0);
		}
	}

	public void OnClickEnterThreeChallenge()
	{
		if (!_moduleStartTimeDic.ContainsKey("sxtz") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("sxtz"))
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("sxtz")));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.JiXianShiLianEnterPanel);
		}
	}

	public void OnClickEnterShop()
	{
		if (!_moduleStartTimeDic.ContainsKey("jdxmp") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("jdxmp"))
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("jdxmp")));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.ChunjieDrawAwardScene, _activityId);
		}
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}
}
