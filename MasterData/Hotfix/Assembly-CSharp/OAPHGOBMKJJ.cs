using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OAPHGOBMKJJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IONGDPIGPCF
	{
		public JDENBPILABA GGKBAGLDEPD;

		public IILCJCLDEJN JPEHDHPINMA;

		public int INAMGLMBJLK;

		public HNOIJIAPLAD HPOFMLPILJM;

		public Dictionary<int, uint> AIDFHAEOIJB;

		public Dictionary<int, uint> FLECCDCJFMO;

		public List<uint> OFJJPEFOPKH;

		public List<List<uint>> MDHEOLPNACC;

		public List<int> CNIDKLMHDFK;

		public IONGDPIGPCF()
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

	private enum OMOEHBLCCDM
	{
		GunList,
		Formation
	}

	private class MPGMMBFACKP
	{
		public List<List<long>> KFOMFFDNHCI = new List<List<long>>();

		public List<int> CEPJEJICJOE = new List<int>();

		public Dictionary<int, int> OJBBOONPEKK = new Dictionary<int, int>();
	}

	[CompilerGenerated]
	private sealed class HHBCLOJNDDN
	{
		public OAPHGOBMKJJ _003C_003E4__this;

		public NDHMMAOAIGH presetTeam;

		public int markTeamIndex;

		internal void EKLDLAOFIMP(object o)
		{
			_003C_003E4__this.NONMPHBEEHH(presetTeam, markTeamIndex);
		}

		public HHBCLOJNDDN()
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
	private sealed class KAEGHBNJKAG
	{
		public OAPHGOBMKJJ _003C_003E4__this;

		public long foundGunId;

		public int teamIndex;

		internal void LCOAFCAJAIP(object o)
		{
			_003C_003E4__this.MNCLFHKCBMD(foundGunId, teamIndex, _003C_003E4__this.KHAGDOLDBKF);
		}

		public KAEGHBNJKAG()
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

	public const uint PPIPHLLEODA = 5u;

	public const uint CBNNOKDCFHE = 6u;

	private IONGDPIGPCF JPCDKDEOKMG;

	private bool ALDCFOGJFEH;

	private int KHAGDOLDBKF;

	private int BCAAKIMPALF;

	private List<List<long>> OIDJMBHJCMP = new List<List<long>>();

	private List<int> OFOFKDAFCHA = new List<int>();

	private Dictionary<long, bool> ONJLGBFHMAD = new Dictionary<long, bool>();

	private Dictionary<int, DONJPKLKMJB> FBBGGLPEJBE = new Dictionary<int, DONJPKLKMJB>();

	private List<AGOFPLGPKPD> BFCDHIEPKNN = new List<AGOFPLGPKPD>();

	private OMOEHBLCCDM DONCGPOIDOO;

	private List<FKLGGCHBLKF> LJGGAAHAKAH = new List<FKLGGCHBLKF>();

	private Dictionary<int, int> AMIFEAIPGCI = new Dictionary<int, int>();

	private MPGMMBFACKP[] MDPPOLJKPLO = new MPGMMBFACKP[2];

	private bool OKCICEAHKEK;

	private bool JGCDPKDCKAJ;

	private ComScreenItemV2Gun JKIOEAEGBAP;

	private List<EOICOPLMKAL> BHDBKPANMFL = new List<EOICOPLMKAL>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button LKCDBAIEFKO;

	private Button IGFEIKOHBKA;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private VirtualListEx KFLFCDMFNNK;

	private RectTransform OBOEPKHJEBJ;

	private ScrollListChild BEBEPPMOMJE;

	private GFButton CNACKNNIFPA;

	private ScrollListChild NEEBIGHDEFI;

	private ScrollListChild CJKFCLJNFFN;

	private MonoScrollerFadeManager MCEALLBNHDJ;

	private RectTransform ODDKBFDKACC;

	private RectTransform IAGGCGGMOFE;

	private ScrollListChild PMCACAPKIJP;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform BMANMGFMGLE;

	private void MLJCNEADNFH()
	{
		bool nGADOECMJMP = DONCGPOIDOO == OMOEHBLCCDM.GunList;
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			if (FBBGGLPEJBE.TryGetValue(i, out var value))
			{
				value.ACIJHCGJHAJ(nGADOECMJMP);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IFKFMAKFBGJ()
	{
		BHDBKPANMFL.Clear();
		if (JKIOEAEGBAP.FNOOFEDENDP() is List<EOICOPLMKAL> collection)
		{
			BHDBKPANMFL.AddRange(collection);
		}
		if (JGCDPKDCKAJ && BHDBKPANMFL.Count > 0)
		{
			List<long> list = OIDJMBHJCMP.get_Item(0);
			List<EOICOPLMKAL> list2 = null;
			List<EOICOPLMKAL> list3 = null;
			for (int i = 0; i < BHDBKPANMFL.Count; i++)
			{
				if (list.Contains(BHDBKPANMFL.get_Item(i).IHCHOJFOAAJ))
				{
					(list3 ?? (list3 = new List<EOICOPLMKAL>())).Add(BHDBKPANMFL.get_Item(i));
				}
				else
				{
					(list2 ?? (list2 = new List<EOICOPLMKAL>())).Add(BHDBKPANMFL.get_Item(i));
				}
			}
			BHDBKPANMFL.Clear();
			if (list2 != null)
			{
				BHDBKPANMFL.AddRange(list2);
			}
			if (list3 != null)
			{
				BHDBKPANMFL.AddRange(list3);
			}
		}
		int count = BHDBKPANMFL.Count;
		KFLFCDMFNNK.NDHGHLJMJKB = count;
		KFLFCDMFNNK.OOBMAFNFHCM();
		MHNLDECCHMD();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.MHEEICBDOEE();
		}
		JKIOEAEGBAP = null;
		for (int i = 0; i < BFCDHIEPKNN.Count; i++)
		{
			BFCDHIEPKNN.get_Item(i).MHEEICBDOEE();
		}
		BFCDHIEPKNN.Clear();
		for (int j = 0; j < LJGGAAHAKAH.Count; j++)
		{
			LJGGAAHAKAH.get_Item(j).ENGADFKMDHK();
		}
		LJGGAAHAKAH.Clear();
		FAALMOIFKAC.PNIJEOPHBEE();
		if (OKCICEAHKEK)
		{
			BGFIPEIIELO(DONCGPOIDOO);
			KELFGJBMFDB();
		}
		MDPPOLJKPLO = new MPGMMBFACKP[2];
		OKCICEAHKEK = false;
		foreach (KeyValuePair<int, DONJPKLKMJB> item in FBBGGLPEJBE)
		{
			item.Value.MHEEICBDOEE();
		}
		FBBGGLPEJBE.Clear();
	}

	protected override void JGJOPCJFIDH()
	{
		AMPEMJFJIOK();
		KOEODCJFJFN();
	}

	private void NONMPHBEEHH(NDHMMAOAIGH MCMOABFFIMA, int KAIOJPHIOJM = -1)
	{
		int kHAGDOLDBKF = KHAGDOLDBKF;
		if (!HLLBECPMDCL(MCMOABFFIMA, kHAGDOLDBKF, KAIOJPHIOJM))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(310123));
			return;
		}
		if (KAIOJPHIOJM >= 0 && KAIOJPHIOJM < OIDJMBHJCMP.Count)
		{
			List<long> list = OIDJMBHJCMP.get_Item(KAIOJPHIOJM);
			for (int i = 0; i < list.Count; i++)
			{
				ONJLGBFHMAD.set_Item(list.get_Item(i), false);
			}
			list.Clear();
			if (KAIOJPHIOJM < OFOFKDAFCHA.Count)
			{
				OFOFKDAFCHA.set_Item(KAIOJPHIOJM, 0);
			}
			AMIFEAIPGCI.Remove(MCMOABFFIMA.JGHOMMNALCB);
		}
		List<long> list2 = OIDJMBHJCMP.get_Item(kHAGDOLDBKF);
		for (int j = 0; j < list2.Count; j++)
		{
			ONJLGBFHMAD.set_Item(list2.get_Item(j), false);
		}
		list2.Clear();
		uint num = NIANBOONIEK(kHAGDOLDBKF);
		int num2 = MCMOABFFIMA.HKBCLHLLPBK();
		for (int k = 0; k < num2; k++)
		{
			if (list2.Count >= num)
			{
				break;
			}
			JABKANNGELA jABKANNGELA = MCMOABFFIMA.POAEDOKBCBL(k);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0)
			{
				long num3 = jABKANNGELA.OMPKIALFHKL;
				if (!GNIFKBPONHL(num3, kHAGDOLDBKF) && !BKJMLEOOHPP(num3, list2))
				{
					list2.Add(num3);
					ONJLGBFHMAD.set_Item(num3, true);
				}
			}
		}
		if (kHAGDOLDBKF < OFOFKDAFCHA.Count)
		{
			OFOFKDAFCHA.set_Item(kHAGDOLDBKF, (int)MCMOABFFIMA.GKFKBKOLDIF);
		}
		List<int> list3 = null;
		foreach (KeyValuePair<int, int> item in AMIFEAIPGCI)
		{
			if (item.Value == kHAGDOLDBKF)
			{
				(list3 ?? (list3 = new List<int>())).Add(item.Key);
			}
		}
		if (list3 != null)
		{
			for (int l = 0; l < list3.Count; l++)
			{
				AMIFEAIPGCI.Remove(list3.get_Item(l));
			}
		}
		AMIFEAIPGCI.set_Item(MCMOABFFIMA.JGHOMMNALCB, kHAGDOLDBKF);
		ALDCFOGJFEH = true;
		IFKFMAKFBGJ();
		HNEJCFMCMNB();
		JBMDLGCGEMN();
		FIFJHLNELDH();
	}

	private bool GNIFKBPONHL(long GLMHFKJLMDP, int HGBKGKIJFCN, int OFDHHGKJBBN = -1)
	{
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			if (i != HGBKGKIJFCN && i != OFDHHGKJBBN && BKJMLEOOHPP(GLMHFKJLMDP, OIDJMBHJCMP.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void PEFEECLIDJG()
	{
		KFLFCDMFNNK.ABEOKLHACPO = IMEGMNLEKDE;
		KFLFCDMFNNK.PLPAJEHLGFB = IBKHNIKNMJB;
		IGFEIKOHBKA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			NIJCKENBIHJ();
		});
		OMBLGEKENFA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			KOEODCJFJFN();
		});
		EOEFCKDNDBN.HNHNMLLJGOI((GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
		LKCDBAIEFKO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MOBHNPGMCAM();
		});
	}

	private void HNEJCFMCMNB()
	{
		int bCAAKIMPALF = BCAAKIMPALF;
		IAGGCGGMOFE.KJKHOEOBEPE(bCAAKIMPALF > 1);
		BEBEPPMOMJE.IMOPKEPAJEB(bCAAKIMPALF, (int LMOJOLOLOCJ, Transform IIHMKDNGOAA) =>
		{
			if (!FBBGGLPEJBE.TryGetValue(LMOJOLOLOCJ, out var value))
			{
				value = new DONJPKLKMJB(IIHMKDNGOAA);
				FBBGGLPEJBE.set_Item(LMOJOLOLOCJ, value);
			}
			List<long> bNFFOMANKLH = OIDJMBHJCMP.get_Item(LMOJOLOLOCJ);
			value.IIOABMACGMK.SetAsLastSibling();
			value.PKBKGFGNFBL(this, LMOJOLOLOCJ, bNFFOMANKLH, LMOJOLOLOCJ == KHAGDOLDBKF, (int IGPMDCMDFFH) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (42 == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Read out of bounds.*/;
			}, (LMOJOLOLOCJ < OFOFKDAFCHA.Count) ? OFOFKDAFCHA.get_Item(LMOJOLOLOCJ) : 0);
		});
		JBMDLGCGEMN();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHNLDECCHMD();
	}

	public void PMKACOIDFOL(long GLMHFKJLMDP)
	{
		KAEGHBNJKAG CS_0024_003C_003E8__locals11 = new KAEGHBNJKAG();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.teamIndex = MMGLLPFEKHF(GLMHFKJLMDP, out CS_0024_003C_003E8__locals11.foundGunId);
		if (JGCDPKDCKAJ && CS_0024_003C_003E8__locals11.teamIndex == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390504));
			return;
		}
		if (CS_0024_003C_003E8__locals11.teamIndex == KHAGDOLDBKF)
		{
			HMCGKPIOKLA(CS_0024_003C_003E8__locals11.foundGunId, KHAGDOLDBKF);
			return;
		}
		List<long> list = OIDJMBHJCMP.get_Item(KHAGDOLDBKF);
		uint num = NIANBOONIEK(KHAGDOLDBKF);
		if (list.Count < num)
		{
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(108117).LDCKJACLBFO(CS_0024_003C_003E8__locals11.teamIndex + 1, KHAGDOLDBKF + 1);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eNone, (object o) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.MNCLFHKCBMD(CS_0024_003C_003E8__locals11.foundGunId, CS_0024_003C_003E8__locals11.teamIndex, CS_0024_003C_003E8__locals11._003C_003E4__this.KHAGDOLDBKF);
			});
		}
	}

	private void COADDBHHOBE(NDHMMAOAIGH MCMOABFFIMA, uint GLMHFKJLMDP)
	{
		if (MCMOABFFIMA == null || GLMHFKJLMDP == 0 || (JGCDPKDCKAJ && KHAGDOLDBKF == 0) || !AMIFEAIPGCI.TryGetValue(MCMOABFFIMA.JGHOMMNALCB, out var value) || value != KHAGDOLDBKF)
		{
			return;
		}
		List<long> list = OIDJMBHJCMP.get_Item(KHAGDOLDBKF);
		long num = GLMHFKJLMDP;
		if (list.Contains(num))
		{
			list.Remove(num);
			ONJLGBFHMAD.set_Item(num, false);
		}
		else
		{
			uint num2 = NIANBOONIEK(KHAGDOLDBKF);
			if (list.Count >= num2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(310121));
				return;
			}
			if (HCNMIPMAPOK(num))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(310122));
				return;
			}
			list.Add(num);
			ONJLGBFHMAD.set_Item(num, true);
		}
		ALDCFOGJFEH = true;
		IFKFMAKFBGJ();
		HNEJCFMCMNB();
		FIFJHLNELDH();
	}

	private void LBCCEJJHPBL()
	{
		if (OKCICEAHKEK)
		{
			BGFIPEIIELO(DONCGPOIDOO);
		}
		MPCNKJNKGOL();
		if (!OKCICEAHKEK)
		{
			KKODAMGOAEN();
			OKCICEAHKEK = true;
		}
		KFKNOBFANPC(DONCGPOIDOO);
		JKIOEAEGBAP.ELJBEGGFCNM(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
		CNACKNNIFPA.KJKHOEOBEPE(JLDANEKNAAH: false);
		IFKFMAKFBGJ();
		FIFJHLNELDH();
		HNEJCFMCMNB();
		MLJCNEADNFH();
		JBMDLGCGEMN();
	}

	private List<List<EOICOPLMKAL>> FLGHJLNNNPE(List<List<long>> AOOMDAPOHIG)
	{
		List<List<EOICOPLMKAL>> list = new List<List<EOICOPLMKAL>>();
		for (int i = 0; i < AOOMDAPOHIG.Count; i++)
		{
			List<long> list2 = AOOMDAPOHIG.get_Item(i);
			List<EOICOPLMKAL> list3 = new List<EOICOPLMKAL>();
			for (int j = 0; j < list2.Count; j++)
			{
				list3.Add(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(list2.get_Item(j)));
			}
			list.Add(list3);
		}
		return list;
	}

	private bool HCNMIPMAPOK(long GLMHFKJLMDP)
	{
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			if (BKJMLEOOHPP(GLMHFKJLMDP, OIDJMBHJCMP.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void NKMKAMAAGBN()
	{
		for (int i = 0; i < 2; i++)
		{
			BFCDHIEPKNN.Add(new AGOFPLGPKPD(PMCACAPKIJP.GHHMGPGKEBD(), new FADFLBJMJCN
			{
				JGHOMMNALCB = i,
				BPNKIHNBAED = JANJCJEIHJC,
				MOLMKCBPIAH = NHMLMIGCNKF((OMOEHBLCCDM)i)
			}));
		}
		JANJCJEIHJC((int)DONCGPOIDOO);
	}

	[CompilerGenerated]
	private void FGIANLKAMEA(int IGPMDCMDFFH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (42 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void FPGNKBNBIBM(int JFDBEBMJNEE)
	{
		if (!FBBGGLPEJBE.TryGetValue(JFDBEBMJNEE, out var value))
		{
			return;
		}
		value.PKBKGFGNFBL(this, JFDBEBMJNEE, OIDJMBHJCMP.get_Item(JFDBEBMJNEE), JFDBEBMJNEE == KHAGDOLDBKF, (int IGPMDCMDFFH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (42 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}, (JFDBEBMJNEE < OFOFKDAFCHA.Count) ? OFOFKDAFCHA.get_Item(JFDBEBMJNEE) : 0);
		value.FPMMHNBAKOM((JFDBEBMJNEE < OFOFKDAFCHA.Count) ? OFOFKDAFCHA.get_Item(JFDBEBMJNEE) : 0);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		EOICOPLMKAL eOICOPLMKAL = BHDBKPANMFL.get_Item(JFDBEBMJNEE);
		MFGDPCEMNDN mFGDPCEMNDN = FDMMKGKDJHI.DMLAAAJAFLL as MFGDPCEMNDN;
		long num = eOICOPLMKAL.IHCHOJFOAAJ;
		mFGDPCEMNDN.PKBKGFGNFBL(eOICOPLMKAL, (EOICOPLMKAL AODHMFGGAJN) =>
		{
			KOFFECAHBAF(AODHMFGGAJN);
		});
		mFGDPCEMNDN.KOIJIFPHLHP(LHAKAMMMCHM: false);
		if (!ONJLGBFHMAD.TryGetValue(num, out var value))
		{
			value = false;
		}
		mFGDPCEMNDN.FDCCAGAIPBJ(value);
		mFGDPCEMNDN.CIFANPMKBKP.FBNHMLBONHM();
		mFGDPCEMNDN.CIFANPMKBKP.HPPJOFJBADM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, null, PPMBNIEFEDN.Common_Triangle, value ? 710079 : 710078);
		mFGDPCEMNDN.ELFBCDHENMN(LHAKAMMMCHM: false);
		bool flag = JGCDPKDCKAJ && OIDJMBHJCMP.get_Item(0).Contains(num);
		mFGDPCEMNDN.OFHLJEKPPBE(flag, HOMJKCMHFCE.OEFJKLGKDEC(390504));
		mFGDPCEMNDN.PMIBPHFKOAG(!flag);
		List<long> list = OIDJMBHJCMP.get_Item(KHAGDOLDBKF);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list.get_Item(num2) == num)
			{
				mFGDPCEMNDN.ELFBCDHENMN(LHAKAMMMCHM: true);
				break;
			}
		}
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		bool flag = false;
		if (OKCICEAHKEK && JFDBEBMJNEE != (int)DONCGPOIDOO)
		{
			BGFIPEIIELO(DONCGPOIDOO);
			KFKNOBFANPC((OMOEHBLCCDM)JFDBEBMJNEE);
			flag = true;
		}
		DONCGPOIDOO = (OMOEHBLCCDM)JFDBEBMJNEE;
		for (int i = 0; i < BFCDHIEPKNN.Count; i++)
		{
			BFCDHIEPKNN.get_Item(i).LIFGEAPPCNK(i != JFDBEBMJNEE);
		}
		MHNLDECCHMD();
		MLJCNEADNFH();
		if (flag)
		{
			IFKFMAKFBGJ();
			HNEJCFMCMNB();
			JBMDLGCGEMN();
			FIFJHLNELDH();
		}
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void NIJCKENBIHJ()
	{
		int num = (JGCDPKDCKAJ ? 1 : 0);
		for (int i = num; i < OIDJMBHJCMP.Count; i++)
		{
			OIDJMBHJCMP.get_Item(i).Clear();
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam) && DONCGPOIDOO == OMOEHBLCCDM.GunList;
		for (int j = num; j < OFOFKDAFCHA.Count; j++)
		{
			OFOFKDAFCHA.set_Item(j, flag ? (j + 1) : 0);
		}
		foreach (KeyValuePair<int, DONJPKLKMJB> item in FBBGGLPEJBE)
		{
			if (!JGCDPKDCKAJ || item.Key != 0)
			{
				item.Value.CLBAKAEHAHF((item.Key < OFOFKDAFCHA.Count) ? OFOFKDAFCHA.get_Item(item.Key) : 0);
			}
		}
		if (num == 0)
		{
			AMIFEAIPGCI.Clear();
		}
		else
		{
			List<int> list = null;
			foreach (KeyValuePair<int, int> item2 in AMIFEAIPGCI)
			{
				if (item2.Value >= num)
				{
					(list ?? (list = new List<int>())).Add(item2.Key);
				}
			}
			if (list != null)
			{
				for (int k = 0; k < list.Count; k++)
				{
					AMIFEAIPGCI.Remove(list.get_Item(k));
				}
			}
		}
		ONJLGBFHMAD.Clear();
		for (int l = 0; l < OIDJMBHJCMP.Count; l++)
		{
			List<long> list2 = OIDJMBHJCMP.get_Item(l);
			for (int m = 0; m < list2.Count; m++)
			{
				ONJLGBFHMAD.set_Item(list2.get_Item(m), true);
			}
		}
		ALDCFOGJFEH = true;
		IFKFMAKFBGJ();
		PLCKMLKJFMK();
		FIFJHLNELDH();
	}

	[CompilerGenerated]
	private void HHNEHPCDKIG()
	{
		IFKFMAKFBGJ();
		PLCKMLKJFMK();
		MCEALLBNHDJ.DHDDIAKBKOB();
	}

	private bool KDLINCACEHE(NDHMMAOAIGH MCMOABFFIMA, long GLMHFKJLMDP)
	{
		int num = MCMOABFFIMA.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = MCMOABFFIMA.POAEDOKBCBL(i);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	private void OBIHFBEKHMM(MPGMMBFACKP MJCKAFAFJCH)
	{
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		if (eKLJLHLAIFM == null || MJCKAFAFJCH.KFOMFFDNHCI.Count < 2)
		{
			return;
		}
		List<long> bNFFOMANKLH = MJCKAFAFJCH.KFOMFFDNHCI.get_Item(0);
		List<int> list = null;
		foreach (KeyValuePair<int, int> item in MJCKAFAFJCH.OJBBOONPEKK)
		{
			if (item.Value == 0)
			{
				(list ?? (list = new List<int>())).Add(item.Key);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				MJCKAFAFJCH.OJBBOONPEKK.Remove(list.get_Item(i));
			}
		}
		int num = eKLJLHLAIFM.LNCEEEKAGBJ();
		for (int j = 0; j < num; j++)
		{
			NDHMMAOAIGH nDHMMAOAIGH = eKLJLHLAIFM.BFDCKDFPLCC(j);
			if (nDHMMAOAIGH != null && JDMLDOIPCCM(nDHMMAOAIGH, bNFFOMANKLH))
			{
				MJCKAFAFJCH.OJBBOONPEKK.set_Item(nDHMMAOAIGH.JGHOMMNALCB, 0);
				break;
			}
		}
		int num2 = -1;
		foreach (KeyValuePair<int, int> item2 in MJCKAFAFJCH.OJBBOONPEKK)
		{
			if (item2.Value == 1)
			{
				num2 = item2.Key;
				break;
			}
		}
		if (num2 < 0)
		{
			return;
		}
		NDHMMAOAIGH nDHMMAOAIGH2 = eKLJLHLAIFM.BFDCKDFPLCC(num2);
		if (nDHMMAOAIGH2 == null)
		{
			return;
		}
		List<long> list2 = MJCKAFAFJCH.KFOMFFDNHCI.get_Item(1);
		list2.Clear();
		uint num3 = NIANBOONIEK(1);
		int num4 = nDHMMAOAIGH2.HKBCLHLLPBK();
		bool flag = false;
		for (int k = 0; k < num4; k++)
		{
			if (list2.Count >= num3)
			{
				break;
			}
			JABKANNGELA jABKANNGELA = nDHMMAOAIGH2.POAEDOKBCBL(k);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0)
			{
				if (BKJMLEOOHPP(jABKANNGELA.OMPKIALFHKL, bNFFOMANKLH))
				{
					flag = true;
				}
				else
				{
					list2.Add(jABKANNGELA.OMPKIALFHKL);
				}
			}
		}
		if (flag)
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(310118));
		}
	}

	public EOICOPLMKAL KIILDJHNEPC(int HGBKGKIJFCN, long GLMHFKJLMDP)
	{
		if (DONCGPOIDOO == OMOEHBLCCDM.Formation && (!JGCDPKDCKAJ || HGBKGKIJFCN != 0))
		{
			foreach (KeyValuePair<int, int> item in AMIFEAIPGCI)
			{
				if (item.Value == HGBKGKIJFCN && DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(item.Key, out var GBBGJIHLGHK))
				{
					JABKANNGELA jABKANNGELA = GBBGJIHLGHK.DEHPDKDDMCN((uint)GLMHFKJLMDP);
					if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0)
					{
						return EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
					}
				}
			}
		}
		return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
	}

	[CompilerGenerated]
	private void LMFOCCABDNA(GameObject PJIBLJBPEAO)
	{
		KOEODCJFJFN();
	}

	private void KOEODCJFJFN()
	{
		ACGENCJKGPO aCGENCJKGPO = new ACGENCJKGPO(JPCDKDEOKMG.GGKBAGLDEPD, JPCDKDEOKMG.HPOFMLPILJM, JPCDKDEOKMG.JPEHDHPINMA, JPCDKDEOKMG.INAMGLMBJLK);
		aCGENCJKGPO.AIDFHAEOIJB = JPCDKDEOKMG.AIDFHAEOIJB;
		aCGENCJKGPO.FLECCDCJFMO = JPCDKDEOKMG.FLECCDCJFMO;
		if (JPCDKDEOKMG.MDHEOLPNACC != null)
		{
			aCGENCJKGPO.BLKFJPCJEMJ = JPCDKDEOKMG.MDHEOLPNACC;
		}
		if (JPCDKDEOKMG.CNIDKLMHDFK != null)
		{
			aCGENCJKGPO.GKFGNLDMGMD = JPCDKDEOKMG.CNIDKLMHDFK;
		}
		if (JPCDKDEOKMG.OFJJPEFOPKH != null)
		{
			aCGENCJKGPO.OFJJPEFOPKH = JPCDKDEOKMG.OFJJPEFOPKH;
		}
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteSeasonInfoDialog, aCGENCJKGPO);
	}

	private void KELFGJBMFDB()
	{
		MPGMMBFACKP mPGMMBFACKP = MDPPOLJKPLO[0];
		NKLBABKMABP.AEMAHBMLKIP(JPCDKDEOKMG.GGKBAGLDEPD.PHFCPKNENHD, JPCDKDEOKMG.JPEHDHPINMA.ADOJIOMJMAD, FLGHJLNNNPE(mPGMMBFACKP.KFOMFFDNHCI), mPGMMBFACKP.CEPJEJICJOE);
	}

	public uint NIANBOONIEK(int HGBKGKIJFCN)
	{
		uint num = ((HGBKGKIJFCN <= 0) ? JPCDKDEOKMG.JPEHDHPINMA.FGFDEEDIBAO : JPCDKDEOKMG.JPEHDHPINMA.DBDMHNGGMGH);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		if (dataById == null)
		{
			return 5u;
		}
		HHJMIOFNAOC hHJMIOFNAOC = HOMJKCMHFCE.JPIBJONFMDH(dataById.DABMILPHGHA);
		if (hHJMIOFNAOC == null || hHJMIOFNAOC.BMHPKCIODBM == 0)
		{
			return 5u;
		}
		return hHJMIOFNAOC.BMHPKCIODBM;
	}

	private int MMGLLPFEKHF(long GLMHFKJLMDP, out long EGCFPIEGLGH)
	{
		EGCFPIEGLGH = 0L;
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP((uint)GLMHFKJLMDP);
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			List<long> list2 = OIDJMBHJCMP.get_Item(i);
			for (int j = 0; j < list2.Count; j++)
			{
				foreach (uint item in list)
				{
					if (list2.get_Item(j) == item)
					{
						EGCFPIEGLGH = item;
						return i;
					}
				}
			}
		}
		return 0;
	}

	private void BGFIPEIIELO(OMOEHBLCCDM GGFKMNJJDLE)
	{
		MPGMMBFACKP mPGMMBFACKP = MDPPOLJKPLO[(int)GGFKMNJJDLE];
		mPGMMBFACKP.KFOMFFDNHCI.Clear();
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			mPGMMBFACKP.KFOMFFDNHCI.Add(new List<long>(OIDJMBHJCMP.get_Item(i)));
		}
		mPGMMBFACKP.CEPJEJICJOE.Clear();
		mPGMMBFACKP.CEPJEJICJOE.AddRange(OFOFKDAFCHA);
		mPGMMBFACKP.OJBBOONPEKK.Clear();
		foreach (KeyValuePair<int, int> item in AMIFEAIPGCI)
		{
			mPGMMBFACKP.OJBBOONPEKK.set_Item(item.Key, item.Value);
		}
	}

	private bool JLLMIEINAPO(long GLMHFKJLMDP)
	{
		foreach (uint item in Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP((uint)GLMHFKJLMDP))
		{
			if (ONJLGBFHMAD.TryGetValue(item, out var value) & value)
			{
				return true;
			}
		}
		return false;
	}

	private void KLCEIJNCGIN()
	{
		if (!(JKIOEAEGBAP != null))
		{
			List<EOICOPLMKAL> jPFCMHEDDEJ = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
			JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.EMGIGOAJONI(CJKFCLJNFFN.gameObject, jPFCMHEDDEJ, () =>
			{
				IFKFMAKFBGJ();
				PLCKMLKJFMK();
				MCEALLBNHDJ.DHDDIAKBKOB();
			}, null, MJFOEKIIKNI: true);
			JKIOEAEGBAP.JGOOHIABBHB(1);
			JKIOEAEGBAP.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void GLGEFLFHKNF(GameObject PJIBLJBPEAO)
	{
		MOBHNPGMCAM();
	}

	private void MHNLDECCHMD()
	{
		bool flag = DONCGPOIDOO == OMOEHBLCCDM.GunList;
		bool flag2 = BHDBKPANMFL.Count > 0;
		KFLFCDMFNNK.KJKHOEOBEPE(flag & flag2);
		OBOEPKHJEBJ.KJKHOEOBEPE(flag && !flag2);
		CJKFCLJNFFN.KJKHOEOBEPE(flag);
		BMANMGFMGLE.KJKHOEOBEPE(!flag);
	}

	private void MNCLFHKCBMD(long GLMHFKJLMDP, int NJLOCCOGBOD, int JIOHMHJDHMH)
	{
		uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK((uint)GLMHFKJLMDP);
		HMCGKPIOKLA(GLMHFKJLMDP, NJLOCCOGBOD, MKNFNMIPLAL: true);
		KGOKNDJHPKK(num, JIOHMHJDHMH, MKNFNMIPLAL: true);
		IFKFMAKFBGJ();
		FPGNKBNBIBM(NJLOCCOGBOD);
		FPGNKBNBIBM(JIOHMHJDHMH);
	}

	[CompilerGenerated]
	private void CKGKFFHNFOF(EOICOPLMKAL AODHMFGGAJN)
	{
		KOFFECAHBAF(AODHMFGGAJN);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		IGFEIKOHBKA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Clear");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KFLFCDMFNNK = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualist");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		BEBEPPMOMJE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_TeamList");
		CNACKNNIFPA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_EnemyInfo");
		NEEBIGHDEFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Gun");
		CJKFCLJNFFN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ScreenList");
		MCEALLBNHDJ = EBPOFLJGDIC.GMBACJEEACH<MonoScrollerFadeManager>("mScrollFade_Team");
		ODDKBFDKACC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select_PS");
		IAGGCGGMOFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIconGroup_PS");
		PMCACAPKIJP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabBtn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BMANMGFMGLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FormationList");
	}

	private void FIJKKNPABOF(MPGMMBFACKP MJCKAFAFJCH)
	{
		if (JPCDKDEOKMG.OFJJPEFOPKH == null)
		{
			return;
		}
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		if (eKLJLHLAIFM == null)
		{
			return;
		}
		int num = eKLJLHLAIFM.LNCEEEKAGBJ();
		for (int i = 0; i < JPCDKDEOKMG.OFJJPEFOPKH.Count && i < OIDJMBHJCMP.Count; i++)
		{
			uint num2 = JPCDKDEOKMG.OFJJPEFOPKH.get_Item(i);
			if (num2 == 0)
			{
				continue;
			}
			for (int j = 0; j < num; j++)
			{
				NDHMMAOAIGH nDHMMAOAIGH = eKLJLHLAIFM.BFDCKDFPLCC(j);
				if (nDHMMAOAIGH != null && nDHMMAOAIGH.BJHIGAPDGBP == num2)
				{
					MJCKAFAFJCH.OJBBOONPEKK.set_Item(nDHMMAOAIGH.JGHOMMNALCB, i);
					break;
				}
			}
		}
	}

	private void HMCGKPIOKLA(long GLMHFKJLMDP, int NJLOCCOGBOD, bool MKNFNMIPLAL = false)
	{
		List<long> list = OIDJMBHJCMP.get_Item(NJLOCCOGBOD);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == GLMHFKJLMDP)
			{
				list.RemoveAt(i);
				break;
			}
		}
		ALDCFOGJFEH = true;
		ONJLGBFHMAD.set_Item(GLMHFKJLMDP, false);
		if (!MKNFNMIPLAL)
		{
			IFKFMAKFBGJ();
			FPGNKBNBIBM(NJLOCCOGBOD);
		}
	}

	private bool JDMLDOIPCCM(NDHMMAOAIGH MCMOABFFIMA, List<long> BNFFOMANKLH)
	{
		int num = MCMOABFFIMA.HKBCLHLLPBK();
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = MCMOABFFIMA.POAEDOKBCBL(i);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0)
			{
				num2++;
			}
		}
		if (num2 != BNFFOMANKLH.Count)
		{
			return false;
		}
		for (int j = 0; j < BNFFOMANKLH.Count; j++)
		{
			if (!KDLINCACEHE(MCMOABFFIMA, BNFFOMANKLH.get_Item(j)))
			{
				return false;
			}
		}
		return true;
	}

	private void IBOFGJLDBBM()
	{
		HNOIJIAPLAD pLIAKPIMEOB = JPCDKDEOKMG.HPOFMLPILJM;
		if (JGCDPKDCKAJ && JPCDKDEOKMG.JPEHDHPINMA.DBDMHNGGMGH != 0 && JPCDKDEOKMG.HPOFMLPILJM.IHCHOJFOAAJ != JPCDKDEOKMG.JPEHDHPINMA.DBDMHNGGMGH)
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.JPEHDHPINMA.DBDMHNGGMGH);
			if (dataById != null)
			{
				pLIAKPIMEOB = dataById;
			}
		}
		List<List<uint>> list = new List<List<uint>>();
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			List<uint> list2 = new List<uint>();
			List<long> list3 = OIDJMBHJCMP.get_Item(i);
			for (int j = 0; j < list3.Count; j++)
			{
				list2.Add((uint)list3.get_Item(j));
			}
			list.Add(list2);
		}
		List<uint> list4 = new List<uint>();
		for (int k = 0; k < OIDJMBHJCMP.Count; k++)
		{
			uint item = 0u;
			foreach (KeyValuePair<int, int> item2 in AMIFEAIPGCI)
			{
				if (item2.Value == k && DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(item2.Key, out var GBBGJIHLGHK))
				{
					item = GBBGJIHLGHK.BJHIGAPDGBP;
					break;
				}
			}
			list4.Add(item);
		}
		NKLBABKMABP.PDNHDPKADLI(JPCDKDEOKMG.AIDFHAEOIJB, pLIAKPIMEOB, JPCDKDEOKMG.GGKBAGLDEPD.PHFCPKNENHD, JPCDKDEOKMG.INAMGLMBJLK, JPCDKDEOKMG.JPEHDHPINMA, JPCDKDEOKMG.FLECCDCJFMO, OFOFKDAFCHA, list, KENDHBLOKBB: false, list4);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KOFFECAHBAF(EOICOPLMKAL KHPNDKKKENF)
	{
		if (JLLMIEINAPO(KHPNDKKKENF.IHCHOJFOAAJ))
		{
			PMKACOIDFOL(KHPNDKKKENF.IHCHOJFOAAJ);
		}
		else
		{
			KGOKNDJHPKK(KHPNDKKKENF.IHCHOJFOAAJ, KHAGDOLDBKF);
		}
	}

	private bool HLLBECPMDCL(NDHMMAOAIGH MCMOABFFIMA, int HGBKGKIJFCN, int OFDHHGKJBBN = -1)
	{
		int num = MCMOABFFIMA.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = MCMOABFFIMA.POAEDOKBCBL(i);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0 && !GNIFKBPONHL(jABKANNGELA.OMPKIALFHKL, HGBKGKIJFCN, OFDHHGKJBBN))
			{
				return true;
			}
		}
		return false;
	}

	private void KFKNOBFANPC(OMOEHBLCCDM GGFKMNJJDLE)
	{
		MPGMMBFACKP mPGMMBFACKP = MDPPOLJKPLO[(int)GGFKMNJJDLE];
		OIDJMBHJCMP.Clear();
		for (int i = 0; i < mPGMMBFACKP.KFOMFFDNHCI.Count; i++)
		{
			OIDJMBHJCMP.Add(new List<long>(mPGMMBFACKP.KFOMFFDNHCI.get_Item(i)));
		}
		OFOFKDAFCHA.Clear();
		OFOFKDAFCHA.AddRange(mPGMMBFACKP.CEPJEJICJOE);
		AMIFEAIPGCI.Clear();
		foreach (KeyValuePair<int, int> item in mPGMMBFACKP.OJBBOONPEKK)
		{
			AMIFEAIPGCI.set_Item(item.Key, item.Value);
		}
		ONJLGBFHMAD.Clear();
		for (int j = 0; j < OIDJMBHJCMP.Count; j++)
		{
			List<long> list = OIDJMBHJCMP.get_Item(j);
			for (int k = 0; k < list.Count; k++)
			{
				ONJLGBFHMAD.set_Item(list.get_Item(k), true);
			}
		}
	}

	[CompilerGenerated]
	private void FIENMMAGOFJ(GameObject PJIBLJBPEAO)
	{
		NIJCKENBIHJ();
	}

	[CompilerGenerated]
	private void JANGPFDBCAI(int IGPMDCMDFFH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (42 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public OAPHGOBMKJJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void OEGCGCAMCIK(int IGPMDCMDFFH)
	{
		int kHAGDOLDBKF = KHAGDOLDBKF;
		KHAGDOLDBKF = IGPMDCMDFFH;
		if (FBBGGLPEJBE.TryGetValue(kHAGDOLDBKF, out var value))
		{
			value.FDCCAGAIPBJ(GFDABLKFBKG: false);
		}
		if (FBBGGLPEJBE.TryGetValue(KHAGDOLDBKF, out var value2))
		{
			value2.FDCCAGAIPBJ(GFDABLKFBKG: true);
		}
		IFKFMAKFBGJ();
		if (DONCGPOIDOO == OMOEHBLCCDM.Formation)
		{
			FIFJHLNELDH();
		}
	}

	private void KKODAMGOAEN()
	{
		for (int i = 0; i < MDPPOLJKPLO.Length; i++)
		{
			MDPPOLJKPLO[i] = new MPGMMBFACKP();
		}
		BGFIPEIIELO(OMOEHBLCCDM.GunList);
		MPGMMBFACKP mPGMMBFACKP = MDPPOLJKPLO[1];
		for (int j = 0; j < OIDJMBHJCMP.Count; j++)
		{
			mPGMMBFACKP.KFOMFFDNHCI.Add(new List<long>());
			mPGMMBFACKP.CEPJEJICJOE.Add(0);
		}
		if (JPCDKDEOKMG.MDHEOLPNACC != null && JPCDKDEOKMG.MDHEOLPNACC.Count > 0)
		{
			mPGMMBFACKP.KFOMFFDNHCI.Clear();
			mPGMMBFACKP.CEPJEJICJOE.Clear();
			for (int k = 0; k < OIDJMBHJCMP.Count; k++)
			{
				List<long> list = new List<long>();
				if (k < JPCDKDEOKMG.MDHEOLPNACC.Count && JPCDKDEOKMG.MDHEOLPNACC.get_Item(k) != null)
				{
					for (int l = 0; l < JPCDKDEOKMG.MDHEOLPNACC.get_Item(k).Count; l++)
					{
						list.Add(JPCDKDEOKMG.MDHEOLPNACC.get_Item(k).get_Item(l));
					}
				}
				mPGMMBFACKP.KFOMFFDNHCI.Add(list);
				mPGMMBFACKP.CEPJEJICJOE.Add(0);
			}
			FIJKKNPABOF(mPGMMBFACKP);
			OBIHFBEKHMM(mPGMMBFACKP);
			JCPDJOGNBAA(mPGMMBFACKP);
			if (JPCDKDEOKMG.CNIDKLMHDFK != null)
			{
				for (int m = 0; m < mPGMMBFACKP.CEPJEJICJOE.Count && m < JPCDKDEOKMG.CNIDKLMHDFK.Count; m++)
				{
					if (mPGMMBFACKP.CEPJEJICJOE.get_Item(m) == 0 && mPGMMBFACKP.KFOMFFDNHCI.get_Item(m).Count > 0 && JPCDKDEOKMG.CNIDKLMHDFK.get_Item(m) > 0)
					{
						mPGMMBFACKP.CEPJEJICJOE.set_Item(m, JPCDKDEOKMG.CNIDKLMHDFK.get_Item(m));
					}
				}
			}
			MPGMMBFACKP mPGMMBFACKP2 = MDPPOLJKPLO[0];
			if (mPGMMBFACKP2.KFOMFFDNHCI.Count > 0 && mPGMMBFACKP.KFOMFFDNHCI.Count > 0)
			{
				mPGMMBFACKP2.KFOMFFDNHCI.set_Item(0, new List<long>(mPGMMBFACKP.KFOMFFDNHCI.get_Item(0)));
				mPGMMBFACKP2.CEPJEJICJOE.set_Item(0, mPGMMBFACKP.CEPJEJICJOE.get_Item(0));
			}
			for (int n = 1; n < mPGMMBFACKP2.KFOMFFDNHCI.Count; n++)
			{
				if (n < JPCDKDEOKMG.MDHEOLPNACC.Count && JPCDKDEOKMG.MDHEOLPNACC.get_Item(n) != null)
				{
					List<long> list2 = new List<long>();
					for (int num = 0; num < JPCDKDEOKMG.MDHEOLPNACC.get_Item(n).Count; num++)
					{
						list2.Add(JPCDKDEOKMG.MDHEOLPNACC.get_Item(n).get_Item(num));
					}
					mPGMMBFACKP2.KFOMFFDNHCI.set_Item(n, list2);
				}
				if (JPCDKDEOKMG.CNIDKLMHDFK != null && n < JPCDKDEOKMG.CNIDKLMHDFK.Count)
				{
					mPGMMBFACKP2.CEPJEJICJOE.set_Item(n, JPCDKDEOKMG.CNIDKLMHDFK.get_Item(n));
				}
			}
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam);
		MPGMMBFACKP mPGMMBFACKP3 = MDPPOLJKPLO[0];
		for (int num2 = 0; num2 < mPGMMBFACKP3.CEPJEJICJOE.Count; num2++)
		{
			if (((mPGMMBFACKP3.CEPJEJICJOE.get_Item(num2) == 0) & flag) && (!JGCDPKDCKAJ || num2 != 0))
			{
				mPGMMBFACKP3.CEPJEJICJOE.set_Item(num2, num2 + 1);
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LBCCEJJHPBL();
	}

	private bool IGIFDFNGNJL(NDHMMAOAIGH MCMOABFFIMA)
	{
		if (!JGCDPKDCKAJ)
		{
			return false;
		}
		List<long> list = OIDJMBHJCMP.get_Item(0);
		if (list.Count == 0)
		{
			return false;
		}
		int num = MCMOABFFIMA.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = MCMOABFFIMA.POAEDOKBCBL(i);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0 && list.Contains(jABKANNGELA.OMPKIALFHKL))
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void JCBABDODPFA(int LMOJOLOLOCJ, Transform IIHMKDNGOAA)
	{
		if (!FBBGGLPEJBE.TryGetValue(LMOJOLOLOCJ, out var value))
		{
			value = new DONJPKLKMJB(IIHMKDNGOAA);
			FBBGGLPEJBE.set_Item(LMOJOLOLOCJ, value);
		}
		List<long> bNFFOMANKLH = OIDJMBHJCMP.get_Item(LMOJOLOLOCJ);
		value.IIOABMACGMK.SetAsLastSibling();
		value.PKBKGFGNFBL(this, LMOJOLOLOCJ, bNFFOMANKLH, LMOJOLOLOCJ == KHAGDOLDBKF, (int IGPMDCMDFFH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (42 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}, (LMOJOLOLOCJ < OFOFKDAFCHA.Count) ? OFOFKDAFCHA.get_Item(LMOJOLOLOCJ) : 0);
	}

	private void MPCNKJNKGOL()
	{
		BCAAKIMPALF = 2;
		List<List<EOICOPLMKAL>> list = NKLBABKMABP.ACIGKHENKMF(JPCDKDEOKMG.GGKBAGLDEPD.PHFCPKNENHD, JPCDKDEOKMG.JPEHDHPINMA.ADOJIOMJMAD, OFOFKDAFCHA);
		int num = list?.Count ?? 0;
		OIDJMBHJCMP.Clear();
		ONJLGBFHMAD.Clear();
		for (int i = 0; i < BCAAKIMPALF; i++)
		{
			List<long> list2 = new List<long>();
			if (i < num)
			{
				List<EOICOPLMKAL> list3 = list.get_Item(i);
				if (list3 != null)
				{
					for (int j = 0; j < list3.Count; j++)
					{
						long num2 = list3.get_Item(j).BJHIGAPDGBP;
						ONJLGBFHMAD.set_Item(num2, true);
						list2.Add(num2);
					}
				}
			}
			OIDJMBHJCMP.Add(list2);
		}
		for (int k = OFOFKDAFCHA.Count; k < BCAAKIMPALF; k++)
		{
			OFOFKDAFCHA.Add(0);
		}
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		MFGDPCEMNDN mFGDPCEMNDN = new MFGDPCEMNDN(NEEBIGHDEFI.GHHMGPGKEBD());
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = mFGDPCEMNDN.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = mFGDPCEMNDN
		};
	}

	private void KGOKNDJHPKK(long GLMHFKJLMDP, int JIOHMHJDHMH, bool MKNFNMIPLAL = false)
	{
		List<long> list = OIDJMBHJCMP.get_Item(JIOHMHJDHMH);
		uint num = NIANBOONIEK(JIOHMHJDHMH);
		if (list.Count >= num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(108149).LDCKJACLBFO(JIOHMHJDHMH + 1));
			return;
		}
		ALDCFOGJFEH = true;
		list.Add(GLMHFKJLMDP);
		ONJLGBFHMAD.set_Item(GLMHFKJLMDP, true);
		if (!MKNFNMIPLAL)
		{
			IFKFMAKFBGJ();
			FPGNKBNBIBM(JIOHMHJDHMH);
		}
	}

	private void PLCKMLKJFMK()
	{
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			FPGNKBNBIBM(i);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPCDKDEOKMG = MMCIMBBDCPD.CEGOMBCLFEM as IONGDPIGPCF;
		ALDCFOGJFEH = false;
		KHAGDOLDBKF = 0;
		JGCDPKDCKAJ = JPCDKDEOKMG.MDHEOLPNACC != null && JPCDKDEOKMG.MDHEOLPNACC.Count > 0;
		if (JGCDPKDCKAJ)
		{
			KHAGDOLDBKF = 1;
		}
		if (JPCDKDEOKMG.OFJJPEFOPKH != null && JPCDKDEOKMG.OFJJPEFOPKH.Count > 0 && JPCDKDEOKMG.OFJJPEFOPKH.get_Item(0) != 0)
		{
			DONCGPOIDOO = OMOEHBLCCDM.Formation;
		}
		PEFEECLIDJG();
		NKMKAMAAGBN();
		KLCEIJNCGIN();
		LBCCEJJHPBL();
		if (JGCDPKDCKAJ && FBBGGLPEJBE.TryGetValue(0, out var value))
		{
			value.EAIAHLAFHKN(LFAFCNAEHPO: true);
		}
	}

	[CompilerGenerated]
	private void MKOPCCAMPNA(object BPHHALPPCME)
	{
		IBOFGJLDBBM();
	}

	private void JBMDLGCGEMN()
	{
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			if (FBBGGLPEJBE.TryGetValue(i, out var value))
			{
				value.FPMMHNBAKOM((i < OFOFKDAFCHA.Count) ? OFOFKDAFCHA.get_Item(i) : 0);
			}
		}
	}

	private void OGCHPFBBMAP(NDHMMAOAIGH MCMOABFFIMA)
	{
		HHBCLOJNDDN CS_0024_003C_003E8__locals13 = new HHBCLOJNDDN();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.presetTeam = MCMOABFFIMA;
		if (CS_0024_003C_003E8__locals13.presetTeam == null || (JGCDPKDCKAJ && KHAGDOLDBKF == 0))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals13.presetTeam.LDANMBHJFMP())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(310123));
		}
		else if (AMIFEAIPGCI.TryGetValue(CS_0024_003C_003E8__locals13.presetTeam.JGHOMMNALCB, out CS_0024_003C_003E8__locals13.markTeamIndex) && CS_0024_003C_003E8__locals13.markTeamIndex != KHAGDOLDBKF)
		{
			if (JGCDPKDCKAJ && CS_0024_003C_003E8__locals13.markTeamIndex == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(310123));
				return;
			}
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(310116).LDCKJACLBFO((CS_0024_003C_003E8__locals13.markTeamIndex + 1).ToString("00"), (KHAGDOLDBKF + 1).ToString("00"));
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eNone, (object o) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.NONMPHBEEHH(CS_0024_003C_003E8__locals13.presetTeam, CS_0024_003C_003E8__locals13.markTeamIndex);
			});
		}
		else
		{
			NONMPHBEEHH(CS_0024_003C_003E8__locals13.presetTeam);
		}
	}

	private string NHMLMIGCNKF(OMOEHBLCCDM GGFKMNJJDLE)
	{
		if (GGFKMNJJDLE != OMOEHBLCCDM.Formation)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(900006);
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(620058);
	}

	private bool BKJMLEOOHPP(long GLMHFKJLMDP, List<long> BNFFOMANKLH)
	{
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP((uint)GLMHFKJLMDP);
		for (int i = 0; i < BNFFOMANKLH.Count; i++)
		{
			foreach (uint item in list)
			{
				if (BNFFOMANKLH.get_Item(i) == item)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void GEHFAGPPPBE(int HGBKGKIJFCN, int EOJEPMCEHJF)
	{
		if (HGBKGKIJFCN >= 0 && HGBKGKIJFCN < OFOFKDAFCHA.Count && OFOFKDAFCHA.get_Item(HGBKGKIJFCN) != EOJEPMCEHJF)
		{
			OFOFKDAFCHA.set_Item(HGBKGKIJFCN, EOJEPMCEHJF);
		}
	}

	private void JCPDJOGNBAA(MPGMMBFACKP MJCKAFAFJCH)
	{
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		for (int i = 0; i < MJCKAFAFJCH.CEPJEJICJOE.Count; i++)
		{
			int value = 0;
			if (eKLJLHLAIFM != null)
			{
				foreach (KeyValuePair<int, int> item in MJCKAFAFJCH.OJBBOONPEKK)
				{
					if (item.Value == i)
					{
						NDHMMAOAIGH nDHMMAOAIGH = eKLJLHLAIFM.BFDCKDFPLCC(item.Key);
						if (nDHMMAOAIGH != null)
						{
							value = (int)nDHMMAOAIGH.GKFKBKOLDIF;
						}
						break;
					}
				}
			}
			MJCKAFAFJCH.CEPJEJICJOE.set_Item(i, value);
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		LBCCEJJHPBL();
	}

	private void FIFJHLNELDH()
	{
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		if (eKLJLHLAIFM == null)
		{
			return;
		}
		int num = eKLJLHLAIFM.LNCEEEKAGBJ();
		List<NDHMMAOAIGH> list = new List<NDHMMAOAIGH>();
		List<NDHMMAOAIGH> list2 = null;
		for (int i = 0; i < num; i++)
		{
			NDHMMAOAIGH nDHMMAOAIGH = eKLJLHLAIFM.BFDCKDFPLCC(i);
			if (nDHMMAOAIGH != null)
			{
				if (IGIFDFNGNJL(nDHMMAOAIGH))
				{
					(list2 ?? (list2 = new List<NDHMMAOAIGH>())).Add(nDHMMAOAIGH);
				}
				else
				{
					list.Add(nDHMMAOAIGH);
				}
			}
		}
		if (list2 != null)
		{
			list.AddRange(list2);
		}
		HashSet<long> hashSet = new HashSet<long>();
		for (int j = 0; j < OIDJMBHJCMP.Count; j++)
		{
			List<long> list3 = OIDJMBHJCMP.get_Item(j);
			for (int k = 0; k < list3.Count; k++)
			{
				List<uint> list4 = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP((uint)list3.get_Item(k));
				for (int l = 0; l < list4.Count; l++)
				{
					hashSet.Add(list4.get_Item(l));
				}
			}
		}
		HashSet<long> hashSet2 = new HashSet<long>();
		if (JGCDPKDCKAJ)
		{
			List<long> list5 = OIDJMBHJCMP.get_Item(0);
			for (int m = 0; m < list5.Count; m++)
			{
				List<uint> list6 = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP((uint)list5.get_Item(m));
				for (int n = 0; n < list6.Count; n++)
				{
					hashSet2.Add(list6.get_Item(n));
				}
			}
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			NDHMMAOAIGH nDHMMAOAIGH2 = list.get_Item(num2);
			if (num2 >= LJGGAAHAKAH.Count)
			{
				FKLGGCHBLKF fKLGGCHBLKF = new FKLGGCHBLKF(FAALMOIFKAC.JBJILGPFMHJ());
				fKLGGCHBLKF.JGAHHOKJHJJ(OGCHPFBBMAP);
				fKLGGCHBLKF.JFOOMDJNDKI(COADDBHHOBE);
				LJGGAAHAKAH.Add(fKLGGCHBLKF);
			}
			LJGGAAHAKAH.get_Item(num2).PKBKGFGNFBL(nDHMMAOAIGH2);
			LJGGAAHAKAH.get_Item(num2).OOBMAFNFHCM();
			LJGGAAHAKAH.get_Item(num2).DJNAAPLBGFE(AMIFEAIPGCI.TryGetValue(nDHMMAOAIGH2.JGHOMMNALCB, out var value) ? value : (-1));
			bool flag = AMIFEAIPGCI.TryGetValue(nDHMMAOAIGH2.JGHOMMNALCB, out var value2);
			HashSet<long> hashSet3 = new HashSet<long>();
			hashSet3.UnionWith(hashSet);
			if (flag)
			{
				List<long> list7 = OIDJMBHJCMP.get_Item(value2);
				for (int num3 = 0; num3 < list7.Count; num3++)
				{
					hashSet3.Remove(list7.get_Item(num3));
				}
			}
			hashSet3.ExceptWith(hashSet2);
			bool flag2 = flag && value2 == KHAGDOLDBKF;
			HashSet<long> kHCIOABMCFN = (flag2 ? new HashSet<long>(OIDJMBHJCMP.get_Item(KHAGDOLDBKF)) : null);
			LJGGAAHAKAH.get_Item(num2).NAGDHAJOFOB(hashSet3, kHCIOABMCFN, flag2, hashSet2);
			LJGGAAHAKAH.get_Item(num2).IIOABMACGMK.SetAsLastSibling();
		}
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		LBCCEJJHPBL();
	}

	private void MOBHNPGMCAM()
	{
		bool flag = true;
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			if (OIDJMBHJCMP.get_Item(i).Count > 0)
			{
				flag = false;
			}
		}
		if (flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(108106));
			return;
		}
		int num = 0;
		List<string> list = new List<string>();
		for (int j = 0; j < OIDJMBHJCMP.Count; j++)
		{
			int count = OIDJMBHJCMP.get_Item(j).Count;
			if (JGCDPKDCKAJ && j == 0)
			{
				num += count;
				continue;
			}
			if (count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(108107));
				return;
			}
			num += count;
			uint num2 = NIANBOONIEK(j);
			if (count < num2)
			{
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(108108).LDCKJACLBFO(j + 1));
			}
		}
		if (list.Count == 0 || num >= Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL.Count)
		{
			IBOFGJLDBBM();
			return;
		}
		string text = "";
		for (int k = 0; k < list.Count; k++)
		{
			if (k != 0)
			{
				text += HOMJKCMHFCE.OEFJKLGKDEC(108110);
			}
			text += list.get_Item(k);
		}
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(108109).LDCKJACLBFO(text);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eNone, (object BPHHALPPCME) =>
		{
			IBOFGJLDBBM();
		});
	}
}
