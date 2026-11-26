using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCEnterGameType : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enterType;

	[ProtoMember(1, Name = "enter_type")]
	public uint enterType
	{
		get
		{
			return __pbn__enterType.GetValueOrDefault();
		}
		set
		{
			__pbn__enterType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEnterType(uint enterType)
	{
		if (!ProtoPoolBase.CheckDefault(enterType))
		{
			this.enterType = enterType;
		}
	}

	public bool ShouldSerializeEnterType()
	{
		return __pbn__enterType.HasValue;
	}

	public void ResetEnterType()
	{
		__pbn__enterType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEnterType();
	}
}
