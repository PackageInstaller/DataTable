using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldBossChestInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__chestId;

	private bool? __pbn__state;

	[ProtoMember(1, Name = "chest_id")]
	public uint chestId
	{
		get
		{
			return __pbn__chestId.GetValueOrDefault();
		}
		set
		{
			__pbn__chestId = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	public bool state
	{
		get
		{
			return __pbn__state == true;
		}
		set
		{
			__pbn__state = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetChestId(uint chestId)
	{
		if (!ProtoPoolBase.CheckDefault(chestId))
		{
			this.chestId = chestId;
		}
	}

	public bool ShouldSerializeChestId()
	{
		return __pbn__chestId.HasValue;
	}

	public void ResetChestId()
	{
		__pbn__chestId = null;
	}

	public void SetState(bool state)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChestId();
		ResetState();
	}
}
