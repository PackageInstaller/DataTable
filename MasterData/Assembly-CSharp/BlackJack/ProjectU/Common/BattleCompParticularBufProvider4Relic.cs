using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider4Relic : BattleCompParticularBufProvider
{
	private readonly IRelicBattleEnv _0024zV;

	public BattleCompParticularBufProvider4Relic(IBattleCompOwner _1, IList<ParticularBufInfo> _1, IList<ParticularBufInfo> _1, IRelicBattleEnv _1)
		: base(_1, _1, _1)
	{
		_0024zV = _1;
	}

	public override List<IBufProvider> _0024obd(BattleActorChar _1)
	{
		List<IBufProvider> list = base._0024obd(_1);
		Grid2D grid2D = _1._0024pbC();
		if (Grid2D._0024afb(_0024zV._0024wAd(), grid2D))
		{
			return list;
		}
		if (!_0024zV._0024XAd(_1._0024QeC()))
		{
			return list;
		}
		if (list.Count == 0)
		{
			list = new List<IBufProvider>();
		}
		int bufId = _0024zV._0024yAd();
		ParticularBufInfo particularBufInfo = new ParticularBufInfo
		{
			CharId = _1._0024QeC(),
			BufSrcType = BufSrcType.RelicBattle,
			BufId = bufId,
			Pos = grid2D
		};
		list.Add(new ParticularBufProvider(particularBufInfo));
		return list;
	}
}
