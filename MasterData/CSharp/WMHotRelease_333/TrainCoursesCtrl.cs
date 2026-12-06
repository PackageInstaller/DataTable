using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrainCoursesCtrl : HotBehaviour
{
	public GameObject winReward;

	public Text courseName;

	public Text courseDescribe;

	public Text strengthText;

	public WmCommonButton Train;

	public CanvasGroup CanvasGroup;

	public GameObject LockedMask;

	public Text UnlockConditionText;

	private MapRecord _mapRecord;

	private List<MissionResItemCtrl> _rewardsItemList;

	private UIItemPoolComponent<MissionResItemCtrl> _winRewardPool;

	private int _costStrength;

	private IReadOnlyDictionary<string, string> mapConfig;

	private bool _entry;

	public string _mapId { get; private set; }

	public bool _isLocked { get; private set; }

	public bool _hasWinFirst { get; private set; }

	private void Awake()
	{
		_rewardsItemList = new List<MissionResItemCtrl>();
		_winRewardPool = new UIItemPoolComponent<MissionResItemCtrl>();
		_winRewardPool.Init(CreateReward, HideReward);
		Train.onClick.AddListener(OnClickTrain);
	}

	private void OnDestroy()
	{
		Train.onClick.RemoveListener(OnClickTrain);
		_winRewardPool.Clear();
	}

	public void ShowCourse(IReadOnlyDictionary<string, string> courseInfo, MapRecord mapRecord, bool isLocked)
	{
		_entry = false;
		_mapRecord = mapRecord;
		_mapId = courseInfo.get_Item("id");
		_costStrength = int.Parse(courseInfo.get_Item("strength"));
		strengthText.text = _costStrength.ToString();
		courseName.text = courseInfo.get_Item("course_name");
		courseDescribe.text = courseInfo.get_Item("course_describe");
		_hasWinFirst = _mapRecord.Stars > 0;
		for (int num = _rewardsItemList.Count - 1; num > -1; num--)
		{
			_winRewardPool.HideObject(_rewardsItemList.get_Item(num));
		}
		_rewardsItemList.Clear();
		if (!string.IsNullOrEmpty(courseInfo.get_Item("first_winReward")) || !string.IsNullOrEmpty(courseInfo.get_Item("winReward")))
		{
			List<string> list = new List<string>();
			string[] array = courseInfo.get_Item("first_winReward").Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					list.Add(array[i]);
				}
			}
			string[] array2 = courseInfo.get_Item("winReward").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				if (!string.IsNullOrEmpty(array2[j]))
				{
					list.Add(array2[j].Split(',')[0]);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				MissionResItemCtrl missionResItemCtrl = _winRewardPool.GetObject();
				missionResItemCtrl.gameObject.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
				missionResItemCtrl.gameObject.SetActive(value: true);
				missionResItemCtrl.ShowResUIInMission(int.Parse(list.get_Item(k).Split('-')[1]), list.get_Item(k).Split('-')[2]);
				if (k < array.Length && _hasWinFirst)
				{
					missionResItemCtrl.ShowHasReceived(HasReceivedShowType.Word);
				}
				_rewardsItemList.Add(missionResItemCtrl);
			}
		}
		_isLocked = isLocked;
		RefreshLockStatus(courseInfo);
	}

	public static TrainCoursesCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/NewSoldierTrain/TrainChapter.prefab", -1, string.Empty).GetHotComponent<TrainCoursesCtrl>();
	}

	public void OnClickTrain()
	{
		if (!_isLocked)
		{
			CheakStrength();
		}
	}

	private void CheakStrength()
	{
		if (LocalPlayer.inst.model.asyn_strength >= _costStrength)
		{
			Cookie.SetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString());
			CheckEnterCardGroup();
		}
		else
		{
			StrengthPanelContral item = StrengthPanelContral.GetItem();
			item.Show();
		}
	}

	private void CheckEnterCardGroup()
	{
		if (!_entry)
		{
			_entry = true;
			mapConfig = LogicCache.GetMapsDicByKey(_mapId);
			if (mapConfig.get_Item("lock_unit") == "1")
			{
				FinallyDialogManagerV2.EnterNoCardGroupBattle(_mapRecord, MapType.Novice);
			}
			else
			{
				Debug.LogError("新兵训练未配置战前编队界面所需要的信息，请检查固定队伍配置");
			}
		}
	}

	private MissionResItemCtrl CreateReward()
	{
		return MissionResItemCtrl.GetItem(winReward.gameObject, null);
	}

	private void HideReward(MissionResItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	private void RefreshLockStatus(IReadOnlyDictionary<string, string> courseInfo)
	{
		LockedMask.SetActive(_isLocked);
		CanvasGroup.alpha = ((!_isLocked) ? 1f : 0.5f);
		CanvasGroup.interactable = !_isLocked;
		CanvasGroup.blocksRaycasts = !_isLocked;
		if (_isLocked)
		{
			string[] array = courseInfo.get_Item("unlock_conditions").Split(';');
			if (array.Length == 1)
			{
				IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(array[0]);
				UnlockConditionText.text = string.Format(HotBehaviour.LANG("861"), mapsDicByKey.get_Item("mapName"));
			}
			else
			{
				UnlockConditionText.text = string.Empty;
			}
		}
	}
}
