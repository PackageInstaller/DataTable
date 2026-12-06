using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityMissionNodeItemCtrl : HotBehaviour
{
	public Text NodeName;

	public RectTransform NameRec;

	public RectTransform NodeRec;

	public RectTransform Group;

	private List<DailyAndWeeklyMissionData> _dataList;

	private List<ActivityMissionItemCtrl> _itemList = new List<ActivityMissionItemCtrl>();

	private UIItemPoolComponent<ActivityMissionItemCtrl> _missionPool;

	private CallbackString _callback;

	private int _chapterId;

	private int _stageId;

	private CallbackVoid _refreshTime;

	private Coroutine _coroutine;

	private void OnDestroy()
	{
		_missionPool.Clear();
	}

	private void Awake()
	{
		_missionPool = new UIItemPoolComponent<ActivityMissionItemCtrl>();
		_missionPool.Init(CreateMission, HideMission);
	}

	public static ActivityMissionNodeItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ActivityScene/ActivityMissionNode", -1, string.Empty).GetHotComponent<ActivityMissionNodeItemCtrl>();
	}

	public void Init(List<DailyAndWeeklyMissionData> dataList, int chapterId, int stageId, CallbackString callback, CallbackVoid refreshTime, bool isLock = false, long openTime = 0L)
	{
		_dataList = dataList;
		_chapterId = chapterId;
		_stageId = stageId;
		_callback = callback;
		_refreshTime = refreshTime;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityMissionStageConfig.get_Item(_chapterId + "_" + _stageId);
		NodeName.text = "| " + readOnlyDictionary.get_Item("name");
		for (int i = 0; i < _itemList.Count; i++)
		{
			_missionPool.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		_dataList.Sort(Sort);
		for (int j = 0; j < _dataList.Count; j++)
		{
			ActivityMissionItemCtrl activityMissionItemCtrl = _missionPool.GetObject();
			activityMissionItemCtrl.gameObject.SetActive(value: true);
			activityMissionItemCtrl.transform.SetAsLastSibling();
			activityMissionItemCtrl.Init(_dataList.get_Item(j), CheckRefreshNextNode, isLock, openTime);
			_itemList.Add(activityMissionItemCtrl);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(Group);
		NodeRec.sizeDelta = new Vector2(NodeRec.sizeDelta.x, NameRec.sizeDelta.y + Group.sizeDelta.y);
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		if (isLock && openTime > RpcClient.inst.ServerTime)
		{
			_coroutine = StartCoroutine(ChangeCd(openTime));
		}
	}

	private void CheckRefreshNextNode(string id)
	{
		if (_callback != null)
		{
			_callback(id);
		}
		foreach (DailyAndWeeklyMissionData data in _dataList)
		{
			if (!data.IsGotAward)
			{
				return;
			}
		}
		if (_refreshTime != null)
		{
			_refreshTime();
		}
	}

	private IEnumerator ChangeCd(long openTime)
	{
		int lastTime;
		for (lastTime = (int)(openTime - RpcClient.inst.ServerTime); lastTime >= 0; lastTime--)
		{
			yield return new WaitForSeconds(1f);
		}
		if (lastTime <= 0)
		{
			if (_refreshTime != null)
			{
				_refreshTime();
			}
			StopCoroutine(_coroutine);
		}
	}

	private int Sort(DailyAndWeeklyMissionData a, DailyAndWeeklyMissionData b)
	{
		if (!a.IsGotAward && b.IsGotAward)
		{
			return -1;
		}
		if (a.IsGotAward && !b.IsGotAward)
		{
			return 1;
		}
		if (a.IsGotAward && b.IsGotAward)
		{
			return (int.Parse(a.Id) > int.Parse(b.Id)) ? 1 : (-1);
		}
		if (a.Complete && !b.Complete)
		{
			return -1;
		}
		if (!a.Complete && b.Complete)
		{
			return 1;
		}
		return (int.Parse(a.Id) > int.Parse(b.Id)) ? 1 : (-1);
	}

	private ActivityMissionItemCtrl CreateMission()
	{
		return ActivityMissionItemCtrl.GetItem(Group.gameObject);
	}

	private void HideMission(ActivityMissionItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}
}
