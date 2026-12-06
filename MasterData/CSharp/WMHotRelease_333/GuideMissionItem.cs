using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuideMissionItem : BaseMissionItemCtrl
{
	public Text MissionDesc;

	public Text Progress;

	public GameObject Get;

	public GameObject Go;

	public GameObject Got;

	public GameObject ResGroup;

	public GameObject Mask;

	private DailyAndWeeklyMissionData _guideData;

	private bool _onGetAward;

	private CallBackBool _onGetAwardBack;

	private CallbackString _callbackId;

	private CallbackVoid _refreshAllMission;

	private bool _canJump = true;

	public static GuideMissionItem GetGuideMissionItem(Transform parent)
	{
		return LogicUtils.AddChild<GuideMissionItem>(parent, "ScenePrefabs/Activity/GuideMissionItem.prefab", -1, string.Empty, isSetSizeZero: false);
	}

	private void Start()
	{
		Get.GetComponent<WmCommonButton>().onClick.AddListener(OnClickAwardBtn);
		Go.GetComponent<WmCommonButton>().onClick.AddListener(OnClickAwardBtn);
	}

	private void OnDestroy()
	{
		Get.GetComponent<WmCommonButton>().onClick.RemoveAllListeners();
		Go.GetComponent<WmCommonButton>().onClick.RemoveAllListeners();
	}

	public void InitShow(DailyAndWeeklyMissionData data, CallBackBool onGetAwardBack, CallbackString callbackId, CallbackVoid refreshAllMission = null)
	{
		_data = data;
		_onGetAwardBack = onGetAwardBack;
		_callbackId = callbackId;
		_guideData = data;
		_refreshAllMission = refreshAllMission;
		MissionDesc.text = LogicUtils.RepalceBreakingSpace(data.Desc);
		string progressStr = GetProgressStr();
		string[] array = progressStr.Split('/');
		Progress.text = array[0] + "/" + $"<color=#908f8a>{array[1]}</color>";
		ShowBtn();
		ShowAward();
	}

	private void ShowBtn()
	{
		if (_guideData.IsGotAward)
		{
			Got.SetActive(value: true);
			Get.SetActive(value: false);
		}
		else if (_guideData.Complete)
		{
			Get.SetActive(value: true);
		}
		else
		{
			Go.SetActive(value: true);
		}
	}

	private void ShowAward()
	{
		string[] array = _data.Award.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			MissionResItemCtrl item = MissionResItemCtrl.GetItem(ResGroup, null);
			item.ShowResUIInMission(int.Parse(array2[1]), array2[2]);
		}
	}

	private void OnClickAwardBtn()
	{
		if (_guideData.IsGotAward)
		{
			return;
		}
		if (_data.Complete)
		{
			if (_onGetAward)
			{
				return;
			}
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.GetMissionAward);
			_onGetAward = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("missionId", (object)_data.Id);
			dictionary.set_Item("missionType", (object)(int)_data.Type);
			RpcClient.inst.RpcWait("main.logic_mission.on_getAward", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				string value = dictionary2.get_Item("missionIdArr").ToString();
				bool value2 = bool.Parse(dictionary2.get_Item("isFinishStage").ToString());
				if (_onGetAwardBack != null)
				{
					_onGetAwardBack(value2);
				}
				if (_callbackId != null)
				{
					_callbackId(_data.Id);
				}
				if (!string.IsNullOrEmpty(value))
				{
					CommonResSceneCtrl.inst.ShowItems(_data.Award, null, isDrawCard: false);
					RefreshUIOnGetAward();
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("431"));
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
			if (_data.GotoType == GotoType.PlayerInfoScene)
			{
				if (FeatureUnlockManager.FeatureLocked(FeatureType.PersonalInfo, showTips: true))
				{
					return;
				}
				GameAudioManger.Inst.StopVoice(isCallBack: false);
				PersonalInfoSceneCtrl.Show(isShowOther: false, string.Empty, string.Empty, null, autoOpenSetSpCard: false, (int backCount) =>
				{
					if (_refreshAllMission != null)
					{
						_refreshAllMission();
					}
				});
				return;
			}
			GotoManager.CheckGotoCondition(_data.GotoType, _data.GotoParam, (bool back) =>
			{
				_canJump = back;
				if (_data.GotoType == GotoType.Chapter)
				{
					AlertManager.ShowMini(HotBehaviour.LANG("763"));
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("432"));
				}
			});
		}
		else if (_data.GotoType == GotoType.Chapter)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("763"));
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		}
	}

	public void RefreshUIOnGetAward()
	{
		_onGetAward = false;
		_guideData.IsGotAward = true;
		transform.SetAsLastSibling();
		ShowBtn();
	}

	public void ShowMask(bool isLock)
	{
		if (isLock)
		{
			Mask.SetActive(value: true);
		}
		else
		{
			Mask.SetActive(value: false);
		}
	}
}
