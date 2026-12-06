public class AddBuffLogic : BaseSkillLogic
{
	private bool _isDamageAppendBuff;

	private float _delayShowBuffEff;

	private StatusData _statusData;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("is_damage_append_buff"))
		{
			_isDamageAppendBuff = data.SkillParamDic.get_Item("is_damage_append_buff").ToString() == "1";
		}
		_statusData = new StatusData(data.SkillParamDic);
	}

	public override void Clear()
	{
		base.Clear();
		_isDamageAppendBuff = false;
		_delayShowBuffEff = 0f;
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (_isDamageAppendBuff)
		{
			DamageAppendBuff(data, inputData);
		}
		else
		{
			AddBuffToUnit(data, inputData);
		}
		return PerformData.NextPerform[0];
	}

	private void AddBuffToUnit(PerformData data, NodeInputData inputData)
	{
		if (_statusData.TargetIsSelf)
		{
			RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, _statusData);
		}
		else if (inputData.Target != null)
		{
			BaseUnitCtrl target = inputData.Target;
			if (!target.model.IsDead)
			{
				RawAddBuffCommand.CreateAndExcute(data, _unit, target, _statusData);
			}
			else if (_statusData.IsTargetGrid)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(target.model.pos);
				RawAddBuffCommand.CreateAndExcute(data, _unit, byPos, _statusData);
			}
		}
		else if (inputData.Targets.Count != 0)
		{
			for (int i = 0; i < inputData.Targets.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = inputData.Targets.get_Item(i);
				if (!baseUnitCtrl.model.IsDead)
				{
					RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, _statusData);
				}
			}
		}
		else if (inputData.GridTargets.Count != 0)
		{
			for (int j = 0; j < inputData.GridTargets.Count; j++)
			{
				MapGridItemCtrl target2 = inputData.GridTargets.get_Item(j);
				RawAddBuffCommand.CreateAndExcute(data, _unit, target2, _statusData);
			}
		}
		else
		{
			RawAddBuffCommand.CreateAndExcute(data, _unit, inputData.GridTarget, _statusData);
		}
	}

	private void DamageAppendBuff(PerformData data, NodeInputData inputData)
	{
		if (inputData.Target != null)
		{
			if (inputData.Attacker != null)
			{
				PreviewUnit previewUnit = data.PreviewUnits.get_Item(inputData.Attacker.model.dynamicId);
				previewUnit.DamageAppendBuff.Add(_statusData);
			}
			else if (inputData.GridAttacker != null)
			{
				PreviewUnit previewUnit2 = data.PreviewUnits.get_Item(-1);
				previewUnit2.DamageAppendBuff.Add(_statusData);
			}
		}
	}

	public override void Pause(PerformData performData)
	{
		base.Pause(performData);
		if (_statusData.TargetIsSelf && _statusData.Duration == -1)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _statusData.Id);
		}
	}

	public override void Continue(PerformData performData)
	{
		base.Continue(performData);
		if (_statusData.TargetIsSelf && _statusData.Duration == -1)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _statusData);
		}
	}
}
