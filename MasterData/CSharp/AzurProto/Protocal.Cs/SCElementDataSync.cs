using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCElementDataSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uid;

	private ulong? __pbn__elementUid;

	[ProtoMember(1, Name = "uid")]
	public ulong uid
	{
		get
		{
			return __pbn__uid.GetValueOrDefault();
		}
		set
		{
			__pbn__uid = value;
		}
	}

	[ProtoMember(2, Name = "element_uid")]
	public ulong elementUid
	{
		get
		{
			return __pbn__elementUid.GetValueOrDefault();
		}
		set
		{
			__pbn__elementUid = value;
		}
	}

	[ProtoMember(3, Name = "elem_data")]
	public ElementDataInfo elemData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUid(ulong uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid.HasValue;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
	}

	public void SetElementUid(ulong elementUid)
	{
		if (!ProtoPoolBase.CheckDefault(elementUid))
		{
			this.elementUid = elementUid;
		}
	}

	public bool ShouldSerializeElementUid()
	{
		return __pbn__elementUid.HasValue;
	}

	public void ResetElementUid()
	{
		__pbn__elementUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetElementUid();
		if (elemData != null)
		{
			ProtoFactory.Recycle(elemData);
			elemData = null;
		}
	}
}
