using GameLogic.Data;

namespace GameLogic.GameModules.MessageModule;

public struct CompSuitGroupData : IDynamicData
{
	public int ownCount;

	public int activeEffect;

	public bool all;

	private GameData_EquipSuitGroup _group;

	public int ID
	{
		get
		{
			if (!all && _group != null)
			{
				return _group.ID;
			}
			return 0;
		}
	}

	public GameData_EquipSuitGroup Group => _group;

	public CompSuitGroupData(GameData_EquipSuitGroup group, int activeEffect, int ownCount)
	{
		_group = group;
		this.ownCount = ownCount;
		this.activeEffect = activeEffect;
		all = false;
	}

	public CompSuitGroupData(int ownCount)
	{
		_group = null;
		activeEffect = 0;
		this.ownCount = ownCount;
		all = true;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.SuitGroup;
	}

	public bool Valid()
	{
		if (!all)
		{
			return _group != null;
		}
		return true;
	}

	public void Dispose()
	{
		_group = null;
		ownCount = 0;
		activeEffect = 0;
		all = false;
	}
}
