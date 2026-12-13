using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBasicCtx : GamePlayerCompBasicCtxBase, IGamePlayerCompBasicCtx, IGamePlayerCompBasicCtxBase, IGamePlayerBasicCtxBase, IGamePlayerComp, IGamePlayerBasicCtx
{
	private IPlayerBasicInfoDataContainer _0024jCb;

	private IClientGamePlayerContextEnv _0024JCb;

	private GamePlayerCompEventPipe _0024kCb;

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
		_0024jCb = _0024fQB()._0024UPd() as IPlayerBasicInfoDataContainer;
		_0024JCb = _0024fQB()._0024zpD() as IClientGamePlayerContextEnv;
		_0024kCb = m_compEventPipeBase as GamePlayerCompEventPipe;
		return true;
	}

	public void _0024lTd(string _1, bool _1)
	{
		if (!_1)
		{
			_0024TMB();
		}
		_0024RMB(_1);
		_0024jCb._0024nrd(_1);
		if (_1)
		{
			_0024jCb._0024Ord(_1: true);
		}
	}

	public void _0024LTd(int _1)
	{
		_0024BjD(_1, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: true, "2");
		_0024cjD(-1 * _1, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "2");
	}

	public void _0024mTd(int _1, int _1, DateTime _1, bool _1)
	{
		int num = _1 - _0024YiD();
		_0024jCb._0024oRd(_1);
		_0024UMB(num);
		int num2 = _1 - _0024ziD();
		_0024jCb._0024PRd(_1);
		_0024vMB(num2);
		_0024jCb._0024YRd(_1, _1);
	}

	public void _0024MTd(CurrencyType _1, long _1)
	{
		_0024jCb._0024uRd(_1, _1);
		_0024uMB(_1);
	}

	public override string _0024nTd()
	{
		if (string.IsNullOrEmpty(m_platformIdOfGM))
		{
			return _0024JCb.GetPlatformId();
		}
		return m_platformIdOfGM;
	}

	public override DateTime _0024NTd()
	{
		if (m_timeOffset != 0)
		{
			return _0024JCb.GetCurrServerTime().AddSeconds(m_timeOffset);
		}
		return _0024JCb.GetCurrServerTime();
	}
}
