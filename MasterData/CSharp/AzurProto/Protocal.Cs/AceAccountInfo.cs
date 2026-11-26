using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AceAccountInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__openId;

	private uint? __pbn__platId;

	private uint? __pbn__gameId;

	private uint? __pbn__playerId;

	[ProtoMember(1, Name = "open_id")]
	[DefaultValue("")]
	public string openId
	{
		get
		{
			return __pbn__openId ?? "";
		}
		set
		{
			__pbn__openId = value;
		}
	}

	[ProtoMember(2, Name = "plat_id")]
	public uint platId
	{
		get
		{
			return __pbn__platId.GetValueOrDefault();
		}
		set
		{
			__pbn__platId = value;
		}
	}

	[ProtoMember(3, Name = "game_id")]
	public uint gameId
	{
		get
		{
			return __pbn__gameId.GetValueOrDefault();
		}
		set
		{
			__pbn__gameId = value;
		}
	}

	[ProtoMember(4, Name = "player_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpenId(string openId)
	{
		if (!ProtoPoolBase.CheckDefault(openId))
		{
			this.openId = openId;
		}
	}

	public bool ShouldSerializeOpenId()
	{
		return __pbn__openId != null;
	}

	public void ResetOpenId()
	{
		__pbn__openId = null;
	}

	public void SetPlatId(uint platId)
	{
		if (!ProtoPoolBase.CheckDefault(platId))
		{
			this.platId = platId;
		}
	}

	public bool ShouldSerializePlatId()
	{
		return __pbn__platId.HasValue;
	}

	public void ResetPlatId()
	{
		__pbn__platId = null;
	}

	public void SetGameId(uint gameId)
	{
		if (!ProtoPoolBase.CheckDefault(gameId))
		{
			this.gameId = gameId;
		}
	}

	public bool ShouldSerializeGameId()
	{
		return __pbn__gameId.HasValue;
	}

	public void ResetGameId()
	{
		__pbn__gameId = null;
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
		ResetOpenId();
		ResetPlatId();
		ResetGameId();
		ResetPlayerId();
	}
}
