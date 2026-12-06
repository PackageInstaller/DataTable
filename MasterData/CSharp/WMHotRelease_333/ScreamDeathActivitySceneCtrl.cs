using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreamDeathActivitySceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public Text ActivityOpenTimeText;

	public GameObject redPointLeft;

	private int _activityId = 39;

	private Coroutine _coroutine;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/ScreamDeathActivity/ui-jxss-ctwp.png");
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
				if (redPointDic != null && redPointDic.ContainsKey(39))
				{
					RedPoint.Show(redPointLeft.transform).SetActive(bool.Parse(redPointDic.get_Item(39).ToString()));
				}
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		_coroutine = StartCoroutine(Tick(LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId)));
	}

	private IEnumerator Tick(long endTime)
	{
		int lastTime = (int)(endTime - RpcClient.inst.ServerTime);
		ActivityBaseCtrl.ShowCdText(lastTime, ActivityOpenTimeText);
		while (lastTime >= 0)
		{
			yield return new WaitForSeconds(1f);
			lastTime--;
			ActivityBaseCtrl.ShowCdText(lastTime, ActivityOpenTimeText);
		}
		if (lastTime <= 0)
		{
			StopCoroutine(_coroutine);
			ActivityOpenTimeText.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("1681"), 0, 0);
		}
	}

	public void OnClickEnter()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 7 + "_" + 39 + "_" + 9);
	}

	public void OnClickEnterReward()
	{
		ActivityMissionPanelCtrl.Show(39);
		redPointLeft.SetActive(value: false);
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
