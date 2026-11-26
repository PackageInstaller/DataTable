using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMailClaim : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MailClaimSelector? __pbn__selector;

	private byte[] __pbn__requestId;

	[ProtoMember(1, Name = "selector")]
	[DefaultValue(MailClaimSelector.MailClaimSelectorUnspecified)]
	public MailClaimSelector selector
	{
		get
		{
			return __pbn__selector.GetValueOrDefault();
		}
		set
		{
			__pbn__selector = value;
		}
	}

	[ProtoMember(2, Name = "mails")]
	public List<MailClaimTarget> mails { get; } = new List<MailClaimTarget>();

	[ProtoMember(3, Name = "request_id")]
	public byte[] requestId
	{
		get
		{
			return __pbn__requestId;
		}
		set
		{
			__pbn__requestId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSelector(MailClaimSelector selector)
	{
		if (!ProtoPoolBase.CheckDefault(in selector))
		{
			this.selector = selector;
		}
	}

	public bool ShouldSerializeSelector()
	{
		return __pbn__selector.HasValue;
	}

	public void ResetSelector()
	{
		__pbn__selector = null;
	}

	public void SetRequestId(byte[] requestId)
	{
		if (!ProtoPoolBase.CheckDefault(requestId))
		{
			this.requestId = requestId;
		}
	}

	public bool ShouldSerializeRequestId()
	{
		return __pbn__requestId != null;
	}

	public void ResetRequestId()
	{
		__pbn__requestId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSelector();
		foreach (MailClaimTarget mail in mails)
		{
			if (mail != null)
			{
				ProtoFactory.Recycle(mail);
			}
		}
		mails.Clear();
		ResetRequestId();
	}
}
