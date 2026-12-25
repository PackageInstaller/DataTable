using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgBotGamePopularityReward : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024Xjb;

	[CompilerGenerated]
	private int _0024Yjb;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024Xjb;
		}
		[CompilerGenerated]
		set
		{
			_0024Xjb = value;
		}
	}

	public int MailId
	{
		[CompilerGenerated]
		get
		{
			return _0024Yjb;
		}
		[CompilerGenerated]
		set
		{
			_0024Yjb = value;
		}
	}

	public PersistentMsgBotGamePopularityReward()
	{
		m_type = PersistentMsgType.BotGamePopularityReward;
	}
}
