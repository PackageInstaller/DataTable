using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueRefreshhSelection : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__npcId;

	private uint? __pbn__npcGuid;

	[ProtoMember(1, Name = "type")]
	public uint type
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

	[ProtoMember(2, Name = "npc_id")]
	public uint npcId
	{
		get
		{
			return __pbn__npcId.GetValueOrDefault();
		}
		set
		{
			__pbn__npcId = value;
		}
	}

	[ProtoMember(3, Name = "npc_guid")]
	public uint npcGuid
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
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

	public void SetNpcId(uint npcId)
	{
		if (!ProtoPoolBase.CheckDefault(npcId))
		{
			this.npcId = npcId;
		}
	}

	public bool ShouldSerializeNpcId()
	{
		return __pbn__npcId.HasValue;
	}

	public void ResetNpcId()
	{
		__pbn__npcId = null;
	}

	public void SetNpcGuid(uint npcGuid)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetNpcId();
		ResetNpcGuid();
	}
}
