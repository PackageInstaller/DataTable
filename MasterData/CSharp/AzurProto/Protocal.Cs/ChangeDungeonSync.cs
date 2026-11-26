using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChangeDungeonSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private bool? __pbn__ask;

	private uint? __pbn__playerId;

	private bool? __pbn__random;

	private bool? __pbn__cancel;

	[ProtoMember(1, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(2, Name = "ask")]
	public bool ask
	{
		get
		{
			return __pbn__ask == true;
		}
		set
		{
			__pbn__ask = value;
		}
	}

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

	[ProtoMember(4, Name = "random")]
	public bool random
	{
		get
		{
			return __pbn__random == true;
		}
		set
		{
			__pbn__random = value;
		}
	}

	[ProtoMember(5, Name = "cancel")]
	public bool cancel
	{
		get
		{
			return __pbn__cancel == true;
		}
		set
		{
			__pbn__cancel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetAsk(bool ask)
	{
		if (!ProtoPoolBase.CheckDefault(ask))
		{
			this.ask = ask;
		}
	}

	public bool ShouldSerializeAsk()
	{
		return __pbn__ask.HasValue;
	}

	public void ResetAsk()
	{
		__pbn__ask = null;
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

	public void SetRandom(bool random)
	{
		if (!ProtoPoolBase.CheckDefault(random))
		{
			this.random = random;
		}
	}

	public bool ShouldSerializeRandom()
	{
		return __pbn__random.HasValue;
	}

	public void ResetRandom()
	{
		__pbn__random = null;
	}

	public void SetCancel(bool cancel)
	{
		if (!ProtoPoolBase.CheckDefault(cancel))
		{
			this.cancel = cancel;
		}
	}

	public bool ShouldSerializeCancel()
	{
		return __pbn__cancel.HasValue;
	}

	public void ResetCancel()
	{
		__pbn__cancel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetAsk();
		ResetPlayerId();
		ResetRandom();
		ResetCancel();
	}
}
