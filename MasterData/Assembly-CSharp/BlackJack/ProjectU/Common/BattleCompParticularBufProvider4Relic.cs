using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider4Relic : BattleCompParticularBufProvider
{
	private readonly IRelicBattleEnv _0024cw;

	public BattleCompParticularBufProvider4Relic(IBattleCompOwner _1, IList<ParticularBufInfo> _1, IList<ParticularBufInfo> _1, IRelicBattleEnv _1)
		: base(_1, _1, _1)
	{
		_0024cw = _1;
	}

	public override List<IBufProvider> _0024qFd(BattleActorChar _1)
	{
		List<IBufProvider> list = base._0024qFd(_1);
		Grid2D grid2D = _1._0024lFC();
		if (Grid2D._0024Bfb(_0024cw._0024yfd(), grid2D))
		{
			return list;
		}
		if (!_0024cw._0024Zfd(_1._0024MIC()))
		{
			return list;
		}
		if (list.Count == 0)
		{
			list = new List<IBufProvider>();
		}
		int bufId = _0024cw._0024aFd();
		ParticularBufInfo particularBufInfo = new ParticularBufInfo
		{
			CharId = _1._0024MIC(),
			BufSrcType = BufSrcType.RelicBattle,
			BufId = bufId,
			Pos = grid2D
		};
		list.Add(new ParticularBufProvider(particularBufInfo));
		return list;
	}
}
