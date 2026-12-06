using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class LPFCMBGLGBM : IGMFGFBJJIM
{
	[CompilerGenerated]
	private sealed class BBMKOIPAFIJ
	{
		public LPFCMBGLGBM _003C_003E4__this;

		public Action finishCallback;

		public BBMKOIPAFIJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void ENJCBOMPJMA(object o)
		{
			_003C_003E4__this.GLJNNIENOBL.SetActive(value: false);
			finishCallback?.Invoke();
		}
	}

	public override void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ)
	{
		NPKGGGHLCMF(NMMILDIJDLE, IHCHOJFOAAJ);
	}

	public void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ, Action MPKADOCJKHE = null)
	{
		BBMKOIPAFIJ CS_0024_003C_003E8__locals4 = new BBMKOIPAFIJ();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.finishCallback = MPKADOCJKHE;
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"listMonopolyPointResourcesDatas can't find data! id = {IHCHOJFOAAJ}");
		}
		else
		{
			if (string.IsNullOrEmpty(dataById.IFPELGCADJL))
			{
				return;
			}
			if (null == GLJNNIENOBL)
			{
				string lJOKKHADJFE = KNEIEALBCIK.OPGMMCKPDLJ + "/" + dataById.IFPELGCADJL + ".prefab";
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
				IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(componentInChildren.main.duration, (object o) =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.GLJNNIENOBL.SetActive(value: false);
					CS_0024_003C_003E8__locals4.finishCallback?.Invoke();
				});
			}
		}
	}
}
