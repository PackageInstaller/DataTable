using System;
using CommonFrameWork;
using UnityEngine;

public class EAOFAMFDECD : JAELBEEIKCK
{
	private const uint NKIBPDAPGGD = 417u;

	public override int OBELIANFOBH
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void NPKGGGHLCMF(GameObject GPMKCBPOMFJ, bool NMBFAHLNFFF, object BLBAOLKJKLI = null)
	{
		Tuple<int, uint> tuple = BLBAOLKJKLI.OEBLPCEKBCC<Tuple<int, uint>>();
		HPABHDCNFIK = 417u;
		base.NPKGGGHLCMF(GPMKCBPOMFJ, NMBFAHLNFFF, tuple);
		ParticleSystem[] componentsInChildren = OBKFIFDAHNF.DGLGJGNBKKD.GetComponentsInChildren<ParticleSystem>();
		if (componentsInChildren == null)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (i == 0)
			{
				Vector3 localEulerAngles = componentsInChildren[i].transform.localEulerAngles;
				componentsInChildren[i].transform.localEulerAngles = localEulerAngles.CACCMFGNHCK(BPEABJHNNOE.HPKDBGFPNCM(tuple.Item2));
			}
			Color startColor = Singleton<HNODGCDADKL>.Instance.NMAINBHGFCB(tuple.Item1);
			componentsInChildren[i].startColor = startColor;
		}
	}

	public override void NALMLFBHNBK()
	{
		base.NALMLFBHNBK();
	}

	public EAOFAMFDECD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}
}
