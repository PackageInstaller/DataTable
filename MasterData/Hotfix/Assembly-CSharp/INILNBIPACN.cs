using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public sealed class INILNBIPACN : global::MMAJNENNFBA<INILNBIPACN>, ODNDGNACLCE
{
	private class CIFHNFEOFFM
	{
		public readonly JNLEFNOFKED[] HBJEJGBPKOF = new JNLEFNOFKED[4];

		public Dictionary<int, JNLEFNOFKED[]> KDGPDFEAJOK;
	}

	private readonly PCPOBPCDMGJ MGMMEHHGEAF = new PCPOBPCDMGJ();

	private readonly Dictionary<uint, MHBCEFDFAKJ> CGOPCEGMAFB = new Dictionary<uint, MHBCEFDFAKJ>();

	private readonly List<MHBCEFDFAKJ> GEJMHHECLKD = new List<MHBCEFDFAKJ>();

	private readonly List<CJNHBNIKHAO> PHOECKNICEL = new List<CJNHBNIKHAO>();

	private readonly List<MHBCEFDFAKJ> JKODPLMJHAF = new List<MHBCEFDFAKJ>(16);

	private uint APKDGKBLKEF;

	private readonly List<GameObject> AGBLFJMHFAA = new List<GameObject>();

	private Dictionary<long, Dictionary<uint, List<BIFHDKAAFEB>>> CCOHMNAOFPK = new Dictionary<long, Dictionary<uint, List<BIFHDKAAFEB>>>();

	private readonly Dictionary<long, CIFHNFEOFFM> GBMLDNLIDGE = new Dictionary<long, CIFHNFEOFFM>();

	private readonly Dictionary<long, List<FMFIMPKJNHH>> MECGIOHHABM = new Dictionary<long, List<FMFIMPKJNHH>>();

	private readonly Dictionary<long, List<uint>> OLHFBCJOOBF = new Dictionary<long, List<uint>>();

	private GameObject AJOJMNFBANG;

	private Transform NDPMLNAJOGK;

	private Camera HKCJENBLAFI;

	private Transform EJINCNGNHOE;

	public Dictionary<long, List<FMFIMPKJNHH>> BGJDPJODGNF => MECGIOHHABM;

	private GameObject NFNHGJCFMEG
	{
		get
		{
			if (AJOJMNFBANG == null)
			{
				AJOJMNFBANG = new GameObject("BindTempRoot");
			}
			return AJOJMNFBANG;
		}
	}

	public Transform MEDCNDBNIPD
	{
		get
		{
			if (NDPMLNAJOGK == null)
			{
				GameObject gameObject = GameObject.Find("EffectRoot");
				if (gameObject == null)
				{
					gameObject = new GameObject("EffectRoot");
				}
				NDPMLNAJOGK = gameObject.transform;
				NDPMLNAJOGK.position = Vector3.zero;
			}
			return NDPMLNAJOGK;
		}
	}

	public Camera IDIFDAKBCOE
	{
		get
		{
			if (HKCJENBLAFI == null)
			{
				HKCJENBLAFI = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
			}
			return HKCJENBLAFI;
		}
	}

	public Transform DKECNKEOGHK
	{
		get
		{
			if (EJINCNGNHOE == null)
			{
				EJINCNGNHOE = IDIFDAKBCOE.transform.Find("MainCameraEffectRoot");
			}
			return EJINCNGNHOE;
		}
	}

	public void IKOAPCAKPCL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint pGKPKFDNGBL = (uint)IHIJNGMLPPK.JOKJKBCBJAG("SkillInstance");
		int fGBALLEPPIP = (int)IHIJNGMLPPK.JOKJKBCBJAG("UniqueId");
		HBLOAPNMMHD eNFLFAMIEGJ = (HBLOAPNMMHD)IHIJNGMLPPK.JOKJKBCBJAG("ChoseTarget");
		long fDNLLFPJDHD = (long)IHIJNGMLPPK.JOKJKBCBJAG("MakerId");
		IFCEHBFCGPK dCNCKLOKFJM = (IFCEHBFCGPK)IHIJNGMLPPK.JOKJKBCBJAG("DelaySkillState");
		List<uint> cJGGMGEDAPJ = IHIJNGMLPPK.JOKJKBCBJAG("TargetGridPoints") as List<uint>;
		IKOAPCAKPCL(pGKPKFDNGBL, fGBALLEPPIP, eNFLFAMIEGJ, fDNLLFPJDHD, dCNCKLOKFJM, cJGGMGEDAPJ);
	}

	private void GHFKEKEHHMO(long HOLICCINOFK, bool KGLHBNLBMMA, JNLEFNOFKED NBFDMFNHPON, bool DFAHIAKJPDD)
	{
		if (!DFAHIAKJPDD)
		{
			DIJLLJKKCAL(HOLICCINOFK, null, KGLHBNLBMMA, NBFDMFNHPON, LHCMMKPAOPA: false, FCBGJNHEDJK: true);
		}
		if (CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value))
		{
			foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item in value)
			{
				foreach (BIFHDKAAFEB item2 in item.Value)
				{
					if (!DFAHIAKJPDD || !item2.ECFDAMBKJJE.HasValue)
					{
						LBOHILAIANL(item2, KGLHBNLBMMA, NBFDMFNHPON, GADJAIBHPNG: true);
					}
				}
			}
		}
		if (KGLHBNLBMMA)
		{
			MLNGKCMNDKG(HOLICCINOFK);
		}
	}

	public void NBPFALPCBEI()
	{
		Singleton<IJKFABKBCFP>.Instance.NIJCKENBIHJ();
		foreach (KeyValuePair<long, List<FMFIMPKJNHH>> item in MECGIOHHABM)
		{
			foreach (FMFIMPKJNHH item2 in item.Value)
			{
				item2.BGEOHDGJPOC();
			}
			global::CBJBMMNFNCJ<List<FMFIMPKJNHH>>.ReleaseGlobal(item.Value);
		}
		MECGIOHHABM.Clear();
		foreach (KeyValuePair<long, List<uint>> item3 in OLHFBCJOOBF)
		{
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(item3.Value);
		}
		OLHFBCJOOBF.Clear();
	}

	public BIFHDKAAFEB BFPFIDBDMMO(uint JDIOPLGDMBD, uint ODKEBGEKBCO, AMOLJFDNBBA MHEDAJBKIAG, AMOLJFDNBBA.EPPNNPLCEAH MCGBBLELIIK, HBLOAPNMMHD IEELGIJIDAL, long FDNLLFPJDHD, EHPPJJJHBAO CEAPCLJJNGH)
	{
		return BFPFIDBDMMO(JDIOPLGDMBD, ODKEBGEKBCO, MHEDAJBKIAG, MCGBBLELIIK, IEELGIJIDAL, FDNLLFPJDHD, CEAPCLJJNGH, null);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(220000u, JGMLDIOCCMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221011u, JGMLDIOCCMA);
		NBPFALPCBEI();
		foreach (CJNHBNIKHAO item in PHOECKNICEL)
		{
			item?.BGEOHDGJPOC();
		}
		PHOECKNICEL.Clear();
		List<MHBCEFDFAKJ> list = global::CBJBMMNFNCJ<List<MHBCEFDFAKJ>>.BPNNBLKPKGL();
		list.AddRange(CGOPCEGMAFB.Values);
		CGOPCEGMAFB.Clear();
		foreach (MHBCEFDFAKJ item2 in list)
		{
			item2?.BGEOHDGJPOC();
		}
		global::CBJBMMNFNCJ<List<MHBCEFDFAKJ>>.ReleaseGlobal(list);
		foreach (KeyValuePair<long, Dictionary<uint, List<BIFHDKAAFEB>>> item3 in CCOHMNAOFPK)
		{
			foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item4 in item3.Value)
			{
				global::CBJBMMNFNCJ<List<BIFHDKAAFEB>>.ReleaseGlobal(item4.Value);
			}
			item3.Value.Clear();
		}
		CCOHMNAOFPK.Clear();
		GBMLDNLIDGE.Clear();
		GEJMHHECLKD.Clear();
		Singleton<JOLKMJMIHOP>.Instance.GCOIBHGFMOC();
		foreach (GameObject item5 in AGBLFJMHFAA)
		{
			UnityEngine.Object.Destroy(item5);
		}
		AGBLFJMHFAA.Clear();
		APKDGKBLKEF = 0u;
		MGMMEHHGEAF.GCOIBHGFMOC();
	}

	public void ELGKIGONGIA(long HOLICCINOFK, bool KGLHBNLBMMA, JNLEFNOFKED NBFDMFNHPON = JNLEFNOFKED.Common, bool NOIMFBMDDKD = true)
	{
		DIJLLJKKCAL(HOLICCINOFK, null, KGLHBNLBMMA, NBFDMFNHPON, NOIMFBMDDKD, FCBGJNHEDJK: false);
		if (!CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value))
		{
			return;
		}
		foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item in value)
		{
			foreach (BIFHDKAAFEB item2 in item.Value)
			{
				if (item2.IJNCFLMAJLB() && (!NOIMFBMDDKD || !item2.IIMKDAIPGMM))
				{
					bool flag = item2.JEKKLONAJKK;
					if (item2.ECFDAMBKJJE.HasValue)
					{
						item2.IHHGFEALAEC(IHGDEADCAOB(item2));
					}
					else
					{
						item2.ABDJHMBFMBN(KGLHBNLBMMA, NBFDMFNHPON);
					}
					if (!flag && item2.JEKKLONAJKK && !JKODPLMJHAF.Contains(item2))
					{
						JKODPLMJHAF.Add(item2);
					}
				}
			}
		}
	}

	public void HNGABFKEIHC()
	{
		foreach (MHBCEFDFAKJ item in GEJMHHECLKD)
		{
			item.OHFLPHKLDIK();
		}
	}

	public void Update(float KPFGMGFMHMO)
	{
		for (int num = GEJMHHECLKD.Count - 1; num >= 0; num--)
		{
			MHBCEFDFAKJ mHBCEFDFAKJ = GEJMHHECLKD.get_Item(num);
			if (mHBCEFDFAKJ != null && !mHBCEFDFAKJ.MPFNGOKDOIA())
			{
				mHBCEFDFAKJ.Update();
			}
		}
		foreach (MHBCEFDFAKJ item in JKODPLMJHAF)
		{
			if (item.JEKKLONAJKK)
			{
				item.BNNFECIHIHC(100f);
			}
		}
		JKODPLMJHAF.Clear();
	}

	public void EIJMGOAIGNJ()
	{
		foreach (KeyValuePair<long, Dictionary<uint, List<BIFHDKAAFEB>>> item in CCOHMNAOFPK)
		{
			foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item2 in item.Value)
			{
				foreach (BIFHDKAAFEB item3 in item2.Value)
				{
					item3.ABDJHMBFMBN(item3.IJNCFLMAJLB());
				}
			}
		}
	}

	private void JGMLDIOCCMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GHGIAPGPBJC gHGIAPGPBJC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.OPGJCNLGGEB;
		if (gHGIAPGPBJC == null || gHGIAPGPBJC.BIAHPPJLMGD == null)
		{
			return;
		}
		bool flag = gHGIAPGPBJC.BIAHPPJLMGD.GDOKHMHOCKH == JEDDCELOEPH.JEEDBIGHHOM.Auto && gHGIAPGPBJC.OOMBBOOCGKH == BBBBFBEABIE.TPS;
		foreach (AutoCameraEffectScaler item in AutoCameraEffectScaler.AFNJFIFJEIP)
		{
			item.transform.localScale = (flag ? new Vector3(item.scale, item.scale, item.scale) : Vector3.one);
		}
	}

	public void NCNHEPLPGKA(long FGBALLEPPIP)
	{
		if (MECGIOHHABM.TryGetValue(FGBALLEPPIP, out var value))
		{
			foreach (FMFIMPKJNHH item in value)
			{
				item.GCOIBHGFMOC();
				Singleton<IJKFABKBCFP>.Instance.OLHFJCKFJBL(item);
			}
			global::CBJBMMNFNCJ<List<FMFIMPKJNHH>>.ReleaseGlobal(value);
			MECGIOHHABM.Remove(FGBALLEPPIP);
		}
		Singleton<IJKFABKBCFP>.Instance.PADJHECFOCO();
	}

	public void KBIEPEIGKDF()
	{
		for (int num = GEJMHHECLKD.Count - 1; num >= 0; num--)
		{
			MHBCEFDFAKJ mHBCEFDFAKJ = GEJMHHECLKD.get_Item(num);
			if (mHBCEFDFAKJ != null && !mHBCEFDFAKJ.MPFNGOKDOIA())
			{
				mHBCEFDFAKJ.KBIEPEIGKDF();
			}
		}
	}

	public void CAFHOIKEGKP(long MGCHOMNCHKJ)
	{
		if (!OLHFBCJOOBF.TryGetValue(MGCHOMNCHKJ, out var value))
		{
			return;
		}
		Dictionary<uint, List<FMFIMPKJNHH>> dictionary = new Dictionary<uint, List<FMFIMPKJNHH>>();
		foreach (uint item in value)
		{
			if (MECGIOHHABM.TryGetValue(item, out var value2))
			{
				dictionary.set_Item(item, new List<FMFIMPKJNHH>());
				for (int num = value2.Count - 1; num >= 0; num--)
				{
					FMFIMPKJNHH fMFIMPKJNHH = value2.get_Item(num);
					dictionary.get_Item(item).Add(fMFIMPKJNHH);
					fMFIMPKJNHH.GCOIBHGFMOC();
					Singleton<IJKFABKBCFP>.Instance.OLHFJCKFJBL(fMFIMPKJNHH);
				}
				MECGIOHHABM.Remove(item);
			}
		}
		foreach (KeyValuePair<uint, List<FMFIMPKJNHH>> item2 in dictionary)
		{
			foreach (FMFIMPKJNHH item3 in item2.Value)
			{
				HHMDMBJLCMA(item3.JKDMMMKNMEF.OJPMAGHMKCH, item2.Key, item3.KKGEHCPMFDC, item3.GFOOCHEGJGC, item3.CJMANGIEOIJ);
			}
		}
	}

	public void HDAABNMNMFA()
	{
		foreach (MHBCEFDFAKJ item in GEJMHHECLKD)
		{
			item.LFBFMANFBDI();
		}
	}

	public void AAIPLOHGODN(float PHLIBECGKMO)
	{
		Singleton<IJKFABKBCFP>.Instance.Update(PHLIBECGKMO);
	}

	public void LPGHBBNLIFA()
	{
		MGMMEHHGEAF.LPGHBBNLIFA();
		Singleton<MessageSystemEx>.Instance.AddListener(220000u, JGMLDIOCCMA);
		Singleton<MessageSystemEx>.Instance.AddListener(221011u, JGMLDIOCCMA);
	}

	public void LDMLDKJPKDI(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		GEJMHHECLKD.Add(OEHBJHOIKDN);
	}

	internal void NDALHOAGOJM(long HOLICCINOFK, uint DONIJOKCEHD, HashSet<uint> DMNHALJHKJA)
	{
		DMNHALJHKJA.Clear();
		if (!CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value) || !value.TryGetValue(DONIJOKCEHD, out var value2))
		{
			return;
		}
		foreach (BIFHDKAAFEB item in value2)
		{
			DMNHALJHKJA.Add(item.HCJPPENCLFB);
		}
	}

	public void AGOCBNJKFCJ()
	{
		List<MHBCEFDFAKJ> list = global::CBJBMMNFNCJ<List<MHBCEFDFAKJ>>.BPNNBLKPKGL();
		list.AddRange(CGOPCEGMAFB.Values);
		CGOPCEGMAFB.Clear();
		foreach (MHBCEFDFAKJ item in list)
		{
			item.BGEOHDGJPOC();
		}
		NBPFALPCBEI();
	}

	public BIFHDKAAFEB BFPFIDBDMMO(uint JDIOPLGDMBD, uint ODKEBGEKBCO, AMOLJFDNBBA MHEDAJBKIAG, AMOLJFDNBBA.EPPNNPLCEAH MCGBBLELIIK, HBLOAPNMMHD IEELGIJIDAL, long FDNLLFPJDHD, EHPPJJJHBAO CEAPCLJJNGH, CGONIFLDBCB? FOPIKBCBFBK)
	{
		if (ODKEBGEKBCO == 0 || !MCGBBLELIIK.AILOIMBCEMJ.TryGetValue((int)ODKEBGEKBCO, out var value))
		{
			value = MCGBBLELIIK.OPGMMCKPDLJ;
		}
		BIFHDKAAFEB bIFHDKAAFEB = EGNBHKDMBNK<BIFHDKAAFEB>(value);
		OKHHMEEDEPI oKHHMEEDEPI = new OKHHMEEDEPI();
		oKHHMEEDEPI.PKBKGFGNFBL(MCGBBLELIIK);
		oKHHMEEDEPI.NJKGCHDCMLB(CEAPCLJJNGH);
		oKHHMEEDEPI.FIOIDILAAHM = MCGBBLELIIK.FIOIDILAAHM;
		bIFHDKAAFEB.FHPIIEHCGHG(MCGBBLELIIK.IJNCFLMAJLB == 1);
		bIFHDKAAFEB.PKBKGFGNFBL(oKHHMEEDEPI, IEELGIJIDAL, FDNLLFPJDHD);
		bIFHDKAAFEB.MCECGOJNAPA = JDIOPLGDMBD;
		bIFHDKAAFEB.LGMFIPNPFAH = MHEDAJBKIAG.PNNJGHFMNKL;
		bIFHDKAAFEB.GALBPNIDNOH = MHEDAJBKIAG.GALBPNIDNOH;
		bIFHDKAAFEB.IIMKDAIPGMM = MCGBBLELIIK.IIMKDAIPGMM;
		bIFHDKAAFEB.ECFDAMBKJJE = FOPIKBCBFBK;
		bIFHDKAAFEB.IHHGFEALAEC(FOPIKBCBFBK.HasValue ? IHGDEADCAOB(bIFHDKAAFEB) : JNLEFNOFKED.None);
		long num = IEELGIJIDAL.GPNEDNDNELJ;
		if (CCOHMNAOFPK.ContainsKey(num))
		{
			if (CCOHMNAOFPK.get_Item(num).ContainsKey(MCGBBLELIIK.IENENFHEJMN))
			{
				CCOHMNAOFPK.get_Item(num).get_Item(MCGBBLELIIK.IENENFHEJMN).Add(bIFHDKAAFEB);
			}
			else
			{
				List<BIFHDKAAFEB> list = global::CBJBMMNFNCJ<List<BIFHDKAAFEB>>.BPNNBLKPKGL();
				list.Add(bIFHDKAAFEB);
				CCOHMNAOFPK.get_Item(num).Add(MCGBBLELIIK.IENENFHEJMN, list);
			}
		}
		else
		{
			Dictionary<uint, List<BIFHDKAAFEB>> dictionary = new Dictionary<uint, List<BIFHDKAAFEB>>();
			List<BIFHDKAAFEB> list2 = global::CBJBMMNFNCJ<List<BIFHDKAAFEB>>.BPNNBLKPKGL();
			list2.Add(bIFHDKAAFEB);
			dictionary.Add(MCGBBLELIIK.IENENFHEJMN, list2);
			CCOHMNAOFPK.Add(num, dictionary);
		}
		MLNGKCMNDKG(num);
		return bIFHDKAAFEB;
	}

	private bool DNENGNJOIDD(long MGCHOMNCHKJ, int JDIOPLGDMBD)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(MGCHOMNCHKJ);
		if (gEDOJPFMCMG == null)
		{
			return false;
		}
		FPJOLKOMCBK fPJOLKOMCBK = gEDOJPFMCMG.JLDFADONOKJ(JDIOPLGDMBD);
		if (fPJOLKOMCBK == null)
		{
			return false;
		}
		return !fPJOLKOMCBK.LADOMFNPHAO;
	}

	public void IKOAPCAKPCL(uint PGKPKFDNGBL, int FGBALLEPPIP, HBLOAPNMMHD ENFLFAMIEGJ, long FDNLLFPJDHD, IFCEHBFCGPK DCNCKLOKFJM, List<uint> CJGGMGEDAPJ = null)
	{
		NKNHEHFKCNL dataById = LKPKEOCIFAI.JAMACLKOLKN.GetDataById(PGKPKFDNGBL);
		if (DCNCKLOKFJM == IFCEHBFCGPK.Create)
		{
			HHMDMBJLCMA(dataById, (uint)FGBALLEPPIP, ENFLFAMIEGJ, FDNLLFPJDHD, CJGGMGEDAPJ);
		}
		else
		{
			NCNHEPLPGKA(FGBALLEPPIP);
		}
	}

	public void GOMDBFPOGGC(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		GEJMHHECLKD.Remove(OEHBJHOIKDN);
	}

	private static void NPMMPCHIFOG(JNLEFNOFKED[] BIHOOBHOMMJ, bool KGLHBNLBMMA, JNLEFNOFKED LIGNEHLDCCF, bool LHCMMKPAOPA, bool FCBGJNHEDJK)
	{
		for (int i = 0; i < BIHOOBHOMMJ.Length; i++)
		{
			if ((!LHCMMKPAOPA || (i & 1) == 0) && (!FCBGJNHEDJK || KGLHBNLBMMA || LIGNEHLDCCF != JNLEFNOFKED.CameraOcclusion || (i & 2) == 0))
			{
				BIHOOBHOMMJ[i] = (KGLHBNLBMMA ? (BIHOOBHOMMJ[i] & ~LIGNEHLDCCF) : (BIHOOBHOMMJ[i] | LIGNEHLDCCF));
			}
		}
	}

	public void BEMBFCOHLME()
	{
		Singleton<IJKFABKBCFP>.Instance.OOBMAFNFHCM();
	}

	private void GFKEADKEBBB(List<BIFHDKAAFEB> COHKOGGBBAJ)
	{
		BIFHDKAAFEB bIFHDKAAFEB = null;
		foreach (BIFHDKAAFEB item in COHKOGGBBAJ)
		{
			if (bIFHDKAAFEB == null)
			{
				bIFHDKAAFEB = item;
			}
			else if (item.LGMFIPNPFAH > bIFHDKAAFEB.LGMFIPNPFAH)
			{
				bIFHDKAAFEB = item;
			}
			else if (item.IJNCFLMAJLB() && !bIFHDKAAFEB.IJNCFLMAJLB())
			{
				bIFHDKAAFEB = item;
			}
			else if (item.HCJPPENCLFB > bIFHDKAAFEB.HCJPPENCLFB)
			{
				bIFHDKAAFEB = item;
			}
		}
		if (bIFHDKAAFEB != null)
		{
			if (bIFHDKAAFEB.GCKEKIHDCJN)
			{
				bIFHDKAAFEB.ABDJHMBFMBN(NMBFAHLNFFF: true);
			}
			else
			{
				bIFHDKAAFEB.PADJHECFOCO();
			}
		}
		foreach (BIFHDKAAFEB item2 in COHKOGGBBAJ)
		{
			if (bIFHDKAAFEB != null && !item2.MPFNGOKDOIA() && item2 != bIFHDKAAFEB)
			{
				item2.ABDJHMBFMBN(NMBFAHLNFFF: false);
			}
		}
	}

	public void HHMDMBJLCMA(NKNHEHFKCNL DACDPDIJGNK, uint FGBALLEPPIP, HBLOAPNMMHD ENFLFAMIEGJ, long FDNLLFPJDHD, List<uint> CJGGMGEDAPJ, EHPPJJJHBAO CEAPCLJJNGH = EHPPJJJHBAO.eNormal)
	{
		if (DACDPDIJGNK == null)
		{
			return;
		}
		uint num = DACDPDIJGNK.AGIJNBHAPMJ;
		DNKEIPBGLHF dataById = LKPKEOCIFAI.KMDCDIKJBJO.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(FDNLLFPJDHD);
		string text = (FEIGEFKHBMM.KNHLHBEEDKK(gEDOJPFMCMG.HPMLIOLJFFH, Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? dataById.HHOHEJCDEJD : dataById.PFGOIOFMADL);
		string pMJNOBKECCA = "Buff/" + text;
		FMFIMPKJNHH fMFIMPKJNHH = EGNBHKDMBNK<FMFIMPKJNHH>(pMJNOBKECCA);
		fMFIMPKJNHH.GFHDLNKPHKG = ENFLFAMIEGJ.MIBCJKCDMDG()?.GPNEDNDNELJ ?? 0;
		fMFIMPKJNHH.DHBAECCFAHO = gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ;
		fMFIMPKJNHH.CJMANGIEOIJ = CJGGMGEDAPJ;
		OKHHMEEDEPI oKHHMEEDEPI = new OKHHMEEDEPI();
		oKHHMEEDEPI.PKBKGFGNFBL(DACDPDIJGNK);
		oKHHMEEDEPI.NJKGCHDCMLB(CEAPCLJJNGH);
		fMFIMPKJNHH.PKBKGFGNFBL(oKHHMEEDEPI, ENFLFAMIEGJ, FDNLLFPJDHD);
		fMFIMPKJNHH.PADJHECFOCO();
		if (!MECGIOHHABM.TryGetValue(FGBALLEPPIP, out var value))
		{
			value = global::CBJBMMNFNCJ<List<FMFIMPKJNHH>>.BPNNBLKPKGL();
			MECGIOHHABM.Add(FGBALLEPPIP, value);
		}
		value.Add(fMFIMPKJNHH);
		CDOJPCMCFID cDOJPCMCFID = (CDOJPCMCFID)DACDPDIJGNK.HOKACEHAENE;
		if (ENFLFAMIEGJ.NLCEOGLCJCH == KJJGJOKJEMG.eRole && cDOJPCMCFID == CDOJPCMCFID.eBindRoleGridWithOffset)
		{
			if (!OLHFBCJOOBF.TryGetValue(ENFLFAMIEGJ.GPNEDNDNELJ, out var value2))
			{
				value2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				OLHFBCJOOBF.Add(ENFLFAMIEGJ.GPNEDNDNELJ, value2);
			}
			value2.Add(FGBALLEPPIP);
		}
		Singleton<IJKFABKBCFP>.Instance.KPCBIGPMEIM(fMFIMPKJNHH);
		Singleton<IJKFABKBCFP>.Instance.PADJHECFOCO();
	}

	public void DFKJBHBOCMC(long HOLICCINOFK, uint FGBALLEPPIP)
	{
		if (!CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value))
		{
			return;
		}
		foreach (List<BIFHDKAAFEB> value2 in value.Values)
		{
			for (int num = value2.Count - 1; num >= 0; num--)
			{
				if (value2.get_Item(num).HCJPPENCLFB == FGBALLEPPIP)
				{
					value2.get_Item(num).GCOIBHGFMOC();
					value2.RemoveAt(num);
					MLNGKCMNDKG(HOLICCINOFK);
					return;
				}
			}
		}
	}

	public void MAMFABDPMHN(long HOLICCINOFK)
	{
		if (!CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value))
		{
			return;
		}
		foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item in value)
		{
			List<BIFHDKAAFEB> value2 = item.Value;
			for (int num = value2.Count - 1; num >= 0; num--)
			{
				value2.get_Item(num).GCOIBHGFMOC();
			}
			value2.Clear();
		}
		MLNGKCMNDKG(HOLICCINOFK);
	}

	public void ABMBEAOGANE(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		if (CGOPCEGMAFB.ContainsKey(OEHBJHOIKDN.HCJPPENCLFB))
		{
			CGOPCEGMAFB.Remove(OEHBJHOIKDN.HCJPPENCLFB);
		}
		MGMMEHHGEAF.NALMLFBHNBK(OEHBJHOIKDN);
	}

	public GameObject FGBAILOBOMO()
	{
		GameObject gameObject = new GameObject("[GridBindEffect]");
		gameObject.transform.SetParent(NFNHGJCFMEG.transform, worldPositionStays: false);
		AGBLFJMHFAA.Add(gameObject);
		return gameObject;
	}

	public void IEPBLNBOHAC(bool KGLHBNLBMMA)
	{
		foreach (KeyValuePair<long, List<FMFIMPKJNHH>> item in MECGIOHHABM)
		{
			foreach (FMFIMPKJNHH item2 in item.Value)
			{
				item2.ABDJHMBFMBN(KGLHBNLBMMA);
			}
		}
	}

	public void GHFKEKEHHMO(long HOLICCINOFK, bool KGLHBNLBMMA, JNLEFNOFKED NBFDMFNHPON = JNLEFNOFKED.Common)
	{
		GHFKEKEHHMO(HOLICCINOFK, KGLHBNLBMMA, NBFDMFNHPON, DFAHIAKJPDD: false);
	}

	public void HJIKGLHPDDH(long HOLICCINOFK)
	{
		GHFKEKEHHMO(HOLICCINOFK, KGLHBNLBMMA: true, JNLEFNOFKED.Common, DFAHIAKJPDD: true);
	}

	public GameObject MENDIMEIEAE(string LOFOELMBDBM = "BindTemp")
	{
		GameObject gameObject = new GameObject();
		gameObject.name = LOFOELMBDBM;
		gameObject.transform.SetParent(NFNHGJCFMEG.transform);
		return gameObject;
	}

	public void MBKPDHFAGGH(long HOLICCINOFK, int JDIOPLGDMBD, bool KGLHBNLBMMA, bool EPIBIBLEICL, JNLEFNOFKED NBFDMFNHPON = JNLEFNOFKED.Common)
	{
		if (!EPIBIBLEICL && !DNENGNJOIDD(HOLICCINOFK, JDIOPLGDMBD))
		{
			return;
		}
		DIJLLJKKCAL(HOLICCINOFK, JDIOPLGDMBD, KGLHBNLBMMA, NBFDMFNHPON, LHCMMKPAOPA: false, FCBGJNHEDJK: true);
		List<BIFHDKAAFEB> list = global::CBJBMMNFNCJ<List<BIFHDKAAFEB>>.BPNNBLKPKGL();
		list.Clear();
		if (!NLKNIOEDEBI(HOLICCINOFK, JDIOPLGDMBD, list))
		{
			return;
		}
		foreach (BIFHDKAAFEB item in list)
		{
			LBOHILAIANL(item, KGLHBNLBMMA, NBFDMFNHPON, GADJAIBHPNG: true);
		}
		global::CBJBMMNFNCJ<List<BIFHDKAAFEB>>.ReleaseGlobal(list);
		if (KGLHBNLBMMA)
		{
			MLNGKCMNDKG(HOLICCINOFK);
		}
	}

	public CJNHBNIKHAO KHHODGFFEPJ(long FDNLLFPJDHD, string CLPIBAHMDDP)
	{
		CJNHBNIKHAO cJNHBNIKHAO = EGNBHKDMBNK<CJNHBNIKHAO>(CLPIBAHMDDP);
		cJNHBNIKHAO.HIFKOJDPFJH(FDNLLFPJDHD);
		return cJNHBNIKHAO;
	}

	public void ACEIALCAGCA(float NLEPJEHDPIN)
	{
		GameObject gameObject = GameObject.Find("_SceneEffect");
		if (gameObject == null)
		{
			return;
		}
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			ParticleSystem particleSystem = componentsInChildren[i];
			if (particleSystem == null)
			{
				NKPCJIMOOLG.NHADPLDNKPF("场景特效在进入子弹时间时有一个粒子为空，index：" + i);
				continue;
			}
			ParticleSystem.Particle[] array = new ParticleSystem.Particle[particleSystem.particleCount];
			int particles = particleSystem.GetParticles(array);
			for (int j = 0; j < particles; j++)
			{
				array[j].velocity = new Vector3(0f, NLEPJEHDPIN, 0f);
			}
			particleSystem.SetParticles(array, particles);
		}
	}

	public EFHAFGNGNDK KHDPGFEPIBA(string CLPIBAHMDDP)
	{
		return EGNBHKDMBNK<EFHAFGNGNDK>(CLPIBAHMDDP);
	}

	public void MLNGKCMNDKG(long HOLICCINOFK)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(HOLICCINOFK);
		if (gEDOJPFMCMG == null || gEDOJPFMCMG.CPBHCKIFHKK || !CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value))
		{
			return;
		}
		foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item in value)
		{
			List<BIFHDKAAFEB> value2 = item.Value;
			for (int num = value2.Count - 1; num >= 0; num--)
			{
				if (!value2.get_Item(num).MPFNGOKDOIA())
				{
					FPJOLKOMCBK fPJOLKOMCBK = gEDOJPFMCMG.JLDFADONOKJ((int)value2.get_Item(num).MCECGOJNAPA);
					if (fPJOLKOMCBK == null || fPJOLKOMCBK.LADOMFNPHAO)
					{
						value2.get_Item(num).GCOIBHGFMOC();
						value2.RemoveAt(num);
					}
				}
			}
		}
		if (gEDOJPFMCMG.KHJNDMJFLDB || gEDOJPFMCMG.IIKLIGKJFEH)
		{
			return;
		}
		foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item2 in value)
		{
			uint key = item2.Key;
			List<BIFHDKAAFEB> value3 = item2.Value;
			if (value3.Count <= 0)
			{
				continue;
			}
			if (key == 0)
			{
				foreach (BIFHDKAAFEB item3 in value3)
				{
					item3?.PADJHECFOCO();
				}
			}
			else
			{
				GFKEADKEBBB(value3);
			}
		}
	}

	public void CKJJGLGDDPP(long MGCHOMNCHKJ, JEMOHMDKCNI IOJPEFJHEJM, bool KGLHBNLBMMA)
	{
		if (!OLHFBCJOOBF.TryGetValue(MGCHOMNCHKJ, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			if (!MECGIOHHABM.TryGetValue(item, out var value2))
			{
				continue;
			}
			foreach (FMFIMPKJNHH item2 in value2)
			{
				if (item2.POOJAPIKEAB is PKDEEIKHMGI pKDEEIKHMGI)
				{
					pKDEEIKHMGI.PIOLPBDJDLI(MGCHOMNCHKJ, IOJPEFJHEJM, KGLHBNLBMMA);
				}
			}
		}
	}

	public void OMGHFHJLMLE(long MGCHOMNCHKJ)
	{
		if (MGCHOMNCHKJ <= 0)
		{
			return;
		}
		for (int num = GEJMHHECLKD.Count - 1; num >= 0; num--)
		{
			MHBCEFDFAKJ mHBCEFDFAKJ = GEJMHHECLKD.get_Item(num);
			if (mHBCEFDFAKJ != null && !mHBCEFDFAKJ.MPFNGOKDOIA() && mHBCEFDFAKJ.KKGEHCPMFDC.KALMAAAPHMK(MGCHOMNCHKJ))
			{
				mHBCEFDFAKJ.MIAPJMPMHFI();
			}
		}
	}

	public CJNHBNIKHAO IDOCLMMMDFD(int HGFCFIEBKEA, HBLOAPNMMHD IEELGIJIDAL, long FDNLLFPJDHD, EHPPJJJHBAO CEAPCLJJNGH)
	{
		BMLDAMNKKHM dataById = LKPKEOCIFAI.ADJDBMLBBKO.GetDataById(HGFCFIEBKEA);
		if (dataById == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("[EffectData--Null] 未找到特效id对应的数据 : id = " + HGFCFIEBKEA);
		}
		CJNHBNIKHAO cJNHBNIKHAO = EGNBHKDMBNK<CJNHBNIKHAO>(dataById.FGKOPCBALLI);
		OKHHMEEDEPI oKHHMEEDEPI = new OKHHMEEDEPI();
		oKHHMEEDEPI.PKBKGFGNFBL(dataById);
		oKHHMEEDEPI.NJKGCHDCMLB(CEAPCLJJNGH);
		cJNHBNIKHAO.PKBKGFGNFBL(oKHHMEEDEPI, IEELGIJIDAL, FDNLLFPJDHD);
		return cJNHBNIKHAO;
	}

	private bool LBOHILAIANL(BIFHDKAAFEB MNKHKJEMKLN, bool KGLHBNLBMMA, JNLEFNOFKED NBFDMFNHPON, bool GADJAIBHPNG)
	{
		bool result = false;
		if (NBFDMFNHPON == JNLEFNOFKED.CameraOcclusion && MNKHKJEMKLN.GALBPNIDNOH && !KGLHBNLBMMA)
		{
			return false;
		}
		bool flag = MNKHKJEMKLN.JEKKLONAJKK;
		try
		{
			if (MNKHKJEMKLN.ECFDAMBKJJE.HasValue)
			{
				MNKHKJEMKLN.IHHGFEALAEC(IHGDEADCAOB(MNKHKJEMKLN));
			}
			else
			{
				MNKHKJEMKLN.ABDJHMBFMBN(KGLHBNLBMMA, NBFDMFNHPON);
			}
			if (GADJAIBHPNG && !flag && MNKHKJEMKLN.JEKKLONAJKK && MNKHKJEMKLN.IJNCFLMAJLB() && !JKODPLMJHAF.Contains(MNKHKJEMKLN))
			{
				JKODPLMJHAF.Add(MNKHKJEMKLN);
			}
			result = true;
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC("尝试设置特效显隐时发生异常，可能是特效已经被销毁了！" + ex);
		}
		return result;
	}

	public void IHNHFMFCGGM(uint FGBALLEPPIP)
	{
		foreach (KeyValuePair<long, Dictionary<uint, List<BIFHDKAAFEB>>> item in CCOHMNAOFPK)
		{
			foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item2 in item.Value)
			{
				for (int num = item2.Value.Count - 1; num >= 0; num--)
				{
					if (item2.Value.get_Item(num).HCJPPENCLFB == FGBALLEPPIP)
					{
						item2.Value.RemoveAt(num);
						if (item2.Key != 0)
						{
							MPFDMCMAFAK(item.Key, item2.Value);
						}
					}
				}
			}
		}
	}

	public CJNHBNIKHAO IDOCLMMMDFD(string PMJNOBKECCA, HBLOAPNMMHD IEELGIJIDAL, long FDNLLFPJDHD, bool EIJJJNEBLLN = false)
	{
		CJNHBNIKHAO cJNHBNIKHAO = EGNBHKDMBNK<CJNHBNIKHAO>(PMJNOBKECCA);
		OKHHMEEDEPI pDEEOEDOEGA = new OKHHMEEDEPI();
		cJNHBNIKHAO.PKBKGFGNFBL(pDEEOEDOEGA, IEELGIJIDAL, FDNLLFPJDHD);
		cJNHBNIKHAO.FHPIIEHCGHG(EIJJJNEBLLN);
		return cJNHBNIKHAO;
	}

	public void DJCMMCOFOPJ<T>(List<string> HNNPDHGOMCL, Action JOIDHFJIKJP = null) where T : MHBCEFDFAKJ, new()
	{
		MGMMEHHGEAF.HBFLEFJPIAD<T>(HNNPDHGOMCL, JOIDHFJIKJP);
	}

	public T EGNBHKDMBNK<T>(string PMJNOBKECCA) where T : MHBCEFDFAKJ, new()
	{
		if (!Singleton<FBMILMFLJFI>.Instance.KNBPDFINHAD)
		{
			NKPCJIMOOLG.HCACLDKOOCC("[EffectManager] 已释放后仍尝试加载特效！effectPath = " + PMJNOBKECCA);
		}
		T val = MGMMEHHGEAF.KIOMHMGBHLJ<T>(PMJNOBKECCA);
		CGOPCEGMAFB.set_Item(val.HCJPPENCLFB, (MHBCEFDFAKJ)val);
		return val;
	}

	private JNLEFNOFKED IHGDEADCAOB(BIFHDKAAFEB OEHBJHOIKDN)
	{
		if (!GBMLDNLIDGE.TryGetValue(OEHBJHOIKDN.KKGEHCPMFDC.GPNEDNDNELJ, out var value))
		{
			return JNLEFNOFKED.None;
		}
		JNLEFNOFKED[] array = value.HBJEJGBPKOF;
		if (value.KDGPDFEAJOK != null && value.KDGPDFEAJOK.TryGetValue((int)OEHBJHOIKDN.MCECGOJNAPA, out var value2))
		{
			array = value2;
		}
		return array[(OEHBJHOIKDN.GALBPNIDNOH ? 2 : 0) | (OEHBJHOIKDN.IIMKDAIPGMM ? 1 : 0)];
	}

	private void MPFDMCMAFAK(long MDGKPNMCALN, List<BIFHDKAAFEB> COHKOGGBBAJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null && Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI != null)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(MDGKPNMCALN);
			if (gEDOJPFMCMG != null && !gEDOJPFMCMG.CPBHCKIFHKK && !gEDOJPFMCMG.KHJNDMJFLDB)
			{
				GFKEADKEBBB(COHKOGGBBAJ);
			}
		}
	}

	private void DIJLLJKKCAL(long HOLICCINOFK, int? JDIOPLGDMBD, bool KGLHBNLBMMA, JNLEFNOFKED LIGNEHLDCCF, bool LHCMMKPAOPA, bool FCBGJNHEDJK)
	{
		if (JDIOPLGDMBD.HasValue && !FEAOJHGABFL.OHBKMKCBINN(JDIOPLGDMBD.Value))
		{
			return;
		}
		if (!GBMLDNLIDGE.TryGetValue(HOLICCINOFK, out var value))
		{
			value = new CIFHNFEOFFM();
			GBMLDNLIDGE.Add(HOLICCINOFK, value);
		}
		if (JDIOPLGDMBD.HasValue)
		{
			if (value.KDGPDFEAJOK == null)
			{
				value.KDGPDFEAJOK = new Dictionary<int, JNLEFNOFKED[]>();
			}
			if (!value.KDGPDFEAJOK.TryGetValue(JDIOPLGDMBD.Value, out var value2))
			{
				value2 = (JNLEFNOFKED[])value.HBJEJGBPKOF.Clone();
				value.KDGPDFEAJOK.Add(JDIOPLGDMBD.Value, value2);
			}
			NPMMPCHIFOG(value2, KGLHBNLBMMA, LIGNEHLDCCF, LHCMMKPAOPA, FCBGJNHEDJK);
			return;
		}
		NPMMPCHIFOG(value.HBJEJGBPKOF, KGLHBNLBMMA, LIGNEHLDCCF, LHCMMKPAOPA, FCBGJNHEDJK);
		if (value.KDGPDFEAJOK == null)
		{
			return;
		}
		foreach (JNLEFNOFKED[] value3 in value.KDGPDFEAJOK.Values)
		{
			NPMMPCHIFOG(value3, KGLHBNLBMMA, LIGNEHLDCCF, LHCMMKPAOPA, FCBGJNHEDJK);
		}
	}

	public void PKFEKEPGCED(long MGCHOMNCHKJ)
	{
		if (!OLHFBCJOOBF.TryGetValue(MGCHOMNCHKJ, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			if (!MECGIOHHABM.TryGetValue(item, out var value2))
			{
				continue;
			}
			for (int num = value2.Count - 1; num >= 0; num--)
			{
				FMFIMPKJNHH fMFIMPKJNHH = value2.get_Item(num);
				if (fMFIMPKJNHH != null && fMFIMPKJNHH.JKDMMMKNMEF?.OJPMAGHMKCH?.HOKACEHAENE == 9)
				{
					fMFIMPKJNHH.GCOIBHGFMOC();
					Singleton<IJKFABKBCFP>.Instance.OLHFJCKFJBL(fMFIMPKJNHH);
					value2.RemoveAt(num);
				}
			}
		}
		OLHFBCJOOBF.Remove(MGCHOMNCHKJ);
	}

	private bool NLKNIOEDEBI(long HOLICCINOFK, int JDIOPLGDMBD, List<BIFHDKAAFEB> COHKOGGBBAJ)
	{
		if (!CCOHMNAOFPK.TryGetValue(HOLICCINOFK, out var value))
		{
			return false;
		}
		foreach (KeyValuePair<uint, List<BIFHDKAAFEB>> item in value)
		{
			foreach (BIFHDKAAFEB item2 in item.Value)
			{
				if (item2.MCECGOJNAPA == JDIOPLGDMBD)
				{
					COHKOGGBBAJ.Add(item2);
				}
			}
		}
		if (COHKOGGBBAJ != null)
		{
			return COHKOGGBBAJ.Count > 0;
		}
		return false;
	}

	public void ELPJMKCDLIH(uint ADGAEJOCILH)
	{
		Singleton<IJKFABKBCFP>.Instance.BPFPOABDLCD(ADGAEJOCILH);
	}
}
