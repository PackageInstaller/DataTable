using System.Collections.Generic;

public class SkillDX66_ImmnueSnowstormBuff : BaseSkillStatus
{
	private StatusData _snowBlockBuff;

	private BaseUnitCtrl _block;

	public SkillDX66_ImmnueSnowstormBuff(MapGridItemCtrl gridTarget)
	{
		StatusId = 10066;
		GridTarget = gridTarget;
		InitEventListenerInfo(100, OnBlockBelongChanged, this);
		_block = GridTarget.block;
		_snowBlockBuff = new StatusData();
		_snowBlockBuff.Id = 258;
		_snowBlockBuff.TargetIsSelf = true;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 100);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 100);
	}

	public void OnBlockBelongChanged(int id, IParam param)
	{
		UnitForcesChangedParam unitForcesChangedParam = param as UnitForcesChangedParam;
		List<BaseUnitCtrl> modifiedUnits = unitForcesChangedParam.modifiedUnits;
		if (!modifiedUnits.Contains(_block))
		{
			return;
		}
		if (unitForcesChangedParam.lastUnitForces != UnitForces.None)
		{
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(unitForcesChangedParam.lastUnitForces, exceptBlock: true);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
				if (baseUnitCtrl.BuffContainer.CheckHadBuff(257))
				{
					RawRemoveBuffCommand.CreateAndExcute(unitForcesChangedParam.PerformData, baseUnitCtrl, null, 257);
				}
			}
		}
		if (unitForcesChangedParam.curUnitForces == UnitForces.None)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByType2 = UnitManager.Inst.GetAllAliveUnitByType(unitForcesChangedParam.curUnitForces, exceptBlock: true);
		for (int j = 0; j < allAliveUnitByType2.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl2 = allAliveUnitByType2.get_Item(j);
			List<BaseSkillStatus> byTag = baseUnitCtrl2.BuffContainer.GetByTag(BuffTag.Cold_BuffTag);
			for (int k = 0; k < byTag.Count; k++)
			{
				RawRemoveBuffCommand.CreateAndExcute(unitForcesChangedParam.PerformData, baseUnitCtrl2, null, byTag.get_Item(k).StatusId);
			}
			RawAddBuffCommand.CreateAndExcute(unitForcesChangedParam.PerformData, null, baseUnitCtrl2, _snowBlockBuff);
		}
	}
}
