using System.Collections.Generic;

public class SkillDX51_BattleFinishBuff : BaseSkillStatus
{
	private List<int> _cardIds = new List<int>();

	private UnitForces _unitForces = UnitForces.Forces1;

	private bool _isVectory = true;

	public SkillDX51_BattleFinishBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10051;
		GridTarget = gridTarget;
		InitParamInfo(param);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	private void InitParamInfo(string param)
	{
		string[] array = param.Split(';');
		_isVectory = array[0] == "0";
		string[] array2 = array[1].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			_cardIds.Add(int.Parse(array2[i]));
		}
		if (array.Length > 2)
		{
			try
			{
				_unitForces = (UnitForces)int.Parse(array[2]);
			}
			catch
			{
				_unitForces = UnitForces.None;
			}
			if (_unitForces == UnitForces.None)
			{
				_unitForces = UnitForces.Forces1;
			}
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public override void Destroy()
	{
		base.Destroy();
		_cardIds.Clear();
		_unitForces = UnitForces.Forces1;
		_isVectory = true;
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.toPos != GridTarget.gridPos || !GridTarget.hasUnit)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < GridTarget.unitSign.Count; i++)
		{
			BaseUnitModel baseUnitModel = GridTarget.unitSign.get_Item(i);
			if (baseUnitModel.unitForce == _unitForces && (_cardIds.Contains(0) || _cardIds.Contains(baseUnitModel.cardId)))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			DX51PerformData battleData = BattleDataPool.Inst.GetBattleData<DX51PerformData>();
			battleData.Init(GridTarget, _isVectory);
			battleData.PreExcute();
			battleReachGridEvtParam.PerformData.AppendPerform(battleData);
		}
	}
}
