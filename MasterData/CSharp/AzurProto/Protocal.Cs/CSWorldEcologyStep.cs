using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldEcologyStep : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__step;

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

	[ProtoMember(2, Name = "step")]
	public uint step
	{
		get
		{
			return __pbn__step.GetValueOrDefault();
		}
		set
		{
			__pbn__step = value;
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

	public void SetStep(uint step)
	{
		if (!ProtoPoolBase.CheckDefault(step))
		{
			this.step = step;
		}
	}

	public bool ShouldSerializeStep()
	{
		return __pbn__step.HasValue;
	}

	public void ResetStep()
	{
		__pbn__step = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetStep();
	}
}
