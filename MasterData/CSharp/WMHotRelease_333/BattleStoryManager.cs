using System.Collections.Generic;
using UnityEngine;

public class BattleStoryManager : IUndo
{
	private enum MapDataChangeType
	{
		MaxRound = 1,
		MapDataDesc
	}

	private enum ConditionType
	{
		Round = 0,
		RoleHP = 1,
		Armor = 2,
		ReachGrid = 3,
		UnitCount = 4,
		GridAttributeChange = 5,
		GetItem = 6,
		WeatherChange = 7,
		RoleEnter = 8,
		MapAreaUnlock = 9,
		UnitsDisplayFinish = 30,
		BattleWin = 32,
		BattleFail = 33,
		RoundEnd = 70,
		BeforeChangeTurn = 73
	}

	private delegate bool CheckCondition(string[] conditionParam, IParam battleParam);

	private class TriggerCondition
	{
		public string id;

		public ConditionType[] type;

		public string[][] param;

		public string scriptTable;

		public string scriptId;

		public string scriptIdWithBG;

		public MapDataChangeType[] mapDataChangeTypes;

		public string[] mapDataChangeParam;

		public TriggerCondition(string id, ConditionType[] type, string[][] param, string scriptTable, string scriptId, string scriptIdWithBG, MapDataChangeType[] mapDataChangeTypes, string[] mapDataChangeParam)
		{
			this.id = id;
			this.type = type;
			this.param = param;
			this.scriptTable = scriptTable;
			this.scriptId = scriptId;
			this.scriptIdWithBG = scriptIdWithBG;
			this.mapDataChangeTypes = mapDataChangeTypes;
			this.mapDataChangeParam = mapDataChangeParam;
		}
	}

	private Dictionary<string, TriggerCondition> _triggerCondition = new Dictionary<string, TriggerCondition>();

	private Dictionary<ConditionType, List<string>> _triggerConditionByType = new Dictionary<ConditionType, List<string>>();

	private List<TriggerCondition> _stroyScriptIdList = new List<TriggerCondition>();

	private readonly Dictionary<int, ConditionType> _eventIdConditionTypeDic = new Dictionary<int, ConditionType>();

	private readonly Dictionary<ConditionType, CheckCondition> _checkCallBackDic = new Dictionary<ConditionType, CheckCondition>();

	private List<int> _enterCardIdRecord = new List<int>();

	private BattleStoryDialogCtrl _dialog;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public BattleStoryManager(string battleId)
	{
		if (!BaseBattleScene.inst.FromVideo)
		{
			InitCheckConditionCallBack();
			InitEventIdMapConditionType();
			InitTriggerConditionData(battleId);
			AddListener();
			UndoCtrl.inst.Add(this);
		}
	}

