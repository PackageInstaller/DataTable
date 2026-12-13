using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBRechargeSignOperationalActivityBase : LBOperationalActivityBase, ILBRechargeSignOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly RechargeSignOperationalActivityInfo _0024DNb;

	public LBRechargeSignOperationalActivityBase(RechargeSignOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024DNb = _1;
	}

	public override void _0024OIe()
	{
		base._0024OIe();
		m_env._0024cke();
	}

	public override void _0024YIe()
	{
		base._0024YIe();
		m_env._0024cke();
	}

	protected override void _0024eje()
	{
		base._0024eje();
		m_env._0024cke();
	}

	public bool _0024Eje(int _1)
	{
		return _0024gje(_1)?.IsActive ?? false;
	}

	public int _0024fje()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RechargeSignMaxDay);
	}

	public bool _0024Fje(int _1, int _1)
	{
		RechargeSignActivityInfo rechargeSignActivityInfo = _0024gje(_1);
		if (rechargeSignActivityInfo == null)
		{
			return false;
		}
		return _1 <= rechargeSignActivityInfo.SignedDays;
	}

	public RechargeSignActivityInfo _0024gje(int _1)
	{
		return _0024DNb.SignInfos.Find((RechargeSignActivityInfo rechargeSignActivityInfo) => rechargeSignActivityInfo.Id == _1);
	}

	public List<RechargeSignActivityInfo> _0024Gje()
	{
		return _0024DNb.SignInfos;
	}

	public bool _0024hje(int _1, int _1)
	{
		return _0024gje(_1)?.GetRewardsDays.Contains(_1) ?? false;
	}
}
