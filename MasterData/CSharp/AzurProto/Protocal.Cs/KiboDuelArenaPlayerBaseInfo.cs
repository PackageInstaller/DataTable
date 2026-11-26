using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelArenaPlayerBaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private string __pbn__name;

	private uint? __pbn__playerCamp;

	private uint? __pbn__rank;

	private ulong? __pbn__heroGuid;

	private uint? __pbn__heroConfId;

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

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "player_camp")]
	public uint playerCamp
	{
		get
		{
			return __pbn__playerCamp.GetValueOrDefault();
		}
		set
		{
			__pbn__playerCamp = value;
		}
	}

	[ProtoMember(4, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(5, Name = "hero_guid")]
	public ulong heroGuid
	{
		get
		{
			return __pbn__heroGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__heroGuid = value;
		}
	}

	[ProtoMember(6, Name = "hero_conf_id")]
	public uint heroConfId
	{
		get
		{
			return __pbn__heroConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroConfId = value;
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

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetPlayerCamp(uint playerCamp)
	{
		if (!ProtoPoolBase.CheckDefault(playerCamp))
		{
			this.playerCamp = playerCamp;
		}
	}

	public bool ShouldSerializePlayerCamp()
	{
		return __pbn__playerCamp.HasValue;
	}

	public void ResetPlayerCamp()
	{
		__pbn__playerCamp = null;
	}

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetHeroGuid(ulong heroGuid)
	{
		if (!ProtoPoolBase.CheckDefault(heroGuid))
		{
			this.heroGuid = heroGuid;
		}
	}

	public bool ShouldSerializeHeroGuid()
	{
		return __pbn__heroGuid.HasValue;
	}

	public void ResetHeroGuid()
	{
		__pbn__heroGuid = null;
	}

	public void SetHeroConfId(uint heroConfId)
	{
		if (!ProtoPoolBase.CheckDefault(heroConfId))
		{
			this.heroConfId = heroConfId;
		}
	}

	public bool ShouldSerializeHeroConfId()
	{
		return __pbn__heroConfId.HasValue;
	}

	public void ResetHeroConfId()
	{
		__pbn__heroConfId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetName();
		ResetPlayerCamp();
		ResetRank();
		ResetHeroGuid();
		ResetHeroConfId();
	}
}
