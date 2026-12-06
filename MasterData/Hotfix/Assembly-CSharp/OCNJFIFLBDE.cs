using System;
using System.Runtime.CompilerServices;

internal sealed class OCNJFIFLBDE
{
	[CompilerGenerated]
	private sealed class HKFFJEHEHBL
	{
		public OCNJFIFLBDE _003C_003E4__this;

		public Action<LIJGIKEGEAI> completion;

		public KMFPCHDNGGL action;

		public EKOFJMJNECE expectedTarget;

		public AJJHPCKPHJO capturedInput;

		public HIHIFAFGBPG expectedEquipment;

		public Action<AJJHPCKPHJO> execute;

		internal void EBAEBKPGEML()
		{
			if (_003C_003E4__this.IDFFLHOHCEG)
			{
				EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
				HIHIFAFGBPG OEDJAIAEONJ;
				if (eFCOCGGDIFI == null)
				{
					completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, action, -1));
				}
				else if (!eFCOCGGDIFI.PLAECOPFPMI(expectedTarget, out OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD)
				{
					completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, action, -1));
					_003C_003E4__this.GHFKIMHEMCP.GELGOACNLAE(capturedInput, KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.EquipAttachmentNeedEquipment, expectedTarget, string.Empty), MIBMKBNCDLF: false);
				}
				else if (!MFOOJCIBHGK(expectedEquipment, OEDJAIAEONJ) || !CHOCGMPCNCC(action.IHNDKMICNLL, OEDJAIAEONJ))
				{
					completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, action, -1));
					_003C_003E4__this.GHFKIMHEMCP.GELGOACNLAE(capturedInput, KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.Other, expectedTarget, string.Empty), MIBMKBNCDLF: false);
				}
				else
				{
					execute(capturedInput);
				}
			}
		}

		internal void PCPEOIKGOAE()
		{
			if (_003C_003E4__this.IDFFLHOHCEG)
			{
				completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, action, -1));
			}
		}

		public HKFFJEHEHBL()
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

	private bool IDFFLHOHCEG = true;

	private readonly BPOJACEDBJE JCHMDFLIJAF;

	private readonly GIDCEAHDPLF GHFKIMHEMCP;

	private static bool CHOCGMPCNCC(ELDAAGKAHNP ICBJNEDNIDH, HIHIFAFGBPG EHIGCJEFAAM)
	{
		return ICBJNEDNIDH switch
		{
			ELDAAGKAHNP.InstallEquipmentAttachment => EHIGCJEFAAM.MLMJINPDLGI == 0, 
			ELDAAGKAHNP.DestroyInstalledEquipmentAttachment => EHIGCJEFAAM.MLMJINPDLGI != 0, 
			_ => false, 
		};
	}

	private static bool MFOOJCIBHGK(HIHIFAFGBPG MBAAGKLBEDO, HIHIFAFGBPG JOCLPKEJGPM)
	{
		if (!MBAAGKLBEDO.AFFJPPPMDLD || !JOCLPKEJGPM.AFFJPPPMDLD || MBAAGKLBEDO.KOKKEMABOMA != JOCLPKEJGPM.KOKKEMABOMA || MBAAGKLBEDO.MLMJINPDLGI != JOCLPKEJGPM.MLMJINPDLGI)
		{
			return false;
		}
		if (MBAAGKLBEDO.FJLPDJOIEAI <= 0)
		{
			return MBAAGKLBEDO.JFDBEBMJNEE == JOCLPKEJGPM.JFDBEBMJNEE;
		}
		return MBAAGKLBEDO.FJLPDJOIEAI == JOCLPKEJGPM.FJLPDJOIEAI;
	}

	public OCNJFIFLBDE(BPOJACEDBJE EIPIMJNNHOG, GIDCEAHDPLF EKHPKDCJEEC)
	{
		JCHMDFLIJAF = EIPIMJNNHOG;
		GHFKIMHEMCP = EKHPKDCJEEC;
	}

	public bool DNGEPHKMIFF(AJJHPCKPHJO NJLELAOLJLP, EFCOCGGDIFI GPCMDMHHFIH, KMFPCHDNGGL EKKHGACDHMG, Action<AJJHPCKPHJO> LMDNMDKLLFO, Action<LIJGIKEGEAI> AGMGNMDIKNC)
	{
		HKFFJEHEHBL CS_0024_003C_003E8__locals41 = new HKFFJEHEHBL();
		CS_0024_003C_003E8__locals41._003C_003E4__this = this;
		CS_0024_003C_003E8__locals41.completion = AGMGNMDIKNC;
		CS_0024_003C_003E8__locals41.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals41.execute = LMDNMDKLLFO;
		if (!IDFFLHOHCEG)
		{
			return false;
		}
		if (!GPCMDMHHFIH.PLAECOPFPMI(CS_0024_003C_003E8__locals41.action.KKGEHCPMFDC, out var OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD)
		{
			JCHMDFLIJAF.AELAMCHCIKC(NJLELAOLJLP, KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.EquipAttachmentNeedEquipment, CS_0024_003C_003E8__locals41.action.KKGEHCPMFDC, string.Empty));
			return false;
		}
		CS_0024_003C_003E8__locals41.capturedInput = NJLELAOLJLP;
		CS_0024_003C_003E8__locals41.capturedInput.FOGGPDJOKBP.HLBEMDFFEFE = CS_0024_003C_003E8__locals41.action.BPALELNKPLE;
		CS_0024_003C_003E8__locals41.capturedInput.PKIHAMMDGJH = CS_0024_003C_003E8__locals41.action.ILKIDKHGBLI;
		CS_0024_003C_003E8__locals41.capturedInput.GGEJKBAHKMK = CS_0024_003C_003E8__locals41.action.GGEJKBAHKMK;
		if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals41.action.GGEJKBAHKMK) || !CHOCGMPCNCC(CS_0024_003C_003E8__locals41.action.IHNDKMICNLL, OEDJAIAEONJ))
		{
			JCHMDFLIJAF.AELAMCHCIKC(NJLELAOLJLP, KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.Other, CS_0024_003C_003E8__locals41.action.KKGEHCPMFDC, string.Empty));
			return false;
		}
		CS_0024_003C_003E8__locals41.expectedTarget = CS_0024_003C_003E8__locals41.action.KKGEHCPMFDC;
		CS_0024_003C_003E8__locals41.expectedEquipment = OEDJAIAEONJ;
		JCHMDFLIJAF.LDECIMICHDJ(CS_0024_003C_003E8__locals41.action, OEDJAIAEONJ, () =>
		{
			if (CS_0024_003C_003E8__locals41._003C_003E4__this.IDFFLHOHCEG)
			{
				EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
				HIHIFAFGBPG OEDJAIAEONJ2;
				if (eFCOCGGDIFI == null)
				{
					CS_0024_003C_003E8__locals41.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, CS_0024_003C_003E8__locals41.action, -1));
				}
				else if (!eFCOCGGDIFI.PLAECOPFPMI(CS_0024_003C_003E8__locals41.expectedTarget, out OEDJAIAEONJ2) || !OEDJAIAEONJ2.AFFJPPPMDLD)
				{
					CS_0024_003C_003E8__locals41.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, CS_0024_003C_003E8__locals41.action, -1));
					CS_0024_003C_003E8__locals41._003C_003E4__this.GHFKIMHEMCP.GELGOACNLAE(CS_0024_003C_003E8__locals41.capturedInput, KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.EquipAttachmentNeedEquipment, CS_0024_003C_003E8__locals41.expectedTarget, string.Empty), MIBMKBNCDLF: false);
				}
				else if (!MFOOJCIBHGK(CS_0024_003C_003E8__locals41.expectedEquipment, OEDJAIAEONJ2) || !CHOCGMPCNCC(CS_0024_003C_003E8__locals41.action.IHNDKMICNLL, OEDJAIAEONJ2))
				{
					CS_0024_003C_003E8__locals41.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, CS_0024_003C_003E8__locals41.action, -1));
					CS_0024_003C_003E8__locals41._003C_003E4__this.GHFKIMHEMCP.GELGOACNLAE(CS_0024_003C_003E8__locals41.capturedInput, KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.Other, CS_0024_003C_003E8__locals41.expectedTarget, string.Empty), MIBMKBNCDLF: false);
				}
				else
				{
					CS_0024_003C_003E8__locals41.execute(CS_0024_003C_003E8__locals41.capturedInput);
				}
			}
		}, () =>
		{
			if (CS_0024_003C_003E8__locals41._003C_003E4__this.IDFFLHOHCEG)
			{
				CS_0024_003C_003E8__locals41.completion?.Invoke(new LIJGIKEGEAI(GGDEDHHKGPD: false, CS_0024_003C_003E8__locals41.action, -1));
			}
		});
		return true;
	}

	internal void KLHCJCNOCMH()
	{
		IDFFLHOHCEG = false;
	}
}
