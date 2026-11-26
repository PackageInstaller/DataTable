using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeDragonInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dragonId;

	private bool? __pbn__isActive;

	private uint? __pbn__activeLevel;

	[ProtoMember(1, Name = "dragon_id")]
	public uint dragonId
	{
		get
		{
			return __pbn__dragonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dragonId = value;
		}
	}

	[ProtoMember(2, Name = "is_active")]
	public bool isActive
	{
		get
		{
			return __pbn__isActive == true;
		}
		set
		{
			__pbn__isActive = value;
		}
	}

	[ProtoMember(3, Name = "active_level")]
	public uint activeLevel
	{
		get
		{
			return __pbn__activeLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__activeLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDragonId(uint dragonId)
	{
		if (!ProtoPoolBase.CheckDefault(dragonId))
		{
			this.dragonId = dragonId;
		}
	}

	public bool ShouldSerializeDragonId()
	{
		return __pbn__dragonId.HasValue;
	}

	public void ResetDragonId()
	{
		__pbn__dragonId = null;
	}

	public void SetIsActive(bool isActive)
	{
		if (!ProtoPoolBase.CheckDefault(isActive))
		{
			this.isActive = isActive;
		}
	}

	public bool ShouldSerializeIsActive()
	{
		return __pbn__isActive.HasValue;
	}

	public void ResetIsActive()
	{
		__pbn__isActive = null;
	}

	public void SetActiveLevel(uint activeLevel)
	{
		if (!ProtoPoolBase.CheckDefault(activeLevel))
		{
			this.activeLevel = activeLevel;
		}
	}

	public bool ShouldSerializeActiveLevel()
	{
		return __pbn__activeLevel.HasValue;
	}

	public void ResetActiveLevel()
	{
		__pbn__activeLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDragonId();
		ResetIsActive();
		ResetActiveLevel();
	}
}
