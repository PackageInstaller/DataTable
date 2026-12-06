using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPHDKEMIOIC
{
	public DJPFBGFCPHG.HCLIOCKFDBN AJMOBGKHBCC;

	public PNNLADICLEM OPKOMAMKOFM;

	public int COACHGFPJNP;

	public uint DLELFFAAAII;

	public uint IFGFJMIFFIN;

	public uint IBPCICEGHGO;

	public GEHFOOKPGAI BPDAGJGEOKI;

	public JJPOIMFEJPD DJLBADDGGOL;

	private List<MJHJCPICCOD> CPIDLOIOMLE = new List<MJHJCPICCOD>();

	private List<MGCOEPOPJGF> DKCMGOPPPLO = new List<MGCOEPOPJGF>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private RectTransform GMJGMENDLDL;

	private RectTransform BPANIINPJPH;

	private Button NMLEDDFACCG;

	private ScrollListChild FLEOPMJPINI;

	private RectTransform PLEOELFLJOO;

	private Text MDPHBEDHNFI;

	private RectTransform EDKBGHAIHEI;

	private ScrollListChild PGKGGJBDDKI;

	private RectTransform DFAJENCEBJF;

	[CompilerGenerated]
	private void DEGPDHIMIEN(GameObject PJIBLJBPEAO)
	{
		if (AJMOBGKHBCC != DJPFBGFCPHG.HCLIOCKFDBN.CanReceive)
		{
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(6u, BPDAGJGEOKI.IHCHOJFOAAJ, new RepeatedField<uint> { IBPCICEGHGO }, (int errCode) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	public void BDIEKIJOEGB()
	{
		AJMOBGKHBCC = Singleton<DJPFBGFCPHG>.Instance.NPOIBMJBAJG(DLELFFAAAII, IFGFJMIFFIN, COACHGFPJNP);
		GMJGMENDLDL.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		BPANIINPJPH.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanNotReceive);
		DFAJENCEBJF.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Expired);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanReceive);
		EDKBGHAIHEI.KJKHOEOBEPE(JLDANEKNAAH: true);
		PLEOELFLJOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		OPKOMAMKOFM = Singleton<DJPFBGFCPHG>.Instance.HOOINNPIBLL(DLELFFAAAII, IFGFJMIFFIN);
		if (OPKOMAMKOFM == null)
		{
			return;
		}
		uint jOCLPKEJGPM = 0u;
		string kLBMEOMAFIA = "";
		switch (COACHGFPJNP)
		{
		case 0:
			kLBMEOMAFIA = OPKOMAMKOFM.FDOIOMELPJK;
			jOCLPKEJGPM = OPKOMAMKOFM.DGGAMPLJNPD;
			break;
		case 1:
			kLBMEOMAFIA = OPKOMAMKOFM.KNAPPOIOCJC;
			jOCLPKEJGPM = OPKOMAMKOFM.BCGIFDMLMHD;
			break;
		case 2:
			kLBMEOMAFIA = OPKOMAMKOFM.BEHIDLJNABC;
			jOCLPKEJGPM = OPKOMAMKOFM.PJMBNHJDAJN;
			break;
		case 3:
			kLBMEOMAFIA = OPKOMAMKOFM.EKOOGNGGEKK;
			jOCLPKEJGPM = OPKOMAMKOFM.JBPAPOGIEDA;
			break;
		case 4:
			kLBMEOMAFIA = OPKOMAMKOFM.APOIKLLIAOP;
			jOCLPKEJGPM = OPKOMAMKOFM.BBPJBHIFJMJ;
			break;
		}
		Dictionary<uint, uint> dictionary = kLBMEOMAFIA.EMMANJGGEMM();
		List<uint> list = dictionary.Keys.ToList();
		list.Sort();
		foreach (MJHJCPICCOD item in CPIDLOIOMLE)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < CPIDLOIOMLE.Count)
			{
				mJHJCPICCOD = CPIDLOIOMLE.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FLEOPMJPINI.GHHMGPGKEBD());
				CPIDLOIOMLE.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), (int)dictionary.get_Item(list.get_Item(i)), 0L);
			mJHJCPICCOD.FJMNGEOGJKF(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		}
		uint num = PKIGDFHAELL(jOCLPKEJGPM, OPKOMAMKOFM.BBPJBHIFJMJ);
		EGGFMCMCMOK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399555), num);
	}

	public uint PKIGDFHAELL(uint JOCLPKEJGPM, uint KJINGCOFNIN)
	{
		if (KJINGCOFNIN == 0)
		{
			return 0u;
		}
		return (uint)((ulong)((long)JOCLPKEJGPM * 100L + KJINGCOFNIN - 1) / (ulong)KJINGCOFNIN);
	}

	public void GNFEIHOJBLD(uint ALILHFIFOGH, uint AMBEGJFIDFJ, GEHFOOKPGAI EMEJOGDEFCE, uint EJEEJLNFKKO)
	{
		DLELFFAAAII = ALILHFIFOGH;
		IFGFJMIFFIN = AMBEGJFIDFJ;
		BPDAGJGEOKI = EMEJOGDEFCE;
		IBPCICEGHGO = EJEEJLNFKKO;
		NMLEDDFACCG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanReceive)
			{
				Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(7u, BPDAGJGEOKI.IHCHOJFOAAJ, new RepeatedField<uint> { IBPCICEGHGO }, (int errCode) =>
				{
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
			}
		});
		EPANEBMBGBO();
	}

	public void EPANEBMBGBO()
	{
		AJMOBGKHBCC = Singleton<DJPFBGFCPHG>.Instance.BJDMBGBFMMI(BPDAGJGEOKI.IHCHOJFOAAJ, IBPCICEGHGO);
		GMJGMENDLDL.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		BPANIINPJPH.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanNotReceive);
		DFAJENCEBJF.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Expired);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanReceive);
		EDKBGHAIHEI.KJKHOEOBEPE(JLDANEKNAAH: false);
		PLEOELFLJOO.KJKHOEOBEPE(JLDANEKNAAH: true);
		DJLBADDGGOL = LKPKEOCIFAI.CIMBCMFDEHI.GetDataById(IBPCICEGHGO);
		EGGFMCMCMOK.text = DJLBADDGGOL.BFMLOLHOLPC.EFBNCCHMFCE;
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(DJLBADDGGOL.KOIOGLNOFPH);
		MDPHBEDHNFI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		List<uint> list = DJLBADDGGOL.AGIAEBKPEIM.Keys.ToList();
		list.Sort();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		if (DJLBADDGGOL.IFPHLBGDADC != 0)
		{
			list.Insert(0, dataById.JPACBOKNIGJ);
			dictionary.Add(list.get_Item(0), (int)DJLBADDGGOL.IFPHLBGDADC);
		}
		foreach (KeyValuePair<uint, int> item in DJLBADDGGOL.AGIAEBKPEIM)
		{
			dictionary.Add(item.Key, item.Value);
		}
		foreach (MJHJCPICCOD item2 in CPIDLOIOMLE)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < CPIDLOIOMLE.Count)
			{
				mJHJCPICCOD = CPIDLOIOMLE.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FLEOPMJPINI.GHHMGPGKEBD());
				CPIDLOIOMLE.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), dictionary.get_Item(list.get_Item(i)), 0L);
			mJHJCPICCOD.FJMNGEOGJKF(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		}
		int num = 0;
		foreach (MGCOEPOPJGF item3 in DKCMGOPPPLO)
		{
			item3.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<uint> list2 = DJLBADDGGOL.CFPDINLKEEA.Keys.ToList();
		list2.Sort();
		for (int j = 0; j < list2.Count; j++)
		{
			num++;
			if (num <= 2)
			{
				MGCOEPOPJGF mGCOEPOPJGF;
				if (j < DKCMGOPPPLO.Count)
				{
					mGCOEPOPJGF = DKCMGOPPPLO.get_Item(j);
				}
				else
				{
					mGCOEPOPJGF = new MGCOEPOPJGF(PGKGGJBDDKI.GHHMGPGKEBD());
					DKCMGOPPPLO.Add(mGCOEPOPJGF);
				}
				mGCOEPOPJGF.AGHHMENBCAK(IDJOLHPECMD: true);
				mGCOEPOPJGF.PKBKGFGNFBL(list2.get_Item(j), DJLBADDGGOL.CFPDINLKEEA[list2.get_Item(j)], BOAPNOPEKNH: false, AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
			}
		}
		List<uint> list3 = DJLBADDGGOL.DOPGLHPEPPD.Keys.ToList();
		list3.Sort();
		for (int k = 0; k < list3.Count; k++)
		{
			num++;
			if (num <= 2)
			{
				MGCOEPOPJGF mGCOEPOPJGF2;
				if (k + num - 1 < DKCMGOPPPLO.Count)
				{
					mGCOEPOPJGF2 = DKCMGOPPPLO.get_Item(k + num - 1);
				}
				else
				{
					mGCOEPOPJGF2 = new MGCOEPOPJGF(PGKGGJBDDKI.GHHMGPGKEBD());
					DKCMGOPPPLO.Add(mGCOEPOPJGF2);
				}
				mGCOEPOPJGF2.AGHHMENBCAK(IDJOLHPECMD: true);
				mGCOEPOPJGF2.PKBKGFGNFBL(list3.get_Item(k), DJLBADDGGOL.DOPGLHPEPPD[list3.get_Item(k)], BOAPNOPEKNH: true, AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
			}
		}
	}

	public NPHDKEMIOIC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void FHJNCFLFECL(GameObject PJIBLJBPEAO)
	{
		if (AJMOBGKHBCC != DJPFBGFCPHG.HCLIOCKFDBN.CanReceive)
		{
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(1u, OPKOMAMKOFM.IHCHOJFOAAJ, new RepeatedField<uint> { (uint)(COACHGFPJNP + 1) }, (int errCode) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	public void LKNALMGHDAC(uint ALILHFIFOGH, uint AMBEGJFIDFJ, GEHFOOKPGAI EMEJOGDEFCE, uint EJEEJLNFKKO)
	{
		DLELFFAAAII = ALILHFIFOGH;
		IFGFJMIFFIN = AMBEGJFIDFJ;
		BPDAGJGEOKI = EMEJOGDEFCE;
		IBPCICEGHGO = EJEEJLNFKKO;
		NMLEDDFACCG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanReceive)
			{
				Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(6u, BPDAGJGEOKI.IHCHOJFOAAJ, new RepeatedField<uint> { IBPCICEGHGO }, (int errCode) =>
				{
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
			}
		});
		EJABONDGBMN();
	}

	public void EJABONDGBMN()
	{
		AJMOBGKHBCC = Singleton<DJPFBGFCPHG>.Instance.KPHHKHIKADK(BPDAGJGEOKI.IHCHOJFOAAJ, IBPCICEGHGO);
		GMJGMENDLDL.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		BPANIINPJPH.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanNotReceive);
		DFAJENCEBJF.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Expired);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanReceive);
		EDKBGHAIHEI.KJKHOEOBEPE(JLDANEKNAAH: true);
		PLEOELFLJOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		DJLBADDGGOL = LKPKEOCIFAI.CIMBCMFDEHI.GetDataById(IBPCICEGHGO);
		EGGFMCMCMOK.text = DJLBADDGGOL.BFMLOLHOLPC.EFBNCCHMFCE;
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(DJLBADDGGOL.KOIOGLNOFPH);
		MDPHBEDHNFI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		List<uint> list = DJLBADDGGOL.AGIAEBKPEIM.Keys.ToList();
		list.Sort();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		if (DJLBADDGGOL.IFPHLBGDADC != 0)
		{
			list.Insert(0, dataById.JPACBOKNIGJ);
			dictionary.Add(list.get_Item(0), (int)DJLBADDGGOL.IFPHLBGDADC);
		}
		foreach (KeyValuePair<uint, int> item in DJLBADDGGOL.AGIAEBKPEIM)
		{
			dictionary.Add(item.Key, item.Value);
		}
		foreach (MJHJCPICCOD item2 in CPIDLOIOMLE)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < CPIDLOIOMLE.Count)
			{
				mJHJCPICCOD = CPIDLOIOMLE.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FLEOPMJPINI.GHHMGPGKEBD());
				CPIDLOIOMLE.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), dictionary.get_Item(list.get_Item(i)), 0L);
			mJHJCPICCOD.FJMNGEOGJKF(AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		}
		int num = 0;
		foreach (MGCOEPOPJGF item3 in DKCMGOPPPLO)
		{
			item3.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<uint> list2 = DJLBADDGGOL.CFPDINLKEEA.Keys.ToList();
		list2.Sort();
		for (int j = 0; j < list2.Count; j++)
		{
			num++;
			if (num <= 2)
			{
				MGCOEPOPJGF mGCOEPOPJGF;
				if (j < DKCMGOPPPLO.Count)
				{
					mGCOEPOPJGF = DKCMGOPPPLO.get_Item(j);
				}
				else
				{
					mGCOEPOPJGF = new MGCOEPOPJGF(PGKGGJBDDKI.GHHMGPGKEBD());
					DKCMGOPPPLO.Add(mGCOEPOPJGF);
				}
				mGCOEPOPJGF.AGHHMENBCAK(IDJOLHPECMD: true);
				mGCOEPOPJGF.PKBKGFGNFBL(list2.get_Item(j), DJLBADDGGOL.CFPDINLKEEA[list2.get_Item(j)], BOAPNOPEKNH: false, AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
			}
		}
		List<uint> list3 = DJLBADDGGOL.DOPGLHPEPPD.Keys.ToList();
		list3.Sort();
		for (int k = 0; k < list3.Count; k++)
		{
			num++;
			if (num <= 2)
			{
				MGCOEPOPJGF mGCOEPOPJGF2;
				if (k + num - 1 < DKCMGOPPPLO.Count)
				{
					mGCOEPOPJGF2 = DKCMGOPPPLO.get_Item(k + num - 1);
				}
				else
				{
					mGCOEPOPJGF2 = new MGCOEPOPJGF(PGKGGJBDDKI.GHHMGPGKEBD());
					DKCMGOPPPLO.Add(mGCOEPOPJGF2);
				}
				mGCOEPOPJGF2.AGHHMENBCAK(IDJOLHPECMD: true);
				mGCOEPOPJGF2.PKBKGFGNFBL(list3.get_Item(k), DJLBADDGGOL.DOPGLHPEPPD[list3.get_Item(k)], BOAPNOPEKNH: true, AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
			}
		}
	}

	[CompilerGenerated]
	private void CKPHFKCAPFL(GameObject PJIBLJBPEAO)
	{
		if (AJMOBGKHBCC != DJPFBGFCPHG.HCLIOCKFDBN.CanReceive)
		{
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(7u, BPDAGJGEOKI.IHCHOJFOAAJ, new RepeatedField<uint> { IBPCICEGHGO }, (int errCode) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HKAEKHEMHIK(uint ALILHFIFOGH, uint AMBEGJFIDFJ, int JFDBEBMJNEE)
	{
		DLELFFAAAII = ALILHFIFOGH;
		IFGFJMIFFIN = AMBEGJFIDFJ;
		COACHGFPJNP = JFDBEBMJNEE;
		NMLEDDFACCG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (AJMOBGKHBCC == DJPFBGFCPHG.HCLIOCKFDBN.CanReceive)
			{
				Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(1u, OPKOMAMKOFM.IHCHOJFOAAJ, new RepeatedField<uint> { (uint)(COACHGFPJNP + 1) }, (int errCode) =>
				{
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
			}
		});
		BDIEKIJOEGB();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		FLEOPMJPINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem2");
		PLEOELFLJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpName");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EDKBGHAIHEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDeco");
		PGKGGJBDDKI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem1");
		DFAJENCEBJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Expired");
	}
}
