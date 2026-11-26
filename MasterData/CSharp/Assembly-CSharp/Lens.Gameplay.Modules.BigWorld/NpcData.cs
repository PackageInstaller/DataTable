using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class NpcData : WorldEntityData
{
	public WorldProperty worldProperty { get; private set; }

	public TDWorldSpawner spwanerData { get; private set; }

	public string specialIdleAnim { get; private set; }

	public bool hasReachedSTPPos { get; private set; }

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void SetSpawnerId(int _spawnerId)
	{
		base.SetSpawnerId(_spawnerId);
		TDWorldSpawner value = (spwanerData = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(_spawnerId));
		if (null == value || value.property == 0)
		{
			if (worldProperty != null)
			{
				worldProperty = null;
			}
			return;
		}
		TDWorldObjProperty data2 = TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetData(value.property);
		if (null == data2)
		{
			if (worldProperty != null)
			{
				worldProperty = null;
			}
			return;
		}
		if (worldProperty == null)
		{
			worldProperty = new WorldProperty();
		}
		data2.InitPropertyBoard(worldProperty);
		if (worldProperty.GetIntProperty("characterState") == 1)
		{
			characterControlProperty.applyGravity = false;
		}
	}

	public virtual string GetModePath()
	{
		return unitConfig.GetModelPath();
	}

	public void SetSpecialIdleAnim(string animName)
	{
		specialIdleAnim = animName;
	}

	public void SetReachedSTPPos(bool isReached)
	{
		hasReachedSTPPos = isReached;
	}
}
