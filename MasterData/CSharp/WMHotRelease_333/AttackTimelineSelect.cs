public class AttackTimelineSelect
{
	private BaseUnitCtrl _unit;

	private BaseUnitModel _model;

	public AttackTimelineSelect(BaseUnitCtrl unit)
	{
		_unit = unit;
		_model = _unit.model;
	}

	public string GetAttackTimelineNameByTarget(BaseUnitCtrl target, bool attackBack)
	{
		if (GameCtrl.IsTestModel())
		{
			string attackSelectTimeline = BattleUI.inst.battleDebugUI.GetAttackSelectTimeline(_unit.model.ModelName);
			if (!string.IsNullOrEmpty(attackSelectTimeline))
			{
				return attackSelectTimeline;
			}
		}
		if (_unit.view.IsInWarinningFieldState())
		{
			if (_unit.model.ArmySoldier == ArmySoldier.LandAntiAirGun && !target.model.ArmyTypes.Contains(ArmyType.Air))
			{
				return GetAttackTimelineName(target, attackBack);
			}
			if (_unit.view.IsInWarning01())
			{
				return "SkillAppend_1b";
			}
			if (_unit.view.IsInWarning02())
			{
				return "SkillAppend_2b";
			}
			if (target.model.ArmyTypes.Contains(ArmyType.Air))
			{
				return "Warn_airattack";
			}
			return "Warn_groundattack";
		}
		return GetAttackTimelineName(target, attackBack);
	}

	private string GetAttackTimelineName(BaseUnitCtrl target, bool attackBack)
	{
		bool flag = target.model.ArmyTypes.Contains(ArmyType.Air);
		string empty = string.Empty;
		if (attackBack)
		{
			empty = ((!flag) ? _model.attackBackToLandTimeline : _model.attackBackToAirTimeline);
		}
		else
		{
			empty = ((!flag) ? _model.attackToLandTimeline : _model.attackToAirTimeline);
		}
		if (string.IsNullOrEmpty(empty))
		{
			if (_unit.UnitAI is ISPGMode iSPGMode)
			{
				if (iSPGMode != null && iSPGMode.GetSPGMode() != SelfPropelledArtilleryMode.Move)
				{
					empty = ((!flag) ? "Attack_1_erect" : "Attack_2_erect");
				}
				else
				{
					empty = ((!flag) ? "Attack_1" : "Attack_2");
				}
			}
			else if (_unit.model.ArmySoldier != ArmySoldier.AirBomber)
			{
				empty = ((!flag) ? "Attack_1" : "Attack_2");
			}
			else
			{
				empty = ((!attackBack) ? "Attack_1" : "AttackPassive_1");
			}
		}
		return empty;
	}
}
