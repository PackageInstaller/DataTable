using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompDunHuangMural : GamePlayerCompDunHuangMuralBase, IGamePlayerCompDunHuangMural, IGamePlayerCompDunHuangMuralBase, IGamePlayerComp, IGamePlayerDunHuangMuralBase, IGamePlayerDunHuangMural
{
	private IDunHuangMuralDataContainer _0024DDb;

	public GamePlayerCompDunHuangMural(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024DDb = _0024NrB()._0024fRd() as IDunHuangMuralDataContainer;
		return true;
	}

	public void _0024aWd(int p1, List<DunHuangMuralRegionInfo> p2)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_0024qrB("OnDunHuangMuralPaintRepair, failed to find paint info:{0}", p1);
			return;
		}
		_0024DDb._0024RYe(configDataDunHuangMuralPaintInfo.RegionIds);
		_0024DDb._0024rYe(p2);
		_0024OrB("OnDunHuangMuralPaintRepair, info:{0}", p2.ToString(','));
	}

	public void _0024AWd(int p1)
	{
		_0024DDb._0024SYe(p1);
		m_compBasicCtxBase._0024kkD();
	}
}
