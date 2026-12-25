using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillCooperateAttackBase : ActorSkillNonNormalAttackBase
{
	protected ActorSkillCooperateAttackBase(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected void _0024zEA(BattleGrid p1, bool p2 = false, List<int> p3 = null, bool p4 = false, bool p5 = true, int p6 = 0)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		if (actionProcessAttackBase is ActionProcessCooperateProcess actionProcessCooperateProcess)
		{
			if (p4)
			{
				actionProcessCooperateProcess.m_cooperateType = CooperateType.CooperateType_AddBuff;
			}
			if (p6 != 0)
			{
				actionProcessCooperateProcess.m_processSkillId = p6;
			}
		}
		RepeatedField<int> funcParams = m_conf.FuncParams;
		int num = ((funcParams.Count > 0) ? funcParams.get_Item(0) : 0);
		int num2 = ((funcParams.Count > 1) ? funcParams.get_Item(1) : 0);
		BattleActorChar battleActorChar = (BattleActorChar)m_env._0024ERC()._0024kEd();
		if (battleActorChar == null)
		{
			return;
		}
		BattleActorChar battleActorChar2 = _0024qeA();
		if (battleActorChar2 == null)
		{
			return;
		}
		actionProcessAttackBase._0024Qab(battleActorChar2._0024wgC());
		if (num != 0)
		{
			battleActorChar._0024AHC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, p9: false, null, p5);
		}
		int num3 = ((funcParams.Count > 2) ? funcParams.get_Item(2) : 0);
		if (num3 != 0 && battleActorChar._0024zhC(num3, 1, p3: false))
		{
			int num4 = ((funcParams.Count > 3) ? funcParams.get_Item(3) : 0);
			if (num4 != 0)
			{
				battleActorChar._0024AHC(num4, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, p9: false, null, p5);
			}
		}
		int num5 = ((funcParams.Count > 4) ? funcParams.get_Item(4) : 0);
		if (num5 != 0)
		{
			m_env._0024ERC()._0024Kgd()?._0024AHC(num5, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, p9: false, null, p5);
		}
		if (num2 != 0)
		{
			battleActorChar2._0024AHC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null, p9: false, null, p5);
		}
	}

	protected void _0024ZEA(BattleGrid p1, bool p2 = false, List<int> p3 = null, bool p4 = false, bool p5 = false, int p6 = 0)
	{
		ActionProcess actionProcess = (p4 ? _0024TuC() : _0024cUC());
		if (actionProcess is ActionProcessCooperateProcess actionProcessCooperateProcess)
		{
			if (p5)
			{
				actionProcessCooperateProcess.m_cooperateType = CooperateType.CooperateType_Attack;
			}
			if (p6 != 0)
			{
				actionProcessCooperateProcess.m_processSkillId = p6;
			}
		}
		BattleActorChar battleActorChar = p1._0024JH();
		_0024CUC(battleActorChar, p2: false, p3: false, p4: false, p5: false, out var p7, out var p8);
		ActorSkillBase actorSkillBase = m_env._0024ERC()._0024Zed();
		BattleActorBase srcActor = actorSkillBase._0024WtC();
		if (p7 == null)
		{
			return;
		}
		p7.m_srcActor = srcActor;
		p7.m_directSrcActor = m_charOwner;
		p7.m_isFromCooperate = true;
		p7.m_damageFlag |= 1024;
		battleActorChar._0024zGC(p7);
		if (!p7._0024eYA())
		{
			ActionProcess actionProcess2 = m_owner._0024yab(p7.m_destActor, p7, actionProcess.m_id, 0);
			if (battleActorChar._0024iGC() && actionProcess2 != null)
			{
				BattleActorChar battleActorChar2 = m_srcBufSrcActor as BattleActorChar;
				int p9 = 0;
				int p10 = 0;
				if (battleActorChar2 != null)
				{
					p9 = battleActorChar2._0024wgC();
					p10 = battleActorChar2._0024kJC();
				}
				m_owner._0024xab(battleActorChar, _0024NCA(), p4: false, actionProcess2.m_id, 0, p9, p10);
				BattleActorBase p11 = ((IBattleActorCompOwner)battleActorChar)._0024PtC()._0024qPC();
				battleActorChar._0024qi(p11, new DamageSourceInfo(DamageSourceType.Skill, actorSkillBase._0024wtC()));
			}
		}
		AttackInfo attackInfo = new AttackInfo();
		attackInfo.m_srcActor = srcActor;
		attackInfo.m_srcSkill = this;
		attackInfo._0024PYA(battleActorChar, p7, p8);
		m_owner._0024ghC()._0024LYA(p7);
		_0024WDA(attackInfo);
		m_owner._0024ghC()._0024mYA(attackInfo);
		_0024YDA();
	}

	protected override ActionProcessAttackBase _0024TuC()
	{
		ActionProcessCooperateProcess actionProcessCooperateProcess = ProcessFactory._0024vab<ActionProcessCooperateProcess>(ProcessType.ProcessType_CooperateAttack);
		actionProcessCooperateProcess.m_owner = m_owner;
		m_castProcess = actionProcessCooperateProcess;
		m_castProcess.m_skillId = _0024wtC();
		actionProcessCooperateProcess.m_processSkillId = m_castProcess.m_skillId;
		m_castProcess.m_changeedSign = m_changeedSkillSign;
		m_env._0024CvC(m_castProcess);
		return m_castProcess;
	}
}
