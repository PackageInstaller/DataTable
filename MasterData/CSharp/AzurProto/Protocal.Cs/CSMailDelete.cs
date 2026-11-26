using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMailDelete : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MailDeleteSelector? __pbn__selector;

	private byte[] __pbn__requestId;

	[ProtoMember(1, Name = "selector")]
	[DefaultValue(MailDeleteSelector.MailDeleteSelectorUnspecified)]
	public MailDeleteSelector selector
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

	[ProtoMember(2, Name = "mail_ids")]
	public ulong[] mailIds { get; set; }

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

	public void SetSelector(MailDeleteSelector selector)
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
		mailIds = null;
		ResetRequestId();
	}
}
