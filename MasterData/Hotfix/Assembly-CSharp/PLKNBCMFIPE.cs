using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using IWanna;
using UnityEngine;

public class PLKNBCMFIPE : GPKCGBMBCFN, BBDLMJHBGNJ, KEACCMCJOOH
{
	public enum DBBDMJHGHCK
	{
		Default = 1,
		Die = 2,
		Win = 3,
		EditorOnly = 999
	}

	private enum IGPBMMJIEHB
	{
		CloseController = 1,
		OpenLoading,
		WaitOpenLoadingDone,
		SwitchStage,
		SwitchStageLoading,
		DestroyActor,
		RebornActor,
		ResetMap,
		RebornPlayer,
		ResetTrigger,
		CloseLoading,
		WaitCloseLoadingDone,
		EnableController,
		End
	}

	[CompilerGenerated]
	private Action DANBDNCODGE__BackingField;

	[CompilerGenerated]
	private Action EGPIDEEBHGI__BackingField;

	private bool DLPLOAGPAPN;

	private bool CLFMKHBGOCL;

	private DBBDMJHGHCK KPLHHIHEPPP;

	private bool BMDDHJIADGK;

	private IGPBMMJIEHB COKEIEEEDKG;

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

	public Action AKLFEFENDJA
	{
		[CompilerGenerated]
		get
		{
			return EGPIDEEBHGI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EGPIDEEBHGI__BackingField = value;
		}
	}

	private DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.EMLIFKNOFMP;

	private void HPLMNDEEPLL()
	{
		if (AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.Progress >= 100)
		{
			COKEIEEEDKG = IGPBMMJIEHB.CloseLoading;
		}
	}

	public void NIJCKENBIHJ()
	{
		GGMBBFPLMHH();
	}

	private void HOKKHEPLHCI()
	{
		IWannaPlayerActor wannaPlayerActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
		if (wannaPlayerActor != null)
		{
			ELBLOPACGEM eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<ELBLOPACGEM>();
			wannaPlayerActor.MLPLHOKHBLE(eKKHGACDHMG);
		}
		(AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ as IWannaStage)?.CEKGDKGPEMF();
		COKEIEEEDKG = IGPBMMJIEHB.ResetTrigger;
	}

	private bool JPGGJIDOMLD()
	{
		if (EMLIFKNOFMP.FECPDCGHPEG("STAGE_ON_PLAYER_REBORN") && EMLIFKNOFMP.PJJMNKGBKFB<bool>("STAGE_ON_PLAYER_REBORN"))
		{
			return false;
		}
		IWannaPlayerActor wannaPlayerActor = IWannaPlayerActor.NAICIBBJFEF();
		if (wannaPlayerActor == null)
		{
			return false;
		}
		DBBDMJHGHCK kPLHHIHEPPP = KPLHHIHEPPP;
		if (kPLHHIHEPPP == DBBDMJHGHCK.Default && wannaPlayerActor.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			return false;
		}
		return true;
	}

