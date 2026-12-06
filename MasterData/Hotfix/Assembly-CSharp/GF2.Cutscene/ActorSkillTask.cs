using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Skill")]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorSkillTask : ActorTaskBase
{
	public enum CEIDDJFJKPK
	{
		NormalAttack
	}

	public enum IGDKNJGEMBP
	{
		Actor,
		Grid
	}

	private DCDGFNLILCJ m_command;

	public CEIDDJFJKPK m_SkillType;

	public IGDKNJGEMBP m_CastType;

	private ActorTrack m_parent;

	public int skillId;

	public int gridId;

	public int CastTarget;

	public bool GetCoverAfterAttack = true;

	public bool PlayHitReaction;

	private void FNLNILCLCKN(int NHGCACJKGEC, CEIDDJFJKPK BDGFOHHAONG, IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_parent.isRuntimeRole)
		{
			if (m_parent.isAlly)
			{
				long num = m_parent.m_playerRoleInternal.MCGAGLHLLPG;
				if (BDGFOHHAONG == CEIDDJFJKPK.NormalAttack)
				{
					skillId = (int)LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).KOPGIMBDJJB;
				}
			}
			else
			{
				KIGIFPPMDJM kIGIFPPMDJM = m_parent.m_npcRoleInternal.LCJGEJKPIFD;
				if (BDGFOHHAONG == CEIDDJFJKPK.NormalAttack)
				{
					skillId = (int)kIGIFPPMDJM.KOPGIMBDJJB;
				}
			}
		}
		else if (m_parent.isAlly)
		{
			uint num2 = ((m_parent.m_SetActorNotActiveType != HFFCHJANBHC.PresetGun) ? m_parent.LogicId : LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(m_parent.LogicId).PLGPDIPMBIF);
			if (BDGFOHHAONG == CEIDDJFJKPK.NormalAttack)
			{
				skillId = (int)LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num2).KOPGIMBDJJB;
			}
		}
		else
		{
			uint logicId = m_parent.LogicId;
			if (BDGFOHHAONG == CEIDDJFJKPK.NormalAttack)
			{
				skillId = (int)LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(logicId).KOPGIMBDJJB;
			}
		}
		m_command = BJNGHCLFJAL.FHFEHEKBHML(m_parent.actorID).AAHLMJMJLOG(skillId, (FOLIEOFGDCF)BJNGHCLFJAL.FHFEHEKBHML(NHGCACJKGEC), PlayHitReaction);
		if (GetCoverAfterAttack)
		{
			m_command = BJNGHCLFJAL.FHFEHEKBHML(m_parent.actorID).BBKIEPDCHKC();
		}
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (IsCompleted)
		{
			return;
		}
		m_parent = (ActorTrack)parent;
		IsCompleted = false;
		if (m_SkillType == CEIDDJFJKPK.NormalAttack)
		{
			if (m_CastType == IGDKNJGEMBP.Actor)
			{
				FNLNILCLCKN(CastTarget, CEIDDJFJKPK.NormalAttack, BJNGHCLFJAL);
			}
			else
			{
				Debug.LogError("普攻配置了对地格释放 不合法");
			}
		}
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_command.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		m_command.CMDIPCEEPHO();
	}
}
