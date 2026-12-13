using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTransformToCharacterBase : ActorBufTriggerable
{
	private BattleActorChar _0024mj;

	protected ActorBufTransformToCharacterBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufTransformToCharacterBase actorBufTransformToCharacterBase)
		{
			_0024mj = actorBufTransformToCharacterBase._0024mj;
		}
	}

	protected void _0024Cu()
	{
		Grid2D grid2D = m_owner._0024lFC();
		m_owner._0024fEC();
		if (!_0024El()._0024dfd(_0024Fu(), m_owner._0024bFC(), m_owner.GetHpPercent(), (int)m_owner._0024gFC(), m_owner._0024FFC(), grid2D.m_x, grid2D.m_y, null, out var , out var _2))
		{
			DebugUtility._0024rdb("ActorBufTransformToCharacterBase fail errCode:{0}", _2);
		}
		m_owner._0024Cab();
		BattleActorChar battleActorChar =  as BattleActorChar;
		_0024mj = m_owner;
		_0024eu(m_owner, battleActorChar);
		_0024Eu(m_owner, battleActorChar);
		_0024fu(m_owner, battleActorChar);
		_0024du(battleActorChar);
		_0024El()._0024Lfd();
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
		_0024mj = null;
		m_owner._0024fGC(this);
	}

	private void _0024du(BattleActorChar _1)
	{
		bool flag = !m_owner._0024HFC();
		if (flag)
		{
			_1._0024zfC(0);
			_1._0024ljC(_1: true);
		}
		m_owner._0024pab(m_owner, _1, null);
		m_owner._0024IiC(_1);
		if (flag)
		{
			_1._0024aab(_1);
		}
	}

	protected void _0024Du()
	{
		if (!m_owner._0024MFC())
		{
			Grid2D grid2D = m_owner._0024lFC();
			m_owner._0024OjC();
			if (_0024mj == null)
			{
				DebugUtility._0024rdb("ActorBufTransformToCharacterBase ResumeSelf fail no m_originalActor");
				return;
			}
			_0024mj._0024kFC(grid2D);
			_0024El()._0024bed(_0024mj);
			_0024mj._0024EEC();
			_0024eu(m_owner, _0024mj);
			_0024fu(m_owner, _0024mj);
			_0024du(_0024mj);
			_0024El()._0024Lfd();
			((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
			_0024mj = null;
			m_owner._0024fGC(this);
		}
	}

	private void _0024eu(BattleActorChar _1, BattleActorChar _1)
	{
		int num = _1._0024XjC();
		if (num > 0)
		{
			_1._0024YjC(num);
		}
	}

	private void _0024Eu(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1._0024tiC())
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024siC();
		if (configDataWeaponGradeInfo != null)
		{
			if (configDataWeaponGradeInfo.ActorBuffId1 != 0)
			{
				_1._0024EGC(_0024Gu(), 1, -1, BufSrcType.Weapon, _1, null, null, null);
			}
			if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
			{
				_1._0024EGC(_0024hu(), 1, -1, BufSrcType.Weapon, _1, null, null, null);
			}
			if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
			{
				_1._0024EGC(_0024Hu(), 1, -1, BufSrcType.Weapon, _1, null, null, null);
			}
		}
	}

	private void _0024fu(BattleActorChar _1, BattleActorChar _1)
	{
		ActorBufTriggerHelper._0024FU(_1, _1);
		if (!_0024gu())
		{
			int num = _0024iu();
			ActorBufBase actorBufBase = _1._0024mgC(num);
			if (actorBufBase == null)
			{
				_1._0024EGC(num, _0024xK(), _0024Fl(), SrcType, _0024bl(), _0024Bl(), _0024cl(), _0024Cl());
				_1._0024mgC(num)?._0024SkC(this);
			}
		}
		ActorBufTriggerHelper._0024gU(_1, _1);
	}

	private int _0024Fu()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected bool _0024gu()
	{
		return _0024Fu() == 0;
	}

	private int _0024Gu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024hu()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Hu()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024iu()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
