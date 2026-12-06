using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReturnTeamSceneCtrl : WMBaseScene
{
	public RawImage TitleImage;

	public Transform ActivityParent;

	public ToggleGroup ActivityBtnItemParent;

	public CanvasGroup SceneSelf;

	public GameObject WaiteBG;

	public GameObject ActivityBtnMask;

	private MapType _type = MapType.Activity;

	private int _topId = -1;

	private int _curActivityId = -1;

	private Dictionary<int, GameObject> _activityPanelDic = new Dictionary<int, GameObject>();

	public Dictionary<int, bool> ActivityRedDic { get; private set; } = new Dictionary<int, bool>();

	public Dictionary<int, ReturnTeamActivityItemCtrl> ActivityItemDic { get; private set; } = new Dictionary<int, ReturnTeamActivityItemCtrl>();

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			string s = sceneData.objParam.ToString();
			if (int.TryParse(s, out var result))
			{
				_topId = result;
			}
		}
		WMClientLanguage.SetLanguageTexture(TitleImage, "Textures/Activity/ui-hg-bt.png");
		InitScene();
	}

	private void InitScene()
	{
		RpcClient.inst.RpcWait("main.logic_activity.on_get_activity_open", null, (object rst) =>
		{
			LocalPlayer.inst.model.RefreshActivityTime(rst);
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<int> list = new List<int>();
			if (LocalPlayer.inst.model.return_activity_ids != null)
			{
				list.AddRange(LocalPlayer.inst.model.return_activity_ids);
			}
			list.Sort(SortByActivtiyOrder);
			Dictionary<string, object> dictionary2 = dictionary.get_Item("activity_mission_award") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item2 in dictionary2)
			{
				if (list.Contains(int.Parse(item2.Key)))
				{
					ActivityRedDic.Add(int.Parse(item2.Key), bool.Parse(item2.Value.ToString()));
				}
			}
			foreach (int item3 in list)
			{
				if (ActivitySceneCtrl.CheckActivityIsOpen(item3))
				{
					ReturnTeamActivityItemCtrl item = ReturnTeamActivityItemCtrl.GetItem(ActivityBtnItemParent.transform);
					item.Init(item3, ActivityBtnItemParent, OnSelectActivity);
					ActivityItemDic.Add(item3, item);
					if (ActivityRedDic.ContainsKey(item3))
					{
						item.ChangeLight(ActivityRedDic.get_Item(item3));
					}
					item.ChangeNew(bool.Parse(Cookie.GetPrivate("ActivityNewUnLockChapter" + item3, "true")));
				}
			}
			if (ActivityItemDic.ContainsKey(_topId))
			{
				ActivityItemDic.get_Item(_topId).ToggleItem.isOn = true;
				return;
			}
			using Dictionary<int, ReturnTeamActivityItemCtrl>.ValueCollection.Enumerator enumerator3 = ActivityItemDic.Values.GetEnumerator();
			if (enumerator3.MoveNext())
			{
				ReturnTeamActivityItemCtrl current3 = enumerator3.Current;
				current3.ToggleItem.isOn = true;
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnSelectActivity(int activityId)
	{
		if (_curActivityId == activityId)
		{
			return;
		}
		if (bool.Parse(Cookie.GetPrivate("ActivityNewUnLockChapter" + activityId, "true")))
		{
			Cookie.SetPrivate("ActivityNewUnLockChapter" + activityId, "false");
			ActivityItemDic.get_Item(activityId).ChangeNew(isNew: false);
		}
		if (ActivityItemDic.get_Item(activityId).RedParent.gameObject.activeSelf)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("activityId", (object)activityId);
			RpcClient.inst.RpcWithoutBack("main.logic_activity.on_cancelActivityRedPoint", dictionary);
			ActivityItemDic.get_Item(activityId).ChangeLight(isNew: false);
		}
		int lastActivityId = _curActivityId;
		_curActivityId = activityId;
		if (_activityPanelDic.ContainsKey(lastActivityId))
		{
			ActivityBtnMask.SetActive(value: true);
			WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(_activityPanelDic.get_Item(lastActivityId), () =>
			{
				ActivityBtnMask.SetActive(value: false);
				_activityPanelDic.get_Item(lastActivityId).SetActive(value: false);
			});
		}
		if (_activityPanelDic.ContainsKey(activityId))
		{
			_activityPanelDic.get_Item(activityId).SetActive(value: true);
		}
		else
		{
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicActivityOpenTimeConfig = LogicCache.DicActivityOpenTimeConfig;
			ActivityBaseCtrl panel = ActivityBaseCtrl.GetPanel(ActivityParent, activityId);
			panel.InitReturnTeam(activityId, this);
			_activityPanelDic.Add(activityId, panel.gameObject);
		}
		GameAudioManger.Inst.PlayBGM();
		sceneData.objParam = (int)_type + "_" + activityId;
	}

	public void CompleteActivityDelete(int id)
	{
		HotBehaviour.Destroy(ActivityItemDic.get_Item(id).gameObject);
		ActivityItemDic.Remove(id);
		if (_activityPanelDic.ContainsKey(id))
		{
			HotBehaviour.Destroy(_activityPanelDic.get_Item(id));
			_activityPanelDic.Remove(id);
		}
		using Dictionary<int, ReturnTeamActivityItemCtrl>.Enumerator enumerator = ActivityItemDic.GetEnumerator();
		if (enumerator.MoveNext())
		{
			enumerator.Current.Value.ToggleItem.isOn = true;
		}
	}

	private int SortByActivtiyOrder(int id1, int id2)
	{
		int num = int.Parse(LogicCache.DicActivityOpenTimeConfig.get_Item(id1).get_Item("order"));
		int num2 = int.Parse(LogicCache.DicActivityOpenTimeConfig.get_Item(id2).get_Item("order"));
		if (num >= num2)
		{
			return 1;
		}
		return -1;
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
