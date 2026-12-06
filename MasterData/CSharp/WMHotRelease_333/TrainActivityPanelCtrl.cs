using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrainActivityPanelCtrl : ActivityBaseCtrl
{
	public Text Name;

	public Text Name2;

	public Text Desc;

	public GameObject Progress;

	public Text DegreeText;

	public Image SliderFill;

	public GameObject Finish;

	public Text EndTime;

	public Transform ResParent;

	public GameObject MissionRedPoint;

	private Coroutine _coroutine;

	private ActivitySceneCtrl _activitySceneCtrl;

	private void OnEnable()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = StartCoroutine(ChangeCd(LocalPlayer.inst.model.train_last_mission_time));
		}
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(8 + "_" + 0);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(ResParent.gameObject);
			itemParent.ShowResUIWithoutCount(array[i]);
		}
		string[] array2 = readOnlyDictionary.get_Item("activity_name_2").Split(';');
		Name2.text = array2[0];
		Name.text = readOnlyDictionary.get_Item("title");
		Desc.text = readOnlyDictionary.get_Item("desc");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)8);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getChaptersByType", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("chapterInfo") as Dictionary<string, object>;
			int num = 0;
			foreach (KeyValuePair<string, object> item in dictionary3)
			{
				Dictionary<string, object> dictionary4 = item.Value as Dictionary<string, object>;
				Dictionary<string, object> dictionary5 = dictionary4.get_Item("mapsInfo") as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item2 in dictionary5)
				{
					Dictionary<string, object> dictionary6 = item2.Value as Dictionary<string, object>;
					if (int.Parse(dictionary6.get_Item("stars").ToString()) == 3)
					{
						num++;
					}
				}
			}
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicTrainMapInfos = LogicCache.DicTrainMapInfos;
			int num2 = 0;
			foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item3 in dicTrainMapInfos)
			{
				if (dicTrainMapInfos.get_Item(item3.Key).get_Item("chapterId") != "0")
				{
					num2++;
				}
			}
			long train_last_mission_time = LocalPlayer.inst.model.train_last_mission_time;
			bool flag = train_last_mission_time != 0;
			Finish.SetActive(flag);
			if (flag)
			{
				_coroutine = StartCoroutine(ChangeCd(train_last_mission_time));
			}
			decimal num3 = (decimal)num / (decimal)num2;
			DegreeText.text = (int)(num3 * 100m) + "%";
			SliderFill.rectTransform.sizeDelta = new Vector2(SliderFill.rectTransform.sizeDelta.x * (float)num3, SliderFill.rectTransform.sizeDelta.y);
			if (activitySceneCtrl.ActivityRedDic.ContainsKey(_activityId) && activitySceneCtrl.ActivityRedDic.get_Item(_activityId))
			{
				Cookie.SetPrivate("TrainActivityRedPoint", "true");
			}
			if (bool.Parse(Cookie.GetPrivate("TrainActivityRedPoint", "false")))
			{
				RedPoint.Show(MissionRedPoint.transform);
				MissionRedPoint.SetActive(value: true);
			}
			else
			{
				MissionRedPoint.SetActive(value: false);
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private IEnumerator ChangeCd(long endTime)
	{
		int lastTime = (int)(endTime - RpcClient.inst.ServerTime);
		ShowCdText(lastTime);
		while (lastTime >= 0)
		{
			yield return new WaitForSeconds(1f);
			lastTime--;
			ShowCdText(lastTime);
		}
		if (lastTime <= 0)
		{
			StopCoroutine(_coroutine);
			_activitySceneCtrl.CompleteActivityDelete(_activityId);
		}
	}

	private void ShowCdText(int lastTime)
	{
		int num = lastTime / 86400;
		int num2 = (lastTime - num * 86400) / 3600;
		int num3 = (lastTime - num * 86400 - num2 * 3600) / 60;
		int num4 = lastTime - num * 86400 - num2 * 3600 - 60 * num3;
		EndTime.text = string.Format(HotBehaviour.LANG("1682"), num, num2, num3, num4);
	}

	public void OnClickMissionAward()
	{
		Cookie.SetPrivate("TrainActivityRedPoint", "false");
		MissionRedPoint.SetActive(value: false);
		TrainMissionPanelCtrl.Show(_activityId, () =>
		{
			RefreshEndTime();
		});
	}

	private void RefreshEndTime()
	{
		long train_last_mission_time = LocalPlayer.inst.model.train_last_mission_time;
		bool flag = train_last_mission_time != 0;
		if (flag)
		{
			Finish.SetActive(flag);
			_coroutine = StartCoroutine(ChangeCd(train_last_mission_time));
		}
	}

	public void OnClickEnter()
	{
		WMSceneManager.inst.Forward(Scenes.NewSoldierTrainScene);
	}

	public override void OnClickExplain()
	{
		TrialActivityExplainDialogCtrl dialog = TrialActivityExplainDialogCtrl.GetDialog();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(8 + "_" + _activityId);
		dialog.Init(HotBehaviour.LANG("762"), readOnlyDictionary.get_Item("panel_desc"));
	}
}
