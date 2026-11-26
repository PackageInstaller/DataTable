using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCObjHatredChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__inc;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetInc();
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
	}
}
