using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgPeakArenaDataShow : PersistentMsgBase
{
	[CompilerGenerated]
	private PeakArenaBattleDataInfo _0024GoA;

	public PeakArenaBattleDataInfo BattleDataInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024GoA;
		}
		[CompilerGenerated]
		set
		{
			_0024GoA = value;
		}
	}

	public PersistentMsgPeakArenaDataShow()
	{
		m_type = PersistentMsgType.PeakArenaDataShow;
	}
}
