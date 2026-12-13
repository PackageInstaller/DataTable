using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufOnTwoPos : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBufOnTwoPos(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override BattleGrid _0024koC(BattleGrid _1)
	{
		return m_owner._0024WbC();
	}

	public override List<BattleGridInfo4Attack> _0024KoC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024KoC(_1, _1, _1, _1, _1);
		if (_1 != null)
		{
			List<BattleGridInfo4Attack> list2 = base._0024KoC(_1, _1, _1, null, _1);
			if (list2.Count > 0)
			{
				list2.AddRange(list);
				return list2;
			}
		}
		return list;
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		BattleActorChar battleActorChar = _1._0024jH();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == _1)
		{
			return false;
		}
		return _0024JoC(_1);
	}

	protected override bool _0024LoC(BattleGrid _1)
	{
		return _0024loC(_1, null);
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (_0024oPC() == SkillDamageType.SkillDamageType_Heal && m_conf.PropertiesList.Count > 0)
		{
			base._0024IoC(_1, _1, _1);
		}
		m_owner._0024bab();
		ActionProcessAttackBase actionProcessAttackBase = ((m_castProcess != null) ? m_castProcess : _0024xOC());
		RepeatedField<int> funcParams = m_conf.FuncParams;
		if (!funcParams.Any())
		{
			return;
		}
		m_skillPipeTargetList.Clear();
		m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024jH());
		if (m_skillPipeSelectGrid2 != null)
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid2._0024jH());
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != null)
			{
				actionProcessAttackBase._0024KZA(skillPipeTarget._0024EbC());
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
				skillPipeTarget2._0024jcC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024bab();
	}
}
