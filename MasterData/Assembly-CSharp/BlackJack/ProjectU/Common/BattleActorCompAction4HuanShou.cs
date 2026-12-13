using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4HuanShou : BattleActorCompAction
{
	private BattleActorHuanShou _0024un;

	protected ConfigDataSBSectHuanShouBaseInfo m_huanShouConfInfo;

	private int _0024Un;

	private int _0024vn;

	public BattleActorCompAction4HuanShou(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		_0024un = _1 as BattleActorHuanShou;
	}

	public override void _0024YQC(int _1)
	{
		base._0024YQC(_1);
		ConfigDataHuanShouSkillInfo configDataHuanShouSkillInfo = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(_1);
		if (configDataHuanShouSkillInfo != null)
		{
			_0024Gz(configDataHuanShouSkillInfo.SkillActionPoint);
		}
	}

	public override void _0024ZQC(bool _1)
	{
		if (m_huanShouConfInfo != null && !m_compBasicCtx._0024IFC())
		{
			_0024Gz(m_huanShouConfInfo.ActionCost);
		}
		base._0024ZQC(_1);
	}

	public void _0024Gz(int _1)
	{
		_0024Un -= _1;
		if (_0024Un <= 0)
		{
			_0024un._0024OjC();
			_0024un._0024Pab(_0024un, _1: true, m_huanShouConfInfo.RetreatEffectId);
		}
		else
		{
			_0024un._0024Tab(_0024un, _0024Un);
		}
	}

	public void _0024hz(int _1)
	{
		_0024Un += _1;
		if (_0024Un >= _0024vn)
		{
			_0024Un = _0024vn;
		}
		_0024un._0024Tab(_0024un, _0024Un);
	}

	public int _0024Hz()
	{
		return _0024Un;
	}

	public int _0024iz()
	{
		return _0024vn;
	}

	public void _0024Iz(int _1)
	{
		m_huanShouConfInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (m_huanShouConfInfo != null)
		{
			_0024Un = m_huanShouConfInfo.InitActionPoints;
			_0024vn = _0024Un;
		}
	}
}
