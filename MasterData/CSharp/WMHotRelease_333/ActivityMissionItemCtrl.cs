using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityMissionItemCtrl : BaseMissionItemCtrl
{
	public Text Desc;

	public GameObject ResGroup;

	public GameObject GetAward;

	public GameObject Got;

	public GameObject Jump;

	public Text ProgressCount;

	public Button CanGet;

	public Button Goto;

	public GameObject FinishMask;

	public GameObject LockMask;

	public Text LockText;

	private CallbackString _callback;

	private int _chapterId;

	private int _stageId;

	private DailyAndWeeklyMissionData _activityData;

	private IReadOnlyDictionary<string, string> _config;

	private string[] _gotoParamArry;

	private Coroutine _coroutine;

	private List<MissionResItemCtrl> _resList = new List<MissionResItemCtrl>();

	private UIItemPoolComponent<MissionResItemCtrl> _resPool;

	private bool _canJump = true;

	private bool _onGetAwardTag;

	public static ActivityMissionItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ActivityScene/ActivityMissionItem", -1, string.Empty).GetHotComponent<ActivityMissionItemCtrl>();
	}

	private void Start()
	{
		CanGet.onClick.AddListener(OnClickAwardBtn);
		Goto.onClick.AddListener(OnClickAwardBtn);
	}

	private void Awake()
	{
		_resPool = new UIItemPoolComponent<MissionResItemCtrl>();
		_resPool.Init(CreateItem, HideItem);
	}

	private void OnDestroy()
	{
		_resPool.Clear();
	}

	public void Init(MissionData data, CallbackString callback, bool isLock = false, long openTime = 0L)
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
		Desc.text = _data.Desc.Replace(" ", "\u00a0");
		ShowAward();
		if (isLock)
		{
			_data.Progress = new List<int>();
			_activityData.Complete = false;
			_activityData.IsGotAward = false;
			LockMask.SetActive(value: true);
		}
		else
		{
			LockMask.SetActive(value: false);
		}
		string[] array = GetProgressStr().Split('/');
		ProgressCount.text = $"<size=70>{array[0]}</size>/{array[1]}";
		_gotoParamArry = data.GotoParam.Split(';');
		ShowInfo();
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		if (isLock && openTime <= RpcClient.inst.ServerTime)
		{
			LockText.text = string.Format(HotBehaviour.LANG("1405"), HotBehaviour.LANG("1551"));
		}
		else if (isLock)
		{
			_coroutine = StartCoroutine(ChangeCd(openTime));
		}
	}

	private void ShowInfo()
	{
		if (_activityData.IsGotAward)
		{
			Got.SetActive(value: true);
			Jump.SetActive(value: false);
			GetAward.SetActive(value: false);
		}
		else if (_activityData.Complete)
		{
			GetAward.SetActive(value: true);
			Jump.SetActive(value: false);
			Got.SetActive(value: false);
		}
		else
		{
			Jump.SetActive(value: true);
			GetAward.SetActive(value: false);
			Got.SetActive(value: false);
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
			string RPCpath = "main.logic_activity.on_getActMissionAward";
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("missionId", (object)_data.Id);
			dictionary.set_Item("missionType", (object)(int)_data.Type);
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
						_callback(_data.Id);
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

	private void ShowCdText(int lastTime)
	{
		int num = lastTime / 86400;
		int num2 = (lastTime - num * 86400) / 3600;
		if (num == 0)
		{
			LockText.text = string.Format(HotBehaviour.LANG("1581"), num2);
		}
		else
		{
			LockText.text = string.Format(HotBehaviour.LANG("1396"), num, num2);
		}
	}

	private IEnumerator ChangeCd(long openTime)
	{
		int lastTime = (int)(openTime - RpcClient.inst.ServerTime);
		ShowCdText(lastTime);
		while (lastTime > 0)
		{
			yield return new WaitForSeconds(1f);
			lastTime--;
			ShowCdText(lastTime);
		}
		if (lastTime <= 0)
		{
			StopCoroutine(_coroutine);
		}
	}
}
