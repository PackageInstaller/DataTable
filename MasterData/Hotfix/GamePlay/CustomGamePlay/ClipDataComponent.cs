using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
[ComponentId(0)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class ClipDataComponent : BaseComponent
{
	public delegate void OnAmmoCountChangedDelegate(ushort oldAmmoCount, ushort newAmmoCount);

	[DontSerialize]
	private ClipDataComponent_FirstAmmoCount_OnRepNotify _OnRep_FirstAmmoCount;

	[ValueChangeNotify]
	public ushort FirstAmmoCount;

	public ushort FirstCarriedAmmoCount;

	public ushort FirstMaxCarriedAmmoCount;

	[DontSerialize]
	public uint FireIndex_V2;

	[DontSerialize]
	public OnAmmoCountChangedDelegate OnAmmoCountChanged;

	public ClipDataComponent_FirstAmmoCount_OnRepNotify OnRep_FirstAmmoCount
	{
		get
		{
			if (_OnRep_FirstAmmoCount == null)
			{
				_OnRep_FirstAmmoCount = new ClipDataComponent_FirstAmmoCount_OnRepNotify();
			}
			return _OnRep_FirstAmmoCount;
		}
	}

	public bool Has_OnRep_FirstAmmoCount => _OnRep_FirstAmmoCount != null;

	public void SetAndSimulateOnRepFirstAmmoCount(World world, ushort newValue)
	{
		OnRep_FirstAmmoCount.SaveOldValueParam(FirstAmmoCount);
		OnRep_FirstAmmoCount.SaveNewValueParam(newValue);
		FirstAmmoCount = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_FirstAmmoCount);
	}

	protected override void OnPartialReset()
	{
		_OnRep_FirstAmmoCount?.Reset();
	}

	public override void OnReset()
	{
		FirstAmmoCount = 0;
		FirstCarriedAmmoCount = 0;
		FirstMaxCarriedAmmoCount = 0;
		FireIndex_V2 = 0u;
		OnAmmoCountChanged = null;
	}

	public ushort GetAmmoCount(FireMode fireMode)
	{
		ushort result = 0;
		if (fireMode == FireMode.First)
		{
			result = FirstAmmoCount;
		}
		return result;
	}

	public ushort GetCurrentCarriedAmmoCount(FireMode fireMode)
	{
		ushort result = 0;
		if (fireMode == FireMode.First)
		{
			result = FirstCarriedAmmoCount;
		}
		return result;
	}

	public ushort GetMaxCarriedAmmoCount(FireMode fireMode)
	{
		ushort result = 0;
		if (fireMode == FireMode.First)
		{
			result = FirstMaxCarriedAmmoCount;
		}
		return result;
	}

	public void SetAmmoCount(FireMode fireMode, ushort num)
	{
		if (fireMode == FireMode.First)
		{
			ushort firstAmmoCount = FirstAmmoCount;
			FirstAmmoCount = num;
			TriggerOnAmmoCountChangedListener(firstAmmoCount, FirstAmmoCount);
		}
	}

	private void TriggerOnAmmoCountChangedListener(ushort oldAmmoCount, ushort newAmmoCount)
	{
		if (OnAmmoCountChanged != null)
		{
			OnAmmoCountChanged(oldAmmoCount, newAmmoCount);
		}
	}

	public ushort TryAddAmmoCount(FireMode fireMode, short num)
	{
		ushort result = 0;
		if (fireMode == FireMode.First)
		{
			result = (ushort)((FirstAmmoCount + num >= 0) ? ((ushort)(FirstAmmoCount + num)) : 0);
		}
		return result;
	}

	public void SetCurrentCarriedAmmoCount(FireMode fireMode, ushort num)
	{
		if (fireMode == FireMode.First)
		{
			FirstCarriedAmmoCount = num;
		}
	}

	public void SetMaxCarriedAmmoCount(FireMode fireMode, ushort num)
	{
		if (fireMode == FireMode.First)
		{
			FirstMaxCarriedAmmoCount = num;
		}
	}
}
