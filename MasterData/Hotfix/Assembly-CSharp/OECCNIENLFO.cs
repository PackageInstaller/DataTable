using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OECCNIENLFO
{
	[CompilerGenerated]
	private sealed class AECOFFOCNOK
	{
		public OECCNIENLFO _003C_003E4__this;

		public bool baseIsUnlock;

		public AECOFFOCNOK()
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
	private sealed class KEEOJFLHFGK
	{
		public bool isGet;

		public AECOFFOCNOK CS_0024_003C_003E8__locals1;

		public Action<MJHJCPICCOD> _003C_003E9__0;

		internal void FKJPIGJMOBL(MJHJCPICCOD commonItem)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: true, CS_0024_003C_003E8__locals1.baseIsUnlock, isGet);
		}

		public KEEOJFLHFGK()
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
	private sealed class LNDGKDCLFEJ
	{
		public bool isUnlock;

		public bool isGet;

		public AECOFFOCNOK CS_0024_003C_003E8__locals2;

		public Action<MJHJCPICCOD> _003C_003E9__1;

		public LNDGKDCLFEJ()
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

		internal void ICADIBANMJG(MJHJCPICCOD commonItem)
		{
			CS_0024_003C_003E8__locals2._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, isUnlock, isGet);
		}
	}

	[CompilerGenerated]
	private sealed class PPHDFGLJMKF
	{
		public uint item_id;

		public OECCNIENLFO _003C_003E4__this;

		public PPHDFGLJMKF()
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

		internal void LIABOIJEICH(MJHJCPICCOD tempItem)
		{
			_003C_003E4__this.OPCPCNHNKLF(tempItem, item_id);
		}
	}

	private GameObject EOOKBGAOKPC;

	private int JDFKIAJKFMN;

	private MJHJCPICCOD OEOEAENPJGB;

	private MJHJCPICCOD OMEPAANIMOH;

	private bool LEKLOICMBMN;

	private int MNDDBMEJKKP;

	private int MKJMGODHKKI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild GCPOGFDJGOK;

	private ScrollListChild JINIKNFIPEA;

	private Animator IIELBLPBLKC;

	private RectTransform HLMNLFEDFHD;

	private RectTransform DGHAHCBFGPC;

	private Text EKGBLKIFPMA;

	private RectTransform ABDALNLHEPI;

	private RectTransform ECCDNIIODOI;

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1184u, CONFGLFGPBC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1185u, GGHONFHHLKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1186u, PAFNHFJBOAP);
	}

	private void FHKCPKOGPPN()
	{
		DGHAHCBFGPC.gameObject.JMHGAPHAOEO(Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO == Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB);
		HLMNLFEDFHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EKGBLKIFPMA.text = Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA + "/" + Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.HNJKBGPGMCB;
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(192004);
		if (OEOEAENPJGB == null)
		{
			return;
		}
		MapField<uint, uint> mapField = Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.MHCMBJDGLPF;
		if (Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF == OEGLCICNAOB.Advance)
		{
			mapField = Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PMDIMCANGEL;
		}
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			PPHDFGLJMKF CS_0024_003C_003E8__locals5 = new PPHDFGLJMKF();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.item_id = item.Key;
			int iNBEPFFJIJG = (int)(Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA / Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.HNJKBGPGMCB);
			OEOEAENPJGB.OEFDOBHINHI(CS_0024_003C_003E8__locals5.item_id, iNBEPFFJIJG, 0L);
			OEOEAENPJGB.PPCLPDHBEPJ((MJHJCPICCOD tempItem) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.OPCPCNHNKLF(tempItem, CS_0024_003C_003E8__locals5.item_id);
			});
			OEOEAENPJGB.NEKENOLFAJM(Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB < Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO);
			OEOEAENPJGB.MMGENNMKPJJ();
			OEOEAENPJGB.OEHACFHOMIH(CEBFNMDHFAA: false);
			OEOEAENPJGB.LIECKMJFODD(Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA >= Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.HNJKBGPGMCB);
			OEOEAENPJGB.EMEKLHGJJBL(JMIBAFKJDJF: false);
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1184u, CONFGLFGPBC);
		Singleton<MessageSystemEx>.Instance.AddListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.AddListener(1185u, GGHONFHHLKP);
		Singleton<MessageSystemEx>.Instance.AddListener(1186u, PAFNHFJBOAP);
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	private void LPMCMFDHGIG()
	{
		AECOFFOCNOK aECOFFOCNOK = new AECOFFOCNOK();
		aECOFFOCNOK._003C_003E4__this = this;
		uint num = Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC;
		OKHABBCCACK dataById = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(num * 1000 + JDFKIAJKFMN);
		if (dataById == null)
		{
			return;
		}
		ALECGJNLLNK.text = $"{JDFKIAJKFMN:D2}";
		aECOFFOCNOK.baseIsUnlock = Singleton<CNDEDCDMLAG>.Instance.FLAKMCGMODO(BPLAIKECKJD: true, (uint)JDFKIAJKFMN);
		IIELBLPBLKC.SetBool("CurrentLevel", aECOFFOCNOK.baseIsUnlock);
		if (OMEPAANIMOH != null)
		{
			KEEOJFLHFGK CS_0024_003C_003E8__locals19 = new KEEOJFLHFGK();
			CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1 = aECOFFOCNOK;
			CS_0024_003C_003E8__locals19.isGet = !Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(BPLAIKECKJD: true, (uint)JDFKIAJKFMN);
			foreach (KeyValuePair<uint, uint> item in dataById.INIJCFJPPFG)
			{
				uint key = item.Key;
				int value = (int)item.Value;
				OMEPAANIMOH.OEFDOBHINHI(key, value, 0L);
				OMEPAANIMOH.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
				{
					CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: true, CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.baseIsUnlock, CS_0024_003C_003E8__locals19.isGet);
				});
				bool jMIBAFKJDJF = HOMJKCMHFCE.OMFPOKKFHHO(key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
				OMEPAANIMOH.EMEKLHGJJBL(jMIBAFKJDJF);
				OMEPAANIMOH.LIECKMJFODD(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.baseIsUnlock && !CS_0024_003C_003E8__locals19.isGet);
				OMEPAANIMOH.NEKENOLFAJM(!CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.baseIsUnlock);
				if (!CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.baseIsUnlock)
				{
					OMEPAANIMOH.MMGENNMKPJJ();
				}
				OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
				OMEPAANIMOH.OEHACFHOMIH(CS_0024_003C_003E8__locals19.isGet);
			}
		}
		if (OEOEAENPJGB != null)
		{
			LNDGKDCLFEJ CS_0024_003C_003E8__locals22 = new LNDGKDCLFEJ();
			CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2 = aECOFFOCNOK;
			CS_0024_003C_003E8__locals22.isUnlock = Singleton<CNDEDCDMLAG>.Instance.FLAKMCGMODO(BPLAIKECKJD: false, (uint)JDFKIAJKFMN);
			CS_0024_003C_003E8__locals22.isGet = !Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(BPLAIKECKJD: false, (uint)JDFKIAJKFMN);
			foreach (KeyValuePair<uint, uint> item2 in dataById.LCMNOPGILLF)
			{
				uint key2 = item2.Key;
				int value2 = (int)item2.Value;
				OEOEAENPJGB.OEFDOBHINHI(key2, value2, 0L);
				OEOEAENPJGB.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
				{
					CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals2._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, CS_0024_003C_003E8__locals22.isUnlock, CS_0024_003C_003E8__locals22.isGet);
				});
				bool jMIBAFKJDJF2 = HOMJKCMHFCE.OMFPOKKFHHO(key2).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
				OEOEAENPJGB.EMEKLHGJJBL(jMIBAFKJDJF2);
				OEOEAENPJGB.LIECKMJFODD(CS_0024_003C_003E8__locals22.isUnlock && !CS_0024_003C_003E8__locals22.isGet);
				OEOEAENPJGB.NEKENOLFAJM(!CS_0024_003C_003E8__locals22.isUnlock);
				if (!CS_0024_003C_003E8__locals22.isUnlock)
				{
					OEOEAENPJGB.MMGENNMKPJJ();
				}
				OEOEAENPJGB.NKIFDEBDADN(NMBFAHLNFFF: false);
				OEOEAENPJGB.OEHACFHOMIH(CS_0024_003C_003E8__locals22.isGet);
			}
		}
		ABDALNLHEPI.gameObject.JMHGAPHAOEO(dataById.INIJCFJPPFG.Count == 0);
		HLMNLFEDFHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		if (OMEPAANIMOH != null)
		{
			OMEPAANIMOH.IGPGPFPFPKL().gameObject.JMHGAPHAOEO(dataById.INIJCFJPPFG.Count != 0);
		}
		DGHAHCBFGPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int JJDBINEHHEK)
	{
		MNDDBMEJKKP = 0;
		JDFKIAJKFMN = JFDBEBMJNEE + 1;
		if (!LEKLOICMBMN)
		{
			if (OMEPAANIMOH == null)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(PKBHHGBHEAG.IEHPBGPBNPG - 2, (object BPNAMLNEDMJ) =>
				{
					if (!HNPDKPBBNJF.HKAJBNMPFNJ(GCPOGFDJGOK))
					{
						OMEPAANIMOH = new MJHJCPICCOD(GCPOGFDJGOK.transform, OCGOGGDCOFE: true);
						OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
						GKHIABNLNHG();
					}
				});
			}
			if (OEOEAENPJGB == null)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(PKBHHGBHEAG.IEHPBGPBNPG - 2, (object BPNAMLNEDMJ) =>
				{
					if (!HNPDKPBBNJF.HKAJBNMPFNJ(JINIKNFIPEA))
					{
						OEOEAENPJGB = new MJHJCPICCOD(JINIKNFIPEA.transform, OCGOGGDCOFE: true);
						OEOEAENPJGB.NKIFDEBDADN(NMBFAHLNFFF: false);
						GKHIABNLNHG();
					}
				});
			}
			PKBHHGBHEAG.IEHPBGPBNPG++;
			LEKLOICMBMN = true;
		}
		else
		{
			GKHIABNLNHG();
		}
	}

	[CompilerGenerated]
	private void LNKKILLGPBB(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(OEOEAENPJGB.IGPGPFPFPKL()))
		{
			OEOEAENPJGB.KJHJBEKMLPC();
		}
	}

	private void OPCPCNHNKLF(MJHJCPICCOD KDHJIKGODKG, uint CICBJAGANKJ)
	{
		if (Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA / Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH >= 1)
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeExtra);
			return;
		}
		HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
		NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KGDGPBMKNGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void CONFGLFGPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void CFHIPHDPNFF(MJHJCPICCOD KDHJIKGODKG, bool GMBJCDEDILC, bool FGHPJNKLJLD, bool FJGDAJNAHEN)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
		if (!FGHPJNKLJLD || FJGDAJNAHEN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)KDHJIKGODKG.BDAJNBJMNKM());
		}
		else if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
		{
			LPNFGIFOKLH.FCILEIKPBAI fCILEIKPBAI = new LPNFGIFOKLH.FCILEIKPBAI
			{
				JGADINCEKHB = new List<LPNFGIFOKLH.FDENLHEFCDH>
				{
					new LPNFGIFOKLH.FDENLHEFCDH
					{
						HFECNFHCGGM = KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ,
						BAGOAGCKDPI = GMBJCDEDILC,
						CBLHHMLLKCE = JDFKIAJKFMN
					}
				},
				EKNGGLBKLLF = CNDEDCDMLAG.GFBLANFBDCP
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonRewardBoxDialog, fCILEIKPBAI);
		}
		else if (GMBJCDEDILC)
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(OEGLCICNAOB.Normal, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeNone);
		}
		else
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(OEGLCICNAOB.Advance, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeNone);
		}
	}

	[CompilerGenerated]
	private void DOLFDADBOEH(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(GCPOGFDJGOK))
		{
			OMEPAANIMOH = new MJHJCPICCOD(GCPOGFDJGOK.transform, OCGOGGDCOFE: true);
			OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
			GKHIABNLNHG();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCPOGFDJGOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem");
		JINIKNFIPEA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem1");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		HLMNLFEDFHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_NormalRoot");
		DGHAHCBFGPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ConsumeExp");
		EKGBLKIFPMA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Consume");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ECCDNIIODOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty1");
	}

	public OECCNIENLFO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOOKBGAOKPC = IIHMKDNGOAA.gameObject;
		BKLNOBHICGJ();
	}

	private void GKHIABNLNHG()
	{
		if (JDFKIAJKFMN <= Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			LPMCMFDHGIG();
		}
		else
		{
			FHKCPKOGPPN();
		}
	}

	[CompilerGenerated]
	private void KOPFDNEGBAP(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(JINIKNFIPEA))
		{
			OEOEAENPJGB = new MJHJCPICCOD(JINIKNFIPEA.transform, OCGOGGDCOFE: true);
			OEOEAENPJGB.NKIFDEBDADN(NMBFAHLNFFF: false);
			GKHIABNLNHG();
		}
	}

	private void PAFNHFJBOAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JDFKIAJKFMN > Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)(JDFKIAJKFMN - (PKBHHGBHEAG.DFOKDAMPGLB - 10)) * 0.05f, (object BPNAMLNEDMJ) =>
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(OEOEAENPJGB.IGPGPFPFPKL()))
			{
				OEOEAENPJGB.KJHJBEKMLPC();
			}
		});
	}

	private void GGHONFHHLKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(EKGBLKIFPMA) && JDFKIAJKFMN > Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			FHKCPKOGPPN();
		}
	}
}
