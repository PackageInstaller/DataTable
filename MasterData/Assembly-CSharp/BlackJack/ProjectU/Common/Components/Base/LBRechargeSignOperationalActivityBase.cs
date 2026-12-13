using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBRechargeSignOperationalActivityBase : LBOperationalActivityBase, ILBRechargeSignOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly RechargeSignOperationalActivityInfo _0024dlb;

	public LBRechargeSignOperationalActivityBase(RechargeSignOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024dlb = _1;
	}

	public override void _0024CCe()
	{
		base._0024CCe();
		m_env._0024qDe();
	}

	public override void _0024MCe()
	{
		base._0024MCe();
		m_env._0024qDe();
	}

	protected override void _0024sCe()
	{
		base._0024sCe();
		m_env._0024qDe();
	}

	public bool _0024SCe(int _1)
	{
		return _0024uCe(_1)?.IsActive ?? false;
	}

	public int _0024tCe()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RechargeSignMaxDay);
	}

	public bool _0024TCe(int _1, int _1)
	{
		RechargeSignActivityInfo rechargeSignActivityInfo = _0024uCe(_1);
		if (rechargeSignActivityInfo == null)
		{
			return false;
		}
		return _1 <= rechargeSignActivityInfo.SignedDays;
	}

	public RechargeSignActivityInfo _0024uCe(int _1)
	{
		return _0024dlb.SignInfos.Find((RechargeSignActivityInfo rechargeSignActivityInfo) => rechargeSignActivityInfo.Id == _1);
	}

	public List<RechargeSignActivityInfo> _0024UCe()
	{
		return _0024dlb.SignInfos;
	}

	public bool _0024vCe(int _1, int _1)
	{
		return _0024uCe(_1)?.GetRewardsDays.Contains(_1) ?? false;
	}
}
