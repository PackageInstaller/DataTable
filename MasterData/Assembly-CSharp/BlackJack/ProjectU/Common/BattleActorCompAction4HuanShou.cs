using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4HuanShou : BattleActorCompAction
{
	private BattleActorHuanShou _0024Yn;

	protected ConfigDataSBSectHuanShouBaseInfo m_huanShouConfInfo;

	private int _0024zn;

	private int _0024Zn;

	public BattleActorCompAction4HuanShou(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		_0024Yn = _1 as BattleActorHuanShou;
	}

	public override void _0024cMC(int _1)
	{
		base._0024cMC(_1);
		ConfigDataHuanShouSkillInfo configDataHuanShouSkillInfo = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(_1);
		if (configDataHuanShouSkillInfo != null)
		{
			_0024iz(configDataHuanShouSkillInfo.SkillActionPoint);
		}
	}

	public override void _0024dMC(bool _1)
	{
		if (m_huanShouConfInfo != null && !m_compBasicCtx._0024MbC())
		{
			_0024iz(m_huanShouConfInfo.ActionCost);
		}
		base._0024dMC(_1);
	}

	public void _0024iz(int _1)
	{
		_0024zn -= _1;
		if (_0024zn <= 0)
		{
			_0024Yn._0024SEC();
			_0024Yn._0024oab(_0024Yn, _1: true, m_huanShouConfInfo.RetreatEffectId);
		}
		else
		{
			_0024Yn._0024sab(_0024Yn, _0024zn);
		}
	}

	public void _0024Iz(int _1)
	{
		_0024zn += _1;
		if (_0024zn >= _0024Zn)
		{
			_0024zn = _0024Zn;
		}
		_0024Yn._0024sab(_0024Yn, _0024zn);
	}

	public int _0024jz()
	{
		return _0024zn;
	}

	public int _0024Jz()
	{
		return _0024Zn;
	}

	public void _0024kz(int _1)
	{
		m_huanShouConfInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (m_huanShouConfInfo != null)
		{
			_0024zn = m_huanShouConfInfo.InitActionPoints;
			_0024Zn = _0024zn;
		}
	}
}
