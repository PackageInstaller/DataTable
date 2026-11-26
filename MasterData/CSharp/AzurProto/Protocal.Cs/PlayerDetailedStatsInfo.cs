using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerDetailedStatsInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private string __pbn__playerName;

	private ulong? __pbn__playerLevel;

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

	[ProtoMember(2, Name = "player_name")]
	[DefaultValue("")]
	public string playerName
	{
		get
		{
			return __pbn__playerName ?? "";
		}
		set
		{
			__pbn__playerName = value;
		}
	}

	[ProtoMember(3, Name = "player_level")]
	public ulong playerLevel
	{
		get
		{
			return __pbn__playerLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__playerLevel = value;
		}
	}

	[ProtoMember(4, Name = "heros")]
	public List<HeroDetailedStatsInfo> heros { get; } = new List<HeroDetailedStatsInfo>();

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

	public void SetPlayerName(string playerName)
	{
		if (!ProtoPoolBase.CheckDefault(playerName))
		{
			this.playerName = playerName;
		}
	}

	public bool ShouldSerializePlayerName()
	{
		return __pbn__playerName != null;
	}

	public void ResetPlayerName()
	{
		__pbn__playerName = null;
	}

	public void SetPlayerLevel(ulong playerLevel)
	{
		if (!ProtoPoolBase.CheckDefault(playerLevel))
		{
			this.playerLevel = playerLevel;
		}
	}

	public bool ShouldSerializePlayerLevel()
	{
		return __pbn__playerLevel.HasValue;
	}

	public void ResetPlayerLevel()
	{
		__pbn__playerLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetPlayerName();
		ResetPlayerLevel();
		foreach (HeroDetailedStatsInfo hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
	}
}
