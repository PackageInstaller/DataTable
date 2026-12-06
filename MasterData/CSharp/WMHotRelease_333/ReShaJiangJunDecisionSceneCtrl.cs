using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReShaJiangJunDecisionSceneCtrl : WMBaseScene
{
	public RawImage Title;

	public ScrollRect ScrollRect;

	public Transform JiangJunItemLoadGroup;

	public Text LastRefreshTime;

	public Transform RedPointAnthor;

	private Coroutine _lastTimeTick;

	private long _lastRefreshTime;

	private Dictionary<int, bool> _todayDecisionFInishDic = new Dictionary<int, bool>();

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Title, "Textures/ExtraChapterScene/ui-jjdjd-title.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		ReqDecisionInfo();
	}

	private void ReqDecisionInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)5);
		RpcClient.inst.RpcWait("main.logic_activity.on_enter_reshaJiangJunDecisionScene", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			long num = long.Parse(dictionary2.get_Item("LastRefreshTime").ToString());
			int lastTime = int.Parse(dictionary2.get_Item("LastTime").ToString());
			if (_lastRefreshTime != 0 && _lastRefreshTime == num)
			{
				ReStartTick(lastTime, num);
			}
			else
			{
				List<object> decisionList = dictionary2.get_Item("ChooseDesion") as List<object>;
				LocalPlayer.inst.model.RefreshDesicon(5, decisionList);
				_todayDecisionFInishDic.Clear();
				Dictionary<string, object> dictionary3 = dictionary2.get_Item("TodayDesion") as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item in dictionary3)
				{
					_todayDecisionFInishDic.Add(int.Parse(item.Key), bool.Parse(item.Value.ToString()));
				}
				Common.ClearChilds(JiangJunItemLoadGroup);
				foreach (KeyValuePair<int, bool> item2 in _todayDecisionFInishDic)
				{
					LoadItem(item2.Key);
				}
				RectTransform component = JiangJunItemLoadGroup.GetComponent<RectTransform>();
				float num2 = 596f * (float)_todayDecisionFInishDic.Count + 10f * (float)(_todayDecisionFInishDic.Count - 1);
				if (num2 > component.sizeDelta.x)
				{
					component.sizeDelta = new Vector2(num2, component.sizeDelta.y);
					ScrollRect.horizontal = true;
				}
				else
				{
					ScrollRect.horizontal = false;
				}
				ReStartTick(lastTime, num);
				CheckRedPointShow(bool.Parse(dictionary2.get_Item("ShowRedPoint").ToString()));
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void CheckRedPointShow(bool redPointNeedShow)
	{
		if (redPointNeedShow)
		{
			RedPoint.Show(RedPointAnthor).SetActive(value: true);
		}
	}

	private void ReStartTick(int lastTime, long netRefreshTime)
	{
		_lastRefreshTime = netRefreshTime;
		if (_lastTimeTick != null)
		{
			StopCoroutine(_lastTimeTick);
		}
		_lastTimeTick = StartCoroutine(Tick(lastTime));
	}

	private void LoadItem(int decisionId)
	{
		JiangJunDecisionItemCtrl jiangJunDecisionItemCtrl = JiangJunDecisionItemCtrl.Show(JiangJunItemLoadGroup);
		jiangJunDecisionItemCtrl.Init(decisionId, _todayDecisionFInishDic.get_Item(decisionId), 5);
	}

	private IEnumerator Tick(int lastTime)
	{
		while (lastTime > 0)
		{
			lastTime--;
			int hour = lastTime / 3600;
			int min = (lastTime - hour * 3600) / 60;
			int ms = lastTime - hour * 3600 - min * 60;
			LastRefreshTime.text = HotBehaviour.LANG("1897") + string.Format(HotBehaviour.LANG("1904"), hour, min, ms);
			yield return new WaitForSecondsRealtime(1f);
		}
		LastRefreshTime.text = HotBehaviour.LANG("1914");
		yield return new WaitForSecondsRealtime(2f);
		ReqDecisionInfo();
	}

	public void OnClickDecisionAwardScene()
	{
		WMSceneManager.inst.Forward(Scenes.ReShaDecisionAwrdScene);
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
