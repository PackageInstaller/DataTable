using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBKJCGBNLKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JAGLCJJBPMN
	{
		public KIKCLDAPMJK KIKCLDAPMJK;

		public GHKPLONLHHN BFMAMPMOEKO;

		public uint ANDJIDGGKCO;

		public uint MEPCOOMMAAK;

		public Action FFBIIDJJBHB;

		public JAGLCJJBPMN()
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
	private sealed class KPDHHBOBPCM
	{
		public NBKJCGBNLKP _003C_003E4__this;

		public long foundGunId;

		public int teamIndex;

		internal void LCOAFCAJAIP(object o)
		{
			_003C_003E4__this.MNCLFHKCBMD(foundGunId, teamIndex, _003C_003E4__this.KHAGDOLDBKF);
		}

		public KPDHHBOBPCM()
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

	private JAGLCJJBPMN JPCDKDEOKMG;

	private bool ALDCFOGJFEH;

	private int KHAGDOLDBKF;

	private HOLDFJCGOMP OPGIFNBEHCB;

	private int BCAAKIMPALF;

	private List<List<long>> OIDJMBHJCMP = new List<List<long>>();

	private Dictionary<long, bool> ONJLGBFHMAD = new Dictionary<long, bool>();

	private Dictionary<int, CBNDBIJMGDD> FBBGGLPEJBE = new Dictionary<int, CBNDBIJMGDD>();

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
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		EOEFCKDNDBN.HNHNMLLJGOI((GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
		LKCDBAIEFKO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			PDFABBKKKLF();
		});
		CNACKNNIFPA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyStageDetailsDialog, JPCDKDEOKMG.BFMAMPMOEKO.PGFIIENJOEI);
		});
	}

	public void PMKACOIDFOL(long GLMHFKJLMDP)
	{
		KPDHHBOBPCM CS_0024_003C_003E8__locals11 = new KPDHHBOBPCM();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.teamIndex = MMGLLPFEKHF(GLMHFKJLMDP, out CS_0024_003C_003E8__locals11.foundGunId);
		if (CS_0024_003C_003E8__locals11.teamIndex == KHAGDOLDBKF)
		{
			HMCGKPIOKLA(CS_0024_003C_003E8__locals11.foundGunId, KHAGDOLDBKF);
			return;
		}
		List<long> list = OIDJMBHJCMP.get_Item(KHAGDOLDBKF);
		uint num = NIANBOONIEK(CS_0024_003C_003E8__locals11.teamIndex);
		if (list.Count < num)
		{
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(108117).LDCKJACLBFO(CS_0024_003C_003E8__locals11.teamIndex + 1, KHAGDOLDBKF + 1);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eNone, (object o) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.MNCLFHKCBMD(CS_0024_003C_003E8__locals11.foundGunId, CS_0024_003C_003E8__locals11.teamIndex, CS_0024_003C_003E8__locals11._003C_003E4__this.KHAGDOLDBKF);
			});
		}
	}

	[CompilerGenerated]
	private void IBCNCPKGDNJ(GameObject PJIBLJBPEAO)
	{
		PDFABBKKKLF();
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

	private List<List<EOICOPLMKAL>> FLGHJLNNNPE()
	{
		List<List<EOICOPLMKAL>> list = new List<List<EOICOPLMKAL>>();
		for (int i = 0; i < OIDJMBHJCMP.Count; i++)
		{
			List<long> list2 = OIDJMBHJCMP.get_Item(i);
			List<EOICOPLMKAL> list3 = new List<EOICOPLMKAL>();
			for (int j = 0; j < list2.Count; j++)
			{
				list3.Add(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(list2.get_Item(j)));
			}
			list.Add(list3);
		}
		return list;
	}

	[CompilerGenerated]
	private void MICEHIMMBIJ(int IGPMDCMDFFH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 78;
		/*Error near IL_0004: Unknown opcode: 0xCB*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void DCOMADCMNLC(EOICOPLMKAL AODHMFGGAJN)
	{
		KOFFECAHBAF(AODHMFGGAJN);
	}

	[CompilerGenerated]
	private void CEJJHLDFIAE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyStageDetailsDialog, JPCDKDEOKMG.BFMAMPMOEKO.PGFIIENJOEI);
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

	private void PLCKMLKJFMK()
	{
		for (int i = 0; i < FBBGGLPEJBE.Count; i++)
		{
			FPGNKBNBIBM(i);
		}
	}

	[CompilerGenerated]
	private void EMAFMNKFGLA(int LMOJOLOLOCJ, Transform IIHMKDNGOAA)
	{
		if (!FBBGGLPEJBE.TryGetValue(LMOJOLOLOCJ, out var value))
		{
			value = new CBNDBIJMGDD(IIHMKDNGOAA);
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
			_ = 78;
			/*Error near IL_0004: Unknown opcode: 0xCB*/;
		});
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

	[CompilerGenerated]
	private void HOIOGAEHHKE()
	{
		IFKFMAKFBGJ();
		PLCKMLKJFMK();
		MCEALLBNHDJ.DHDDIAKBKOB();
	}

	public NBKJCGBNLKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	[CompilerGenerated]
	private void IFLHMHIAHDO(int IGPMDCMDFFH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 78;
		/*Error near IL_0004: Unknown opcode: 0xCB*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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
	}

	private void PDFABBKKKLF()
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
			KBJEEOMGKAI();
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
			KBJEEOMGKAI();
		});
	}

	private void IBOFGJLDBBM()
	{
		List<List<EOICOPLMKAL>> cEAMKIPMOHE = FLGHJLNNNPE();
		OPGIFNBEHCB.ENPELCDFFDK(JPCDKDEOKMG.BFMAMPMOEKO.BJHIGAPDGBP, cEAMKIPMOHE);
		if (JPCDKDEOKMG.FFBIIDJJBHB != null)
		{
			JPCDKDEOKMG.FFBIIDJJBHB.OIGDDKFNLFK();
		}
	}

	private void IFKFMAKFBGJ()
	{
		BHDBKPANMFL.Clear();
		if (JKIOEAEGBAP.FNOOFEDENDP() is List<EOICOPLMKAL> collection)
		{
			BHDBKPANMFL.AddRange(collection);
		}
		int count = BHDBKPANMFL.Count;
		KFLFCDMFNNK.NDHGHLJMJKB = count;
		KFLFCDMFNNK.OOBMAFNFHCM();
		KFLFCDMFNNK.KJKHOEOBEPE(count > 0);
		OBOEPKHJEBJ.KJKHOEOBEPE(count == 0);
	}

	[CompilerGenerated]
	private void KKPEMCIALJH(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void NIJCKENBIHJ()
	{
		ONJLGBFHMAD.Clear();
		foreach (List<long> item in OIDJMBHJCMP)
		{
			item.Clear();
		}
		IFKFMAKFBGJ();
		PLCKMLKJFMK();
	}

	[CompilerGenerated]
	private void APNOEHKIECP(object BPHHALPPCME)
	{
		IBOFGJLDBBM();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		LBCCEJJHPBL();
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

	private void HNEJCFMCMNB()
	{
		int bCAAKIMPALF = BCAAKIMPALF;
		IAGGCGGMOFE.KJKHOEOBEPE(bCAAKIMPALF > 1);
		BEBEPPMOMJE.IMOPKEPAJEB(bCAAKIMPALF, (int LMOJOLOLOCJ, Transform IIHMKDNGOAA) =>
		{
			if (!FBBGGLPEJBE.TryGetValue(LMOJOLOLOCJ, out var value))
			{
				value = new CBNDBIJMGDD(IIHMKDNGOAA);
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
				_ = 78;
				/*Error near IL_0004: Unknown opcode: 0xCB*/;
			});
		});
	}

	[CompilerGenerated]
	private void GAJEJFFMPLC(GameObject PJIBLJBPEAO)
	{
		NIJCKENBIHJ();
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

	private void KOLJLCJJBBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!Singleton<KILGDGPEMBF>.Instance.NFGGEHOEKBI())
		{
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(180161), () =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
			FJMIGGEDOHK(1009u, KOLJLCJJBBD);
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

	private void LBCCEJJHPBL()
	{
		MPCNKJNKGOL();
		JKIOEAEGBAP.ELJBEGGFCNM(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
		CNACKNNIFPA.KJKHOEOBEPE(JLDANEKNAAH: true);
		IFKFMAKFBGJ();
		HNEJCFMCMNB();
	}

	private void KBJEEOMGKAI()
	{
		if (JPCDKDEOKMG.KIKCLDAPMJK != KIKCLDAPMJK.Normal)
		{
			IBOFGJLDBBM();
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JPCDKDEOKMG.MEPCOOMMAAK);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(180174).LDCKJACLBFO(JPCDKDEOKMG.ANDJIDGGKCO, dataById?.LOFOELMBDBM?.EFBNCCHMFCE);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eNone, (object BPHHALPPCME) =>
		{
			IBOFGJLDBBM();
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		LBCCEJJHPBL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.MHEEICBDOEE();
		}
		JKIOEAEGBAP = null;
		foreach (KeyValuePair<int, CBNDBIJMGDD> item in FBBGGLPEJBE)
		{
			item.Value.MHEEICBDOEE();
		}
		FBBGGLPEJBE.Clear();
	}

	public uint NIANBOONIEK(int HGBKGKIJFCN)
	{
		if (HGBKGKIJFCN >= JPCDKDEOKMG.BFMAMPMOEKO.JACHDGHCHHO.Count)
		{
			return IAAFMLEAENM.PPIPHLLEODA;
		}
		return JPCDKDEOKMG.BFMAMPMOEKO.JACHDGHCHHO[HGBKGKIJFCN];
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LBCCEJJHPBL();
	}

	[CompilerGenerated]
	private void OAEDOLDDMON(object BPHHALPPCME)
	{
		KBJEEOMGKAI();
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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
	}

	private void MPCNKJNKGOL()
	{
		BCAAKIMPALF = JPCDKDEOKMG.BFMAMPMOEKO.PLDAKKNIMNB.Length;
		List<List<EOICOPLMKAL>> list = OPGIFNBEHCB.APOJHKIAIAJ(JPCDKDEOKMG.KIKCLDAPMJK, JPCDKDEOKMG.BFMAMPMOEKO.BJHIGAPDGBP);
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
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPCDKDEOKMG = MMCIMBBDCPD.CEGOMBCLFEM as JAGLCJJBPMN;
		ALDCFOGJFEH = false;
		KHAGDOLDBKF = 0;
		OPGIFNBEHCB = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
		PEFEECLIDJG();
		MLMKNPCIAIB(1009u, KOLJLCJJBBD);
		KLCEIJNCGIN();
		LBCCEJJHPBL();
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
			_ = 78;
			/*Error near IL_0004: Unknown opcode: 0xCB*/;
		});
	}
}
