using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightStateInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__state;

	private uint? __pbn__aiPlayerId;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(3, Name = "ai_player_id")]
	public uint aiPlayerId
	{
		get
		{
			return __pbn__aiPlayerId.GetValueOrDefault();
		}
		set
		{
			__pbn__aiPlayerId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetAiPlayerId(uint aiPlayerId)
	{
		if (!ProtoPoolBase.CheckDefault(aiPlayerId))
		{
			this.aiPlayerId = aiPlayerId;
		}
	}

	public bool ShouldSerializeAiPlayerId()
	{
		return __pbn__aiPlayerId.HasValue;
	}

	public void ResetAiPlayerId()
	{
		__pbn__aiPlayerId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetState();
		ResetAiPlayerId();
	}
}
