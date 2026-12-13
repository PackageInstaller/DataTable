using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTransformToCharacterBase : ActorBufTriggerable
{
	private BattleActorChar _0024mj;

	protected ActorBufTransformToCharacterBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufTransformToCharacterBase actorBufTransformToCharacterBase)
		{
			_0024mj = actorBufTransformToCharacterBase._0024mj;
		}
	}

	protected void _0024du()
	{
		Grid2D grid2D = m_owner._0024pbC();
		m_owner._0024JaC();
		if (!_0024El()._0024bAd(_0024gu(), m_owner._0024fbC(), m_owner.GetHpPercent(), (int)m_owner._0024kbC(), m_owner._0024JbC(), grid2D.m_x, grid2D.m_y, null, out var , out var _2))
		{
			DebugUtility._0024Pdb("ActorBufTransformToCharacterBase fail errCode:{0}", _2);
		}
		m_owner._0024bab();
		BattleActorChar battleActorChar =  as BattleActorChar;
		_0024mj = m_owner;
		_0024Eu(m_owner, battleActorChar);
		_0024fu(m_owner, battleActorChar);
		_0024Fu(m_owner, battleActorChar);
		_0024Du(battleActorChar);
		_0024El()._0024JAd();
		((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
		_0024mj = null;
		m_owner._0024JcC(this);
	}

	private void _0024Du(BattleActorChar _1)
	{
		bool flag = !m_owner._0024LbC();
		if (flag)
		{
			_1._0024dbC(0);
			_1._0024pEC(_1: true);
		}
		m_owner._0024Nab(m_owner, _1, null);
		m_owner._0024nDC(_1);
		if (flag)
		{
			_1._0024YZA(_1);
		}
	}

	protected void _0024eu()
	{
		if (!m_owner._0024QbC())
		{
			Grid2D grid2D = m_owner._0024pbC();
			m_owner._0024SEC();
			if (_0024mj == null)
			{
				DebugUtility._0024Pdb("ActorBufTransformToCharacterBase ResumeSelf fail no m_originalActor");
				return;
			}
			_0024mj._0024obC(grid2D);
			_0024El()._0024zzC(_0024mj);
			_0024mj._0024jaC();
			_0024Eu(m_owner, _0024mj);
			_0024Fu(m_owner, _0024mj);
			_0024Du(_0024mj);
			_0024El()._0024JAd();
			((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
			_0024mj = null;
			m_owner._0024JcC(this);
		}
	}

	private void _0024Eu(BattleActorChar _1, BattleActorChar _1)
	{
		int num = _1._0024BfC();
		if (num > 0)
		{
			_1._0024CfC(num);
		}
	}

	private void _0024fu(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1._0024XDC())
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024WDC();
		if (configDataWeaponGradeInfo != null)
		{
			if (configDataWeaponGradeInfo.ActorBuffId1 != 0)
			{
				_1._0024jcC(_0024hu(), 1, -1, BufSrcType.Weapon, _1, null, null, null);
			}
			if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
			{
				_1._0024jcC(_0024Hu(), 1, -1, BufSrcType.Weapon, _1, null, null, null);
			}
			if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
			{
				_1._0024jcC(_0024iu(), 1, -1, BufSrcType.Weapon, _1, null, null, null);
			}
		}
	}

	private void _0024Fu(BattleActorChar _1, BattleActorChar _1)
	{
		ActorBufTriggerHelper._0024gU(_1, _1);
		if (!_0024Gu())
		{
			int num = _0024Iu();
			ActorBufBase actorBufBase = _1._0024QBC(num);
			if (actorBufBase == null)
			{
				_1._0024jcC(num, _0024xK(), _0024Fl(), SrcType, _0024bl(), _0024Bl(), _0024cl(), _0024Cl());
				_1._0024QBC(num)?._0024wFC(this);
			}
		}
		ActorBufTriggerHelper._0024GU(_1, _1);
	}

	private int _0024gu()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected bool _0024Gu()
	{
		return _0024gu() == 0;
	}

	private int _0024hu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Hu()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024iu()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Iu()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
