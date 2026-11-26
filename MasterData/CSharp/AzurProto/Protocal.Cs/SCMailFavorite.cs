using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMailFavorite : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MailOperationCode? __pbn__code;

	[ProtoMember(1, Name = "result")]
	public MailOperationResult result { get; set; }

	[ProtoMember(2, Name = "delta")]
	public MailboxDelta delta { get; set; }

	[ProtoMember(3, Name = "code")]
	[DefaultValue(MailOperationCode.MailOperationOk)]
	public MailOperationCode code
	{
		get
		{
			return __pbn__code.GetValueOrDefault();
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

	public void SetCode(MailOperationCode code)
	{
		if (!ProtoPoolBase.CheckDefault(in code))
		{
			this.code = code;
		}
	}

	public bool ShouldSerializeCode()
	{
		return __pbn__code.HasValue;
	}

	public void ResetCode()
	{
		__pbn__code = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (result != null)
		{
			ProtoFactory.Recycle(result);
			result = null;
		}
		if (delta != null)
		{
			ProtoFactory.Recycle(delta);
			delta = null;
		}
		ResetCode();
	}
}
