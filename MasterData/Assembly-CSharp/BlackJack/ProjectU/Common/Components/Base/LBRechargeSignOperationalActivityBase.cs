using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBRechargeSignOperationalActivityBase : LBOperationalActivityBase, ILBRechargeSignOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly RechargeSignOperationalActivityInfo _0024bob;

	public LBRechargeSignOperationalActivityBase(RechargeSignOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024bob = p1;
	}

	public override void _0024Dke()
	{
		base._0024Dke();
		m_env._0024rle();
	}

	public override void _0024Nke()
	{
		base._0024Nke();
		m_env._0024rle();
	}

	protected override void _0024tke()
	{
		base._0024tke();
		m_env._0024rle();
	}

	public bool _0024Tke(int p1)
	{
		return _0024vke(p1)?.IsActive ?? false;
	}

	public int _0024uke()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RechargeSignMaxDay);
	}

	public bool _0024Uke(int p1, int p2)
	{
		RechargeSignActivityInfo rechargeSignActivityInfo = _0024vke(p1);
		if (rechargeSignActivityInfo == null)
		{
			return false;
		}
		return p2 <= rechargeSignActivityInfo.SignedDays;
	}

	public RechargeSignActivityInfo _0024vke(int p1)
	{
		return _0024bob.SignInfos.Find((RechargeSignActivityInfo rechargeSignActivityInfo) => rechargeSignActivityInfo.Id == p1);
	}

	public List<RechargeSignActivityInfo> _0024Vke()
	{
		return _0024bob.SignInfos;
	}

	public bool _0024wke(int p1, int p2)
	{
		return _0024vke(p1)?.GetRewardsDays.Contains(p2) ?? false;
	}
}
