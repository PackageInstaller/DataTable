using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class IGMFGFBJJIM : NEMEANFGFJM
{
	protected AJKNCHEJGEA IGGJIGCDGHA;

	public override void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ)
	{
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"listMonopolyPointResourcesDatas can't find data! id = {IHCHOJFOAAJ}");
		}
		else
		{
			if (string.IsNullOrEmpty(dataById.AILGAHHGJLM))
			{
				return;
			}
			if (null == GLJNNIENOBL)
			{
				string lJOKKHADJFE = KNEIEALBCIK.OPGMMCKPDLJ + "/" + dataById.AILGAHHGJLM + ".prefab";
				GLJNNIENOBL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			}
			if (!PMCPLKKFLPK(NMMILDIJDLE))
			{
				return;
			}
			ParticleSystem componentInChildren = GLJNNIENOBL.GetComponentInChildren<ParticleSystem>();
			if (componentInChildren != null)
			{
				IGGJIGCDGHA?.OFCHJEBIIKP();
				IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(componentInChildren.main.duration, (object BPHHALPPCME) =>
				{
					GLJNNIENOBL.SetActive(value: false);
				});
			}
		}
	}

	[CompilerGenerated]
	private void MIEKNBHOKIH(object BPHHALPPCME)
	{
		GLJNNIENOBL.SetActive(value: false);
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		IGGJIGCDGHA?.OFCHJEBIIKP();
		IGGJIGCDGHA = null;
	}

	public override void NALMLFBHNBK()
	{
	}
}
