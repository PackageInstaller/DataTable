using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MailAttachmentInfo
{
	[CompilerGenerated]
	private ulong _0024oJA;

	public List<BagItem> Attachment = new List<BagItem>();

	public List<AddCurrencyRule> AddCurrencyRules = new List<AddCurrencyRule>();

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024oJA;
		}
		[CompilerGenerated]
		set
		{
			_0024oJA = value;
		}
	}
}