	private bool FNCJEHPBGKL(Actor IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return true;
		}
		if (CLFMKHBGOCL)
		{
			return true;
		}
		IWannaBlackboardBase wannaBlackboardBase = IEELGIJIDAL.LIDAOPJEMCN<IWannaBlackboardBase>();
		if (wannaBlackboardBase == null)
		{
			return true;
		}
		return wannaBlackboardBase.JILLNHKEAKG;
	}

	private void CALLHKAOKFM()
	{
		BMDDHJIADGK = true;
	}

	public bool AEACLBMCOGB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private bool DHOIDNPCNCO(TriggerBase MGECHKNIMJO)
	{
		if (CLFMKHBGOCL)
		{
			return true;
		}
		if (MGECHKNIMJO is IWannaTriggerBase wannaTriggerBase)
		{
			return wannaTriggerBase.RebornReset;
		}
		return false;
	}

	private void JNIKCEBGAHE()
	{
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<JCBJLMJPPFG, string> item in MBBBKJALPHC.PEJKOHBLJEI)
		{
			JCBJLMJPPFG key = item.Key;
			if (key == JCBJLMJPPFG.IWannaPlayer || key == JCBJLMJPPFG.IWannaPlayerCamera)
			{
				continue;
			}
			HashSet<Actor> hashSet = MBBBKJALPHC.IMEHFOJFKKB.HHLOKJNMMKA(key);
			if (hashSet == null)
			{
				continue;
			}
			foreach (Actor item2 in hashSet)
			{
				if (FNCJEHPBGKL(item2))
				{
					list.Add(item2.AMOIHKOCEAL());
				}
			}
		}
		foreach (ulong item3 in list)
		{
			MBBBKJALPHC.IMEHFOJFKKB.JNIKCEBGAHE(item3);
		}
		COKEIEEEDKG = IGPBMMJIEHB.RebornActor;
	}

	private void HEBAKGKOBIB()
	{
		COKEIEEEDKG = IGPBMMJIEHB.RebornPlayer;
	}

	private void EHMDJBPDNHP()
	{
		CEGJEFDDHMG.IMEHFOJFKKB.EHMDJBPDNHP((TriggerBase MGECHKNIMJO) =>
		{
			if (CLFMKHBGOCL)
			{
				return true;
			}
			return MGECHKNIMJO is IWannaTriggerBase wannaTriggerBase && wannaTriggerBase.RebornReset;
		});
		COKEIEEEDKG = IGPBMMJIEHB.CloseLoading;
	}

	private void IOEEGONBMMH()
	{
		BMJOKKMANLA();
		if (CLFMKHBGOCL)
		{
			BEFABEBBGMH = 0f;
			COKEIEEEDKG = IGPBMMJIEHB.WaitCloseLoadingDone;
		}
		else
		{
			BCEJMPBBNAB.IMEHFOJFKKB.HLIEKKMCHJK();
			BEFABEBBGMH = 0f;
			COKEIEEEDKG = IGPBMMJIEHB.WaitCloseLoadingDone;
		}
	}

	public void GGMBBFPLMHH()
	{
		LCJPHCHEHGO = null;
		AKLFEFENDJA = null;
		DLPLOAGPAPN = false;
		CLFMKHBGOCL = false;
	}

	private void HOKAPNKMCNM()
	{
		AKLFEFENDJA?.Invoke();
		if (CLFMKHBGOCL)
		{
			BMDDHJIADGK = false;
			BCEJMPBBNAB.IMEHFOJFKKB.CNMFLEIGPBE(MLONKKDPICO: true, CALLHKAOKFM);
		}
		else
		{
			BCEJMPBBNAB.IMEHFOJFKKB.KCHDBFMDFFO();
		}
		FINPFMGKEDJ = 0f;
		COKEIEEEDKG = IGPBMMJIEHB.WaitOpenLoadingDone;
	}

	public void DGFCIHCNDKP()
	{
		if (!JPGGJIDOMLD())
		{
			BFBOFABHFJK.GCOIBHGFMOC(this);
			return;
		}
		EMLIFKNOFMP.GADGCNEMIBJ("STAGE_ON_PLAYER_REBORN", IMBDBDFDNLH: true);
		if (!CLFMKHBGOCL)
		{
			IWannaGameSave.Instance.GameSave.OIHIIEEPIJE();
		}
		DLPLOAGPAPN = true;
		COKEIEEEDKG = IGPBMMJIEHB.CloseController;
		LNAFJAHECFO();
		KNMCDFIADBI.IMEHFOJFKKB.HBADCEFODGB(this);
	}

	private void IKGHCHCPKPJ()
	{
		FINPFMGKEDJ += Time.deltaTime;
		if (FINPFMGKEDJ > 1f)
		{
			IWannaStageGroupSaveContext gameSave = IWannaGameSave.Instance.GameSave;
			uint num = gameSave.StartStage;
			KEEPOPCNBAL lastSavePointStage = gameSave.LastSavePointStage;
			if (lastSavePointStage.GICFPAGICGE != 0)
			{
				num = lastSavePointStage.GICFPAGICGE;
			}
			ANHMAGGKLGK();
			if (CLFMKHBGOCL)
			{
				num = gameSave.StartStage;
				COKEIEEEDKG = IGPBMMJIEHB.SwitchStage;
			}
			else if (num == IWannaGameSave.Instance.CurrentStageId)
			{
				COKEIEEEDKG = IGPBMMJIEHB.DestroyActor;
			}
			else
			{
				COKEIEEEDKG = IGPBMMJIEHB.SwitchStage;
			}
		}
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DLPLOAGPAPN)
		{
			switch (COKEIEEEDKG)
			{
			case IGPBMMJIEHB.OpenLoading:
				HOKAPNKMCNM();
				break;
			case IGPBMMJIEHB.WaitOpenLoadingDone:
				IKGHCHCPKPJ();
				break;
			case IGPBMMJIEHB.SwitchStage:
				LHACDELNNBN();
				break;
			case IGPBMMJIEHB.SwitchStageLoading:
				HPLMNDEEPLL();
				break;
			case IGPBMMJIEHB.DestroyActor:
				JNIKCEBGAHE();
				break;
			case IGPBMMJIEHB.RebornActor:
				FHPNPHLHFCB();
				break;
			case IGPBMMJIEHB.ResetMap:
				HEBAKGKOBIB();
				break;
			case IGPBMMJIEHB.RebornPlayer:
				HOKKHEPLHCI();
				break;
			case IGPBMMJIEHB.ResetTrigger:
				EHMDJBPDNHP();
				break;
			case IGPBMMJIEHB.CloseLoading:
				IOEEGONBMMH();
				break;
			case IGPBMMJIEHB.WaitCloseLoadingDone:
				KKILPOHMGPJ();
				break;
			case IGPBMMJIEHB.EnableController:
				FGGOBLEBCAP();
				break;
			case IGPBMMJIEHB.End:
				DLPLOAGPAPN = false;
				EMLIFKNOFMP.GADGCNEMIBJ("STAGE_ON_PLAYER_REBORN", IMBDBDFDNLH: false);
				KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
				LCJPHCHEHGO?.Invoke();
				BFBOFABHFJK.GCOIBHGFMOC(this);
				break;
			case IGPBMMJIEHB.CloseController:
				break;
			}
		}
	}

	private void LHACDELNNBN()
	{
		IWannaStageGroupSaveContext gameSave = IWannaGameSave.Instance.GameSave;
		uint pAPNJOHELJJ = gameSave.StartStage;
		KEEPOPCNBAL lastSavePointStage = gameSave.LastSavePointStage;
		if (lastSavePointStage.GICFPAGICGE != 0)
		{
			pAPNJOHELJJ = lastSavePointStage.GICFPAGICGE;
		}
		if (CLFMKHBGOCL)
		{
			pAPNJOHELJJ = gameSave.StartStage;
			IWannaGameSave.Instance.GGMBBFPLMHH();
			AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.KNAGPCLLBGH();
		}
		FNOAEGPOJKD.DOEAHBKNDEB(new PIFEFKIGMGN
		{
			PAPNJOHELJJ = pAPNJOHELJJ
		});
		COKEIEEEDKG = IGPBMMJIEHB.SwitchStageLoading;
	}

	public static PLKNBCMFIPE KIOMHMGBHLJ(Action NBMEINEPCOJ, Action AKLFEFENDJA = null, bool CNGDKBAHIJF = false, DBBDMJHGHCK MOCNOCHBIGD = DBBDMJHGHCK.Default)
	{
		PLKNBCMFIPE pLKNBCMFIPE = BFBOFABHFJK.KIOMHMGBHLJ<PLKNBCMFIPE>();
		pLKNBCMFIPE.LCJPHCHEHGO = NBMEINEPCOJ;
		pLKNBCMFIPE.AKLFEFENDJA = AKLFEFENDJA;
		pLKNBCMFIPE.CLFMKHBGOCL = CNGDKBAHIJF;
		pLKNBCMFIPE.KPLHHIHEPPP = MOCNOCHBIGD;
		return pLKNBCMFIPE;
	}

	public PLKNBCMFIPE()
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

	private void FGGOBLEBCAP()
	{
		GameWorld.MABAKADPOBA();
		if (!CLFMKHBGOCL)
		{
			IWannaPlayerActor wannaPlayerActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
			if (wannaPlayerActor != null)
			{
				PAMHINPCECB eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<PAMHINPCECB>();
				wannaPlayerActor.MLPLHOKHBLE(eKKHGACDHMG);
			}
		}
		COKEIEEEDKG = IGPBMMJIEHB.End;
	}

	private void FHPNPHLHFCB()
	{
		IWannaStage.FHPNPHLHFCB(CLFMKHBGOCL);
		COKEIEEEDKG = IGPBMMJIEHB.ResetMap;
	}

	public void KDJGOAOGOLM()
	{
		KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
		BFBOFABHFJK.GCOIBHGFMOC(this);
	}

	private void KKILPOHMGPJ()
	{
		if (CLFMKHBGOCL)
		{
			if (BMDDHJIADGK)
			{
				COKEIEEEDKG = IGPBMMJIEHB.EnableController;
			}
			return;
		}
		BEFABEBBGMH += Time.deltaTime;
		if (BEFABEBBGMH > 0.5f)
		{
			COKEIEEEDKG = IGPBMMJIEHB.EnableController;
		}
	}

	private void LNAFJAHECFO()
	{
		GameWorld.FANBMNGPLKC();
		COKEIEEEDKG = IGPBMMJIEHB.OpenLoading;
	}

	private void BMJOKKMANLA()
	{
		IWannaPlayerCameraActor wannaPlayerCameraActor = IWannaPlayerCameraActor.BHNONALLPHG();
		if (wannaPlayerCameraActor != null)
		{
			DBHKOJJELHM eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<DBHKOJJELHM>();
			wannaPlayerCameraActor.MLPLHOKHBLE(eKKHGACDHMG);
		}
	}

	private void ANHMAGGKLGK()
	{
		BCEJMPBBNAB.IMEHFOJFKKB.ANHMAGGKLGK();
	}
}
