using System.Runtime.CompilerServices;
using UnityEngine;

public class FPHBEOMEPFB : GFPKAOMCCAD
{
	[CompilerGenerated]
	private sealed class NNKKHMLLBOE
	{
		public NOIBENINIII player;

		public NNKKHMLLBOE()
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

		internal void NHNENDMNADO()
		{
			IFDFPIGHBAG.AOENIADPBDK(player.EJNJEKKMDMC, player.COAJIAIFHLN.NNIKPDKALCI, player.COAJIAIFHLN.GKNDENADGJN, JKALMNLNOGN.MoveStateWalk);
		}
	}

	private const float DNDMAHBJFFD = 5f;

	private const float IABNOBDIGNO = 2f;

	private const float GNAFBGLLOMD = 0.5f;

	private Vector3 NDJJHOAGHHO;

	private LLIOPCOIGLD BFALFNLKLDL;

	public void PPMMOGDCNCC(LLIOPCOIGLD LBAGFFMFJLC)
	{
		BFALFNLKLDL = LBAGFFMFJLC;
	}

	public FPHBEOMEPFB(Vector3 AIKBEILBMJH)
	{
		NDJJHOAGHHO = AIKBEILBMJH;
	}

	public void KIENALJFGEE(Vector3 AIKBEILBMJH)
	{
		NDJJHOAGHHO = AIKBEILBMJH;
	}

	public sealed override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ)
	{
		NNKKHMLLBOE CS_0024_003C_003E8__locals7 = new NNKKHMLLBOE();
		CS_0024_003C_003E8__locals7.player = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (CS_0024_003C_003E8__locals7.player == null || CS_0024_003C_003E8__locals7.player.FEFHBDAHJNK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Grapple] 无法获取前台人形或其 PerformComp, 钩锁表演中止");
			return;
		}
		if (BFALFNLKLDL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Grapple] 缺少 EsGrapple_Ctrl_Context, 钩锁表演中止");
			return;
		}
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		BGNBLFECOPE bGNBLFECOPE = pJOIKHJECGH.AJFNGMFJPAG();
		bGNBLFECOPE.KIPLBJAPPDH(new CKKACONIKJI(NDJJHOAGHHO));
		BFMNLAJOIGN fJOHFBDLKDH = new BFMNLAJOIGN
		{
			MPDNCJKBLCC = BFALFNLKLDL.MPDNCJKBLCC,
			DMAAIGFACCJ = BFALFNLKLDL.HMMMLKPOEBG,
			PDHIPPCBEOJ = BFALFNLKLDL.PDHIPPCBEOJ,
			DNDMAHBJFFD = 5f,
			EAEKLGCPLGA = 2f,
			GNAFBGLLOMD = 0.5f,
			EGKDHNDCKCH = BFALFNLKLDL.EGKDHNDCKCH,
			GPGGJDEEPOD = BFALFNLKLDL.NIBOHHDLOBD
		};
		bGNBLFECOPE.KIPLBJAPPDH(new HKHOCJOBJNB(fJOHFBDLKDH));
		pJOIKHJECGH.KNGEEAGMJOE = () =>
		{
			IFDFPIGHBAG.AOENIADPBDK(CS_0024_003C_003E8__locals7.player.EJNJEKKMDMC, CS_0024_003C_003E8__locals7.player.COAJIAIFHLN.NNIKPDKALCI, CS_0024_003C_003E8__locals7.player.COAJIAIFHLN.GKNDENADGJN, JKALMNLNOGN.MoveStateWalk);
		};
		CS_0024_003C_003E8__locals7.player.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
	}
}
