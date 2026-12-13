using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBasicCtx : GamePlayerCompBasicCtxBase, IGamePlayerCompBasicCtx, IGamePlayerCompBasicCtxBase, IGamePlayerBasicCtxBase, IGamePlayerComp, IGamePlayerBasicCtx
{
	private IPlayerBasicInfoDataContainer _0024NAb;

	private IClientGamePlayerContextEnv _0024oAb;

	private GamePlayerCompEventPipe _0024OAb;

	public GamePlayerCompBasicCtx(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024NAb = _0024kPB()._0024Rld() as IPlayerBasicInfoDataContainer;
		_0024oAb = _0024kPB()._0024jkD() as IClientGamePlayerContextEnv;
		_0024OAb = m_compEventPipeBase as GamePlayerCompEventPipe;
		return true;
	}

	public void _0024hpd(string _1, bool _1)
	{
		if (!_1)
		{
			_0024ULB();
		}
		_0024SLB(_1);
		_0024NAb._0024jMd(_1);
		if (_1)
		{
			_0024NAb._0024KMd(_1: true);
		}
	}

	public void _0024Hpd(int _1)
	{
		_0024deD(_1, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: true, "2");
		_0024DeD(-1 * _1, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "2");
	}

	public void _0024ipd(int _1, int _1, DateTime _1, bool _1)
	{
		int num = _1 - _0024aDD();
		_0024NAb._0024knd(_1);
		_0024VLB(num);
		int num2 = _1 - _0024ADD();
		_0024NAb._0024Lnd(_1);
		_0024wLB(num2);
		_0024NAb._0024Und(_1, _1);
	}

	public void _0024Ipd(CurrencyType _1, long _1)
	{
		_0024NAb._0024qnd(_1, _1);
		_0024vLB(_1);
	}

	public override string _0024jpd()
	{
		if (string.IsNullOrEmpty(m_platformIdOfGM))
		{
			return _0024oAb.GetPlatformId();
		}
		return m_platformIdOfGM;
	}

	public override DateTime _0024Jpd()
	{
		if (m_timeOffset != 0)
		{
			return _0024oAb.GetCurrServerTime().AddSeconds(m_timeOffset);
		}
		return _0024oAb.GetCurrServerTime();
	}
}
