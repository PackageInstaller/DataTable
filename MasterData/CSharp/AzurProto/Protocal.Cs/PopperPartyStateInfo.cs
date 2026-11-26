using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyStateInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private PopperPartyState? __pbn__state;

	private uint? __pbn__stateStartTime;

	private uint? __pbn__stateEndTime;

	[ProtoMember(1, Name = "state")]
	[DefaultValue(PopperPartyState.PpcsNone)]
	public PopperPartyState state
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

	[ProtoMember(2, Name = "state_start_time")]
	public uint stateStartTime
	{
		get
		{
			return __pbn__stateStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stateStartTime = value;
		}
	}

	[ProtoMember(3, Name = "state_end_time")]
	public uint stateEndTime
	{
		get
		{
			return __pbn__stateEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stateEndTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetState(PopperPartyState state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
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

	public void SetStateStartTime(uint stateStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(stateStartTime))
		{
			this.stateStartTime = stateStartTime;
		}
	}

	public bool ShouldSerializeStateStartTime()
	{
		return __pbn__stateStartTime.HasValue;
	}

	public void ResetStateStartTime()
	{
		__pbn__stateStartTime = null;
	}

	public void SetStateEndTime(uint stateEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(stateEndTime))
		{
			this.stateEndTime = stateEndTime;
		}
	}

	public bool ShouldSerializeStateEndTime()
	{
		return __pbn__stateEndTime.HasValue;
	}

	public void ResetStateEndTime()
	{
		__pbn__stateEndTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetState();
		ResetStateStartTime();
		ResetStateEndTime();
	}
}
