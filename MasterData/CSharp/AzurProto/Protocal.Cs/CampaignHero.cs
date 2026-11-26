using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignHero : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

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

	[ProtoMember(2, Name = "hero_item")]
	public HeroItemInfo heroItem { get; set; }

	[ProtoMember(3, Name = "hero_attr")]
	public HeroAttrInfo heroAttr { get; set; }

	[ProtoMember(4, Name = "move")]
	public MoveInfo move { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		if (heroItem != null)
		{
			ProtoFactory.Recycle(heroItem);
			heroItem = null;
		}
		if (heroAttr != null)
		{
			ProtoFactory.Recycle(heroAttr);
			heroAttr = null;
		}
		if (move != null)
		{
			ProtoFactory.Recycle(move);
			move = null;
		}
	}
}
