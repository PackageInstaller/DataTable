using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class NotificationMessage
{
	[CompilerGenerated]
	private NotificationMessageType _0024SDb;

	[CompilerGenerated]
	private IList<object> _0024tDb;

	public NotificationMessageType MessageType
	{
		[CompilerGenerated]
		get
		{
			return _0024SDb;
		}
		[CompilerGenerated]
		private set
		{
			_0024SDb = value;
		}
	}

	public IList<object> MessageParams
	{
		[CompilerGenerated]
		get
		{
			return _0024tDb;
		}
		[CompilerGenerated]
		private set
		{
			_0024tDb = value;
		}
	}

	public NotificationMessage(NotificationMessageType _1, params object[] _1)
	{
		MessageType = _1;
		MessageParams = _1;
	}
}
