using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopNpcInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__npcId;

	private ulong? __pbn__npcGuid;

	[ProtoMember(1, Name = "npc_id")]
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

	[ProtoMember(2, Name = "npc_guid")]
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

	[ProtoMember(3, Name = "catch_pet_info")]
	public PetbaseInfo catchPetInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNpcId();
		ResetNpcGuid();
		if (catchPetInfo != null)
		{
			ProtoFactory.Recycle(catchPetInfo);
			catchPetInfo = null;
		}
	}
}
