using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopSummonReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private NestCoopSummonType? __pbn__type;

	private ulong? __pbn__npcGuid;

	private int? __pbn__angle;

	private ulong? __pbn__sourcePetGuid;

	private ulong? __pbn__replaceGuid;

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

	[ProtoMember(4, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(5, Name = "angle", DataFormat = DataFormat.ZigZag)]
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

	[ProtoMember(6, Name = "source_pet_guid")]
	public ulong sourcePetGuid
	{
		get
		{
			return __pbn__sourcePetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__sourcePetGuid = value;
		}
	}

	[ProtoMember(8, Name = "replace_guid")]
	public ulong replaceGuid
	{
		get
		{
			return __pbn__replaceGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__replaceGuid = value;
		}
	}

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

	public void SetSourcePetGuid(ulong sourcePetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(sourcePetGuid))
		{
			this.sourcePetGuid = sourcePetGuid;
		}
	}

	public bool ShouldSerializeSourcePetGuid()
	{
		return __pbn__sourcePetGuid.HasValue;
	}

	public void ResetSourcePetGuid()
	{
		__pbn__sourcePetGuid = null;
	}

	public void SetReplaceGuid(ulong replaceGuid)
	{
		if (!ProtoPoolBase.CheckDefault(replaceGuid))
		{
			this.replaceGuid = replaceGuid;
		}
	}

	public bool ShouldSerializeReplaceGuid()
	{
		return __pbn__replaceGuid.HasValue;
	}

	public void ResetReplaceGuid()
	{
		__pbn__replaceGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetNpcGuid();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAngle();
		ResetSourcePetGuid();
		ResetReplaceGuid();
	}
}
