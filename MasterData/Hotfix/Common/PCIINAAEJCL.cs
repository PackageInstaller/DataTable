using System.Collections.Generic;
using GF2.Battle.Meta;
using GF2.BattleRecorder;
using Google.Protobuf.Collections;

[AKKEFECJKHH]
public class PCIINAAEJCL
{
	private static object BLENLANKFOL = new object();

	private FDDNKAKLHJP JANAPAILMDH;

	private GLDLCAPCLJN HMPGLIOPIKE;

	private List<EGBMAKFBMOC> NMEPPKFEFAJ = new List<EGBMAKFBMOC>();

	private List<EGBMAKFBMOC> OPKENOGLOEJ = new List<EGBMAKFBMOC>();

	private byte[] MIELFMHDNHM;

	private byte[] BOFBIBCOPNN;

	private EGBMAKFBMOC EIIEOAAKDCN = new EGBMAKFBMOC();

	public GLDLCAPCLJN GEBOPOEPKBG => HMPGLIOPIKE;

	public int LMCEEDBFGLD
	{
		get
		{
			lock (BLENLANKFOL)
			{
				return NMEPPKFEFAJ.Count;
			}
		}
	}

	public List<EGBMAKFBMOC> NBBLOLGGLKJ(bool EPBALDGNFPO)
	{
		lock (BLENLANKFOL)
		{
			List<EGBMAKFBMOC> list = new List<EGBMAKFBMOC>();
			foreach (EGBMAKFBMOC item in NMEPPKFEFAJ)
			{
				list.Add(item.JGKOFOCFLPK());
			}
			list.Add(EIIEOAAKDCN.JGKOFOCFLPK());
			return list;
		}
	}

	public void MAOLDPLIAMO(IABCJINPGJE JPJDLIOBCAB, long MGCHOMNCHKJ = 0L, int FOMNMGMFCOC = 0, uint OGMMFJMFBMM = 0u)
	{
		lock (BLENLANKFOL)
		{
			long mGCHOMNCHKJ = ((MGCHOMNCHKJ == 0L) ? EIIEOAAKDCN.IEBJBCIMBDM : MGCHOMNCHKJ);
			int hOLGLJJKALN = ((FOMNMGMFCOC == 0) ? EIIEOAAKDCN.KKKCENBMFKI : FOMNMGMFCOC);
			EIIEOAAKDCN.FNMBBNMDKDM(JPJDLIOBCAB, HMPGLIOPIKE, mGCHOMNCHKJ, hOLGLJJKALN, OGMMFJMFBMM, ref MIELFMHDNHM);
			EIIEOAAKDCN.LBBBCCGAFGH = false;
			if (MGCHOMNCHKJ != 0L && FOMNMGMFCOC != 0)
			{
				PHKLHBILHCI(JPJDLIOBCAB);
			}
		}
	}

	public void BPJNEFCHFBJ(StageSide ECPLMNIMDGH, int GOJDGFHEBBB, int GABNCOJHDKJ = -1)
	{
		lock (BLENLANKFOL)
		{
			if (ECPLMNIMDGH == StageSide.Player1)
			{
				if (OPKENOGLOEJ.Count > 0 && GOJDGFHEBBB == OPKENOGLOEJ.get_Item(0).KKKCENBMFKI)
				{
					EIIEOAAKDCN.ECCHDABDFOG(OPKENOGLOEJ.get_Item(0));
				}
			}
			else if (GABNCOJHDKJ >= 0 && GABNCOJHDKJ < OPKENOGLOEJ.Count)
			{
				EIIEOAAKDCN.ECCHDABDFOG(OPKENOGLOEJ.get_Item(GABNCOJHDKJ));
			}
			foreach (EGBMAKFBMOC item in OPKENOGLOEJ)
			{
				item.GCOIBHGFMOC();
				global::CBJBMMNFNCJ<EGBMAKFBMOC>.ReleaseGlobal(item);
			}
			OPKENOGLOEJ.Clear();
		}
	}

