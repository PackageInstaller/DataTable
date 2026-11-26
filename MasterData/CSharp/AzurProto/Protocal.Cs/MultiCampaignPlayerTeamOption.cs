using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignPlayerTeamOption : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private bool? __pbn__stay;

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

	[ProtoMember(2, Name = "stay")]
	public bool stay
	{
		get
		{
			return __pbn__stay == true;
		}
		set
		{
			__pbn__stay = value;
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

	public void SetStay(bool stay)
	{
		if (!ProtoPoolBase.CheckDefault(stay))
		{
			this.stay = stay;
		}
	}

	public bool ShouldSerializeStay()
	{
		return __pbn__stay.HasValue;
	}

	public void ResetStay()
	{
		__pbn__stay = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetStay();
	}
}
