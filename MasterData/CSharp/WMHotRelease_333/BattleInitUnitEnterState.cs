public class BattleInitUnitEnterState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		MapData mapData = MapCtrl.inst.mapData;
		BattleTittleShowCtrl battleTittleShowCtrl = BattleTittleShowCtrl.Show(BaseBattleScene.inst.transform, mapData);
		float totalTime = battleTittleShowCtrl.GetTotalTime();
		float num = 0f;
		if (HotQualitySetting.CurQualityLevel == QualityLevel.Low)
		{
			num = totalTime;
		}
		else
		{
			MapDisplayAnimCtrl.inst.ScanInReady(totalTime);
			num = 2f + totalTime;
		}
		WMTimer.Delay(num, () =>
		{
			if (FormationCtrl.inst != null && mapData.battleMode != BattleMode.AddUnit)
			{
				SelectGridManager.inst.ShowFormationGrids(FormationCtrl.inst.formationGrids);
			}
			WMTimer.Delay(0.5f, () =>
			{
				if (BaseBattleScene.inst != null)
				{
					new UnitDisplayAnimCtrl().Show(() =>
					{
						End();
					});
				}
				else
				{
					End();
				}
			});
		});
	}

	public override void End()
	{
		OnUnitDisplayFinishParam onUnitDisplayFinishParam = new OnUnitDisplayFinishParam();
		PerformData performData = new PerformData();
		onUnitDisplayFinishParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(30, onUnitDisplayFinishParam);
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
	}
}
