using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BattleSubstituteCtrl
{
	private class UnitRestRoundRecord
	{
		public int cardId;

		public int restRound;
	}

	private bool _openSubsitute;

	private int _leftCount;

	private bool _hasSubstitute;

	private bool _readySub;

	private List<BaseUnitCtrl> _canReplaceUnits = new List<BaseUnitCtrl>();

	private Dictionary<int, UnitRestRoundRecord> _restRecord = new Dictionary<int, UnitRestRoundRecord>();

	private BattleUnitIconCtrl _currentIcon;

	public bool readySub
	{
		[CompilerGenerated]
		get
		{
			return _readySub;
		}
	}

	public static BattleSubstituteCtrl Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.battleSubstituteCtrl;
		}
	}

	public bool IsEnable
	{
		[CompilerGenerated]
		get
		{
			return _openSubsitute;
		}
	}

	public BattleSubstituteCtrl()
	{
		_openSubsitute = MapGridLayout.inst.gridData.openChangeUnit;
		if (_openSubsitute)
		{
			_leftCount = MapGridLayout.inst.gridData.changeUnitCount;
			BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
			BattleEventSystem.Inst.AddEventListener(35, OnClickUnit, this);
		}
	}

	public void DestroySelf()
	{
		if (_openSubsitute)
		{
			BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
			BattleEventSystem.Inst.RemoveEventListener(35, OnClickUnit, this);
		}
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		_hasSubstitute = false;
		foreach (KeyValuePair<int, UnitRestRoundRecord> item in _restRecord)
		{
			item.Value.restRound++;
			if (item.Value.restRound > 1)
			{
				BattleUnitIconCtrl iconCtrlByCardId = BattleUnitIcons.inst.GetIconCtrlByCardId(item.Key);
				if (iconCtrlByCardId != null && iconCtrlByCardId.CurrentState == BattleUnitIcons.UnitIconState.Rest)
				{
					iconCtrlByCardId.SetIconState(BattleUnitIcons.UnitIconState.Substitude);
				}
			}
		}
	}

	private void OnClickUnit(int id, IParam param)
	{
		if (!_readySub)
		{
			return;
		}
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (battleClickUnitEventParam.clickGrid)
		{
			SubFinish();
			return;
		}
		GridVector clickGridPos = battleClickUnitEventParam.clickGridPos;
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(clickGridPos);
		if (byPos == null)
		{
			SubFinish();
			return;
		}
		if (!byPos.hasUnit)
		{
			SubFinish();
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
		if (!CanSubstituteSuccess(unitCtrl))
		{
			SubFinish();
			return;
		}
		battleClickUnitEventParam.clickToReplaceUnit = true;
		ReplaceUnit(unitCtrl);
	}

	public void ReplaceUnit(BaseUnitCtrl replaceUnit)
	{
		_hasSubstitute = true;
		GridVector pos = replaceUnit.model.pos;
		FaceTo faceTo = replaceUnit.model.faceTo;
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		replaceUnit.BuffContainer.OnDead(battleData, replaceUnit, null);
		replaceUnit.skillCtrl.OnDead(battleData);
		_restRecord.set_Item(replaceUnit.model.cardId, new UnitRestRoundRecord());
		UnitSubstituteOutData battleData2 = BattleDataPool.Inst.GetBattleData<UnitSubstituteOutData>();
		battleData2.Init(replaceUnit);
		battleData2.PreExcute();
		battleData.AppendPerform(battleData2);
		RawSummonBySubstituteCommand.CreateAndExcute(battleData, _currentIcon.cardBaseModel, pos, faceTo);
		IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
		for (int i = 0; i < performList.Count; i++)
		{
			BattlePerformData battlePerformData = performList.get_Item(i);
			battlePerformData.OnPerform();
		}
		battleData.Clear();
		BattleDataPool.Inst.ClearBattleData(battleData);
		SubFinish();
	}

	public bool CanSubstitutePreCheck(BattleUnitIconCtrl icon)
	{
		if (!_openSubsitute)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key1780"));
			return false;
		}
		if (_leftCount == 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key1620"));
			return false;
		}
		if (_hasSubstitute)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key1621"));
			return false;
		}
		if (!RoundManager.inst.CurCorpsTurn.CanOperate)
		{
			return false;
		}
		int cardId = icon.cardBaseModel.CardId;
		if (_restRecord.ContainsKey(cardId) && _restRecord.get_Item(cardId).restRound <= 1)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key1622"));
			return false;
		}
		_currentIcon = icon;
		return true;
	}

	public bool CanSubstituteSuccess(BaseUnitCtrl replaceUnit)
	{
		if (replaceUnit == null)
		{
			return false;
		}
		if (!_canReplaceUnits.Contains(replaceUnit))
		{
			return false;
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(replaceUnit.model.pos);
		return !byPos.data.IsCannotStay(_currentIcon.cardBaseModel.ArmyTypes, UnitForcesManager.Inst.playerUnitForces, canWalkOnTheSea: false);
	}

	public void ReadySubstitute()
	{
		_readySub = true;
		RefreshCanReplaceUnits();
		DarkMap();
	}

	private void RefreshCanReplaceUnits()
	{
		_canReplaceUnits.Clear();
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(UnitForcesManager.Inst.playerForcesData.forces);
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allUnitByType.get_Item(i);
			if (!baseUnitCtrl.UnitAI.AlreadyActed && !baseUnitCtrl.model.isFromMap && !baseUnitCtrl.model.IsSummoned && !baseUnitCtrl.model.isMapConfigCard && !IsManned(baseUnitCtrl))
			{
				_canReplaceUnits.Add(baseUnitCtrl);
			}
		}
	}

	public bool IsManned(BaseUnitCtrl unit)
	{
		if (unit.model.CommandSkill != null && unit.model.CommandSkill.ID == 20122)
		{
			return true;
		}
		return false;
	}

	private void DarkMap()
	{
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		int count = gridsByAreaId.Count;
		for (int i = 0; i < count; i++)
		{
			MapGridItemCtrl mapGridItemCtrl = gridsByAreaId.get_Item(i);
			BattleMask.inst.PrepareDark(mapGridItemCtrl);
			if (mapGridItemCtrl.block != null)
			{
				BattleMask.inst.PrepareDark(mapGridItemCtrl.block.view);
			}
		}
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true);
		for (int j = 0; j < allAliveUnitCtrls.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitCtrls.get_Item(j);
			if (!_canReplaceUnits.Contains(baseUnitCtrl))
			{
				BattleMask.inst.PrepareDark(baseUnitCtrl.view);
			}
		}
		BattleMask.inst.Bake();
	}

	public void SubFinish()
	{
		_currentIcon = null;
		if (_readySub)
		{
			_readySub = false;
			BattleMask.inst.Revert();
		}
	}
}
