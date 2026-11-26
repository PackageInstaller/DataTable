using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSProtoChangeNameOpenRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isOpen;

	[ProtoMember(1, Name = "is_open")]
	public bool isOpen
	{
		get
		{
			return __pbn__isOpen == true;
		}
		set
		{
			__pbn__isOpen = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsOpen(bool isOpen)
	{
		if (!ProtoPoolBase.CheckDefault(isOpen))
		{
			this.isOpen = isOpen;
		}
	}

	public bool ShouldSerializeIsOpen()
	{
		return __pbn__isOpen.HasValue;
	}

	public void ResetIsOpen()
	{
		__pbn__isOpen = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsOpen();
	}
}
