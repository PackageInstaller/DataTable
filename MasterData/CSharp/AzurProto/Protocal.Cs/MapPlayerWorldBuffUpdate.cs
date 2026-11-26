using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapPlayerWorldBuffUpdate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__deleteGuid;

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

	[ProtoMember(2, Name = "delete_guid")]
	public uint deleteGuid
	{
		get
		{
			return __pbn__deleteGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__deleteGuid = value;
		}
	}

	[ProtoMember(3, Name = "info")]
	public WordBuffInfo info { get; set; }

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

	public void SetDeleteGuid(uint deleteGuid)
	{
		if (!ProtoPoolBase.CheckDefault(deleteGuid))
		{
			this.deleteGuid = deleteGuid;
		}
	}

	public bool ShouldSerializeDeleteGuid()
	{
		return __pbn__deleteGuid.HasValue;
	}

	public void ResetDeleteGuid()
	{
		__pbn__deleteGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetDeleteGuid();
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
	}
}
