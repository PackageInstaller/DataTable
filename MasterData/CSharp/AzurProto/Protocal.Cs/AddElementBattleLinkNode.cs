using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AddElementBattleLinkNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uid;

	private ulong? __pbn__elemUid;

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

	[ProtoMember(2, Name = "elem_uid")]
	public ulong elemUid
	{
		get
		{
			return __pbn__elemUid.GetValueOrDefault();
		}
		set
		{
			__pbn__elemUid = value;
		}
	}

	[ProtoMember(3, Name = "node")]
	public BattleLinkNode node { get; set; }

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

	public void SetElemUid(ulong elemUid)
	{
		if (!ProtoPoolBase.CheckDefault(elemUid))
		{
			this.elemUid = elemUid;
		}
	}

	public bool ShouldSerializeElemUid()
	{
		return __pbn__elemUid.HasValue;
	}

	public void ResetElemUid()
	{
		__pbn__elemUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetElemUid();
		if (node != null)
		{
			ProtoFactory.Recycle(node);
			node = null;
		}
	}
}
