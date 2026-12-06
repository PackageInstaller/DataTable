using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FEDKCLFAFGA : JAELBEEIKCK
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	public override int OBELIANFOBH => 12;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		BJHIGAPDGBP = 0u;
	}

	public override void NPKGGGHLCMF(GameObject GPMKCBPOMFJ, bool NMBFAHLNFFF, object BLBAOLKJKLI = null)
	{
		HPABHDCNFIK = BLBAOLKJKLI.OEBLPCEKBCC(0u);
		uint aDGAEJOCILH = 0u;
		if (HPABHDCNFIK == 0)
		{
			Tuple<uint, uint> tuple = BLBAOLKJKLI.OEBLPCEKBCC<Tuple<uint, uint>>();
			if (tuple != null)
			{
				HPABHDCNFIK = tuple.Item1;
				aDGAEJOCILH = tuple.Item2;
			}
		}
		base.NPKGGGHLCMF(GPMKCBPOMFJ, NMBFAHLNFFF);
		if (HPABHDCNFIK != KNEIEALBCIK.OHBFLBPFCKH)
		{
			return;
		}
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
				componentsInChildren[i].transform.localEulerAngles = localEulerAngles.CACCMFGNHCK(BPEABJHNNOE.HPKDBGFPNCM(aDGAEJOCILH));
				break;
			}
		}
	}

	public new void NALMLFBHNBK()
	{
		base.NALMLFBHNBK();
		BJHIGAPDGBP = 0u;
	}

	public FEDKCLFAFGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}
}
