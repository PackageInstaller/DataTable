using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyPlayerInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private string __pbn__playerName;

	private uint? __pbn__controlHero;

	[ProtoMember(3, Name = "player_id")]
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

	[ProtoMember(1, Name = "player_name")]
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

	[ProtoMember(2, Name = "control_hero")]
	public uint controlHero
	{
		get
		{
			return __pbn__controlHero.GetValueOrDefault();
		}
		set
		{
			__pbn__controlHero = value;
		}
	}

	[ProtoMember(4, Name = "wardrobe")]
	public WardrobeInfo wardrobe { get; set; }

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

	public void SetControlHero(uint controlHero)
	{
		if (!ProtoPoolBase.CheckDefault(controlHero))
		{
			this.controlHero = controlHero;
		}
	}

	public bool ShouldSerializeControlHero()
	{
		return __pbn__controlHero.HasValue;
	}

	public void ResetControlHero()
	{
		__pbn__controlHero = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetPlayerName();
		ResetControlHero();
		if (wardrobe != null)
		{
			ProtoFactory.Recycle(wardrobe);
			wardrobe = null;
		}
	}
}
