using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NDayTargetActivity : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__progress;

	private uint? __pbn__state;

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

	[ProtoMember(2, Name = "progress")]
	public uint progress
	{
		get
		{
			return __pbn__progress.GetValueOrDefault();
		}
		set
		{
			__pbn__progress = value;
		}
	}

	[ProtoMember(3, Name = "state")]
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

	public void SetProgress(uint progress)
	{
		if (!ProtoPoolBase.CheckDefault(progress))
		{
			this.progress = progress;
		}
	}

	public bool ShouldSerializeProgress()
	{
		return __pbn__progress.HasValue;
	}

	public void ResetProgress()
	{
		__pbn__progress = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetProgress();
		ResetState();
	}
}
