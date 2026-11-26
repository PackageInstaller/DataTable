using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCTechnologyLevelUp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errorCode;

	[ProtoMember(1)]
	public uint errorCode
	{
		get
		{
			return __pbn__errorCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errorCode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrorCode(uint errorCode)
	{
		if (!ProtoPoolBase.CheckDefault(errorCode))
		{
			this.errorCode = errorCode;
		}
	}

	public bool ShouldSerializeErrorCode()
	{
		return __pbn__errorCode.HasValue;
	}

	public void ResetErrorCode()
	{
		__pbn__errorCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrorCode();
	}
}
