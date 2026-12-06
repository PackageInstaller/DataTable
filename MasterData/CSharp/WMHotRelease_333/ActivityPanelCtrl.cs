using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityPanelCtrl : ActivityBaseCtrl
{
	public Text Name;

	public Text Name2;

	public Text EndTime;

	public Text Desc;

	public Transform ResParent;

	public GameObject MissionRedPoint;

	public Text ProgressText;

	public Image SliderFill;

	private int _storyId;

	private Coroutine _coroutine;

	private ActivitySceneCtrl _activitySceneCtrl;

	private void OnEnable()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			if (!LocalPlayer.inst.model.activation_close_activity_ids.ContainsKey(_activityId))
			{
				Debug.LogError("活动id未开启");
				return;
			}
			long endTime = LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId);
			_coroutine = StartCoroutine(ChangeCd(endTime, _coroutine, EndTime));
		}
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(7 + "_" + _activityId);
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
		string[] array3 = readOnlyDictionary.get_Item("storyLineId").Split(';');
		_storyId = int.Parse(array3[0]);
		if (LocalPlayer.inst.model.activation_close_activity_ids.ContainsKey(_activityId))
		{
			long endTime = LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId);
			_coroutine = StartCoroutine(ChangeCd(endTime, _coroutine, EndTime));
		}
		else
		{
			Debug.LogError("活动id未开启");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("chapterId", (object)_activityId);
		dictionary.set_Item("typeId", (object)7);
		RpcClient.inst.RpcWait("main.logic_activity.on_enterActivityPannel", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (activitySceneCtrl.ActivityRedDic.ContainsKey(_activityId) && activitySceneCtrl.ActivityRedDic.get_Item(_activityId))
			{
				Cookie.SetPrivate("ActivityMissionRedPoint" + _activityId, "true");
			}
			if (bool.Parse(Cookie.GetPrivate("ActivityMissionRedPoint" + _activityId, "false")))
			{
				RedPoint.Show(MissionRedPoint.transform);
				MissionRedPoint.SetActive(value: true);
			}
			else
			{
				MissionRedPoint.SetActive(value: false);
			}
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicActivityMapInfos = LogicCache.DicActivityMapInfos;
			int num = 0;
			foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in dicActivityMapInfos)
			{
				if (dicActivityMapInfos.get_Item(item.Key).get_Item("activity_id") != _activityId.ToString())
				{
					num++;
				}
			}
			int num2 = int.Parse(dictionary2.get_Item("finishMapCount").ToString());
			decimal num3 = (decimal)num2 / (decimal)num;
			ProgressText.text = (int)(num3 * 100m) + "%";
			SliderFill.rectTransform.sizeDelta = new Vector2(SliderFill.rectTransform.sizeDelta.x * (float)num3, SliderFill.rectTransform.sizeDelta.y);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClickMissionAward()
	{
		Cookie.SetPrivate("ActivityMissionRedPoint" + _activityId, "false");
		MissionRedPoint.SetActive(value: false);
		ActivityMissionPanelCtrl.Show(_activityId);
	}

	public void OnClickEnter()
	{
		_activitySceneCtrl.EnterActivity(_storyId);
	}

	public override void OnClickExplain()
	{
		TrialActivityExplainDialogCtrl dialog = TrialActivityExplainDialogCtrl.GetDialog();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(7 + "_" + _activityId);
		dialog.Init(HotBehaviour.LANG("1725"), readOnlyDictionary.get_Item("panel_desc"));
	}
}
