using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailOperationResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailId;

	private MailOperationCode? __pbn__code;

	private byte[] __pbn__detail;

	[ProtoMember(1, Name = "mail_id")]
	public ulong mailId
	{
		get
		{
			return __pbn__mailId.GetValueOrDefault();
		}
		set
		{
			__pbn__mailId = value;
		}
	}

	[ProtoMember(2, Name = "code")]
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

	[ProtoMember(3, Name = "detail")]
	public byte[] detail
	{
		get
		{
			return __pbn__detail;
		}
		set
		{
			__pbn__detail = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailId(ulong mailId)
	{
		if (!ProtoPoolBase.CheckDefault(mailId))
		{
			this.mailId = mailId;
		}
	}

	public bool ShouldSerializeMailId()
	{
		return __pbn__mailId.HasValue;
	}

	public void ResetMailId()
	{
		__pbn__mailId = null;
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

	public void SetDetail(byte[] detail)
	{
		if (!ProtoPoolBase.CheckDefault(detail))
		{
			this.detail = detail;
		}
	}

	public bool ShouldSerializeDetail()
	{
		return __pbn__detail != null;
	}

	public void ResetDetail()
	{
		__pbn__detail = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetCode();
		ResetDetail();
	}
}
