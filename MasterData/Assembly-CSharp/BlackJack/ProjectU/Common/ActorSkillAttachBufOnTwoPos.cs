using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufOnTwoPos : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBufOnTwoPos(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override BattleGrid _0024FTC(BattleGrid p1)
	{
		return m_owner._0024oGC();
	}

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024gTC(p1, p2, p3, p4, p5);
		if (p4 != null)
		{
			List<BattleGridInfo4Attack> list2 = base._0024gTC(p4, p2, p3, null, p5);
			if (list2.Count > 0)
			{
				list2.AddRange(list);
				return list2;
			}
		}
		return list;
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		BattleActorChar battleActorChar = p1._0024JH();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == p2)
		{
			return false;
		}
		return _0024fTC(p1);
	}

	protected override bool _0024hTC(BattleGrid p1)
	{
		return _0024GTC(p1, null);
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (_0024mvC() == SkillDamageType.SkillDamageType_Heal && m_conf.PropertiesList.Count > 0)
		{
			base._0024eTC(p1, p2, p3);
		}
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = ((m_castProcess != null) ? m_castProcess : _0024TuC());
		RepeatedField<int> funcParams = m_conf.FuncParams;
		if (!funcParams.Any())
		{
			return;
		}
		m_skillPipeTargetList.Clear();
		m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024JH());
		if (m_skillPipeSelectGrid2 != null)
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid2._0024JH());
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != null)
			{
				actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
			}
		}
		foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
		{
			if (skillPipeTarget2 == null)
			{
				continue;
			}
			foreach (int item in funcParams)
			{
				skillPipeTarget2._0024AHC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024hAb();
	}
}
