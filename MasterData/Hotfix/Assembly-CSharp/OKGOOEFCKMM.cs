using System;
using System.Collections.Generic;
using System.IO;
using CommonFrameWork;
using GF2.Battle.Replay;
using GF2.BattleRecorder;
using LogEngine;

public class OKGOOEFCKMM : AGFDOICKHCO, GBGKODMIKAO
{
	private readonly string CDPCJDLAOCH;

	private readonly string DDOLLFACPJC;

	private INNEPKDCCGK JNENHIICPIH;

	private readonly HashSet<NBCOP.FieldOneofCase> EEKGFJFFGPF = new HashSet<NBCOP.FieldOneofCase>
	{
		NBCOP.FieldOneofCase.RoleAction,
		NBCOP.FieldOneofCase.AIRoleAction,
		NBCOP.FieldOneofCase.SystemGM,
		NBCOP.FieldOneofCase.EndRound,
		NBCOP.FieldOneofCase.RoleAutoEndRound
	};

	private void LNKKAFBJKCG(string LJOKKHADJFE, EGBMAKFBMOC CGPBNGADNMA, PJLAPJPIJFN KABNCFELFCB)
	{
		if (CGPBNGADNMA == null)
		{
			return;
		}
		using FileStream pIDKCNDGKEF = new FileStream(LJOKKHADJFE, FileMode.Append, FileAccess.Write);
		using EPHFMGECLMJ ePHFMGECLMJ = new EPHFMGECLMJ(pIDKCNDGKEF);
		int oHIMDGMPGPH = OGBIFGLHNPG.KEBACILIAGK(CGPBNGADNMA.GetType());
		ePHFMGECLMJ.LNKKAFBJKCG(oHIMDGMPGPH, CGPBNGADNMA, KABNCFELFCB);
	}

	private void ENABAHGIPEH(string LJOKKHADJFE, NBCOP OBAIPGKGPAH)
	{
		if (OBAIPGKGPAH == null)
		{
			return;
		}
		using FileStream pIDKCNDGKEF = new FileStream(LJOKKHADJFE, FileMode.Append, FileAccess.Write);
		using EPHFMGECLMJ ePHFMGECLMJ = new EPHFMGECLMJ(pIDKCNDGKEF);
		int oHIMDGMPGPH = OGBIFGLHNPG.KEBACILIAGK(OBAIPGKGPAH.GetType());
		ePHFMGECLMJ.ENABAHGIPEH(oHIMDGMPGPH, OBAIPGKGPAH);
	}

	public void FDLHAPGCEJO(EGBMAKFBMOC CGPBNGADNMA, PJLAPJPIJFN KABNCFELFCB)
	{
		try
		{
			if (JLEJJEHHNON() && CGPBNGADNMA != null)
			{
				LNKKAFBJKCG(DDOLLFACPJC, CGPBNGADNMA, KABNCFELFCB);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public void Release()
	{
	}

	public void CMOFLNEPELG(NBCOP OBAIPGKGPAH)
	{
		try
		{
			if (JLEJJEHHNON() && OBAIPGKGPAH != null && !OBAIPGKGPAH.Derivative)
			{
				HLGFAGJPJIK aIRoleAction = OBAIPGKGPAH.AIRoleAction;
				if ((aIRoleAction == null || aIRoleAction.PLICGIHDNMN?.HPMLIOLJFFH != 2) && EEKGFJFFGPF.Contains(OBAIPGKGPAH.FieldCase))
				{
					ENABAHGIPEH(DDOLLFACPJC, OBAIPGKGPAH);
				}
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public OKGOOEFCKMM(string HJCNCMCOAPL)
	{
		CDPCJDLAOCH = HJCNCMCOAPL;
		DDOLLFACPJC = Path.Combine(CDPCJDLAOCH, "replay_file.rec");
	}

	public void FJDMAEIFAKJ(uint PAPNJOHELJJ)
	{
		try
		{
			if (JLEJJEHHNON())
			{
				ReplayFile replayFile = DKFMJIMEKBK.KDNPNAFKJBP();
				if (replayFile != null && !replayFile.IsReplay)
				{
					DKFMJIMEKBK.KDJNIGDBLJJ();
				}
				KAOFLFGGEPF kGDHMOCDEHJ = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.DMLAAAJAFLL as KAOFLFGGEPF;
				ReplayFile nNHJEPJNHBO = ReplayFile.EPBGECLOGCC(PAPNJOHELJJ, kGDHMOCDEHJ);
				DKFMJIMEKBK.LAJNKGJGNHL(DDOLLFACPJC, nNHJEPJNHBO);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		JNENHIICPIH = LBAGFFMFJLC;
	}

	private bool JLEJJEHHNON()
	{
		if (JNENHIICPIH == null)
		{
			return false;
		}
		if (JNENHIICPIH.LEADNIFHFPD.EDJONGGPIBN != LAGDGBCOLJP.Battle)
		{
			return false;
		}
		if (JNENHIICPIH.LEADNIFHFPD.NIBAGKCFBHC.Contains(KAPDDFHCLLF.IsReplay))
		{
			return false;
		}
		return true;
	}
}
