using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjChangePerchent : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objid;

	private bool? __pbn__isupper;

	private uint? __pbn__percent;

	[ProtoMember(1, Name = "objid")]
	public uint objid
	{
		get
		{
			return __pbn__objid.GetValueOrDefault();
		}
		set
		{
			__pbn__objid = value;
		}
	}

	[ProtoMember(2, Name = "isupper")]
	public bool isupper
	{
		get
		{
			return __pbn__isupper == true;
		}
		set
		{
			__pbn__isupper = value;
		}
	}

	[ProtoMember(3, Name = "percent")]
	public uint percent
	{
		get
		{
			return __pbn__percent.GetValueOrDefault();
		}
		set
		{
			__pbn__percent = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjid(uint objid)
	{
		if (!ProtoPoolBase.CheckDefault(objid))
		{
			this.objid = objid;
		}
	}

	public bool ShouldSerializeObjid()
	{
		return __pbn__objid.HasValue;
	}

	public void ResetObjid()
	{
		__pbn__objid = null;
	}

	public void SetIsupper(bool isupper)
	{
		if (!ProtoPoolBase.CheckDefault(isupper))
		{
			this.isupper = isupper;
		}
	}

	public bool ShouldSerializeIsupper()
	{
		return __pbn__isupper.HasValue;
	}

	public void ResetIsupper()
	{
		__pbn__isupper = null;
	}

	public void SetPercent(uint percent)
	{
		if (!ProtoPoolBase.CheckDefault(percent))
		{
			this.percent = percent;
		}
	}

	public bool ShouldSerializePercent()
	{
		return __pbn__percent.HasValue;
	}

	public void ResetPercent()
	{
		__pbn__percent = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjid();
		ResetIsupper();
		ResetPercent();
	}
}
