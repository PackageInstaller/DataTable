using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrainMissionItemCtrl : BaseMissionItemCtrl
{
	public Text Desc;

	public TextMeshProUGUI DescMeshPro;

	public GameObject ResGroup;

	public GameObject GetAward;

	public GameObject Got;

	public GameObject Jump;

	public Text ProgressCount;

	public GameObject FinishMask;

	private CallbackVoid _callback;

	private int _chapterId;

	private int _stageId;

	private DailyAndWeeklyMissionData _activityData;

	private IReadOnlyDictionary<string, string> _config;

	private string[] _gotoParamArry;

	private List<MissionResItemCtrl> _resList = new List<MissionResItemCtrl>();

	private UIItemPoolComponent<MissionResItemCtrl> _resPool;

	private bool _canJump = true;

	private bool _onGetAwardTag;

	public static TrainMissionItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/NewSoldierTrain/TrainMissionItem", -1, string.Empty).GetHotComponent<TrainMissionItemCtrl>();
	}

	private void Start()
	{
		GetAward.GetComponent<WmCommonButton>().onClick.AddListener(OnClickAwardBtn);
		Jump.GetComponent<WmCommonButton>().onClick.AddListener(OnClickAwardBtn);
	}

	private void Awake()
	{
		_resPool = new UIItemPoolComponent<MissionResItemCtrl>();
		_resPool.Init(CreateItem, HideItem);
	}

	private void OnDestroy()
	{
		GetAward.GetComponent<WmCommonButton>().onClick.RemoveAllListeners();
		Jump.GetComponent<WmCommonButton>().onClick.RemoveAllListeners();
		_resPool.Clear();
	}

	public void Init(MissionData data, CallbackVoid callback)
	{
		_callback = callback;
		_data = data;
		_activityData = data as DailyAndWeeklyMissionData;
		if (_data.Type == MissionType.Activity)
		{
			_config = LogicCache.DicActivityMissionConfig.get_Item(_data.Id);
			_chapterId = int.Parse(_config.get_Item("chapterId"));
			_stageId = int.Parse(_config.get_Item("stageId"));
		}
		string[] array = GetProgressStr().Split('/');
		ProgressCount.text = $"<size=70>{array[0]}</size>/{array[1]}";
		Desc.text = _data.Desc.Replace(" ", "\u00a0");
		DescMeshPro.text = _data.Desc.Replace(" ", "\u00a0");
		ShowAward();
		_gotoParamArry = data.GotoParam.Split(';');
		ShowInfo();
	}

	private void ShowInfo()
	{
		if (_activityData.IsGotAward)
		{
			Got.SetActive(value: true);
			FinishMask.SetActive(value: true);
			Jump.SetActive(value: false);
			GetAward.SetActive(value: false);
		}
		else if (_activityData.Complete)
		{
			GetAward.SetActive(value: true);
			Jump.SetActive(value: false);
			Got.SetActive(value: false);
			FinishMask.SetActive(value: false);
		}
		else
		{
			Jump.SetActive(value: true);
			GetAward.SetActive(value: false);
			Got.SetActive(value: false);
			FinishMask.SetActive(value: false);
		}
	}

	private void ShowAward()
	{
		string[] array = _data.Award.Split(';');
		for (int i = 0; i < _resList.Count; i++)
		{
			_resPool.HideObject(_resList.get_Item(i));
		}
		_resList.Clear();
		for (int j = 0; j < array.Length; j++)
		{
			string[] array2 = array[j].Split('-');
			MissionResItemCtrl missionResItemCtrl = _resPool.GetObject();
			missionResItemCtrl.ShowResUIInMission(int.Parse(array2[1]), array2[2]);
			missionResItemCtrl.transform.SetAsLastSibling();
			missionResItemCtrl.gameObject.SetActive(value: true);
			_resList.Add(missionResItemCtrl);
		}
	}

	private void OnClickAwardBtn()
	{
		if (_activityData.IsGotAward)
		{
			return;
		}
		if (_data.Complete)
		{
			if (_onGetAwardTag)
			{
				return;
			}
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.GetMissionAward);
			_onGetAwardTag = true;
			string RPCpath = "main.logic_guide.on_get_new_trainer_awards";
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("missionId", (object)_data.Id);
			dictionary.set_Item("missionType", (object)(int)_data.Type);
			if (_data.Type != MissionType.Train)
			{
				Debug.LogError("任务类型错误，此次应当为新兵训练任务");
			}
			RpcClient.inst.RpcWait(RPCpath, dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				string value = dictionary2.get_Item("missionIdArr").ToString();
				if (dictionary2.ContainsKey("trainLastTime"))
				{
					long num = int.Parse(dictionary2.get_Item("trainLastTime").ToString());
					if (num != 0)
					{
						LocalPlayer.inst.model.RefreshTrainLastTime(num);
					}
				}
				if (!string.IsNullOrEmpty(value))
				{
					CommonResSceneCtrl.inst.ShowItems(_data.Award, null, isDrawCard: false);
					RefreshUIOnGetAward();
					if (_callback != null)
					{
						_callback();
					}
					_onGetAwardTag = false;
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("431"));
				}
			}, (string err) =>
			{
				Debug.LogError("ActivityMissionItemCtrl.OnClickAwardBtn error: " + err);
				AlertManager.ShowMini("ERROR:" + RPCpath);
				_onGetAwardTag = false;
			});
		}
		else if (_canJump)
		{
			_canJump = false;
			GotoManager.CheckGotoCondition(_data.GotoType, _gotoParamArry[0], (bool back) =>
			{
				if (_gotoParamArry.Length > 1)
				{
					GotoManager.CheckGotoCondition(_data.GotoType, _gotoParamArry[1], (bool canJump) =>
					{
						if (_gotoParamArry.Length > 2)
						{
							GotoManager.CheckGotoCondition(_data.GotoType, _gotoParamArry[2], (bool canJump2) =>
							{
								ResetJumpStatusAndShowTips(canJump2);
							});
						}
						else
						{
							ResetJumpStatusAndShowTips(canJump);
						}
					});
				}
				else
				{
					ResetJumpStatusAndShowTips(back);
				}
			});
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("763"));
		}
	}

	public void RefreshUIOnGetAward()
	{
		_activityData.IsGotAward = true;
		transform.SetAsLastSibling();
		ShowInfo();
	}

	private void ResetJumpStatusAndShowTips(bool canJump)
	{
		_canJump = canJump;
		AlertManager.ShowMini(HotBehaviour.LANG("763"));
	}

	private MissionResItemCtrl CreateItem()
	{
		return MissionResItemCtrl.GetItem(ResGroup, null);
	}

	private void HideItem(MissionResItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}
}
