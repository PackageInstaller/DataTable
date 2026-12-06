using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class DHKECFLINOK : GFPKAOMCCAD
{
	[CompilerGenerated]
	private sealed class CEGFOGJGFDC
	{
		public CGKHNJMOKCF interactData;

		public DHKECFLINOK _003C_003E4__this;

		public NOIBENINIII entity;

		internal void NHNENDMNADO(List<HIHIFAFGBPG> items)
		{
			DMAIBPDOCDD.OHHLCBNLLHK.DMFPFIPFKNM(interactData.EJNJEKKMDMC, items);
			_003C_003E4__this.LMECMECMJIN(entity, items, "BoxLooted");
		}

		public CEGFOGJGFDC()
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
	}

	[CompilerGenerated]
	private sealed class PDALHDCLEMI
	{
		public bool callbackInvoked;

		public uint itemId;

		public DHKECFLINOK _003C_003E4__this;

		public NOIBENINIII entity;

		internal void LCCODLCLICO(int code)
		{
			callbackInvoked = true;
			if (code == -1000001)
			{
				EBKIANCIKLJ.BCHALHMDDGC(2003022, itemId, GLHBGBMADKM: true);
				_003C_003E4__this.LMECMECMJIN(entity, null, "BoxLooted");
			}
			else
			{
				JPOIDHGCFIM();
			}
		}

		public PDALHDCLEMI()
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
	}

	private int HGBFLAPDKOG;

	private void AFPIKBCPFLF(NOIBENINIII DKCCIKDMMLJ, CGKHNJMOKCF EBFPIMBCJIN)
	{
		PDALHDCLEMI CS_0024_003C_003E8__locals9 = new PDALHDCLEMI();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.entity = DKCCIKDMMLJ;
		List<HIHIFAFGBPG> list = DMAIBPDOCDD.OHHLCBNLLHK.IPCMKEAENFD(EBFPIMBCJIN.EJNJEKKMDMC);
		if (list == null || list.Count == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[EsItem拾取] 掉落数据未就绪, entityId:{EBFPIMBCJIN.EJNJEKKMDMC}");
			return;
		}
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).AFFJPPPMDLD)
			{
				if (num2 < 0)
				{
					num2 = i;
				}
				num++;
			}
		}
		if (num2 < 0)
		{
			return;
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI != null)
		{
			CS_0024_003C_003E8__locals9.itemId = list.get_Item(num2).IMMJDDPMPDO;
			CS_0024_003C_003E8__locals9.callbackInvoked = false;
			if (!eFCOCGGDIFI.BEOJBHENFAK(EBFPIMBCJIN.EJNJEKKMDMC, list, (int code) =>
			{
				CS_0024_003C_003E8__locals9.callbackInvoked = true;
				if (code == -1000001)
				{
					EBKIANCIKLJ.BCHALHMDDGC(2003022, CS_0024_003C_003E8__locals9.itemId, GLHBGBMADKM: true);
					CS_0024_003C_003E8__locals9._003C_003E4__this.LMECMECMJIN(CS_0024_003C_003E8__locals9.entity, null, "BoxLooted");
				}
				else
				{
					JPOIDHGCFIM();
				}
			}) && !CS_0024_003C_003E8__locals9.callbackInvoked)
			{
				JPOIDHGCFIM();
			}
		}
	}

	public void NMGNBBLFIGM(int NOBCHPNIHLC)
	{
		HGBFLAPDKOG = NOBCHPNIHLC;
	}

	private static void JPOIDHGCFIM()
	{
		PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(2003021));
	}

	private static bool KGOEPLNAJFH(List<HIHIFAFGBPG> FJCKKPPFOEF)
	{
		if (FJCKKPPFOEF == null)
		{
			return false;
		}
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			if (FJCKKPPFOEF.get_Item(i).AFFJPPPMDLD && FJCKKPPFOEF.get_Item(i).DCNCKLOKFJM != JCGNEDCDKPI.Empty)
			{
				return true;
			}
		}
		return false;
	}

	public override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ, bool PCDINILOOJJ)
	{
		CEGFOGJGFDC CS_0024_003C_003E8__locals18 = new CEGFOGJGFDC();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.entity = DKCCIKDMMLJ;
		CS_0024_003C_003E8__locals18.interactData = CS_0024_003C_003E8__locals18.entity.ENJLGCDCFFB<CGKHNJMOKCF>();
		if (KOGHHNJMGHO.PCCLEODHGHN(CS_0024_003C_003E8__locals18.interactData))
		{
			AFPIKBCPFLF(CS_0024_003C_003E8__locals18.entity, CS_0024_003C_003E8__locals18.interactData);
		}
		else
		{
			if (!PCDINILOOJJ || Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<JDOEBBAABDG>(LODPNJFOIBN.UIESPlayerDetailsPanel) != null)
			{
				return;
			}
			List<HIHIFAFGBPG> list = DMAIBPDOCDD.OHHLCBNLLHK.IPCMKEAENFD(CS_0024_003C_003E8__locals18.interactData.EJNJEKKMDMC);
			if (list != null)
			{
				int num = DMAIBPDOCDD.OHHLCBNLLHK.FMLKCFEPLFL(CS_0024_003C_003E8__locals18.interactData.EJNJEKKMDMC);
				int hGBFLAPDKOG = ((num > 0) ? num : HGBFLAPDKOG);
				FILBJFEGLHE fILBJFEGLHE = FILBJFEGLHE.BPIKNDJGMFA(list, hGBFLAPDKOG, (List<HIHIFAFGBPG> items) =>
				{
					DMAIBPDOCDD.OHHLCBNLLHK.DMFPFIPFKNM(CS_0024_003C_003E8__locals18.interactData.EJNJEKKMDMC, items);
					CS_0024_003C_003E8__locals18._003C_003E4__this.LMECMECMJIN(CS_0024_003C_003E8__locals18.entity, items, "BoxLooted");
				});
				fILBJFEGLHE.ALHIJNLHOHE = CS_0024_003C_003E8__locals18.interactData.EJNJEKKMDMC;
				fILBJFEGLHE.DGMKMLBJDDM = (int)(CS_0024_003C_003E8__locals18.interactData.AKFBPHIKGDJ?.MBFMPGDLIKN ?? 0);
				if (KOGHHNJMGHO.CKHPDHPKMNA(CS_0024_003C_003E8__locals18.interactData))
				{
					fILBJFEGLHE.AHCDGAPKPAI = CS_0024_003C_003E8__locals18.interactData.AKFBPHIKGDJ.LOFOELMBDBM.EFBNCCHMFCE;
				}
				EIHHPPAADKL.MOEEIJKEIHH(LODPNJFOIBN.UIESPlayerDetailsPanel, fILBJFEGLHE);
				HBFKLIACNPM.BNJAEDGDMCB((int)CS_0024_003C_003E8__locals18.interactData.NBFMAIGCMHB, (int)CS_0024_003C_003E8__locals18.interactData.KDILAFCPNBE);
			}
		}
	}

	public sealed override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ)
	{
		CGOLMBEAJIA(DKCCIKDMMLJ, PCDINILOOJJ: true);
	}

	protected void LMECMECMJIN(NOIBENINIII AGFOOEIJDHF, List<HIHIFAFGBPG> FJCKKPPFOEF, string BHLMMLBBCAM = "Looted", bool GDIENFKIHDH = false)
	{
		if (AGFOOEIJDHF?.ENJLGCDCFFB<CGKHNJMOKCF>() != null && !KGOEPLNAJFH(FJCKKPPFOEF))
		{
			PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.GDCAJODGEDD(AGFOOEIJDHF.DECAHODEMEC, BHLMMLBBCAM, GDIENFKIHDH);
		}
	}
}
