using CommonFrameWork;
using Google.Protobuf.Collections;
using MiniGames.TpsShoot;
using UnityEngine;

public class LLKJGIOBBJO : DIDHDFKLOEP
{
	private Vector3 NAOPAKKNOGP;

	private bool AGBIEHBLJJM;

	private float PGLGLCNGIEM;

	private int PDAFHICGPFD = 10;

	private int BBJJELMEDMD = 1000;

	private float CPLDLJPKNBN;

	public override void PPDFDNHBAIB()
	{
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (AGBIEHBLJJM)
		{
			PGLGLCNGIEM += Time.deltaTime * OAJLFLLMFJC;
			if (PGLGLCNGIEM >= 1f)
			{
				AGFOOEIJDHF.PGHFCCEOMKG(DCEJBBHADLK: true);
			}
		}
		else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.defense.transform.position.x < PPJGFEAOAKE.position.x)
		{
			AGBIEHBLJJM = true;
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.NLMGOFPBELF((int)MHOMGIADNBB.JJLMJOPGJNE);
		}
	}

	public override void MGNDPPLEBDM(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == DEDEPKJMNDP.OnImpactingNut && (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CPLDLJPKNBN) * 1000f > (float)BBJJELMEDMD)
		{
			NutWall obj = AAIHONDHEGA as NutWall;
			float num = AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.DamageUp) / 100f;
			float num2 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.OCNPCELJEEF();
			obj.PFNMINLLJFD((int)((float)PDAFHICGPFD * (num + 1f) * num2), AGFOOEIJDHF);
			CPLDLJPKNBN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		}
	}

	public override void FAGHHFMMNLH()
	{
		NAOPAKKNOGP = PPJGFEAOAKE.position;
		AGBIEHBLJJM = false;
		PGLGLCNGIEM = 0f;
		CPLDLJPKNBN = 0f;
		RepeatedField<uint> repeatedField = MHOMGIADNBB.FBGGANHPOHP;
		if (repeatedField.Count > 0)
		{
			PDAFHICGPFD = (int)repeatedField[0];
		}
		if (repeatedField.Count > 1)
		{
			BBJJELMEDMD = (int)repeatedField[1];
		}
	}
}
