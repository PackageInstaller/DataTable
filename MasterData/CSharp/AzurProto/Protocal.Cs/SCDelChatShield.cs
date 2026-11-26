using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCDelChatShield : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__del;

	[ProtoMember(1, Name = "del")]
	public uint del
	{
		get
		{
			return __pbn__del.GetValueOrDefault();
		}
		set
		{
			__pbn__del = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDel(uint del)
	{
		if (!ProtoPoolBase.CheckDefault(del))
		{
			this.del = del;
		}
	}

	public bool ShouldSerializeDel()
	{
		return __pbn__del.HasValue;
	}

	public void ResetDel()
	{
		__pbn__del = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDel();
	}
}
