using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOGKMBEMHIB
{
	[CompilerGenerated]
	private sealed class DKFNGNBKIHF
	{
		public GOGKMBEMHIB _003C_003E4__this;

		public bool hasRewardLevelInfo;

		public DKFNGNBKIHF()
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
	private sealed class GIPLDGNFPGD
	{
		public bool isGet;

		public DKFNGNBKIHF CS_0024_003C_003E8__locals1;

		public GIPLDGNFPGD()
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

		internal void FKJPIGJMOBL(MJHJCPICCOD commonItem)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: true, CS_0024_003C_003E8__locals1.hasRewardLevelInfo, isGet);
		}
	}

	[CompilerGenerated]
	private sealed class LAPFNIIMIDE
	{
		public bool hasPaidRewardLevelInfo;

		public bool isGet;

		public DKFNGNBKIHF CS_0024_003C_003E8__locals2;

		public LAPFNIIMIDE()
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
			CS_0024_003C_003E8__locals2._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, hasPaidRewardLevelInfo, isGet);
		}
	}

	[CompilerGenerated]
	private sealed class ELGEAMHDGBE
	{
		public uint item_id;

		public GOGKMBEMHIB _003C_003E4__this;

		internal void LIABOIJEICH(MJHJCPICCOD tempItem)
		{
			_003C_003E4__this.OPCPCNHNKLF(tempItem, item_id);
		}

		public ELGEAMHDGBE()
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

	private GameObject EOOKBGAOKPC;

	private int JDFKIAJKFMN;

	private List<MJHJCPICCOD> ABBEFKFDCIJ = new List<MJHJCPICCOD>();

	private MJHJCPICCOD OMEPAANIMOH;

	private AMONOMMLEJI NNKEEFGPNIM;

	private bool LEKLOICMBMN;

	private int ENOJPDICOBM = 2;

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

	private RectTransform BAKEHIPJECP;

	private void FHKCPKOGPPN()
	{
		uint num = Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		DGHAHCBFGPC.gameObject.JMHGAPHAOEO(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO == Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB);
		HLMNLFEDFHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BAKEHIPJECP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		EKGBLKIFPMA.text = Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA + "/" + Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.HNJKBGPGMCB;
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(192004);
		if (ABBEFKFDCIJ.Count < ENOJPDICOBM)
		{
			return;
		}
		bool flag = Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB >= dataById.BNMOFKOHMOO;
		int num2 = 0;
		foreach (KeyValuePair<uint, uint> item in dataById.MHCMBJDGLPF)
		{
			ELGEAMHDGBE CS_0024_003C_003E8__locals5 = new ELGEAMHDGBE();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			if (num2 >= ENOJPDICOBM)
			{
				break;
			}
			MJHJCPICCOD mJHJCPICCOD = ABBEFKFDCIJ.get_Item(num2);
			num2++;
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			CS_0024_003C_003E8__locals5.item_id = item.Key;
			_ = item.Value;
			mJHJCPICCOD.OEFDOBHINHI(INBEPFFJIJG: (int)(flag ? (Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA / Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.HNJKBGPGMCB) : 0), IHCHOJFOAAJ: CS_0024_003C_003E8__locals5.item_id, FLHJHNHEODB: 0L);
			mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD tempItem) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.OPCPCNHNKLF(tempItem, CS_0024_003C_003E8__locals5.item_id);
			});
			mJHJCPICCOD.NEKENOLFAJM(Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB < dataById.BNMOFKOHMOO);
			mJHJCPICCOD.MMGENNMKPJJ();
			mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: false);
			mJHJCPICCOD.LIECKMJFODD(flag && Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA / dataById.HNJKBGPGMCB >= 1);
			mJHJCPICCOD.EMEKLHGJJBL(JMIBAFKJDJF: false);
		}
		for (int num3 = num2; num3 < ABBEFKFDCIJ.Count; num3++)
		{
			ABBEFKFDCIJ.get_Item(num3).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	private void PAFNHFJBOAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JDFKIAJKFMN > Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)(JDFKIAJKFMN - (POPBKJOCPNH.DFOKDAMPGLB - 10)) * 0.05f, (object BPNAMLNEDMJ) =>
		{
			for (int i = 0; i < ABBEFKFDCIJ.Count; i++)
			{
				if (!HNPDKPBBNJF.HKAJBNMPFNJ(ABBEFKFDCIJ.get_Item(i).IGPGPFPFPKL()) && ABBEFKFDCIJ.get_Item(i).GGAMCFHBHBP())
				{
					ABBEFKFDCIJ.get_Item(i).KJHJBEKMLPC();
				}
			}
		});
	}

	private void GKHIABNLNHG(AMONOMMLEJI DNEIMDPHAFN)
	{
		if (NNKEEFGPNIM != null)
		{
			if (JDFKIAJKFMN <= DNEIMDPHAFN.BNMOFKOHMOO)
			{
				LPMCMFDHGIG();
			}
			else
			{
				FHKCPKOGPPN();
			}
		}
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void GGHONFHHLKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(EKGBLKIFPMA) && JDFKIAJKFMN > Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			FHKCPKOGPPN();
		}
	}

	private void CONFGLFGPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xE6*/;
	}

	private void OPCPCNHNKLF(MJHJCPICCOD KDHJIKGODKG, uint CICBJAGANKJ)
	{
		uint num = Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB >= dataById.BNMOFKOHMOO && Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA / dataById.HNJKBGPGMCB >= 1)
		{
			Singleton<OPGCIHCJCFK>.Instance.OOOFIFJDEME(Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeExtra, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					Singleton<MessageSystemEx>.Instance.SendMessage(41907u, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(41902u, null);
				}
			});
		}
		else
		{
			HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
			NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	[CompilerGenerated]
	private void KOPFDNEGBAP(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(JINIKNFIPEA))
		{
			for (int i = 0; i < ENOJPDICOBM; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(JINIKNFIPEA.transform, OCGOGGDCOFE: true);
				mJHJCPICCOD.NKIFDEBDADN(NMBFAHLNFFF: false);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: false);
				ABBEFKFDCIJ.Add(mJHJCPICCOD);
			}
			GKHIABNLNHG(NNKEEFGPNIM);
		}
	}

	private void KGDGPBMKNGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xE6*/;
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41907u, CONFGLFGPBC);
		Singleton<MessageSystemEx>.Instance.AddListener(41907u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.AddListener(41904u, GGHONFHHLKP);
		Singleton<MessageSystemEx>.Instance.AddListener(41913u, PAFNHFJBOAP);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41907u, CONFGLFGPBC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41907u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41904u, GGHONFHHLKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41913u, PAFNHFJBOAP);
	}

	public GOGKMBEMHIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOOKBGAOKPC = IIHMKDNGOAA.gameObject;
		BKLNOBHICGJ();
	}

	[CompilerGenerated]
	private void DOLFDADBOEH(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(GCPOGFDJGOK))
		{
			OMEPAANIMOH = new MJHJCPICCOD(GCPOGFDJGOK.transform, OCGOGGDCOFE: true);
			OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
			GKHIABNLNHG(NNKEEFGPNIM);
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
		BAKEHIPJECP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gap");
	}

	private void CFHIPHDPNFF(MJHJCPICCOD KDHJIKGODKG, bool GMBJCDEDILC, bool FGHPJNKLJLD, bool FJGDAJNAHEN)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
		if (!FGHPJNKLJLD || FJGDAJNAHEN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)KDHJIKGODKG.BDAJNBJMNKM());
			return;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
		{
			IFCKMMPKKGO item = new IFCKMMPKKGO
			{
				HFECNFHCGGM = KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ,
				BAGOAGCKDPI = GMBJCDEDILC,
				CBLHHMLLKCE = JDFKIAJKFMN
			};
			POPBKJOCPNH.BIKEAGGNKOO = JFFEAFNCKDN.BpSingle;
			DFPFMBPDGOM dFPFMBPDGOM = new DFPFMBPDGOM();
			dFPFMBPDGOM.LFMDPFKOOMA.Add(item);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog, dFPFMBPDGOM);
			return;
		}
		if (GMBJCDEDILC)
		{
			Singleton<OPGCIHCJCFK>.Instance.OOOFIFJDEME(INCOCGJCMFI.Base, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeNone, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
					{
						_ = 4;
						/*Error near IL_0001: Unknown opcode: 0xEC*/;
					});
				}
			});
			return;
		}
		Singleton<OPGCIHCJCFK>.Instance.OOOFIFJDEME(Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeNone, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				});
			}
		});
	}

	private void LPMCMFDHGIG()
	{
		DKFNGNBKIHF dKFNGNBKIHF = new DKFNGNBKIHF();
		dKFNGNBKIHF._003C_003E4__this = this;
		uint num = Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		uint num2 = dataById.LDEGPPKONFJ;
		HOEEDENLMHN dataById2 = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(num2 * 1000 + JDFKIAJKFMN);
		if (dataById2 == null)
		{
			return;
		}
		IIELBLPBLKC.SetBool("CurrentLevel", Singleton<OPGCIHCJCFK>.Instance.NLDIEBOKMDP.Count == JDFKIAJKFMN);
		ALECGJNLLNK.text = $"{JDFKIAJKFMN:D2}";
		dKFNGNBKIHF.hasRewardLevelInfo = Singleton<OPGCIHCJCFK>.Instance.NLDIEBOKMDP.TryGetValue((uint)JDFKIAJKFMN, out var _);
		if (OMEPAANIMOH != null)
		{
			foreach (KeyValuePair<uint, uint> item in dataById2.INIJCFJPPFG)
			{
				GIPLDGNFPGD CS_0024_003C_003E8__locals16 = new GIPLDGNFPGD();
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1 = dKFNGNBKIHF;
				uint key = item.Key;
				int value2 = (int)item.Value;
				CS_0024_003C_003E8__locals16.isGet = Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(BPLAIKECKJD: true, (uint)JDFKIAJKFMN);
				OMEPAANIMOH.OEFDOBHINHI(key, value2, 0L);
				OMEPAANIMOH.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
				{
					CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: true, CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1.hasRewardLevelInfo, CS_0024_003C_003E8__locals16.isGet);
				});
				bool jMIBAFKJDJF = HOMJKCMHFCE.OMFPOKKFHHO(key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
				OMEPAANIMOH.EMEKLHGJJBL(jMIBAFKJDJF);
				OMEPAANIMOH.LIECKMJFODD(JMIBAFKJDJF: false);
				if (CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1.hasRewardLevelInfo)
				{
					OMEPAANIMOH.LIECKMJFODD(!CS_0024_003C_003E8__locals16.isGet);
					OMEPAANIMOH.NEKENOLFAJM(OLNJLCGMCGL: false);
				}
				else
				{
					OMEPAANIMOH.NEKENOLFAJM(OLNJLCGMCGL: true);
					OMEPAANIMOH.MMGENNMKPJJ();
				}
				OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
				OMEPAANIMOH.OEHACFHOMIH(CS_0024_003C_003E8__locals16.isGet);
			}
		}
		INCOCGJCMFI iNCOCGJCMFI = Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF;
		if (ABBEFKFDCIJ.Count >= ENOJPDICOBM)
		{
			for (int num3 = 0; num3 < dataById2.FJAKANCAHKB.OMLJOLDNBOE.Count && num3 < ENOJPDICOBM; num3++)
			{
				uint num4 = dataById2.FJAKANCAHKB.OMLJOLDNBOE[num3];
				if (dataById2.LCMNOPGILLF.TryGetValue(num4, out var value3))
				{
					LAPFNIIMIDE CS_0024_003C_003E8__locals19 = new LAPFNIIMIDE();
					CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2 = dKFNGNBKIHF;
					MJHJCPICCOD mJHJCPICCOD = ABBEFKFDCIJ.get_Item(num3);
					mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
					CS_0024_003C_003E8__locals19.isGet = Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)JDFKIAJKFMN);
					CS_0024_003C_003E8__locals19.hasPaidRewardLevelInfo = CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.hasRewardLevelInfo && iNCOCGJCMFI != INCOCGJCMFI.Base && iNCOCGJCMFI != INCOCGJCMFI.None;
					mJHJCPICCOD.OEFDOBHINHI(num4, (int)value3, 0L);
					mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
					{
						CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, CS_0024_003C_003E8__locals19.hasPaidRewardLevelInfo, CS_0024_003C_003E8__locals19.isGet);
					});
					bool jMIBAFKJDJF2 = HOMJKCMHFCE.OMFPOKKFHHO(num4).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
					mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: false);
					mJHJCPICCOD.EMEKLHGJJBL(jMIBAFKJDJF2);
					if (CS_0024_003C_003E8__locals19.hasPaidRewardLevelInfo)
					{
						mJHJCPICCOD.NEKENOLFAJM(OLNJLCGMCGL: false);
						mJHJCPICCOD.LIECKMJFODD(!CS_0024_003C_003E8__locals19.isGet);
					}
					else
					{
						mJHJCPICCOD.NEKENOLFAJM(OLNJLCGMCGL: true);
						mJHJCPICCOD.MMGENNMKPJJ();
					}
					mJHJCPICCOD.NKIFDEBDADN(NMBFAHLNFFF: false);
					mJHJCPICCOD.OEHACFHOMIH(CS_0024_003C_003E8__locals19.isGet);
				}
			}
			for (int num5 = dataById2.FJAKANCAHKB.OMLJOLDNBOE.Count; num5 < ABBEFKFDCIJ.Count; num5++)
			{
				ABBEFKFDCIJ.get_Item(num5).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
		}
		ABDALNLHEPI.gameObject.JMHGAPHAOEO(dataById2.INIJCFJPPFG.Count == 0);
		HLMNLFEDFHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		BAKEHIPJECP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (OMEPAANIMOH != null)
		{
			OMEPAANIMOH.IGPGPFPFPKL().gameObject.JMHGAPHAOEO(dataById2.INIJCFJPPFG.Count != 0);
		}
		DGHAHCBFGPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	[CompilerGenerated]
	private void LNKKILLGPBB(object BPNAMLNEDMJ)
	{
		for (int i = 0; i < ABBEFKFDCIJ.Count; i++)
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(ABBEFKFDCIJ.get_Item(i).IGPGPFPFPKL()) && ABBEFKFDCIJ.get_Item(i).GGAMCFHBHBP())
			{
				ABBEFKFDCIJ.get_Item(i).KJHJBEKMLPC();
			}
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int JJDBINEHHEK)
	{
		JDFKIAJKFMN = JFDBEBMJNEE + 1;
		uint num = Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		NNKEEFGPNIM = dataById;
		if (!LEKLOICMBMN)
		{
			if (OMEPAANIMOH == null)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(POPBKJOCPNH.IEHPBGPBNPG - 2, (object BPNAMLNEDMJ) =>
				{
					if (!HNPDKPBBNJF.HKAJBNMPFNJ(GCPOGFDJGOK))
					{
						OMEPAANIMOH = new MJHJCPICCOD(GCPOGFDJGOK.transform, OCGOGGDCOFE: true);
						OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
						GKHIABNLNHG(NNKEEFGPNIM);
					}
				});
			}
			if (ABBEFKFDCIJ.Count <= 0)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(POPBKJOCPNH.IEHPBGPBNPG - 2, (object BPNAMLNEDMJ) =>
				{
					if (!HNPDKPBBNJF.HKAJBNMPFNJ(JINIKNFIPEA))
					{
						for (int i = 0; i < ENOJPDICOBM; i++)
						{
							MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(JINIKNFIPEA.transform, OCGOGGDCOFE: true);
							mJHJCPICCOD.NKIFDEBDADN(NMBFAHLNFFF: false);
							mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: false);
							ABBEFKFDCIJ.Add(mJHJCPICCOD);
						}
						GKHIABNLNHG(NNKEEFGPNIM);
					}
				});
			}
			POPBKJOCPNH.IEHPBGPBNPG++;
			LEKLOICMBMN = true;
		}
		else
		{
			GKHIABNLNHG(NNKEEFGPNIM);
		}
	}
}
