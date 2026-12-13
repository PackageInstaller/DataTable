using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgPeakArenaDataShow : PersistentMsgBase
{
	[CompilerGenerated]
	private PeakArenaBattleDataInfo _0024NNA;

	public PeakArenaBattleDataInfo BattleDataInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NNA;
		}
		[CompilerGenerated]
		set
		{
			_0024NNA = value;
		}
	}

	public PersistentMsgPeakArenaDataShow()
	{
		m_type = PersistentMsgType.PeakArenaDataShow;
	}
}