	public bool IJNIAEPFPLK(IABCJINPGJE HBDENOOILBE)
	{
		lock (BLENLANKFOL)
		{
			if (!(HBDENOOILBE is LAEBHMIKPNN lAEBHMIKPNN))
			{
				return false;
			}
			List<EGBMAKFBMOC> list = lAEBHMIKPNN.MJDAEMLDAOM.KFDKLMNMACJ.BAMJPNGNDAI();
			int count = list.Count;
			if (count > 0)
			{
				for (int i = 0; i < count - 1; i++)
				{
					NMEPPKFEFAJ.Add(list.get_Item(i));
				}
				EIIEOAAKDCN = list.get_Item(count - 1);
				return true;
			}
		}
		return false;
	}

	public void NOALJNGFILI(IABCJINPGJE JPJDLIOBCAB)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void DMHBCBBOMJN(int JFDBEBMJNEE, IABCJINPGJE AGHDGOOHMNC)
	{
		lock (BLENLANKFOL)
		{
			int count = NMEPPKFEFAJ.Count;
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < count)
			{
				EIIEOAAKDCN.ECCHDABDFOG(NMEPPKFEFAJ.get_Item(JFDBEBMJNEE));
				NMEPPKFEFAJ.RemoveRange(JFDBEBMJNEE, count - JFDBEBMJNEE);
			}
			EIIEOAAKDCN.KCCFLHAEGFG(AGHDGOOHMNC, HMPGLIOPIKE, CCCJEJHIKDB: false, MIELFMHDNHM);
			AGHDGOOHMNC.FDLHAPGCEJO(EIIEOAAKDCN, PJLAPJPIJFN.FinishRewinder);
			foreach (EGBMAKFBMOC item in OPKENOGLOEJ)
			{
				item.GCOIBHGFMOC();
				global::CBJBMMNFNCJ<EGBMAKFBMOC>.ReleaseGlobal(item);
			}
			OPKENOGLOEJ.Clear();
		}
	}

	private bool EHJDEDIBPDM(IABCJINPGJE HBDENOOILBE)
	{
		return HBDENOOILBE.CFBCCHMKPHG().BLCIJBMLNOL.ANCLLGMIGPE();
	}

	private void PHKLHBILHCI(IABCJINPGJE HBDENOOILBE)
	{
		if (HBDENOOILBE is LAEBHMIKPNN lAEBHMIKPNN)
		{
			List<EGBMAKFBMOC> list = global::CBJBMMNFNCJ<List<EGBMAKFBMOC>>.BPNNBLKPKGL();
			list.AddRange(NMEPPKFEFAJ);
			list.Add(EIIEOAAKDCN);
			long num = 0L;
			for (int i = 0; i < list.Count; i++)
			{
				EGBMAKFBMOC eGBMAKFBMOC = list.get_Item(i);
				eGBMAKFBMOC.PFCIFIFFBNA(i, num);
				num += eGBMAKFBMOC.GCOFACOCFFC;
			}
			lAEBHMIKPNN.MJDAEMLDAOM.KFDKLMNMACJ.HPAIBCEGLKE(list);
			global::CBJBMMNFNCJ<List<EGBMAKFBMOC>>.ReleaseGlobal(list);
		}
	}

	public void GAKJGELODJM(IABCJINPGJE JPJDLIOBCAB, int JFDBEBMJNEE)
	{
		lock (BLENLANKFOL)
		{
			int count = NMEPPKFEFAJ.Count;
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < count)
			{
				NMEPPKFEFAJ.get_Item(JFDBEBMJNEE).KCCFLHAEGFG(JPJDLIOBCAB, HMPGLIOPIKE, CCCJEJHIKDB: true, BOFBIBCOPNN);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"[SnapshotManager] RestoreSnapshot failed, index = {JFDBEBMJNEE}, count = {count}");
			}
		}
	}

	public void LPLMPNFJLMA(IABCJINPGJE JPJDLIOBCAB)
	{
		lock (BLENLANKFOL)
		{
			if (EIIEOAAKDCN != null)
			{
				byte[] LBLBLOIPCMM = null;
				EIIEOAAKDCN.FNMBBNMDKDM(JPJDLIOBCAB, HMPGLIOPIKE, EIIEOAAKDCN.IEBJBCIMBDM, EIIEOAAKDCN.KKKCENBMFKI, EIIEOAAKDCN.OKDJILPKGKL, ref LBLBLOIPCMM);
				EIIEOAAKDCN.LBBBCCGAFGH = false;
			}
		}
	}

	public static uint MGDEINPPHAN(BMELDMHLCHM HHDBCMECABH)
	{
		if (HHDBCMECABH.PGKHFAIIAJA?.PGKHFAIIAJA != null)
		{
			RepeatedField<BMELDMHLCHM> repeatedField = HHDBCMECABH.PGKHFAIIAJA.PGKHFAIIAJA;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i].OCBKOKIHDOB == BMELDMHLCHM.FOIBMIIGEID.Skill)
				{
					return repeatedField[i].AMOOGBFOCCJ.FENKHJDMABL;
				}
			}
		}
		return 0u;
	}

	public void GAKJGELODJM(IABCJINPGJE JPJDLIOBCAB, EGBMAKFBMOC CGPBNGADNMA, bool CCCJEJHIKDB)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void FCHOFKPIBOE(IABCJINPGJE HBDENOOILBE)
	{
		if (HBDENOOILBE is LAEBHMIKPNN lAEBHMIKPNN)
		{
			List<EGBMAKFBMOC> list = global::CBJBMMNFNCJ<List<EGBMAKFBMOC>>.BPNNBLKPKGL();
			list.AddRange(OPKENOGLOEJ);
			long num = 0L;
			for (int i = 0; i < list.Count; i++)
			{
				EGBMAKFBMOC eGBMAKFBMOC = list.get_Item(i);
				eGBMAKFBMOC.PFCIFIFFBNA(i, num);
				num += eGBMAKFBMOC.GCOFACOCFFC;
			}
			lAEBHMIKPNN.MJDAEMLDAOM.KFDKLMNMACJ.LFCDJMJJNBF(list);
			JNIOMFNJBID.EJCOJJOOHFG(list);
		}
	}

	public void MMPLDGPFEHG(IABCJINPGJE JPJDLIOBCAB)
	{
		lock (BLENLANKFOL)
		{
			EIIEOAAKDCN.KCCFLHAEGFG(JPJDLIOBCAB, HMPGLIOPIKE, CCCJEJHIKDB: false, MIELFMHDNHM);
		}
	}

	public void APLCALMALFE(IABCJINPGJE JPJDLIOBCAB, NBCOP OBAIPGKGPAH)
	{
		if (EHJDEDIBPDM(JPJDLIOBCAB))
		{
			return;
		}
		StageSide stageSide = StageSide.NAN;
		bool flag = false;
		long num = 0L;
		int hOLGLJJKALN = 0;
		uint oGMMFJMFBMM = 0u;
		switch (OBAIPGKGPAH.FieldCase)
		{
		case NBCOP.FieldOneofCase.RoleAction:
		{
			BMELDMHLCHM roleAction = OBAIPGKGPAH.RoleAction;
			stageSide = (StageSide)roleAction.HPMLIOLJFFH;
			num = roleAction.GGCNAAFDMME;
			hOLGLJJKALN = roleAction.CNLDLBNDOJO;
			oGMMFJMFBMM = MGDEINPPHAN(roleAction);
			break;
		}
		case NBCOP.FieldOneofCase.AIRoleAction:
		{
			BMELDMHLCHM bMELDMHLCHM = OBAIPGKGPAH.AIRoleAction.PLICGIHDNMN;
			stageSide = (StageSide)bMELDMHLCHM.HPMLIOLJFFH;
			num = bMELDMHLCHM.GGCNAAFDMME;
			hOLGLJJKALN = bMELDMHLCHM.CNLDLBNDOJO;
			flag = OBAIPGKGPAH.AIRoleAction.HMECJHCLMBE;
			oGMMFJMFBMM = MGDEINPPHAN(bMELDMHLCHM);
			break;
		}
		}
		lock (BLENLANKFOL)
		{
			switch (stageSide)
			{
			case StageSide.Player1:
			{
				bool flag2 = true;
				if (JPJDLIOBCAB is LAEBHMIKPNN lAEBHMIKPNN)
				{
					Unique.HKCCDPJNJKL(num, out var FJLPDJOIEAI);
					KPMGCBPIFBH kPMGCBPIFBH = lAEBHMIKPNN.DNBBMBFIJIP(FJLPDJOIEAI);
					if (kPMGCBPIFBH != null && kPMGCBPIFBH.CIDMEPDFGNC(out MACPFNOHLDH AAKDAINNPBB) && AAKDAINNPBB.HOEHFGHIEOO && !AAKDAINNPBB.AEICEFFJCMP)
					{
						flag2 = false;
					}
				}
				if (!flag & flag2)
				{
					EGBMAKFBMOC eGBMAKFBMOC2 = global::CBJBMMNFNCJ<EGBMAKFBMOC>.BPNNBLKPKGL();
					eGBMAKFBMOC2.LPGHBBNLIFA();
					eGBMAKFBMOC2.FNMBBNMDKDM(JPJDLIOBCAB, HMPGLIOPIKE, num, hOLGLJJKALN, oGMMFJMFBMM, ref BOFBIBCOPNN);
					eGBMAKFBMOC2.LBBBCCGAFGH = false;
					NMEPPKFEFAJ.Add(eGBMAKFBMOC2);
					JPJDLIOBCAB.FDLHAPGCEJO(eGBMAKFBMOC2, PJLAPJPIJFN.BeforeOp);
					PHKLHBILHCI(JPJDLIOBCAB);
				}
				foreach (EGBMAKFBMOC item in OPKENOGLOEJ)
				{
					item.GCOIBHGFMOC();
					global::CBJBMMNFNCJ<EGBMAKFBMOC>.ReleaseGlobal(item);
				}
				OPKENOGLOEJ.Clear();
				break;
			}
			default:
			{
				EGBMAKFBMOC eGBMAKFBMOC = global::CBJBMMNFNCJ<EGBMAKFBMOC>.BPNNBLKPKGL();
				eGBMAKFBMOC.LPGHBBNLIFA();
				eGBMAKFBMOC.FNMBBNMDKDM(JPJDLIOBCAB, HMPGLIOPIKE, num, hOLGLJJKALN, oGMMFJMFBMM, ref BOFBIBCOPNN);
				eGBMAKFBMOC.LBBBCCGAFGH = true;
				OPKENOGLOEJ.Add(eGBMAKFBMOC);
				FCHOFKPIBOE(JPJDLIOBCAB);
				break;
			}
			case StageSide.NAN:
				break;
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		lock (BLENLANKFOL)
		{
			foreach (EGBMAKFBMOC item in NMEPPKFEFAJ)
			{
				item.GCOIBHGFMOC();
				global::CBJBMMNFNCJ<EGBMAKFBMOC>.ReleaseGlobal(item);
			}
			NMEPPKFEFAJ.Clear();
			EIIEOAAKDCN.GCOIBHGFMOC();
			HMPGLIOPIKE.NIJCKENBIHJ();
			foreach (EGBMAKFBMOC item2 in OPKENOGLOEJ)
			{
				item2.GCOIBHGFMOC();
				global::CBJBMMNFNCJ<EGBMAKFBMOC>.ReleaseGlobal(item2);
			}
			OPKENOGLOEJ.Clear();
		}
		MIELFMHDNHM = null;
		BOFBIBCOPNN = null;
	}

	public void LPGHBBNLIFA()
	{
		JANAPAILMDH = new FDDNKAKLHJP();
		HMPGLIOPIKE = new GLDLCAPCLJN(JANAPAILMDH, 4194304);
		MIELFMHDNHM = new byte[6291456];
		BOFBIBCOPNN = new byte[6291456];
	}
}
