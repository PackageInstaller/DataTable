using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TDWMissionItemCtrl : BaseMissionItemCtrl
{
	public delegate void CallBackMissionData(object obj);

	public Text MissionDesc;

	public Text Progress;

	public Transform RewardGroup;

	public GameObject CanGet;

	public GameObject Goto;

	public GameObject HadFinish;

	public GameObject FinshMask;

	private DailyAndWeeklyMissionData _dailyAndWeelyData;

	private bool _canJump = true;

	private bool _onGetAward;

	private CallBackMissionData _onGetActive;

	public static TDWMissionItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Mission/TDWMissionItem.prefab", -1, string.Empty).GetHotComponent<TDWMissionItemCtrl>();
	}

	public void Init(DailyAndWeeklyMissionData missionData, CallBackMissionData onGetActive)
	{
		GetComponent<RectTransform>().sizeDelta = new Vector2(transform.parent.GetComponent<RectTransform>().rect.width - 74f, GetComponent<RectTransform>().rect.height);
		_onGetActive = onGetActive;
		_data = missionData;
		_dailyAndWeelyData = missionData;
		MissionDesc.text = _dailyAndWeelyData.Desc;
		string[] array = GetProgressStr().Split('/');
		Progress.text = $"<size=70>{array[0]}</size>/{array[1]}";
		CanGet.GetComponent<WmCommonButton>().onClick.AddListener(OnClickAwardBtn);
		Goto.GetComponent<WmCommonButton>().onClick.AddListener(OnClickAwardBtn);
		ShowReward();
		ShowBtn();
	}

	private void ShowReward()
	{
		string[] array = _dailyAndWeelyData.Award.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			MissionResItemCtrl item = MissionResItemCtrl.GetItem(RewardGroup.gameObject, null);
			item.ShowResUIInMission(int.Parse(array2[1]), array2[2]);
		}
	}

	private void OnClickAwardBtn()
	{
		if (_dailyAndWeelyData.IsGotAward)
		{
			return;
		}
		if (_dailyAndWeelyData.Complete)
		{
			if (_onGetAward)
			{
				return;
			}
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.GetMissionAward);
			_onGetAward = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("missionId", (object)_dailyAndWeelyData.Id);
			dictionary.set_Item("missionType", (object)(int)_dailyAndWeelyData.Type);
			RpcClient.inst.RpcWait("main.logic_mission.on_getAward", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				if (string.IsNullOrEmpty(dictionary2.get_Item("missionIdArr").ToString()))
				{
					AlertManager.ShowMini(HotBehaviour.LANG("431"));
				}
				else
				{
					if (!string.IsNullOrEmpty(dictionary2.get_Item("missionAwards").ToString()))
					{
						CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("missionAwards").ToString(), null, isDrawCard: false);
					}
					RefreshUIOnGetAward();
					if (!string.IsNullOrEmpty(dictionary2.get_Item("activeMission").ToString()) && _onGetActive != null)
					{
						_onGetActive(dictionary2.get_Item("activeMission"));
					}
					_onGetAward = false;
				}
			}, (string err) =>
			{
				Debug.LogError("DailyAndWeeklyItemCtrl.OnClickAwardBtn error: " + err);
				AlertManager.ShowMini(err);
				_onGetAward = false;
			});
		}
		else if (_canJump)
		{
			GotoManager.CheckGotoCondition(_dailyAndWeelyData.GotoType, _dailyAndWeelyData.GotoParam, (bool back) =>
			{
				_canJump = back;
				AlertManager.ShowMini(HotBehaviour.LANG("432"));
			});
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		}
	}

	public void RefreshUIOnGetAward()
	{
		_dailyAndWeelyData.IsGotAward = true;
		ShowBtn();
	}

	private void ShowBtn()
	{
		CanGet.SetActive(_dailyAndWeelyData.Complete && !_dailyAndWeelyData.IsGotAward);
		Goto.SetActive(!_dailyAndWeelyData.Complete);
		FinshMask.SetActive(_dailyAndWeelyData.IsGotAward);
		HadFinish.SetActive(_dailyAndWeelyData.IsGotAward);
	}
}
