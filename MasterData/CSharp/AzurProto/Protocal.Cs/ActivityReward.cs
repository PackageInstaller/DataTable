using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivityReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__val;

	private ActivityRewardState? __pbn__state;

	private uint? __pbn__flag;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "val")]
	public uint val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
		}
	}

	[ProtoMember(3, Name = "state")]
	[DefaultValue(ActivityRewardState.ArsNone)]
	public ActivityRewardState state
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

	[ProtoMember(4, Name = "flag")]
	public uint flag
	{
		get
		{
			return __pbn__flag.GetValueOrDefault();
		}
		set
		{
			__pbn__flag = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetVal(uint val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
	}

	public void SetState(ActivityRewardState state)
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

	public void SetFlag(uint flag)
	{
		if (!ProtoPoolBase.CheckDefault(flag))
		{
			this.flag = flag;
		}
	}

	public bool ShouldSerializeFlag()
	{
		return __pbn__flag.HasValue;
	}

	public void ResetFlag()
	{
		__pbn__flag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetVal();
		ResetState();
		ResetFlag();
	}
}
