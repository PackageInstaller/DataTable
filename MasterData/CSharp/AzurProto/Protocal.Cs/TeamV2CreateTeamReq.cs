using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2CreateTeamReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private CampaignType? __pbn__typ;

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

	[ProtoMember(3, Name = "typ")]
	[DefaultValue(CampaignType.CtScene)]
	public CampaignType typ
	{
		get
		{
			return __pbn__typ ?? CampaignType.CtScene;
		}
		set
		{
			__pbn__typ = value;
		}
	}

	[ProtoMember(4, Name = "limit")]
	public TeamV2Limit limit { get; set; }

	[ProtoMember(5, Name = "target")]
	public TeamV2Target target { get; set; }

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

	public void SetTyp(CampaignType typ)
	{
		if (!ProtoPoolBase.CheckDefault(in typ))
		{
			this.typ = typ;
		}
	}

	public bool ShouldSerializeTyp()
	{
		return __pbn__typ.HasValue;
	}

	public void ResetTyp()
	{
		__pbn__typ = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetTyp();
		if (limit != null)
		{
			ProtoFactory.Recycle(limit);
			limit = null;
		}
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
	}
}
