using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReplyChangeDungeonSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private bool? __pbn__accept;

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

	[ProtoMember(2, Name = "accept")]
	public bool accept
	{
		get
		{
			return __pbn__accept == true;
		}
		set
		{
			__pbn__accept = value;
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

	public void SetAccept(bool accept)
	{
		if (!ProtoPoolBase.CheckDefault(accept))
		{
			this.accept = accept;
		}
	}

	public bool ShouldSerializeAccept()
	{
		return __pbn__accept.HasValue;
	}

	public void ResetAccept()
	{
		__pbn__accept = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetAccept();
	}
}
