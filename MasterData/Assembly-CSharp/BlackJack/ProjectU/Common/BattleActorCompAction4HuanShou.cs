using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4HuanShou : BattleActorCompAction
{
	private BattleActorHuanShou _0024Zn;

	protected ConfigDataSBSectHuanShouBaseInfo m_huanShouConfInfo;

	private int _0024aN;

	private int _0024AN;

	public BattleActorCompAction4HuanShou(IBattleActorCharCompOwner p1)
		: base(p1)
	{
		_0024Zn = p1 as BattleActorHuanShou;
	}

	public override void _0024xRC(int p1)
	{
		base._0024xRC(p1);
		ConfigDataHuanShouSkillInfo configDataHuanShouSkillInfo = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(p1);
		if (configDataHuanShouSkillInfo != null)
		{
			_0024Kz(configDataHuanShouSkillInfo.SkillActionPoint);
		}
	}

	public override void _0024yRC(bool p1)
	{
		if (m_huanShouConfInfo != null && !m_compBasicCtx._0024eGC())
		{
			_0024Kz(m_huanShouConfInfo.ActionCost);
		}
		base._0024yRC(p1);
	}

	public void _0024Kz(int p1)
	{
		_0024aN -= p1;
		if (_0024aN <= 0)
		{
			_0024Zn._0024KkC();
			_0024Zn._0024uAb(_0024Zn, p3: true, m_huanShouConfInfo.RetreatEffectId);
		}
		else
		{
			_0024Zn._0024yAb(_0024Zn, _0024aN);
		}
	}

	public void _0024lz(int p1)
	{
		_0024aN += p1;
		if (_0024aN >= _0024AN)
		{
			_0024aN = _0024AN;
		}
		_0024Zn._0024yAb(_0024Zn, _0024aN);
	}

	public int _0024Lz()
	{
		return _0024aN;
	}

	public int _0024mz()
	{
		return _0024AN;
	}

	public void _0024Mz(int p1)
	{
		m_huanShouConfInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p1);
		if (m_huanShouConfInfo != null)
		{
			_0024aN = m_huanShouConfInfo.InitActionPoints;
			_0024AN = _0024aN;
		}
	}
}
