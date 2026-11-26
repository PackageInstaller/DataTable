using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCExchangeGiftCode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__statusCode;

	[ProtoMember(1, Name = "status_code")]
	public uint statusCode
	{
		get
		{
			return __pbn__statusCode.GetValueOrDefault();
		}
		set
		{
			__pbn__statusCode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStatusCode(uint statusCode)
	{
		if (!ProtoPoolBase.CheckDefault(statusCode))
		{
			this.statusCode = statusCode;
		}
	}

	public bool ShouldSerializeStatusCode()
	{
		return __pbn__statusCode.HasValue;
	}

	public void ResetStatusCode()
	{
		__pbn__statusCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatusCode();
	}
}
