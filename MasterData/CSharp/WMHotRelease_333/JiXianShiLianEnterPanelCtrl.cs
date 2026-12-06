using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JiXianShiLianEnterPanelCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public GameObject ChapterOneLock;

	public GameObject ChapterTwoLock;

	public Text ChapterOneTitle;

	public Text ChapterTwoTitle;

	private int _activityId = 31;

	private Dictionary<string, long> _moduleStartTimeDic = new Dictionary<string, long>();

	private Dictionary<string, string> _moduleStartDataDic = new Dictionary<string, string>();

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		WMClientLanguage.SetLanguageTexture(TitleImg, "FirstStarFireNewYear/ui_xctbhd_jx_logo.png");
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
		bool flag = !_moduleStartTimeDic.ContainsKey("hlsl") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("hlsl");
		bool flag2 = !_moduleStartTimeDic.ContainsKey("nlsl") || RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("nlsl");
		ChapterOneLock.SetActive(flag);
		ChapterTwoLock.SetActive(flag2);
		ChapterOneTitle.text = ((!flag) ? string.Format("<color=#f4d3a0>{0}</color>", HotBehaviour.LANG("2257")) : string.Format("<color=#988262>{0}</color>", HotBehaviour.LANG("2257")));
		ChapterTwoTitle.text = ((!flag2) ? string.Format("<color=#f4d3a0>{0}</color>", HotBehaviour.LANG("2258")) : string.Format("<color=#988262>{0}</color>", HotBehaviour.LANG("2258")));
	}

	public void OnClickEnterChapterOne()
	{
		if (_moduleStartTimeDic.ContainsKey("hlsl"))
		{
			if (RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("hlsl"))
			{
				AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("hlsl")));
				return;
			}
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 21 + "_" + 8);
		}
	}

	public void OnClickEnterChapterTwo()
	{
		if (_moduleStartTimeDic.ContainsKey("nlsl"))
		{
			if (RpcClient.inst.ServerTime < _moduleStartTimeDic.get_Item("nlsl"))
			{
				AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1073"), _moduleStartDataDic.get_Item("nlsl")));
				return;
			}
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 21 + "_" + 7);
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
