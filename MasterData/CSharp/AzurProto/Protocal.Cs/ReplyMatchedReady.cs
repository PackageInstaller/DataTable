using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReplyMatchedReady : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private bool? __pbn__ready;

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

	[ProtoMember(2, Name = "ready")]
	public bool ready
	{
		get
		{
			return __pbn__ready == true;
		}
		set
		{
			__pbn__ready = value;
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

	public void SetReady(bool ready)
	{
		if (!ProtoPoolBase.CheckDefault(ready))
		{
			this.ready = ready;
		}
	}

	public bool ShouldSerializeReady()
	{
		return __pbn__ready.HasValue;
	}

	public void ResetReady()
	{
		__pbn__ready = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetReady();
	}
}
