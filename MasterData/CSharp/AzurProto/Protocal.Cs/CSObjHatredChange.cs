using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSObjHatredChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__inc;

	private bool? __pbn__forceReset;

	[ProtoMember(1, Name = "inc")]
	public bool inc
	{
		get
		{
			return __pbn__inc == true;
		}
		set
		{
			__pbn__inc = value;
		}
	}

	[ProtoMember(2, Name = "info")]
	public HatredData info { get; set; }

	[ProtoMember(3, Name = "force_reset")]
	public bool forceReset
	{
		get
		{
			return __pbn__forceReset == true;
		}
		set
		{
			__pbn__forceReset = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetInc(bool inc)
	{
		if (!ProtoPoolBase.CheckDefault(inc))
		{
			this.inc = inc;
		}
	}

	public bool ShouldSerializeInc()
	{
		return __pbn__inc.HasValue;
	}

	public void ResetInc()
	{
		__pbn__inc = null;
	}

	public void SetForceReset(bool forceReset)
	{
		if (!ProtoPoolBase.CheckDefault(forceReset))
		{
			this.forceReset = forceReset;
		}
	}

	public bool ShouldSerializeForceReset()
	{
		return __pbn__forceReset.HasValue;
	}

	public void ResetForceReset()
	{
		__pbn__forceReset = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetInc();
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
		ResetForceReset();
	}
}
