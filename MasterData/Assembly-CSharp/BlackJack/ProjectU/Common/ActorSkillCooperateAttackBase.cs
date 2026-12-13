using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillCooperateAttackBase : ActorSkillNonNormalAttackBase
{
	protected ActorSkillCooperateAttackBase(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected void _0024wEA(BattleGrid _1, bool _1 = false, List<int> _1 = null, bool _1 = false, bool _1 = true, int _1 = 0)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		if (actionProcessAttackBase is ActionProcessCooperateProcess actionProcessCooperateProcess)
		{
			if (_1)
			{
				actionProcessCooperateProcess.m_cooperateType = CooperateType.CooperateType_AddBuff;
			}
			if (_1 != 0)
			{
				actionProcessCooperateProcess.m_processSkillId = _1;
			}
		}
		RepeatedField<int> funcParams = m_conf.FuncParams;
		int num = ((funcParams.Count > 0) ? funcParams.get_Item(0) : 0);
		int num2 = ((funcParams.Count > 1) ? funcParams.get_Item(1) : 0);
		BattleActorChar battleActorChar = (BattleActorChar)m_env._0024JmC()._0024gzC();
		if (battleActorChar == null)
		{
			return;
		}
		BattleActorChar battleActorChar2 = _0024NeA();
		if (battleActorChar2 == null)
		{
			return;
		}
		actionProcessAttackBase._0024KZA(battleActorChar2._0024EbC());
		if (num != 0)
		{
			battleActorChar._0024jcC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, _1: false, null, _1);
		}
		int num3 = ((funcParams.Count > 2) ? funcParams.get_Item(2) : 0);
		if (num3 != 0 && battleActorChar._0024HcC(num3, 1, false, false))
		{
			int num4 = ((funcParams.Count > 3) ? funcParams.get_Item(3) : 0);
			if (num4 != 0)
			{
				battleActorChar._0024jcC(num4, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, _1: false, null, _1);
			}
		}
		int num5 = ((funcParams.Count > 4) ? funcParams.get_Item(4) : 0);
		if (num5 != 0)
		{
			m_env._0024JmC()._0024GAd()?._0024jcC(num5, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, _1: false, null, _1);
		}
		if (num2 != 0)
		{
			battleActorChar2._0024jcC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, _1: false, null, _1);
		}
	}

	protected void _0024WEA(BattleGrid _1, bool _1 = false, List<int> _1 = null, bool _1 = false, bool _1 = false, int _1 = 0)
	{
		ActionProcess actionProcess = (_1 ? _0024xOC() : _0024FpC());
		if (actionProcess is ActionProcessCooperateProcess actionProcessCooperateProcess)
		{
			if (_1)
			{
				actionProcessCooperateProcess.m_cooperateType = CooperateType.CooperateType_Attack;
			}
			if (_1 != 0)
			{
				actionProcessCooperateProcess.m_processSkillId = _1;
			}
		}
		BattleActorChar battleActorChar = _1._0024jH();
		_0024gpC(battleActorChar, _1: false, _1: false, _1: false, _1: false, out var _2, out var _3);
		ActorSkillBase actorSkillBase = m_env._0024JmC()._0024VYC();
		BattleActorBase srcActor = actorSkillBase._0024boC();
		if (_2 == null)
		{
			return;
		}
		_2.m_srcActor = srcActor;
		_2.m_directSrcActor = m_charOwner;
		_2.m_isFromCooperate = true;
		_2.m_damageFlag |= 1024;
		battleActorChar._0024HBC(_2);
		if (!_2._0024IyA())
		{
			ActionProcess actionProcess2 = m_owner._0024sZA(_2.m_destActor, _2, actionProcess.m_id, 0);
			if (battleActorChar._0024QbC() && actionProcess2 != null)
			{
				BattleActorChar battleActorChar2 = m_srcBufSrcActor as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar2 != null)
				{
					num = battleActorChar2._0024EbC();
					num2 = battleActorChar2._0024seC();
				}
				m_owner._0024rZA(battleActorChar, _0024lCA(), _1: false, actionProcess2.m_id, 0, num, num2);
				BattleActorBase battleActorBase = ((IBattleActorCompOwner)battleActorChar)._0024uNC()._0024vkC();
				battleActorChar._0024qi(battleActorBase, new DamageSourceInfo(DamageSourceType.Skill, actorSkillBase._0024AoC()));
			}
		}
		AttackInfo attackInfo = new AttackInfo();
		attackInfo.m_srcActor = srcActor;
		attackInfo.m_srcSkill = this;
		attackInfo._0024uyA(battleActorChar, _2, _3);
		m_owner._0024OBC()._0024qyA(_2);
		_0024uDA(attackInfo);
		m_owner._0024OBC()._0024QyA(attackInfo);
		_0024wDA();
	}

	protected override ActionProcessAttackBase _0024xOC()
	{
		ActionProcessCooperateProcess actionProcessCooperateProcess = ProcessFactory._0024pZA<ActionProcessCooperateProcess>(ProcessType.ProcessType_CooperateAttack);
		actionProcessCooperateProcess.m_owner = m_owner;
		m_castProcess = actionProcessCooperateProcess;
		m_castProcess.m_skillId = _0024AoC();
		actionProcessCooperateProcess.m_processSkillId = m_castProcess.m_skillId;
		m_castProcess.m_changeedSign = m_changeedSkillSign;
		m_env._0024FPC(m_castProcess);
		return m_castProcess;
	}
}