	private void InitTriggerConditionData(string battleId)
	{
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(battleId, LogicCache.DicBattleStoryTriggerConfig);
		for (int i = 0; i < listByKey.Count; i++)
		{
			string[] array = listByKey.get_Item(i).get_Item("param").Split('#');
			string[][] array2 = new string[array.Length][];
			for (int j = 0; j < array.Length; j++)
			{
				string[] array3 = array[j].Split(';');
				string[] array4 = new string[array3.Length];
				for (int k = 0; k < array3.Length; k++)
				{
					array4[k] = array3[k];
				}
				array2[j] = array4;
			}
			string[] array5 = listByKey.get_Item(i).get_Item("type").Split('#');
			string scriptTable = listByKey.get_Item(i).get_Item("script_table");
			string scriptId = listByKey.get_Item(i).get_Item("script_id");
			string scriptIdWithBG = listByKey.get_Item(i).get_Item("script_id_withBG");
			ConditionType[] array6 = new ConditionType[array5.Length];
			for (int l = 0; l < array5.Length; l++)
			{
				array6[l] = (ConditionType)int.Parse(array5[l]);
			}
			string text = listByKey.get_Item(i).get_Item("map_data_change");
			MapDataChangeType[] array7 = null;
			string[] array8 = null;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array9 = text.Split(';');
				array7 = new MapDataChangeType[array9.Length];
				for (int m = 0; m < array9.Length; m++)
				{
					array7[m] = (MapDataChangeType)int.Parse(array9[m]);
				}
				string text2 = listByKey.get_Item(i).get_Item("map_data_change_param");
				if (string.IsNullOrEmpty(text2))
				{
					array7 = null;
					EditorDebug.LogError("t_battle_story_trigger 配置错误,配置map_data_change后必须配置他的参数");
				}
				else
				{
					array8 = text2.Split(';');
					if (array8.Length != array7.Length)
					{
						EditorDebug.LogError("t_battle_story_trigger 配置错误,map_data_change与map_data_change_param长度不匹配");
						array7 = null;
						array8 = null;
					}
				}
			}
			TriggerCondition triggerCondition = new TriggerCondition(i.ToString(), array6, array2, scriptTable, scriptId, scriptIdWithBG, array7, array8);
			_triggerCondition.Add(triggerCondition.id, triggerCondition);
			TriggerConditionAddToTypeDic(triggerCondition);
		}
	}

	private void TriggerConditionAddToTypeDic(TriggerCondition temp)
	{
		for (int i = 0; i < temp.type.Length; i++)
		{
			if (!_triggerConditionByType.ContainsKey(temp.type[i]))
			{
				_triggerConditionByType.Add(temp.type[i], new List<string>());
			}
			_triggerConditionByType.get_Item(temp.type[i]).Add(temp.id);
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
		_eventIdConditionTypeDic.Add(73, ConditionType.BeforeChangeTurn);
	}

	private void OnGetEvent(int eventId, IParam param)
	{
		if (!_eventIdConditionTypeDic.TryGetValue(eventId, out var value))
		{
			Debug.LogError("发现有未初始化的剧情事件id，BattleEventID:" + eventId);
		}
		else
		{
			CheckAndShowStory(value, param);
		}
	}

	private void CheckAndShowStory(ConditionType type, IParam param)
	{
		if (!_triggerConditionByType.TryGetValue(type, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			TriggerCondition triggerCondition = _triggerCondition.get_Item(value.get_Item(i));
			bool flag = true;
			for (int j = 0; j < triggerCondition.type.Length; j++)
			{
				flag = flag && _checkCallBackDic.get_Item(triggerCondition.type[j])(triggerCondition.param[j], param);
			}
			if (flag && !_stroyScriptIdList.Contains(triggerCondition))
			{
				_stroyScriptIdList.Add(triggerCondition);
				break;
			}
		}
	}

	private void InitCheckConditionCallBack()
	{
		_checkCallBackDic.Add(ConditionType.Round, Check_ConditionType_Round);
		_checkCallBackDic.Add(ConditionType.RoleHP, Check_ConditionType_RoleHP);
		_checkCallBackDic.Add(ConditionType.Armor, Check_ConditionType_Armor);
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
		_checkCallBackDic.Add(ConditionType.BeforeChangeTurn, Check_ConditionType_BeforeTurnChange);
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

	private bool Check_ConditionType_BeforeTurnChange(string[] param, IParam battleParam)
	{
		int num = int.Parse(param[0]);
		int num2 = int.Parse(param[1]);
		int corpsIndex = RoundManager.inst.GetNextFaction().corpsIndex;
		if (num > 0 && !RoundManager.inst.hasReset)
		{
			return num == RoundManager.inst.CurRound && num2 == corpsIndex;
		}
		if (num < 0 && RoundManager.inst.hasReset)
		{
			return -num == RoundManager.inst.CurRound && num2 == corpsIndex;
		}
		return false;
	}

	private bool Check_ConditionType_RoleHP(string[] param, IParam battleParam)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = battleParam as UnitHpAndArmorChangeEvtParam;
		BaseUnitModel unitModel = MapCtrl.inst.GetUnitModel(unitHpAndArmorChangeEvtParam.DynamicId);
		if (unitModel != null && unitModel.cardId == int.Parse(param[0]))
		{
			return float.Parse(param[1]) >= (float)unitHpAndArmorChangeEvtParam.NewHp / (float)(int)unitModel.MaxHp * 100f;
		}
		return false;
	}

	private bool Check_ConditionType_Armor(string[] param, IParam battleParam)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = battleParam as UnitHpAndArmorChangeEvtParam;
		BaseUnitModel unitModel = MapCtrl.inst.GetUnitModel(unitHpAndArmorChangeEvtParam.DynamicId);
		if (unitModel != null && unitModel.cardId == int.Parse(param[0]))
		{
			return float.Parse(param[1]) >= (float)unitHpAndArmorChangeEvtParam.NewArmor / (float)(int)unitModel.MaxArmor * 100f;
		}
		return false;
	}

	private bool Check_ConditionType_ReachGrid(string[] param, IParam battleParam)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = battleParam as BattleReachGridEvtParam;
		BaseUnitModel unitModel = MapCtrl.inst.GetUnitModel(battleReachGridEvtParam.dynamicId);
		if (unitModel != null && unitModel.cardId == int.Parse(param[0]))
		{
			GridVector gridVector = GridVector.FromString(param[1]);
			return battleReachGridEvtParam.grids.ContainsGridVector(gridVector);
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

	public void OnDestroy()
	{
		if (!BaseBattleScene.inst.FromVideo)
		{
			RemoveListener();
			if (_dialog != null)
			{
				_dialog.DestroySelf();
			}
		}
	}

	public void TriggerRoundEvent(int eventId, IParam param, CallBackVoid finishCallBack)
	{
		ConditionType type = ConditionType.Round;
		CheckAndShowStory(type, param);
		TriggerEvents(finishCallBack);
	}

	public void TriggerRoundEndEvent(int eventId, IParam param, CallBackVoid finishCallBack)
	{
		ConditionType type = ConditionType.RoundEnd;
		CheckAndShowStory(type, param);
		TriggerEvents(finishCallBack);
	}

	public void TriggerStoryEvent(int eventId, IParam param, CallBackVoid finishCallBack)
	{
		CheckAndShowStory((ConditionType)eventId, param);
		TriggerEvents(finishCallBack);
	}

	public void TriggerEvents(CallBackVoid callback)
	{
		if (_stroyScriptIdList.Count == 0)
		{
			callback?.Invoke();
			return;
		}
		OnMapDataChange();
		string scriptTable = _stroyScriptIdList.get_Item(0).scriptTable;
		string scriptId = _stroyScriptIdList.get_Item(0).scriptId;
		if (!string.IsNullOrEmpty(scriptId))
		{
			_dialog = BattleStoryDialogCtrl.Show(scriptId, callback);
		}
		else
		{
			scriptId = _stroyScriptIdList.get_Item(0).scriptIdWithBG;
			MapData mapData = MapCtrl.inst.mapData;
			StoryManager.Inst.ShowStoryDialog(scriptTable, scriptId, mapData.storyLineID, 2, mapData.mapName, mapData.id, () =>
			{
				callback?.Invoke();
			});
		}
		ClearCondition(_stroyScriptIdList.get_Item(0));
	}

	private void OnMapDataChange()
	{
		MapDataChangeType[] mapDataChangeTypes = _stroyScriptIdList.get_Item(0).mapDataChangeTypes;
		string[] mapDataChangeParam = _stroyScriptIdList.get_Item(0).mapDataChangeParam;
		if (mapDataChangeTypes == null)
		{
			return;
		}
		for (int i = 0; i < mapDataChangeTypes.Length; i++)
		{
			if (mapDataChangeTypes[i] == MapDataChangeType.MaxRound)
			{
				RoundManager.inst.ModifyMaxRound(int.Parse(mapDataChangeParam[i]));
				RoundManager.inst.ResetCurRound();
				BattleUI.inst.UpdataMaxRound();
			}
			else if (mapDataChangeTypes[i] == MapDataChangeType.MapDataDesc)
			{
				BattleUI.inst.ConditionDesc.text = mapDataChangeParam[i];
				BattleUI.inst.ConditionBG.sizeDelta = new Vector2(BattleUI.inst.ConditionDesc.preferredWidth + 41f, BattleUI.inst.ConditionBG.sizeDelta.y);
			}
		}
	}

	private void ClearCondition(TriggerCondition condition)
	{
		for (int i = 0; i < condition.type.Length; i++)
		{
			_triggerConditionByType.get_Item(condition.type[i]).Remove(condition.id);
		}
		_triggerCondition.Remove(condition.id);
		_stroyScriptIdList.RemoveAt(0);
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			return;
		}
		Dictionary<string, TriggerCondition> dictionary2 = dictionary.get_Item("triggerConditionCopy") as Dictionary<string, TriggerCondition>;
		_triggerCondition.Clear();
		foreach (KeyValuePair<string, TriggerCondition> item in dictionary2)
		{
			_triggerCondition.Add(item.Key, item.Value);
		}
		Dictionary<ConditionType, List<string>> dictionary3 = dictionary.get_Item("triggerConditionByTypeCopy") as Dictionary<ConditionType, List<string>>;
		_triggerConditionByType.Clear();
		foreach (KeyValuePair<ConditionType, List<string>> item2 in dictionary3)
		{
			_triggerConditionByType.Add(item2.Key, new List<string>(item2.Value));
		}
	}

	public void Record()
	{
		Dictionary<string, TriggerCondition> dictionary = new Dictionary<string, TriggerCondition>();
		foreach (KeyValuePair<string, TriggerCondition> item in _triggerCondition)
		{
			dictionary.Add(item.Key, item.Value);
		}
		Dictionary<ConditionType, List<string>> dictionary2 = new Dictionary<ConditionType, List<string>>();
		foreach (KeyValuePair<ConditionType, List<string>> item2 in _triggerConditionByType)
		{
			List<string> list = new List<string>();
			list.AddRange(item2.Value);
			dictionary2.Add(item2.Key, list);
		}
		Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
		dictionary3.Add("triggerConditionCopy", dictionary);
		dictionary3.Add("triggerConditionByTypeCopy", dictionary2);
		Dictionary<string, object> data = dictionary3;
		_record.Record(data);
	}
}
