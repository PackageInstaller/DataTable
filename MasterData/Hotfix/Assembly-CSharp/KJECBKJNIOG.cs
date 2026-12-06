using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;

public class KJECBKJNIOG : DIDHDFKLOEP
{
	public Animator JODIKCJCEIP;

	public OJHAEMCFGCP HJLFIPMGNGH;

	public override void FAGHHFMMNLH()
	{
		HJLFIPMGNGH = OJHAEMCFGCP.Idle;
		JODIKCJCEIP = AGFOOEIJDHF.GetComponent<Animator>();
	}

	public override void PPDFDNHBAIB()
	{
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.speed = OAJLFLLMFJC;
			JODIKCJCEIP.enabled = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState != PDHODOACMJP.Pause;
		}
		if (HJLFIPMGNGH != OJHAEMCFGCP.Die)
		{
			float num = AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.CantMove);
			if (HJLFIPMGNGH != OJHAEMCFGCP.Stun && num > 0f)
			{
				HNGKBCKANEL(OJHAEMCFGCP.Stun);
			}
			else if (HJLFIPMGNGH == OJHAEMCFGCP.Stun && num <= 0f)
			{
				HNGKBCKANEL(OJHAEMCFGCP.Idle);
			}
		}
	}

	public override void MGNDPPLEBDM(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnHit && JODIKCJCEIP != null)
		{
			JODIKCJCEIP.SetTrigger("LightHurt");
		}
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnMoveStart)
		{
			HNGKBCKANEL(OJHAEMCFGCP.Move);
		}
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnMoveEnd)
		{
			HNGKBCKANEL(OJHAEMCFGCP.Idle);
		}
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnDie)
		{
			HNGKBCKANEL(OJHAEMCFGCP.Die);
		}
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnSkillStart)
		{
			HNGKBCKANEL(OJHAEMCFGCP.Skill, AAIHONDHEGA);
		}
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnSkillEnding)
		{
			HNGKBCKANEL(OJHAEMCFGCP.SkillEnding, AAIHONDHEGA);
		}
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnSkillEnd || ILCDDLDDHCM == DEDEPKJMNDP.OnMoveEnd)
		{
			HNGKBCKANEL(OJHAEMCFGCP.Idle);
		}
	}

	public bool OIAJDGGINCE()
	{
		if (HJLFIPMGNGH != OJHAEMCFGCP.Idle)
		{
			return HJLFIPMGNGH == OJHAEMCFGCP.Move;
		}
		return true;
	}

	private void HNGKBCKANEL(OJHAEMCFGCP FMDHHEJLPML, object AAIHONDHEGA = null)
	{
		HJLFIPMGNGH = FMDHHEJLPML;
		OOGADIEIEOC(" ChangeFsm:" + FMDHHEJLPML);
		if (!(JODIKCJCEIP == null))
		{
			if (FMDHHEJLPML == OJHAEMCFGCP.Skill)
			{
				int num = (int)AAIHONDHEGA;
				JODIKCJCEIP.SetInteger("State", 10 + num);
			}
			else
			{
				JODIKCJCEIP.SetInteger("State", (int)FMDHHEJLPML);
			}
		}
	}
}
