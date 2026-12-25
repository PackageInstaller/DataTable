using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBasicCtx : GamePlayerCompBasicCtxBase, IGamePlayerCompBasicCtx, IGamePlayerCompBasicCtxBase, IGamePlayerBasicCtxBase, IGamePlayerComp, IGamePlayerBasicCtx
{
	private IPlayerBasicInfoDataContainer _0024Gdb;

	private IClientGamePlayerContextEnv _0024hdb;

	private GamePlayerCompEventPipe _0024Hdb;

	public GamePlayerCompBasicCtx(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Gdb = _0024NrB()._0024WQd() as IPlayerBasicInfoDataContainer;
		_0024hdb = _0024NrB()._0024bQD() as IClientGamePlayerContextEnv;
		_0024Hdb = m_compEventPipeBase as GamePlayerCompEventPipe;
		return true;
	}

	public void _0024nUd(string p1, bool p2)
	{
		if (!p2)
		{
			_0024cNB();
		}
		_0024aNB(p1);
		_0024Gdb._0024psd(p1);
		if (p2)
		{
			_0024Gdb._0024Qsd(p1: true);
		}
	}

	public void _0024NUd(int p1)
	{
		_0024DkD(p1, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, p3: true, "2");
		_0024ekD(-1 * p1, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, p3: false, "2");
	}

	public void _0024oUd(int p1, int p2, DateTime p3, bool p4)
	{
		int p5 = p1 - _0024AJD();
		_0024Gdb._0024qSd(p1);
		_0024dNB(p5);
		int p6 = p2 - _0024bJD();
		_0024Gdb._0024RSd(p2);
		_0024DNB(p6);
		_0024Gdb._0024Atd(p3, p4);
	}

	public void _0024OUd(CurrencyType p1, long p2)
	{
		_0024Gdb._0024wSd(p1, p2);
		_0024CNB(p1);
	}

	public override string _0024pUd()
	{
		if (string.IsNullOrEmpty(m_platformIdOfGM))
		{
			return _0024hdb.GetPlatformId();
		}
		return m_platformIdOfGM;
	}

	public override DateTime _0024PUd()
	{
		if (m_timeOffset != 0)
		{
			return _0024hdb.GetCurrServerTime().AddSeconds(m_timeOffset);
		}
		return _0024hdb.GetCurrServerTime();
	}
}
