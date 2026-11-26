using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopCards : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private ulong? __pbn__npcGuid;

	[ProtoMember(1, Name = "player_id")]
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

	[ProtoMember(3, Name = "guids")]
	public ulong[] guids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetNpcGuid();
		guids = null;
	}
}
