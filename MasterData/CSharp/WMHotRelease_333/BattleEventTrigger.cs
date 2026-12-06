using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleEventTrigger
{
	private class TriggerData
	{
		public ConditionType conditionType;

		public string[] param;

		public TriggerData(ConditionType conditionType, string[] param)
		{
			this.conditionType = conditionType;
			this.param = param;
		}
	}

	private enum ConditionType
	{
		Round = 0,
		ReachGrid = 3,
		UnitCount = 4,
		GridAttributeChange = 5,
		GetItem = 6,
		WeatherChange = 7,
		RoleEnter = 8,
		MapAreaUnlock = 9,
		RoundEnd = 21,
		UnitsDisplayFinish = 30,
		BattleWin = 32,
		BattleFail = 33,
		BeforeIssueSkill = 112,
		UnitGetBuff = 113,
		UnitLossBuff = 114
	}

	private class EventData
	{
		public object EvtObj;

		public Action<int, IParam, CallBackVoid> EvtCallback;
	}

	private delegate bool CheckCondition(string[] conditionParam, IParam battleParam);

	private readonly Dictionary<int, ConditionType> _eventIdConditionTypeDic = new Dictionary<int, ConditionType>();

	private Dictionary<int, List<EventData>> _evtMap = new Dictionary<int, List<EventData>>();

	private readonly Dictionary<ConditionType, CheckCondition> _checkCallBackDic = new Dictionary<ConditionType, CheckCondition>();

	private List<int> _enterCardIdRecord = new List<int>();

	private readonly Dictionary<ConditionType, List<TriggerData>> _type2TriggerData = new Dictionary<ConditionType, List<TriggerData>>();

	public static BattleEventTrigger inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.BattleEventTrigger;
		}
	}

	public BattleEventTrigger()
	{
		InitCheckConditionCallBack();
		InitEventIdMapConditionType();
		AddListener();
	}

	public void OnDestroy()
	{
		RemoveListener();
	}

	public void AddTriggerData(string param)
	{
		if (string.IsNullOrEmpty(param))
		{
			return;
		}
		param = param.TrimEnd(';');
		string[] array = param.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			ConditionType conditionType = (ConditionType)int.Parse(array2[0]);
			string[] param2 = array2[1].Split('#');
			TriggerData item = new TriggerData(conditionType, param2);
			if (!_type2TriggerData.ContainsKey(conditionType))
			{
				List<TriggerData> value = new List<TriggerData>();
				_type2TriggerData.Add(conditionType, value);
			}
			_type2TriggerData.get_Item(conditionType).Add(item);
		}
	}

	private void AddListener()
	{
		foreach (KeyValuePair<int, ConditionType> item in _eventIdConditionTypeDic)
		{
			BattleEventSystem.Inst.AddEventListener(item.Key, OnGetEvent, this);
		}
	}

	private void RemoveListener()
	{
		foreach (KeyValuePair<int, ConditionType> item in _eventIdConditionTypeDic)
		{
			BattleEventSystem.Inst.RemoveEventListener(item.Key, OnGetEvent, this);
		}
	}

	private void InitEventIdMapConditionType()
	{
		_eventIdConditionTypeDic.Add(0, ConditionType.Round);
		_eventIdConditionTypeDic.Add(3, ConditionType.ReachGrid);
		_eventIdConditionTypeDic.Add(4, ConditionType.UnitCount);
		_eventIdConditionTypeDic.Add(5, ConditionType.GridAttributeChange);
		_eventIdConditionTypeDic.Add(6, ConditionType.GetItem);
		_eventIdConditionTypeDic.Add(7, ConditionType.WeatherChange);
		_eventIdConditionTypeDic.Add(8, ConditionType.RoleEnter);
		_eventIdConditionTypeDic.Add(9, ConditionType.MapAreaUnlock);
		_eventIdConditionTypeDic.Add(30, ConditionType.UnitsDisplayFinish);
		_eventIdConditionTypeDic.Add(32, ConditionType.BattleWin);
		_eventIdConditionTypeDic.Add(33, ConditionType.BattleFail);
		_eventIdConditionTypeDic.Add(70, ConditionType.RoundEnd);
		_eventIdConditionTypeDic.Add(112, ConditionType.BeforeIssueSkill);
		_eventIdConditionTypeDic.Add(113, ConditionType.UnitGetBuff);
		_eventIdConditionTypeDic.Add(114, ConditionType.UnitLossBuff);
	}

	private void OnGetEvent(int eventId, IParam param)
	{
		if (!_eventIdConditionTypeDic.TryGetValue(eventId, out var _))
		{
			Debug.LogError("发现有未初始化的事件id，BattleEventID:" + eventId);
		}
	}

	public void TriggerEvent(int eventId, IParam param, CallBackVoid finishCallBack)
	{
		if (Check((ConditionType)eventId, param))
		{
			DispatchEvent(eventId, param, finishCallBack);
		}
		else
		{
			finishCallBack?.Invoke();
		}
	}

	private void DispatchEvent(int id, IParam param, CallBackVoid finishCallBack)
	{
		List<EventData> value = null;
		if (!_evtMap.TryGetValue(id, out value) || value == null)
		{
			return;
		}
		List<EventData> list = new List<EventData>();
		list.AddRange(value);
		for (int i = 0; i < list.Count; i++)
		{
			try
			{
				list.get_Item(i).EvtCallback(id, param, finishCallBack);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
			}
		}
	}

	public void AddEventListener(int id, Action<int, IParam, CallBackVoid> func, object obj)
	{
		if (!_evtMap.ContainsKey(id))
		{
			_evtMap.Add(id, new List<EventData>());
		}
		int count = _evtMap.get_Item(id).Count;
		for (int i = 0; i < count; i++)
		{
			EventData eventData = _evtMap.get_Item(id).get_Item(i);
			if (object.ReferenceEquals(eventData.EvtObj, obj) && eventData.EvtCallback == func)
			{
				Debug.LogWarning("事件重复添加:" + id);
				return;
			}
		}
		EventData eventData2 = new EventData();
		eventData2.EvtCallback = func;
		eventData2.EvtObj = obj;
		_evtMap.get_Item(id).Add(eventData2);
	}

	public void RemoveEventListener(int id, Action<int, IParam, CallBackVoid> func, object obj)
	{
		if (!_evtMap.ContainsKey(id))
		{
			return;
		}
		int count = _evtMap.get_Item(id).Count;
		for (int num = count - 1; num >= 0; num--)
		{
			EventData eventData = _evtMap.get_Item(id).get_Item(num);
			if (eventData != null && eventData.EvtCallback == func && object.ReferenceEquals(eventData.EvtObj, obj))
			{
				_evtMap.get_Item(id).RemoveAt(num);
				break;
			}
		}
	}

	private void InitCheckConditionCallBack()
	{
		_checkCallBackDic.Add(ConditionType.Round, Check_ConditionType_Round);
		_checkCallBackDic.Add(ConditionType.ReachGrid, Check_ConditionType_ReachGrid);
		_checkCallBackDic.Add(ConditionType.UnitCount, Check_ConditionType_ArmyCount);
		_checkCallBackDic.Add(ConditionType.GridAttributeChange, Check_ConditionType_GridAttributeChange);
		_checkCallBackDic.Add(ConditionType.GetItem, Check_ConditionType_GetItem);
		_checkCallBackDic.Add(ConditionType.WeatherChange, Check_ConditionType_WeatherChange);
		_checkCallBackDic.Add(ConditionType.RoleEnter, Check_ConditionType_RoleEnter);
		_checkCallBackDic.Add(ConditionType.MapAreaUnlock, Check_ConditionType_MapAreaUnlock);
		_checkCallBackDic.Add(ConditionType.UnitsDisplayFinish, Check_ConditionType_MapDisplayFinish);
		_checkCallBackDic.Add(ConditionType.BattleWin, Check_ConditionType_BattleWin);
		_checkCallBackDic.Add(ConditionType.BattleFail, Check_ConditionType_BattleFail);
		_checkCallBackDic.Add(ConditionType.RoundEnd, Check_ConditionType_Round);
		_checkCallBackDic.Add(ConditionType.BeforeIssueSkill, Check_ConditionType_IssueSkill);
		_checkCallBackDic.Add(ConditionType.UnitGetBuff, Check_ConditionType_UnitGetOrLossBuff);
		_checkCallBackDic.Add(ConditionType.UnitLossBuff, Check_ConditionType_UnitGetOrLossBuff);
	}

	private bool Check_ConditionType_UnitGetOrLossBuff(string[] param, IParam battleParam)
	{
		UnitGetOrLossBuffParam unitGetOrLossBuffParam = battleParam as UnitGetOrLossBuffParam;
		int num = int.Parse(param[0]);
		int num2 = int.Parse(param[1]);
		if ((num == 0 || unitGetOrLossBuffParam.unit.model.cardId == num) && unitGetOrLossBuffParam.buffId == num2)
		{
			return true;
		}
		return false;
	}

	private bool Check_ConditionType_IssueSkill(string[] param, IParam battleParam)
	{
		BeforeSkillIssueParam beforeSkillIssueParam = battleParam as BeforeSkillIssueParam;
		int num = int.Parse(param[0]);
		int num2 = int.Parse(param[1]);
		if ((num == 0 || beforeSkillIssueParam.unit.model.cardId == num) && num2 == beforeSkillIssueParam.skill.ID)
		{
			return true;
		}
		return false;
	}

	private bool Check_ConditionType_Round(string[] param, IParam battleParam)
	{
		int num = int.Parse(param[0]);
		if (num > 0 && !RoundManager.inst.hasReset)
		{
			return num == RoundManager.inst.CurRound;
		}
		if (num < 0 && RoundManager.inst.hasReset)
		{
			return -num == RoundManager.inst.CurRound;
		}
		return false;
	}

	private bool Check_ConditionType_ReachGrid(string[] param, IParam battleParam)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = battleParam as BattleReachGridEvtParam;
		BaseUnitModel unitModel = MapCtrl.inst.GetUnitModel(battleReachGridEvtParam.dynamicId);
		if (unitModel != null && unitModel.cardId == int.Parse(param[0]))
		{
			List<GridVector> grids = GridVector.ListFromString(param[1]);
			return battleReachGridEvtParam.grids.HasIntersection(grids);
		}
		return false;
	}

	private bool Check_ConditionType_ArmyCount(string[] param, IParam battleParam)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = battleParam as BattleUnitDeadEvtParam;
		UnitForces type = (UnitForces)int.Parse(param[0]);
		int num = int.Parse(param[0]);
		return UnitManager.Inst.GetAllAliveUnitByType(type).Count <= num;
	}

	private bool Check_ConditionType_GridAttributeChange(string[] param, IParam battleParam)
	{
		BattleGridAttributeChangeEvtParam battleGridAttributeChangeEvtParam = battleParam as BattleGridAttributeChangeEvtParam;
		return battleGridAttributeChangeEvtParam.grid == GridVector.FromString(param[0]);
	}

	private bool Check_ConditionType_GetItem(string[] param, IParam battleParam)
	{
		BattleGetItemEvtParam battleGetItemEvtParam = battleParam as BattleGetItemEvtParam;
		return int.Parse(param[0]) == battleGetItemEvtParam.itemId;
	}

	private bool Check_ConditionType_WeatherChange(string[] param, IParam battleParam)
	{
		BattleWeatherChangeEvtParam battleWeatherChangeEvtParam = battleParam as BattleWeatherChangeEvtParam;
		return int.Parse(param[0]) == battleWeatherChangeEvtParam.weatherId;
	}

	private bool Check_ConditionType_RoleEnter(string[] param, IParam battleParam)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = battleParam as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.IsFromCardGroup)
		{
			return false;
		}
		int cardId = battleRoleEnterEvtParam.CardId;
		if (_enterCardIdRecord.Contains(cardId))
		{
			return false;
		}
		return param[0] == cardId.ToString();
	}

	private bool Check_ConditionType_MapAreaUnlock(string[] param, IParam battleParam)
	{
		BattleMapAreaUnlockEvtParam battleMapAreaUnlockEvtParam = battleParam as BattleMapAreaUnlockEvtParam;
		return int.Parse(param[0]) == battleMapAreaUnlockEvtParam.mapAreaId;
	}

	private bool Check_ConditionType_MapDisplayFinish(string[] param, IParam battleParam)
	{
		return true;
	}

	private bool Check_ConditionType_BattleWin(string[] param, IParam battleParam)
	{
		return true;
	}

	private bool Check_ConditionType_BattleFail(string[] param, IParam battleParam)
	{
		return true;
	}

	private bool Check(ConditionType type, IParam param)
	{
		if (!_type2TriggerData.TryGetValue(type, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			TriggerData triggerData = value.get_Item(i);
			if (_checkCallBackDic.get_Item(triggerData.conditionType)(triggerData.param, param))
			{
				_type2TriggerData.get_Item(triggerData.conditionType).Remove(triggerData);
				return true;
			}
		}
		return false;
	}
}
