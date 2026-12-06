public class BuffHaloData : BattlePerformData
{
	private int _componentId = -1;

	private int _dynamicId = -1;

	private bool _isEnter = true;

	public void Init(int componentId, int dynamicId, bool isEnter)
	{
		_componentId = componentId;
		_dynamicId = dynamicId;
		_isEnter = isEnter;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		BuffHalo componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<BuffHalo>(_componentId);
		if (_isEnter)
		{
			componentInUseById.UnitEnter(_dynamicId);
		}
		else
		{
			componentInUseById.UnitLeave(_dynamicId);
		}
	}

	public override void Undo()
	{
		base.Undo();
		BuffHalo componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<BuffHalo>(_componentId);
		if (_isEnter)
		{
			componentInUseById.UnitLeave(_dynamicId);
		}
		else
		{
			componentInUseById.UnitEnter(_dynamicId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_componentId = -1;
		_dynamicId = -1;
		_isEnter = true;
	}

	public static void UnitEnter(int haloId, PerformData data, int dynamicId)
	{
		BuffHaloData battleData = BattleDataPool.Inst.GetBattleData<BuffHaloData>();
		battleData.Init(haloId, dynamicId, isEnter: true);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	public static void UnitLeave(int haloId, PerformData data, int dynamicId)
	{
		BuffHaloData battleData = BattleDataPool.Inst.GetBattleData<BuffHaloData>();
		battleData.Init(haloId, dynamicId, isEnter: false);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}
}
