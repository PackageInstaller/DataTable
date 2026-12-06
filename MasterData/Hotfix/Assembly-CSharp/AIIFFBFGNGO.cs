using CommonFrameWork;
using UnityEngine;

public class AIIFFBFGNGO : JAELBEEIKCK
{
	public override int OBELIANFOBH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void NPKGGGHLCMF(GameObject GPMKCBPOMFJ, bool NMBFAHLNFFF, object BLBAOLKJKLI = null)
	{
		uint aDGAEJOCILH = BLBAOLKJKLI.OEBLPCEKBCC(0u);
		EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(aDGAEJOCILH);
		if (eKKKHKMDFCI != null && eKKKHKMDFCI.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Build)
		{
			HPABHDCNFIK = 418u;
		}
		else
		{
			HPABHDCNFIK = 9006u;
		}
		base.NPKGGGHLCMF(GPMKCBPOMFJ, NMBFAHLNFFF, BLBAOLKJKLI);
		if (eKKKHKMDFCI != null && eKKKHKMDFCI.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Build)
		{
			ParticleSystem componentInChildren = OBKFIFDAHNF.DGLGJGNBKKD.GetComponentInChildren<ParticleSystem>();
			if (componentInChildren != null)
			{
				Vector3 localEulerAngles = componentInChildren.transform.localEulerAngles;
				componentInChildren.transform.localEulerAngles = localEulerAngles.CACCMFGNHCK(BPEABJHNNOE.OCONKBEEGLO(aDGAEJOCILH));
			}
		}
	}

	public AIIFFBFGNGO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}
}
