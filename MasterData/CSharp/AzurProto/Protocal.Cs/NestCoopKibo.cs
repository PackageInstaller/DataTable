using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopKibo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private NestCoopSummonType? __pbn__type;

	private uint? __pbn__playerId;

	private ulong? __pbn__npcGuid;

	private uint? __pbn__camp;

	private int? __pbn__angle;

	[ProtoMember(1, Name = "type")]
	[DefaultValue(NestCoopSummonType.NcstNone)]
	public NestCoopSummonType type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(3, Name = "npc_guid")]
	public ulong npcGuid
	{
		get
		{
			return __pbn__npcGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__npcGuid = value;
		}
	}

	[ProtoMember(5, Name = "camp")]
	public uint camp
	{
		get
		{
			return __pbn__camp.GetValueOrDefault();
		}
		set
		{
			__pbn__camp = value;
		}
	}

	[ProtoMember(6, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(7, Name = "angle", DataFormat = DataFormat.ZigZag)]
	public int angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	[ProtoMember(4, Name = "info")]
	public KiboDuelPetAttrInfo info { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(NestCoopSummonType type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetNpcGuid(ulong npcGuid)
	{
		if (!ProtoPoolBase.CheckDefault(npcGuid))
		{
			this.npcGuid = npcGuid;
		}
	}

	public bool ShouldSerializeNpcGuid()
	{
		return __pbn__npcGuid.HasValue;
	}

	public void ResetNpcGuid()
	{
		__pbn__npcGuid = null;
	}

	public void SetCamp(uint camp)
	{
		if (!ProtoPoolBase.CheckDefault(camp))
		{
			this.camp = camp;
		}
	}

	public bool ShouldSerializeCamp()
	{
		return __pbn__camp.HasValue;
	}

	public void ResetCamp()
	{
		__pbn__camp = null;
	}

	public void SetAngle(int angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetPlayerId();
		ResetNpcGuid();
		ResetCamp();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAngle();
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
	}
}
