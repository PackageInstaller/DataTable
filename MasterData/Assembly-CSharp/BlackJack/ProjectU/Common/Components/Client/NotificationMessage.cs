using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class NotificationMessage
{
	[CompilerGenerated]
	private NotificationMessageType _0024wBb;

	[CompilerGenerated]
	private IList<object> _0024WBb;

	public NotificationMessageType MessageType
	{
		[CompilerGenerated]
		get
		{
			return _0024wBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024wBb = value;
		}
	}

	public IList<object> MessageParams
	{
		[CompilerGenerated]
		get
		{
			return _0024WBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024WBb = value;
		}
	}

	public NotificationMessage(NotificationMessageType _1, params object[] _1)
	{
		MessageType = _1;
		MessageParams = _1;
	}
}
