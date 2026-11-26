using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSExchangeGiftCode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__code;

	[ProtoMember(1, Name = "code")]
	[DefaultValue("")]
	public string code
	{
		get
		{
			return __pbn__code ?? "";
		}
		set
		{
			__pbn__code = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCode(string code)
	{
		if (!ProtoPoolBase.CheckDefault(code))
		{
			this.code = code;
		}
	}

	public bool ShouldSerializeCode()
	{
		return __pbn__code != null;
	}

	public void ResetCode()
	{
		__pbn__code = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCode();
	}
}
