using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider4Relic : BattleCompParticularBufProvider
{
	private readonly IRelicBattleEnv _0024Sw;

	public BattleCompParticularBufProvider4Relic(IBattleCompOwner p1, IList<ParticularBufInfo> p2, IList<ParticularBufInfo> p3, IRelicBattleEnv p4)
		: base(p1, p2, p3)
	{
		_0024Sw = p4;
	}

	public override List<IBufProvider> _0024sGd(BattleActorChar p1)
	{
		List<IBufProvider> list = base._0024sGd(p1);
		Grid2D grid2D = p1._0024GGC();
		if (Grid2D._0024HFb(_0024Sw._0024aGd(), grid2D))
		{
			return list;
		}
		if (!_0024Sw._0024BGd(p1._0024IJC()))
		{
			return list;
		}
		if (list.Count == 0)
		{
			list = new List<IBufProvider>();
		}
		int bufId = _0024Sw._0024cGd();
		ParticularBufInfo p2 = new ParticularBufInfo
		{
			CharId = p1._0024IJC(),
			BufSrcType = BufSrcType.RelicBattle,
			BufId = bufId,
			Pos = grid2D
		};
		list.Add(new ParticularBufProvider(p2));
		return list;
	}
}
