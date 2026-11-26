using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMailDelete : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MailOperationCode? __pbn__code;

	private bool? __pbn__hasMore;

	[ProtoMember(1, Name = "results")]
	public List<MailOperationResult> results { get; } = new List<MailOperationResult>();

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

	[ProtoMember(4, Name = "has_more")]
	public bool hasMore
	{
		get
		{
			return __pbn__hasMore == true;
		}
		set
		{
			__pbn__hasMore = value;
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

	public void SetHasMore(bool hasMore)
	{
		if (!ProtoPoolBase.CheckDefault(hasMore))
		{
			this.hasMore = hasMore;
		}
	}

	public bool ShouldSerializeHasMore()
	{
		return __pbn__hasMore.HasValue;
	}

	public void ResetHasMore()
	{
		__pbn__hasMore = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MailOperationResult result in results)
		{
			if (result != null)
			{
				ProtoFactory.Recycle(result);
			}
		}
		results.Clear();
		if (delta != null)
		{
			ProtoFactory.Recycle(delta);
			delta = null;
		}
		ResetCode();
		ResetHasMore();
	}
}
