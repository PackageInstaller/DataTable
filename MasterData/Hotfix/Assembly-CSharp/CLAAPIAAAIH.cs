using System;
using System.Runtime.CompilerServices;
using IWanna;
using UnityEngine;

public class CLAAPIAAAIH : GPKCGBMBCFN, BBDLMJHBGNJ, KEACCMCJOOH
{
	private enum HEELNCFNCBE
	{
		CloseController = 1,
		OpenLoading,
		WaitOpenLoadingDone,
		SwitchStage,
		SwitchStageLoading,
		CloseLoading,
		WaitCloseLoadingDone,
		EnableController,
		End
	}

	[CompilerGenerated]
	private Action DANBDNCODGE__BackingField;

	private bool DLPLOAGPAPN;

	private HEELNCFNCBE KJENFBLPILB;

	private uint GICFPAGICGE;

	private float FINPFMGKEDJ;

	private float BEFABEBBGMH;

	public Action LCJPHCHEHGO
	{
		[CompilerGenerated]
		get
		{
			return DANBDNCODGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DANBDNCODGE__BackingField = value;
		}
	}

	private DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.EMLIFKNOFMP;

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DLPLOAGPAPN)
		{
			switch (KJENFBLPILB)
			{
			case HEELNCFNCBE.CloseController:
				LNAFJAHECFO();
				break;
			case HEELNCFNCBE.OpenLoading:
				HOKAPNKMCNM();
				break;
			case HEELNCFNCBE.WaitOpenLoadingDone:
				IKGHCHCPKPJ();
				break;
			case HEELNCFNCBE.SwitchStage:
				LHACDELNNBN();
				break;
			case HEELNCFNCBE.SwitchStageLoading:
				HPLMNDEEPLL();
				break;
			case HEELNCFNCBE.CloseLoading:
				IOEEGONBMMH();
				break;
			case HEELNCFNCBE.WaitCloseLoadingDone:
				KKILPOHMGPJ();
				break;
			case HEELNCFNCBE.EnableController:
				FGGOBLEBCAP();
				break;
			case HEELNCFNCBE.End:
				DLPLOAGPAPN = false;
				EMLIFKNOFMP.GADGCNEMIBJ("STAGE_ON_PLAYER_REBORN", IMBDBDFDNLH: false);
				KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
				LCJPHCHEHGO?.Invoke();
				BFBOFABHFJK.GCOIBHGFMOC(this);
				break;
			}
		}
	}

	private void KKILPOHMGPJ()
	{
		BEFABEBBGMH += Time.deltaTime;
		if (BEFABEBBGMH > 1f)
		{
			KJENFBLPILB = HEELNCFNCBE.EnableController;
		}
	}

	private void IKGHCHCPKPJ()
	{
		FINPFMGKEDJ += Time.deltaTime;
		if (FINPFMGKEDJ > 1f)
		{
			KJENFBLPILB = HEELNCFNCBE.SwitchStage;
		}
	}

	private void LNAFJAHECFO()
	{
		GameWorld.FANBMNGPLKC();
		KJENFBLPILB = HEELNCFNCBE.OpenLoading;
	}

	public void NIJCKENBIHJ()
	{
		GGMBBFPLMHH();
	}

	public void DGFCIHCNDKP()
	{
		if (EMLIFKNOFMP.FECPDCGHPEG("STAGE_ON_SWITCH") && EMLIFKNOFMP.PJJMNKGBKFB<bool>("STAGE_ON_SWITCH"))
		{
			BFBOFABHFJK.GCOIBHGFMOC(this);
			return;
		}
		EMLIFKNOFMP.GADGCNEMIBJ("STAGE_ON_SWITCH", IMBDBDFDNLH: true);
		DLPLOAGPAPN = true;
		KJENFBLPILB = HEELNCFNCBE.CloseController;
		KNMCDFIADBI.IMEHFOJFKKB.HBADCEFODGB(this);
	}

	public void GGMBBFPLMHH()
	{
		LCJPHCHEHGO = null;
		DLPLOAGPAPN = false;
	}

	private void IOEEGONBMMH()
	{
		BCEJMPBBNAB.IMEHFOJFKKB.HLIEKKMCHJK();
		BEFABEBBGMH = 0f;
		KJENFBLPILB = HEELNCFNCBE.WaitCloseLoadingDone;
	}

	public bool AEACLBMCOGB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void KDJGOAOGOLM()
	{
		KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
		BFBOFABHFJK.GCOIBHGFMOC(this);
	}

	public static CLAAPIAAAIH KIOMHMGBHLJ(uint PAPNJOHELJJ)
	{
		CLAAPIAAAIH cLAAPIAAAIH = BFBOFABHFJK.KIOMHMGBHLJ<CLAAPIAAAIH>();
		cLAAPIAAAIH.GICFPAGICGE = PAPNJOHELJJ;
		return cLAAPIAAAIH;
	}

	private void HOKAPNKMCNM()
	{
		BCEJMPBBNAB.IMEHFOJFKKB.KCHDBFMDFFO();
		FINPFMGKEDJ = 0f;
		KJENFBLPILB = HEELNCFNCBE.WaitOpenLoadingDone;
	}

	private void FGGOBLEBCAP()
	{
		GameWorld.MABAKADPOBA();
		KJENFBLPILB = HEELNCFNCBE.End;
	}

	private void LHACDELNNBN()
	{
		IWannaTestMono wannaTestMono = UnityEngine.Object.FindObjectOfType<IWannaTestMono>();
		if (wannaTestMono != null)
		{
			wannaTestMono.StageId = GICFPAGICGE;
			wannaTestMono.KBECHKOOGKI();
		}
		else
		{
			PIFEFKIGMGN pIFEFKIGMGN = new PIFEFKIGMGN();
			pIFEFKIGMGN.PAPNJOHELJJ = GICFPAGICGE;
			AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<LPPHHODMGEH>(pIFEFKIGMGN);
		}
		KJENFBLPILB = HEELNCFNCBE.SwitchStageLoading;
	}

	public CLAAPIAAAIH()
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

	private void HPLMNDEEPLL()
	{
		if (AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.Progress >= 100)
		{
			KJENFBLPILB = HEELNCFNCBE.CloseLoading;
		}
	}
}
