using System.Collections.Generic;

public class NPCRescue_NPCRetreatPointBuff : BaseSkillStatus
{
	private List<int> _canRetreatCorps;

	private int _winPoint;

	private BlockUnitView _blockView;

	public NPCRescue_NPCRetreatPointBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10042;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		string[] array2 = array[0].Split('#');
		_canRetreatCorps = new List<int>();
		for (int i = 0; i < array2.Length; i++)
		{
			_canRetreatCorps.Add(int.Parse(array2[i]));
		}
		if (array.Length > 1)
		{
			_winPoint = int.Parse(array[1]);
		}
		InitEventListenerInfo(116, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 116);
		BlockUnitCtrl block = GridTarget.block;
		if (block != null)
		{
			_blockView = block.blockView;
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 116);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		GridEffectTriggerParam gridEffectTriggerParam = param as GridEffectTriggerParam;
		BaseUnitCtrl unit = gridEffectTriggerParam.unit;
		if (GridTarget.IsOccupyByUnit(unit) && (_canRetreatCorps.Contains(-1) || _canRetreatCorps.Contains(unit.model.unitForcesData.corpsIndex)))
		{
			RawUnitRetreatCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, unit, _winPoint);
		}
	}
}
