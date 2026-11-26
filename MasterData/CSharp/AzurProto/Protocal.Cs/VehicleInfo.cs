using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class VehicleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private uint? __pbn__confId;

	private uint? __pbn__roulettePos;

	private uint? __pbn__speed;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "conf_id")]
	public uint confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	[ProtoMember(3, Name = "roulette_pos")]
	public uint roulettePos
	{
		get
		{
			return __pbn__roulettePos.GetValueOrDefault();
		}
		set
		{
			__pbn__roulettePos = value;
		}
	}

	[ProtoMember(4, Name = "speed")]
	public uint speed
	{
		get
		{
			return __pbn__speed.GetValueOrDefault();
		}
		set
		{
			__pbn__speed = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetConfId(uint confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public void SetRoulettePos(uint roulettePos)
	{
		if (!ProtoPoolBase.CheckDefault(roulettePos))
		{
			this.roulettePos = roulettePos;
		}
	}

	public bool ShouldSerializeRoulettePos()
	{
		return __pbn__roulettePos.HasValue;
	}

	public void ResetRoulettePos()
	{
		__pbn__roulettePos = null;
	}

	public void SetSpeed(uint speed)
	{
		if (!ProtoPoolBase.CheckDefault(speed))
		{
			this.speed = speed;
		}
	}

	public bool ShouldSerializeSpeed()
	{
		return __pbn__speed.HasValue;
	}

	public void ResetSpeed()
	{
		__pbn__speed = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetConfId();
		ResetRoulettePos();
		ResetSpeed();
	}
}
