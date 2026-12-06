using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCPEMBLAOKM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class DJBGCEHAGIO
	{
		public OCPEMBLAOKM _003C_003E4__this;

		public Action selectedCallback;

		internal void IBAJLEHGIID(object obj)
		{
			_003C_003E4__this.LJGFGNKJAOB(HOMJKCMHFCE.OEFJKLGKDEC(620012));
			selectedCallback?.Invoke();
		}

		internal void GDJAFFEPPLG(object obj)
		{
			selectedCallback?.Invoke();
		}

		public DJBGCEHAGIO()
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
	private sealed class NKKJDNEHMLI
	{
		public OCPEMBLAOKM _003C_003E4__this;

		public string tips;

		public NKKJDNEHMLI()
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

		internal void AJMHDJJHLPN()
		{
			_003C_003E4__this.LJGFGNKJAOB(tips, LDMHEHEFKNL: true);
		}
	}

	[CompilerGenerated]
	private sealed class BCNGIJBBIKI
	{
		public string successTip;

		public bool refresh;

		public OCPEMBLAOKM _003C_003E4__this;

		internal void PJIJPJCFDEK(int code)
		{
			switch (code)
			{
			case -1000001:
				if (!string.IsNullOrWhiteSpace(successTip))
				{
					PDOCNHDPILG.DBMKKEFBMDF(successTip);
				}
				if (refresh)
				{
					int jFDBEBMJNEE = _003C_003E4__this.AOOMDAPOHIG.JGHOMMNALCB;
					if (DMAIBPDOCDD.PLFEPCEOJHB.IPPDHFNJJHL(jFDBEBMJNEE, out var GBBGJIHLGHK))
					{
						_003C_003E4__this.AOOMDAPOHIG = GBBGJIHLGHK;
					}
					_003C_003E4__this.OOBMAFNFHCM();
				}
				break;
			case -14551:
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(7004));
				break;
			}
		}

		public BCNGIJBBIKI()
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
	private sealed class ICPMNJELIMJ
	{
		public OCPEMBLAOKM _003C_003E4__this;

		public List<uint> isSelectedGunIds;

		internal void IAPHMPOCILD(IList<uint> gunIds)
		{
			if (gunIds != null)
			{
				_003C_003E4__this.IFKFMAKFBGJ(isSelectedGunIds, gunIds as List<uint>);
			}
		}

		public ICPMNJELIMJ()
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

	private bool FIKIEOJBCLJ = true;

	private NDHMMAOAIGH AOOMDAPOHIG;

	private List<FIDNAAKLOKL> HPCOIPNCBBB = new List<FIDNAAKLOKL>();

	private float HCBOLPJDEAL = float.MinValue;

	private float CBJMBGJMGIC = 1.1f;

	private List<NNEPKCPFIJJ> EKCNIGFGFNM = new List<NNEPKCPFIJJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text AHOOLCCMHAM;

	private Text LPNMCANKKCB;

	private GFButton HNBDNJKODHG;

	private ScrollListChild JOGFINBFFAM;

	private Button JJBHFIPJIEF;

	private Button KNACOBIMPKB;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private RectTransform JKOHDPMFACP;

	private Button PKCAAJEDDLG;

	private Image LFFPIAINMFP;

	private Image PJPDOLJPHFP;

	private Button NDHJMEADGPD;

	private Button NMLPJKFKOEG;

	private AutoScrollFade NOLLFNKPJDF;

	private GFButton JDPHPLBCAAG;

	private GFButton JIPMEPPPLBP;

	private Text EBHKDFHEBID;

	private RectTransform ENJPFIKAGAH;

	private RectTransform JFPMLMCONBJ;

	private ScrollListChild GOAJIGNOCDI;

	private RectTransform LHFGANECJCJ;

	private RectTransform LDFAEHEBNAG;

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
	}

	private void ODBJKPCHDJF()
	{
		int num = AOOMDAPOHIG.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			FIDNAAKLOKL item = new FIDNAAKLOKL(JOGFINBFFAM.JBJILGPFMHJ(), JKCDIEHMJCL, NHDMAFCHFIK, NMLOANCPIHL, GJIPECLFKPK);
			HPCOIPNCBBB.Add(item);
		}
	}

	private void IMDBMKAOJID(uint GLMHFKJLMDP, List<uint> CDPBPDHCNGH, List<uint> BHOPKDLGAGF)
	{
		JABKANNGELA jABKANNGELA = AOOMDAPOHIG.DEHPDKDDMCN(GLMHFKJLMDP);
		ICGIBJMKKJL.IIKAEJAGLLB(jABKANNGELA != null, "检查逻辑!");
		jABKANNGELA.HAJGKHAEIEF(CDPBPDHCNGH.Select((uint x) => x).ToList(), BHOPKDLGAGF.Select((uint x) => x).ToList());
	}

	public OCPEMBLAOKM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		AOOMDAPOHIG = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.DOGGHHLEOJJ((int)BLBAOLKJKLI.CEGOMBCLFEM);
	}

	private void NMLOANCPIHL(JABKANNGELA HPAIIEKCBNN, CNHKAIGGCEJ.BCFKPPDIGDJ GGFKMNJJDLE, CNHKAIGGCEJ.PGGMAIIEBBB KMGKMBGJOCK)
	{
		if (GGFKMNJJDLE == CNHKAIGGCEJ.BCFKPPDIGDJ.RemouldPattern)
		{
			PDALJIJKOCI.DPJAJKGAKNJ lCHDHKPOFMB = new PDALJIJKOCI.DPJAJKGAKNJ
			{
				OMPKIALFHKL = HPAIIEKCBNN.OMPKIALFHKL,
				AMOIIDJFOIF = AOOMDAPOHIG,
				FLENMJFHPKK = (NDHMMAOAIGH GBBGJIHLGHK) =>
				{
					OOBMAFNFHCM();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.RemouldCoreMainPanel, lCHDHKPOFMB);
		}
		else
		{
			CNHKAIGGCEJ.OMGKJKOIMBP oMGKJKOIMBP = null;
			oMGKJKOIMBP = ((KMGKMBGJOCK != CNHKAIGGCEJ.PGGMAIIEBBB.None) ? new CNHKAIGGCEJ.OMGKJKOIMBP(HPAIIEKCBNN.OMPKIALFHKL, AOOMDAPOHIG, KMGKMBGJOCK, HPPAFMDLCNE) : new CNHKAIGGCEJ.OMGKJKOIMBP(HPAIIEKCBNN.OMPKIALFHKL, AOOMDAPOHIG, GGFKMNJJDLE, HPPAFMDLCNE));
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationBarrackDialog, oMGKJKOIMBP);
		}
	}

	private void LLIHACNODEH(GameObject PJIBLJBPEAO)
	{
		if (MHFNOKDEPBK())
		{
			KJDHBMPGMIG(() =>
			{
				IAJCCIGICJD(-1);
			});
		}
		else
		{
			IAJCCIGICJD(-1);
		}
	}

	private void MIEHJKHCBJH(GameObject PJIBLJBPEAO)
	{
		NKKJDNEHMLI CS_0024_003C_003E8__locals6 = new NKKJDNEHMLI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (LCPDBEPLEHN())
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(391094));
			return;
		}
		bool flag = AOOMDAPOHIG.LKLGLKDECGB();
		CS_0024_003C_003E8__locals6.tips = HOMJKCMHFCE.OEFJKLGKDEC(620012);
		if (flag)
		{
			LJGFGNKJAOB(CS_0024_003C_003E8__locals6.tips, LDMHEHEFKNL: true);
			return;
		}
		string fEKDBLLCBHK = IJNGNNBCAON.LIAPBCFDLCM();
		string dAGKDNMBOKK = IJNGNNBCAON.PIJJJKMCLNF("presetTeamNotFullTip");
		if (IJNGNNBCAON.CGAOHGHPLPG(dAGKDNMBOKK))
		{
			LJGFGNKJAOB(CS_0024_003C_003E8__locals6.tips, LDMHEHEFKNL: true);
			return;
		}
		Action jOCLBKEECAA = () =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.LJGFGNKJAOB(CS_0024_003C_003E8__locals6.tips, LDMHEHEFKNL: true);
		};
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(620011), dAGKDNMBOKK, jOCLBKEECAA, null, EIEFPGOLEPL: true, fEKDBLLCBHK, 64);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	private void JJAHCGOINPO(NDHMMAOAIGH FNJEFADAHPE, NDHMMAOAIGH ONEHEBGKNAO, List<uint> KKLNCEHIIAJ, IOBBKKODLHL GDOKHMHOCKH)
	{
		NNIBKCGLBNI nNIBKCGLBNI = new NNIBKCGLBNI();
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		for (int i = 0; i < KKLNCEHIIAJ.Count; i++)
		{
			uint num = KKLNCEHIIAJ.get_Item(i);
			EOICOPLMKAL item = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			list.Add(item);
		}
		nNIBKCGLBNI.MDDGHKKLDJJ = true;
		nNIBKCGLBNI.PENBKGDBKDB = list;
		nNIBKCGLBNI.PLNDEKDFFBJ = 0;
		nNIBKCGLBNI.JBHFIPKAPJJ = GDOKHMHOCKH;
		nNIBKCGLBNI.OLHHOHBGCGP = ((PPJADKLCJLA)(nNIBKCGLBNI.GDGDPCIHBOI = new PPJADKLCJLA(FNJEFADAHPE, ONEHEBGKNAO, KKLNCEHIIAJ, GDOKHMHOCKH, FIOJEIKOBBG, BLCFLHKDODE))).GCKLKCDOFDL();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComChrInfoDialog, nNIBKCGLBNI);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JEDCMFNAGEF();
	}

	[CompilerGenerated]
	private void ENPFNNNHAPC()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void IFKFMAKFBGJ(List<uint> LJEMHDKEDHD, List<uint> DKLIBAEKNCK)
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		foreach (uint item in DKLIBAEKNCK)
		{
			if (LJEMHDKEDHD.Contains(item))
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			AOOMDAPOHIG.JFJGCMKCGPK(DKLIBAEKNCK, MJEADNPFONA.Default);
			OOBMAFNFHCM();
		}
		else
		{
			AOOMDAPOHIG.JFJGCMKCGPK(DKLIBAEKNCK, MJEADNPFONA.Dont);
			NDHMMAOAIGH oNEHEBGKNAO = NDHMMAOAIGH.CFNAOEAFCEB(AOOMDAPOHIG);
			JJAHCGOINPO(AOOMDAPOHIG, oNEHEBGKNAO, list2, IOBBKKODLHL.Formation_Create);
		}
	}

	private void KJDHBMPGMIG(Action NJDOPMLPKKN)
	{
		DJBGCEHAGIO CS_0024_003C_003E8__locals5 = new DJBGCEHAGIO();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.selectedCallback = NJDOPMLPKKN;
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(620013), (object obj) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.LJGFGNKJAOB(HOMJKCMHFCE.OEFJKLGKDEC(620012));
			CS_0024_003C_003E8__locals5.selectedCallback?.Invoke();
		}, (object obj) =>
		{
			CS_0024_003C_003E8__locals5.selectedCallback?.Invoke();
		}, (object obj) =>
		{
		}, HOMJKCMHFCE.OEFJKLGKDEC(620075), HOMJKCMHFCE.OEFJKLGKDEC(620076));
	}

	[CompilerGenerated]
	private void LAAPJKBIPKH(int LMOJOLOLOCJ)
	{
		AOOMDAPOHIG.LDIAICKGAKC((uint)LMOJOLOLOCJ);
		OOBMAFNFHCM();
	}

	private void NHDMAFCHFIK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE2*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(HNBDNJKODHG).onClick = PNKMCHJCLIF;
		MHCKECCEIAH.DCCGIKDBLPO(JJBHFIPJIEF).onClick = LOCOIOLEJBJ;
		MHCKECCEIAH.DCCGIKDBLPO(KNACOBIMPKB).onClick = MIEHJKHCBJH;
		MHCKECCEIAH.DCCGIKDBLPO(PKCAAJEDDLG).onClick = EGIPMMNNPMP;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = LLIHACNODEH;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = BBGBHBOFLFM;
		MHCKECCEIAH.DCCGIKDBLPO(JDPHPLBCAAG).onClick = MBJIODAJKIP;
		MHCKECCEIAH.DCCGIKDBLPO(JIPMEPPPLBP).onClick = NBIONCGKHNO;
		bool flag = HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.SupportTeam);
		LDFAEHEBNAG.KJKHOEOBEPE(flag && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100079) != 0);
		ODBJKPCHDJF();
		OOBMAFNFHCM();
	}

	private void FIOJEIKOBBG(NDHMMAOAIGH FNJEFADAHPE, NDHMMAOAIGH ONEHEBGKNAO, bool PJCEPKBAGPC, IOBBKKODLHL GDOKHMHOCKH)
	{
		switch (GDOKHMHOCKH)
		{
		case IOBBKKODLHL.Formation_Sync:
			if (PJCEPKBAGPC)
			{
				AOOMDAPOHIG = ONEHEBGKNAO;
				LJGFGNKJAOB(HOMJKCMHFCE.OEFJKLGKDEC(620008), LDMHEHEFKNL: true);
			}
			break;
		case IOBBKKODLHL.Formation_Create:
			if (PJCEPKBAGPC)
			{
				AOOMDAPOHIG = ONEHEBGKNAO;
				OOBMAFNFHCM();
			}
			break;
		}
	}

	[CompilerGenerated]
	private void LAKLICGPKFP()
	{
		IAJCCIGICJD(1);
	}

	private bool MHFNOKDEPBK()
	{
		if (AOOMDAPOHIG == null)
		{
			return false;
		}
		int jFDBEBMJNEE = AOOMDAPOHIG.JGHOMMNALCB;
		if (!DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(jFDBEBMJNEE, out var GBBGJIHLGHK))
		{
			return false;
		}
		return NDHMMAOAIGH.FBDFGMAKAOK(AOOMDAPOHIG, GBBGJIHLGHK);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JEDCMFNAGEF();
	}

	public void OOBMAFNFHCM(bool IMOLDHLKMIC = false)
	{
		if (AOOMDAPOHIG != null)
		{
			if (IMOLDHLKMIC)
			{
				NOLLFNKPJDF.JIIOAIEHLDE();
			}
			AHOOLCCMHAM.text = AOOMDAPOHIG.BJHIGAPDGBP.ToString();
			LPNMCANKKCB.text = AOOMDAPOHIG.NHPNKOLHADO();
			for (int i = 0; i < HPCOIPNCBBB.Count; i++)
			{
				FIDNAAKLOKL fIDNAAKLOKL = HPCOIPNCBBB.get_Item(i);
				JABKANNGELA hPAIIEKCBNN = AOOMDAPOHIG.POAEDOKBCBL(i);
				fIDNAAKLOKL.PKBKGFGNFBL(hPAIIEKCBNN);
				fIDNAAKLOKL.OOBMAFNFHCM();
			}
			KNACOBIMPKB.interactable = MHFNOKDEPBK();
			PKCAAJEDDLG.interactable = !AOOMDAPOHIG.EACPLBALIPI();
			Sprite sprite = IJNGNNBCAON.LLGGJJFMGMO(AOOMDAPOHIG.BJHIGAPDGBP);
			LFFPIAINMFP.sprite = sprite;
			JEDCMFNAGEF();
		}
	}

	private void BLCFLHKDODE(IOBBKKODLHL GDOKHMHOCKH, List<uint> KKLNCEHIIAJ)
	{
		if (GDOKHMHOCKH == IOBBKKODLHL.Formation_Create)
		{
			for (int i = 0; i < KKLNCEHIIAJ.Count; i++)
			{
				uint gLMHFKJLMDP = KKLNCEHIIAJ.get_Item(i);
				foreach (PFACLNFAHKH value in Enum.GetValues(typeof(PFACLNFAHKH)))
				{
					JABKANNGELA hPAIIEKCBNN = AOOMDAPOHIG.DEHPDKDDMCN(gLMHFKJLMDP);
					PPJADKLCJLA.KPOFLDGKEOJ(AOOMDAPOHIG, hPAIIEKCBNN, value);
				}
			}
		}
		OOBMAFNFHCM();
	}

	private bool LCPDBEPLEHN()
	{
		return Time.realtimeSinceStartup < HCBOLPJDEAL;
	}

	[CompilerGenerated]
	private void DDODOHIMHCM(NDHMMAOAIGH GBBGJIHLGHK)
	{
		OOBMAFNFHCM();
	}

	private void IABFDCMJFHB()
	{
		ICPMNJELIMJ CS_0024_003C_003E8__locals5 = new ICPMNJELIMJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.isSelectedGunIds = AOOMDAPOHIG.MBHGENPJLFD();
		CLNNHBLHCBD.FOKNFOPANLL lCHDHKPOFMB = new CLNNHBLHCBD.FOKNFOPANLL(CS_0024_003C_003E8__locals5.isSelectedGunIds, (IList<uint> gunIds) =>
		{
			if (gunIds != null)
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.IFKFMAKFBGJ(CS_0024_003C_003E8__locals5.isSelectedGunIds, gunIds as List<uint>);
			}
		}, (uint)AOOMDAPOHIG.HKBCLHLLPBK(), HOMJKCMHFCE.OEFJKLGKDEC(620014));
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationMultiSelectChrDialog, lCHDHKPOFMB);
	}

	private void MBJIODAJKIP(GameObject PJIBLJBPEAO)
	{
		AOOMDAPOHIG.LDIAICKGAKC(0u);
		OOBMAFNFHCM();
	}

	private void LJGFGNKJAOB(string AKMDKHFDGAF = "", bool LDMHEHEFKNL = false)
	{
		BCNGIJBBIKI CS_0024_003C_003E8__locals9 = new BCNGIJBBIKI();
		CS_0024_003C_003E8__locals9.successTip = AKMDKHFDGAF;
		CS_0024_003C_003E8__locals9.refresh = LDMHEHEFKNL;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		EPHDMPNNAAB();
		DMAIBPDOCDD.PLFEPCEOJHB.ILNFMPMFFIK(AOOMDAPOHIG, (int code) =>
		{
			switch (code)
			{
			case -1000001:
				if (!string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals9.successTip))
				{
					PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals9.successTip);
				}
				if (CS_0024_003C_003E8__locals9.refresh)
				{
					int jFDBEBMJNEE = CS_0024_003C_003E8__locals9._003C_003E4__this.AOOMDAPOHIG.JGHOMMNALCB;
					if (DMAIBPDOCDD.PLFEPCEOJHB.IPPDHFNJJHL(jFDBEBMJNEE, out var GBBGJIHLGHK))
					{
						CS_0024_003C_003E8__locals9._003C_003E4__this.AOOMDAPOHIG = GBBGJIHLGHK;
					}
					CS_0024_003C_003E8__locals9._003C_003E4__this.OOBMAFNFHCM();
				}
				break;
			case -14551:
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(7004));
				break;
			}
		});
	}

	private void NBIONCGKHNO(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam, CKNCOAIPHIN: true))
		{
			ACBKJEPCNPF.HDBEEBHNFFH hDBEEBHNFFH = new ACBKJEPCNPF.HDBEEBHNFFH
			{
				MIABBHBOEIL = (int)AOOMDAPOHIG.GKFKBKOLDIF,
				FLENMJFHPKK = (int LMOJOLOLOCJ) =>
				{
					AOOMDAPOHIG.LDIAICKGAKC((uint)LMOJOLOLOCJ);
					OOBMAFNFHCM();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationSupportTeamPanel, hDBEEBHNFFH);
		}
	}

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < HPCOIPNCBBB.Count; i++)
		{
			HPCOIPNCBBB.get_Item(i).ENGADFKMDHK();
		}
		HPCOIPNCBBB.Clear();
		JOGFINBFFAM.PNIJEOPHBEE();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HNBDNJKODHG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(JJBHFIPJIEF).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KNACOBIMPKB).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(PKCAAJEDDLG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = null;
		base.FALCDMCOLAO();
	}

	private void JCHMDNCJLEO(bool IPCPKIEPOGN, uint GLMHFKJLMDP, IICHMKNFKGC LHLNGPHLMOB)
	{
		JABKANNGELA jABKANNGELA = AOOMDAPOHIG.DEHPDKDDMCN(GLMHFKJLMDP);
		ICGIBJMKKJL.IIKAEJAGLLB(jABKANNGELA != null, "检查逻辑!");
		jABKANNGELA.NCCLKIHCLEC(LHLNGPHLMOB);
		OOBMAFNFHCM();
	}

	private void IAJCCIGICJD(int INBEPFFJIJG)
	{
		int num = AOOMDAPOHIG.JGHOMMNALCB;
		int num2 = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.LNCEEEKAGBJ();
		int hGBKGKIJFCN = (num + num2 + INBEPFFJIJG) % num2;
		NDHMMAOAIGH aOOMDAPOHIG = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.DOGGHHLEOJJ(hGBKGKIJFCN);
		AOOMDAPOHIG = aOOMDAPOHIG;
		OOBMAFNFHCM(IMOLDHLKMIC: true);
	}

	private void EGIPMMNNPMP(GameObject PJIBLJBPEAO)
	{
		if (!AOOMDAPOHIG.EACPLBALIPI())
		{
			NDHMMAOAIGH nDHMMAOAIGH = NDHMMAOAIGH.CFNAOEAFCEB(AOOMDAPOHIG);
			List<uint> kKLNCEHIIAJ = nDHMMAOAIGH.MBHGENPJLFD();
			JJAHCGOINPO(AOOMDAPOHIG, nDHMMAOAIGH, kKLNCEHIIAJ, IOBBKKODLHL.Formation_Sync);
		}
	}

	private void HPPAFMDLCNE(JABKANNGELA IOGBKJJPFDD)
	{
		EOICOPLMKAL hFFBNOLPGEK = EOICOPLMKAL.HDKOLHJFODF(IOGBKJJPFDD);
		IICHMKNFKGC LHLNGPHLMOB = IOGBKJJPFDD.GCIOIBPMONH;
		if (LHLNGPHLMOB != null && !MGBILBPFPJF.PPCOPKPBGPJ(hFFBNOLPGEK, LHLNGPHLMOB))
		{
			MGBILBPFPJF.IOCIJGEPBOH(hFFBNOLPGEK, ref LHLNGPHLMOB);
			IOGBKJJPFDD.NCCLKIHCLEC(LHLNGPHLMOB.Clone());
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(580035));
		}
		AOOMDAPOHIG.HPPAFMDLCNE(IOGBKJJPFDD);
		OOBMAFNFHCM();
	}

	private void BBGBHBOFLFM(GameObject PJIBLJBPEAO)
	{
		if (MHFNOKDEPBK())
		{
			KJDHBMPGMIG(() =>
			{
				IAJCCIGICJD(1);
			});
		}
		else
		{
			IAJCCIGICJD(1);
		}
	}

	private void GJIPECLFKPK(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("gunId == 0");
			return;
		}
		JABKANNGELA jABKANNGELA = AOOMDAPOHIG.DEHPDKDDMCN(GLMHFKJLMDP);
		if (jABKANNGELA == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"gunInfo == null, gunId:{GLMHFKJLMDP}");
			return;
		}
		List<uint> list = new List<uint>();
		foreach (uint item in jABKANNGELA.FEMLALMNGBI)
		{
			list.Add(item);
		}
		foreach (uint item2 in jABKANNGELA.KJBPEPEKGFL)
		{
			list.Add(item2);
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(jABKANNGELA.OMPKIALFHKL);
		MGBILBPFPJF.OPNJBDHJNAB((int)AOOMDAPOHIG.BJHIGAPDGBP, jABKANNGELA.OMPKIALFHKL, eOICOPLMKAL.KKEKLOFIBOE, list, jABKANNGELA.GCIOIBPMONH, JCHMDNCJLEO, IMDBMKAOJID);
	}

	protected override void ALOHINJCNFG()
	{
		if (FIKIEOJBCLJ)
		{
			FIKIEOJBCLJ = false;
			NOLLFNKPJDF.JIIOAIEHLDE();
		}
		base.ALOHINJCNFG();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		if (MHFNOKDEPBK())
		{
			KJDHBMPGMIG(() =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void LOCOIOLEJBJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE2*/;
	}

	private void JLNMPOKGNOO(GameObject PJIBLJBPEAO)
	{
	}

	private void EPHDMPNNAAB()
	{
		HCBOLPJDEAL = Time.realtimeSinceStartup + CBJMBGJMGIC;
	}

	private void JEDCMFNAGEF()
	{
		uint gKFKBKOLDIF = AOOMDAPOHIG.GKFKBKOLDIF;
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam);
		ENJPFIKAGAH.KJKHOEOBEPE(gKFKBKOLDIF != 0);
		JFPMLMCONBJ.KJKHOEOBEPE((gKFKBKOLDIF == 0) & flag);
		LHFGANECJCJ.KJKHOEOBEPE(!flag);
		JDPHPLBCAAG.KJKHOEOBEPE(gKFKBKOLDIF != 0);
		if (gKFKBKOLDIF == 0)
		{
			return;
		}
		ALFOOBAFOFO aLFOOBAFOFO = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)gKFKBKOLDIF);
		EBHKDFHEBID.text = aLFOOBAFOFO.NFOHNMBCPAM();
		if (EKCNIGFGFNM.Count <= 0)
		{
			GOAJIGNOCDI.PNIJEOPHBEE();
			for (int i = 1; i <= 3; i++)
			{
				EKCNIGFGFNM.Add(new NNEPKCPFIJJ(GOAJIGNOCDI.JBJILGPFMHJ()));
			}
		}
		for (int j = 1; j <= 3; j++)
		{
			uint gNJBJFIDANB = aLFOOBAFOFO.FIIBMIKDFLK[j - 1];
			EKCNIGFGFNM.get_Item(j - 1).PKBKGFGNFBL(j, gNJBJFIDANB);
		}
	}

	[CompilerGenerated]
	private void FJMCFNPJJGG()
	{
		IAJCCIGICJD(-1);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AHOOLCCMHAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamIndex");
		LPNMCANKKCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamName");
		HNBDNJKODHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rename");
		JOGFINBFFAM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_TeamRoot");
		JJBHFIPJIEF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TeamSelect");
		KNACOBIMPKB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TeamSave");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		PKCAAJEDDLG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_UseCommonConfig");
		LFFPIAINMFP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_TeamIndex");
		PJPDOLJPHFP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_TeamIndexMask");
		JDPHPLBCAAG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SupportDisboard");
		JIPMEPPPLBP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SupportFormation");
		EBHKDFHEBID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportName");
		ENJPFIKAGAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportGrpInfo");
		JFPMLMCONBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportGrpEmpty");
		GOAJIGNOCDI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SupportGrpList");
		LHFGANECJCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportGrpLock");
		LDFAEHEBNAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSupport");
		LuaBindingNew component = JKOHDPMFACP.GetComponent<LuaBindingNew>();
		NDHJMEADGPD = component.GMBACJEEACH<Button>("mBtn_PreGun");
		NMLPJKFKOEG = component.GMBACJEEACH<Button>("mBtn_NextGun");
		NOLLFNKPJDF = JOGFINBFFAM.GetComponent<AutoScrollFade>();
	}

	private void PNKMCHJCLIF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.KCMCEAAIPKH(DPEHEKJACDO.CustomFormationModifyName, HOCFLLMOHIJ: true))
		{
			IIHFPFHDLIN iIHFPFHDLIN = new IIHFPFHDLIN();
			iIHFPFHDLIN.ELFGOJGEBLJ = LKPKEOCIFAI.NFHGNKKDPII.HDLLEJHKMPC;
			iIHFPFHDLIN.HPNJLGMHKAB = LPAEFPEIOOO;
			iIHFPFHDLIN.FPPBIBCLBAP = AOOMDAPOHIG.NHPNKOLHADO();
			iIHFPFHDLIN.KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(620002);
			iIHFPFHDLIN.LOHCILLPBHG = false;
			iIHFPFHDLIN.JAFNBAJNEPD = false;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderNameModifyDialogV2, iIHFPFHDLIN);
		}
	}

	private void LPAEFPEIOOO(string EBIOCGCBKIG)
	{
		AOOMDAPOHIG.PMDNALODJLM(EBIOCGCBKIG);
		OOBMAFNFHCM();
	}

	private void JKCDIEHMJCL(JABKANNGELA HPAIIEKCBNN)
	{
		AOOMDAPOHIG.HLOPPEKPAEO(HPAIIEKCBNN.OMPKIALFHKL);
		OOBMAFNFHCM();
	}
}
