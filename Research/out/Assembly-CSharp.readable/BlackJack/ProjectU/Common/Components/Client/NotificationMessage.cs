using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class NotificationMessage
{
	[CompilerGenerated]
	private NotificationMessageType _0024qeb;

	[CompilerGenerated]
	private IList<object> _0024Qeb;

	public NotificationMessageType MessageType
	{
		[CompilerGenerated]
		get
		{
			return _0024qeb;
		}
		[CompilerGenerated]
		private set
		{
			_0024qeb = value;
		}
	}

	public IList<object> MessageParams
	{
		[CompilerGenerated]
		get
		{
			return _0024Qeb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Qeb = value;
		}
	}

	public NotificationMessage(NotificationMessageType p1, params object[] p2)
	{
		MessageType = p1;
		MessageParams = p2;
	}
}
