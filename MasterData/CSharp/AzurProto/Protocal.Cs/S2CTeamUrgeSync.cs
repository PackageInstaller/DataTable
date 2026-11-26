using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class S2CTeamUrgeSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private ulong? __pbn__urgeEndCd;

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

	[ProtoMember(2, Name = "urge_end_cd")]
	public ulong urgeEndCd
	{
		get
		{
			return __pbn__urgeEndCd.GetValueOrDefault();
		}
		set
		{
			__pbn__urgeEndCd = value;
		}
	}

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

	public void SetUrgeEndCd(ulong urgeEndCd)
	{
		if (!ProtoPoolBase.CheckDefault(urgeEndCd))
		{
			this.urgeEndCd = urgeEndCd;
		}
	}

	public bool ShouldSerializeUrgeEndCd()
	{
		return __pbn__urgeEndCd.HasValue;
	}

	public void ResetUrgeEndCd()
	{
		__pbn__urgeEndCd = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetUrgeEndCd();
	}
}
