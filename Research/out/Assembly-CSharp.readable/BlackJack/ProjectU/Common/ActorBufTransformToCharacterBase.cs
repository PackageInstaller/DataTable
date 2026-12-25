using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTransformToCharacterBase : ActorBufTriggerable
{
	private BattleActorChar _0024Mj;

	protected ActorBufTransformToCharacterBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufTransformToCharacterBase actorBufTransformToCharacterBase)
		{
			_0024Mj = actorBufTransformToCharacterBase._0024Mj;
		}
	}

	protected void _0024eu()
	{
		Grid2D grid2D = m_owner._0024GGC();
		m_owner._0024AFC();
		if (!_0024El()._0024fgd(_0024hu(), m_owner._0024WgC(), m_owner.GetHpPercent(), (int)m_owner._0024BGC(), m_owner._0024bGC(), grid2D.m_x, grid2D.m_y, null, out var p, out var p2))
		{
			DebugUtility._0024WDb("ActorBufTransformToCharacterBase fail errCode:{0}", p2);
		}
		m_owner._0024hAb();
		BattleActorChar battleActorChar = p as BattleActorChar;
		_0024Mj = m_owner;
		_0024Fu(m_owner, battleActorChar);
		_0024gu(m_owner, battleActorChar);
		_0024Gu(m_owner, battleActorChar);
		_0024Eu(battleActorChar);
		_0024El()._0024Ngd();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
		_0024Mj = null;
		m_owner._0024bHC(this);
	}

	private void _0024Eu(BattleActorChar p1)
	{
		bool flag = !m_owner._0024dGC();
		if (flag)
		{
			p1._0024UgC(0);
			p1._0024hkC(p1: true);
		}
		m_owner._0024TAb(m_owner, p1, null);
		m_owner._0024EjC(p1);
		if (flag)
		{
			p1._0024EAb(p1);
		}
	}

	protected void _0024fu()
	{
		if (!m_owner._0024iGC())
		{
			Grid2D p = m_owner._0024GGC();
			m_owner._0024KkC();
			if (_0024Mj == null)
			{
				DebugUtility._0024WDb("ActorBufTransformToCharacterBase ResumeSelf fail no m_originalActor");
				return;
			}
			_0024Mj._0024FGC(p);
			_0024El()._0024dfd(_0024Mj);
			_0024Mj._0024aFC();
			_0024Fu(m_owner, _0024Mj);
			_0024Gu(m_owner, _0024Mj);
			_0024Eu(_0024Mj);
			_0024El()._0024Ngd();
			((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
			_0024Mj = null;
			m_owner._0024bHC(this);
		}
	}

	private void _0024Fu(BattleActorChar p1, BattleActorChar p2)
	{
		int num = p1._0024VkC();
		if (num > 0)
		{
			p2._0024WkC(num);
		}
	}

	private void _0024gu(BattleActorChar p1, BattleActorChar p2)
	{
		if (p1._0024pjC())
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1._0024ojC();
		if (configDataWeaponGradeInfo != null)
		{
			if (configDataWeaponGradeInfo.ActorBuffId1 != 0)
			{
				p2._0024AHC(_0024iu(), 1, -1, BufSrcType.Weapon, p2, null, null, null);
			}
			if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
			{
				p2._0024AHC(_0024Iu(), 1, -1, BufSrcType.Weapon, p2, null, null, null);
			}
			if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
			{
				p2._0024AHC(_0024ju(), 1, -1, BufSrcType.Weapon, p2, null, null, null);
			}
		}
	}

	private void _0024Gu(BattleActorChar p1, BattleActorChar p2)
	{
		ActorBufTriggerHelper._0024hU(p1, p2);
		if (!_0024Hu())
		{
			int p3 = _0024Ju();
			ActorBufBase actorBufBase = p2._0024ihC(p3);
			if (actorBufBase == null)
			{
				p2._0024AHC(p3, _0024xK(), _0024Fl(), SrcType, _0024bl(), _0024Bl(), _0024cl(), _0024Cl());
				p2._0024ihC(p3)?._0024qlC(this);
			}
		}
		ActorBufTriggerHelper._0024HU(p1, p2);
	}

	private int _0024hu()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected bool _0024Hu()
	{
		return _0024hu() == 0;
	}

	private int _0024iu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Iu()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ju()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Ju()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
