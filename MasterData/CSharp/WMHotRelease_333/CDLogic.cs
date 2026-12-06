using UnityEngine;

public class CDLogic : BaseSkillLogic
{
	private int _maxCD = 1;

	private int _cd;

	private string _cdReduceType = "0";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_maxCD = int.Parse(data.SkillParamDic.get_Item("cd").ToString());
		_cdReduceType = data.SkillParamDic.get_Item("cd_reduce_type").ToString();
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (_cdReduceType == "0")
		{
			BattleEventSystem.Inst.AddEventListener(88, OnBeforeChangeRound, this);
		}
		else
		{
			BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
		}
		return PerformData.NextPerform[0];
	}

	public int GetCurrentCD()
	{
		return _cd;
	}

	public void CDTrigger()
	{
		_cd = _maxCD;
	}

	public void CDReady()
	{
		_cd = 0;
	}

	public void ReduceCD()
	{
		if (_cd == 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("_cd已经为0了还在扣CD，技能：" + PerformData.SkillId);
			}
		}
		else
		{
			_cd--;
		}
	}

	public void AddCD()
	{
		if (_cd < _maxCD)
		{
			_cd++;
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _unit.model.dynamicId && _cd > 0)
		{
			CDRefreshData battleData = BattleDataPool.Inst.GetBattleData<CDRefreshData>();
			battleData.Init(_unit, PerformData.SkillId, PerformData.Id, "0", "1");
			battleData.PreExcute();
			battleUnitActEndEvtParam.PerformData.AppendPerform(battleData);
		}
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		if (_cd > 0)
		{
			CDRefreshData battleData = BattleDataPool.Inst.GetBattleData<CDRefreshData>();
			battleData.Init(_unit, PerformData.SkillId, PerformData.Id, "0", "1");
			battleData.PreExcute();
			beforeChangeRoundParam.PerformData.AppendPerform(battleData);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_maxCD = 1;
		_cd = 0;
		if (_cdReduceType == "0")
		{
			BattleEventSystem.Inst.RemoveEventListener(88, OnBeforeChangeRound, this);
		}
		else
		{
			BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
		}
	}
}
