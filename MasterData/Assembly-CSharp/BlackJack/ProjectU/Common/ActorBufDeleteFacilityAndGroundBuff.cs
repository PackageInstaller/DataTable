using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDeleteFacilityAndGroundBuff(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	protected readonly List<BattleActorChar> m_toDeleteActors = new List<BattleActorChar>();

	protected override bool _0024GlC()
	{
		_0024rN();
		return m_toDeleteActors.Count > 0;
	}

	protected void _0024rN()
	{
		m_toDeleteActors.Clear();
		List<BattleGrid> list = ((_0024UN() != -2 || _0024El()._0024Wed() == null || _0024El()._0024Wed().ActionInitiatorActiveSkill == null) ? (SkillFormHelper._0024Cy(_0024El(), _0024al()._0024oGC(), _0024al()._0024hGC(), _0024UN()) as List<BattleGrid>) : _0024El()._0024Wed().ActionInitiatorActiveSkill._0024EEA());
		if (list == null || list.Count == 0)
		{
			return;
		}
		bool flag = m_owner._0024GJC();
		foreach (BattleActorChar item3 in _0024El()._0024rVC())
		{
			if (item3 != null && item3._0024FJC() && (flag || _0024sN(item3)) && list.Contains(item3._0024oGC()) && (_0024tN() != 1 || BattleTeamTypeRelationship._0024bYA(m_owner, item3)) && (_0024tN() != 2 || !BattleTeamTypeRelationship._0024bYA(m_owner, item3)) && (_0024TN() == 0 || item3._0024ihC(_0024TN()) == null) && (_0024vN() == 0 || item3._0024ihC(_0024vN()) != null))
			{
				if ((_0024SN() == 0 || _0024SN() == 1) && item3 is BattleActorFacilitie item)
				{
					m_toDeleteActors.Add(item);
				}
				if ((_0024SN() == 0 || _0024SN() == 2) && item3 is BattleActorGroundBuf item2)
				{
					m_toDeleteActors.Add(item2);
				}
			}
		}
	}

	protected void _0024RN()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < m_toDeleteActors.Count; i++)
		{
			BattleActorChar battleActorChar = m_toDeleteActors.get_Item(i);
			if (battleActorChar != null && (!battleActorChar._0024iGC() || !battleActorChar._0024kkC()))
			{
				if (battleActorChar is BattleActorFacilitie battleActorFacilitie)
				{
					battleActorFacilitie._0024ccA(ActionProcessFacilitieVanish.VanishType.Retreat);
				}
				battleActorChar._0024KkC();
				battleActorChar._0024uAb(battleActorChar, p3: true);
				int item = battleActorChar._0024IJC();
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		m_toDeleteActors.Clear();
		for (int j = 6; j < m_confInfo.FuncParams.Count; j += 2)
		{
			int num = m_confInfo.FuncParams.get_Item(j);
			if (list.Count >= num)
			{
				int p = m_confInfo.FuncParams.get_Item(j + 1);
				m_owner._0024AHC(p, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
		}
	}

	private bool _0024sN(BattleActorChar p1)
	{
		if (p1 is IBattleActorDeleteable battleActorDeleteable)
		{
			if (battleActorDeleteable._0024itC(this))
			{
				return false;
			}
			if (battleActorDeleteable._0024HtC(this))
			{
				return true;
			}
		}
		if (BattleActorSourceType.Summon != p1._0024vgC())
		{
			return false;
		}
		if (p1.MasterID <= 0)
		{
			return false;
		}
		return true;
	}

	protected override void _0024FlC()
	{
		_0024RN();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	protected int _0024SN()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024tN()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024TN()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024uN()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024UN()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024vN()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}
}
