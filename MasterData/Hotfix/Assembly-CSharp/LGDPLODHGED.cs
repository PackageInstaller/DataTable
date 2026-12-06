using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class LGDPLODHGED : Singleton<LGDPLODHGED>, HJFAAFEIBBF, GBGKODMIKAO
{
	[CompilerGenerated]
	private sealed class BGHGFIMGDJL
	{
		public LGDPLODHGED _003C_003E4__this;

		public IBNIPDLJNJP snapshotPB;

		public EGBMAKFBMOC snapshotItem;

		internal void EBEBGHNLMOG()
		{
			_003C_003E4__this.GJJCGDNHIAJ(snapshotPB, snapshotItem);
		}

		public BGHGFIMGDJL()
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
	private sealed class JBJBFKCEIME
	{
		public LGDPLODHGED _003C_003E4__this;

		public IBNIPDLJNJP snapshotPB;

		public EGBMAKFBMOC snapshotItem;

		public JBJBFKCEIME()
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

		internal void PNKJGIGFKMP()
		{
			_003C_003E4__this.AOGLBPLCHJD(snapshotPB, snapshotItem);
		}
	}

	private int NCBEOFJEMCM = -1;

	private List<EGBMAKFBMOC> BCFLJCJLGOE;

	private bool AAOLAJNKLAC;

	private Action<bool, List<EGBMAKFBMOC>, int> BEIIELKJBKC;

	private Action<bool, IBNIPDLJNJP> DFJDFHKGHCD;

	private bool PLADAIMPAOL;

	private COFKOADEIAK GEJKHFANBNN;

	private IABCJINPGJE KIJNILELHBA;

	private DANHNIGMMNI DMHPIBNJJIL;

	private bool KJFDLBHKLFE;

	public int MINCOOPPMND => NCBEOFJEMCM;

	public event Action<EGBMAKFBMOC> BGMCPENMJPF;

	private void CEJLEOGBFJD(IBNIPDLJNJP AJKBHEEDADB)
	{
		Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new HGIEFHMOHPM(FCPDHAAKCMI, AJKBHEEDADB));
	}

	private EGBMAKFBMOC DPKEEIAPMGN()
	{
		EGBMAKFBMOC result = null;
		if (NCBEOFJEMCM < BCFLJCJLGOE.Count)
		{
			result = BCFLJCJLGOE.get_Item(NCBEOFJEMCM);
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC($"[RewinderManager] SyncRenderCore Error, Index = {NCBEOFJEMCM}, Count = {BCFLJCJLGOE.Count}");
		}
		return result;
	}

	public void Release()
	{
		PLADAIMPAOL = false;
		NCBEOFJEMCM = -1;
		DMHPIBNJJIL?.GCOIBHGFMOC();
		DMHPIBNJJIL = null;
		BCFLJCJLGOE = null;
		BEIIELKJBKC = null;
		DFJDFHKGHCD = null;
		GEJKHFANBNN = null;
		KIJNILELHBA = null;
	}

	private void GJJCGDNHIAJ(IBNIPDLJNJP CNHMNFDOLHH, EGBMAKFBMOC CGPBNGADNMA)
	{
		IBALODHIMME(CNHMNFDOLHH, CGPBNGADNMA);
		BEIIELKJBKC?.Invoke(arg1: true, BCFLJCJLGOE, NCBEOFJEMCM);
		BEIIELKJBKC = null;
		KJFDLBHKLFE = false;
		PLADAIMPAOL = false;
		BGMCPENMJPF?.Invoke(CGPBNGADNMA);
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		GEJKHFANBNN = LBAGFFMFJLC.LEADNIFHFPD as COFKOADEIAK;
		KIJNILELHBA = GEJKHFANBNN.AKKOFPMMLNN;
		MLGCBFDMNPA lBAGFFMFJLC = LBAGFFMFJLC as MLGCBFDMNPA;
		DMHPIBNJJIL = new DANHNIGMMNI(lBAGFFMFJLC);
		PLADAIMPAOL = false;
	}

	private void FCPDHAAKCMI(IBNIPDLJNJP AJKBHEEDADB)
	{
		BGHGFIMGDJL CS_0024_003C_003E8__locals10 = new BGHGFIMGDJL();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.snapshotPB = AJKBHEEDADB;
		PCIINAAEJCL pCIINAAEJCL = GEJKHFANBNN.PCFIINPLMKD;
		BCFLJCJLGOE = pCIINAAEJCL.NBBLOLGGLKJ(AAOLAJNKLAC);
		NCBEOFJEMCM = (AAOLAJNKLAC ? (BCFLJCJLGOE.Count - 2) : (BCFLJCJLGOE.Count - 1));
		CS_0024_003C_003E8__locals10.snapshotItem = DPKEEIAPMGN();
		if (CS_0024_003C_003E8__locals10.snapshotItem != null && KJFDLBHKLFE)
		{
			MLMMDOKGBBF((int)CS_0024_003C_003E8__locals10.snapshotItem.OKDJILPKGKL, () =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.GJJCGDNHIAJ(CS_0024_003C_003E8__locals10.snapshotPB, CS_0024_003C_003E8__locals10.snapshotItem);
			});
		}
		else
		{
			GJJCGDNHIAJ(CS_0024_003C_003E8__locals10.snapshotPB, CS_0024_003C_003E8__locals10.snapshotItem);
		}
	}

	private void IBALODHIMME(IBNIPDLJNJP AJKBHEEDADB, EGBMAKFBMOC BBGEAJDJGMJ)
	{
		if (BBGEAJDJGMJ != null)
		{
			AJKBHEEDADB.KNKCELILFHF = BBGEAJDJGMJ.IEBJBCIMBDM;
		}
		DMHPIBNJJIL.FDCHEKJPFDJ(AJKBHEEDADB);
	}

	private static void MLMMDOKGBBF(int MFHLJMIABBI, Action JJKNCOLEFOO)
	{
		KNNBKLJMOCC kNNBKLJMOCC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP;
		if (kNNBKLJMOCC.OEOKGIFEJKG == MFHLJMIABBI)
		{
			JJKNCOLEFOO?.Invoke();
		}
		else if (MFHLJMIABBI == 0)
		{
			kNNBKLJMOCC.PKNFHEFCEIC(JJKNCOLEFOO);
		}
		else
		{
			kNNBKLJMOCC.CBGIOMPMLIF(MFHLJMIABBI - 1, JJKNCOLEFOO);
		}
	}

	private void AOGLBPLCHJD(IBNIPDLJNJP AJKBHEEDADB, EGBMAKFBMOC CGPBNGADNMA)
	{
		IBALODHIMME(AJKBHEEDADB, CGPBNGADNMA);
		DFJDFHKGHCD?.Invoke(arg1: true, AJKBHEEDADB);
		DFJDFHKGHCD = null;
		KJFDLBHKLFE = false;
		PLADAIMPAOL = false;
		BGMCPENMJPF?.Invoke(CGPBNGADNMA);
	}

	public void FPNOHLNDBLA(int JFDBEBMJNEE, Action<bool, IBNIPDLJNJP> POBMHKHELHH, bool DNFFMKLIDME)
	{
		if (PLADAIMPAOL || Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CEGLHPJPGDC)
		{
			NKPCJIMOOLG.HCACLDKOOCC("[RewinderManager] JumpToRewinder Error1, now is running");
			POBMHKHELHH?.Invoke(arg1: false, null);
		}
		else if (JFDBEBMJNEE >= BCFLJCJLGOE.Count)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"[RewinderManager] JumpToRewinder Error2, Index = {JFDBEBMJNEE}, Count = {BCFLJCJLGOE.Count}");
			POBMHKHELHH?.Invoke(arg1: false, null);
		}
		else if (JFDBEBMJNEE != NCBEOFJEMCM)
		{
			PLADAIMPAOL = true;
			DFJDFHKGHCD = POBMHKHELHH;
			KJFDLBHKLFE = DNFFMKLIDME;
			NCBEOFJEMCM = JFDBEBMJNEE;
			FMDFHNLMCJA fMDFHNLMCJA = new FMDFHNLMCJA();
			fMDFHNLMCJA.LPGHBBNLIFA(JFDBEBMJNEE, MCIHPHEPJAM);
			KIJNILELHBA.EOFFLOAGNEJ(fMDFHNLMCJA);
		}
		else
		{
			POBMHKHELHH?.Invoke(arg1: true, null);
		}
	}

	private void MCIHPHEPJAM(IBNIPDLJNJP AJKBHEEDADB)
	{
		Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new HGIEFHMOHPM(ANKEGHJPNLF, AJKBHEEDADB));
	}

	private void PKLCIDMAGMO()
	{
		KIJNILELHBA.OIDGFPIENGH(EBHNDJNGLEE);
	}

	private void ANKEGHJPNLF(IBNIPDLJNJP AJKBHEEDADB)
	{
		JBJBFKCEIME CS_0024_003C_003E8__locals10 = new JBJBFKCEIME();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.snapshotPB = AJKBHEEDADB;
		CS_0024_003C_003E8__locals10.snapshotItem = DPKEEIAPMGN();
		if (CS_0024_003C_003E8__locals10.snapshotItem != null && KJFDLBHKLFE)
		{
			MLMMDOKGBBF((int)CS_0024_003C_003E8__locals10.snapshotItem.OKDJILPKGKL, () =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.AOGLBPLCHJD(CS_0024_003C_003E8__locals10.snapshotPB, CS_0024_003C_003E8__locals10.snapshotItem);
			});
		}
		else
		{
			AOGLBPLCHJD(CS_0024_003C_003E8__locals10.snapshotPB, CS_0024_003C_003E8__locals10.snapshotItem);
		}
	}

	public void DMHBCBBOMJN(bool GHMDDJNJGPG, Action<bool, IBNIPDLJNJP> POBMHKHELHH, bool DNFFMKLIDME)
	{
		if (GHMDDJNJGPG)
		{
			EGBMAKFBMOC obj = DPKEEIAPMGN();
			GEJKHFANBNN.PCFIINPLMKD.DMHBCBBOMJN(NCBEOFJEMCM, KIJNILELHBA);
			POBMHKHELHH?.Invoke(arg1: true, null);
			BGMCPENMJPF?.Invoke(obj);
		}
		else
		{
			FPNOHLNDBLA(BCFLJCJLGOE.Count - 1, POBMHKHELHH, DNFFMKLIDME);
		}
		PKLCIDMAGMO();
	}

	private void EBHNDJNGLEE(FPKJNKJODNN HBDENOOILBE)
	{
		HBDENOOILBE.PKLCIDMAGMO();
	}

	public void BPJNEFCHFBJ(bool EPBALDGNFPO, Action<bool, List<EGBMAKFBMOC>, int> FKAPKNJEPPG, StageSide ECPLMNIMDGH, int GOJDGFHEBBB = -1, int GABNCOJHDKJ = -1, bool DNFFMKLIDME = false)
	{
		if (PLADAIMPAOL || Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CEGLHPJPGDC)
		{
			NKPCJIMOOLG.HCACLDKOOCC("[RewinderManager] StartRewinder Error1, m_IsRunning = true");
			FKAPKNJEPPG?.Invoke(arg1: false, null, -1);
			return;
		}
		PLADAIMPAOL = true;
		BEIIELKJBKC = FKAPKNJEPPG;
		AAOLAJNKLAC = EPBALDGNFPO;
		KJFDLBHKLFE = DNFFMKLIDME;
		NCBEOFJEMCM = -1;
		MGOIOHDIGOM mGOIOHDIGOM = new MGOIOHDIGOM();
		mGOIOHDIGOM.LPGHBBNLIFA(EPBALDGNFPO, CEJLEOGBFJD, ECPLMNIMDGH, GOJDGFHEBBB, GABNCOJHDKJ);
		KIJNILELHBA.EOFFLOAGNEJ(mGOIOHDIGOM);
	}
}
