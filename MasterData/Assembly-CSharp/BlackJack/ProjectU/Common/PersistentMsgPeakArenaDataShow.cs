using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgPeakArenaDataShow : PersistentMsgBase
{
	[CompilerGenerated]
	private PeakArenaBattleDataInfo _0024dnA;

	public PeakArenaBattleDataInfo BattleDataInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024dnA;
		}
		[CompilerGenerated]
		set
		{
			_0024dnA = value;
		}
	}

	public PersistentMsgPeakArenaDataShow()
	{
		m_type = PersistentMsgType.PeakArenaDataShow;
	}
}
