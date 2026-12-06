using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ABOKPIAFEON
{
	[CompilerGenerated]
	private sealed class APDOHIJMLCD
	{
		public ABOKPIAFEON _003C_003E4__this;

		public bool hasRewardLevelInfo;

		public APDOHIJMLCD()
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
	private sealed class HKCBFMNHNGB
	{
		public bool isGet;

		public APDOHIJMLCD CS_0024_003C_003E8__locals1;

		internal void FKJPIGJMOBL(MJHJCPICCOD commonItem)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: true, CS_0024_003C_003E8__locals1.hasRewardLevelInfo, isGet);
		}

		public HKCBFMNHNGB()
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
	private sealed class HGAONGAFKIB
	{
		public bool hasPaidRewardLevelInfo;

		public bool isGet;

		public APDOHIJMLCD CS_0024_003C_003E8__locals2;

		internal void ICADIBANMJG(MJHJCPICCOD commonItem)
		{
			CS_0024_003C_003E8__locals2._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, hasPaidRewardLevelInfo, isGet);
		}

		public HGAONGAFKIB()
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
	private sealed class OJOMFMOFMHB
	{
		public uint item_id;

		public ABOKPIAFEON _003C_003E4__this;

		public OJOMFMOFMHB()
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

	private AMONOMMLEJI NNKEEFGPNIM;

	private bool LEKLOICMBMN;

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

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int JJDBINEHHEK)
	{
		JDFKIAJKFMN = JFDBEBMJNEE + 1;
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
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
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(CBLGHACLOKH.IEHPBGPBNPG - 2, (object BPNAMLNEDMJ) =>
				{
					if (!HNPDKPBBNJF.HKAJBNMPFNJ(GCPOGFDJGOK))
					{
						OMEPAANIMOH = new MJHJCPICCOD(GCPOGFDJGOK.transform, OCGOGGDCOFE: true);
						OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
						GKHIABNLNHG(NNKEEFGPNIM);
					}
				});
			}
			if (OEOEAENPJGB == null)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(CBLGHACLOKH.IEHPBGPBNPG - 2, (object BPNAMLNEDMJ) =>
				{
					if (!HNPDKPBBNJF.HKAJBNMPFNJ(JINIKNFIPEA))
					{
						OEOEAENPJGB = new MJHJCPICCOD(JINIKNFIPEA.transform, OCGOGGDCOFE: true);
						OEOEAENPJGB.NKIFDEBDADN(NMBFAHLNFFF: false);
						GKHIABNLNHG(NNKEEFGPNIM);
					}
				});
			}
			CBLGHACLOKH.IEHPBGPBNPG++;
			LEKLOICMBMN = true;
		}
		else
		{
			GKHIABNLNHG(NNKEEFGPNIM);
		}
	}

	private void FHKCPKOGPPN()
	{
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		DGHAHCBFGPC.gameObject.JMHGAPHAOEO(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO == Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB);
		HLMNLFEDFHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EKGBLKIFPMA.text = Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA + "/" + Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.HNJKBGPGMCB;
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(192004);
		if (OEOEAENPJGB == null)
		{
			return;
		}
		bool flag = Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB >= dataById.BNMOFKOHMOO;
		foreach (KeyValuePair<uint, uint> item in dataById.MHCMBJDGLPF)
		{
			OJOMFMOFMHB CS_0024_003C_003E8__locals5 = new OJOMFMOFMHB();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.item_id = item.Key;
			_ = item.Value;
			int iNBEPFFJIJG = (int)(flag ? (Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA / Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.HNJKBGPGMCB) : 0);
			OEOEAENPJGB.OEFDOBHINHI(CS_0024_003C_003E8__locals5.item_id, iNBEPFFJIJG, 0L);
			OEOEAENPJGB.PPCLPDHBEPJ((MJHJCPICCOD tempItem) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.OPCPCNHNKLF(tempItem, CS_0024_003C_003E8__locals5.item_id);
			});
			OEOEAENPJGB.NEKENOLFAJM(Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB < dataById.BNMOFKOHMOO);
			OEOEAENPJGB.MMGENNMKPJJ();
			OEOEAENPJGB.OEHACFHOMIH(CEBFNMDHFAA: false);
			OEOEAENPJGB.LIECKMJFODD(flag && Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA / dataById.HNJKBGPGMCB >= 1);
			OEOEAENPJGB.EMEKLHGJJBL(JMIBAFKJDJF: false);
		}
	}

	[CompilerGenerated]
	private void LAKOGGLOPFE(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(OEOEAENPJGB.IGPGPFPFPKL()))
		{
			OEOEAENPJGB.KJHJBEKMLPC();
		}
	}

	[CompilerGenerated]
	private void IIAKIKCFKMP(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(GCPOGFDJGOK))
		{
			OMEPAANIMOH = new MJHJCPICCOD(GCPOGFDJGOK.transform, OCGOGGDCOFE: true);
			OMEPAANIMOH.NKIFDEBDADN(NMBFAHLNFFF: false);
			GKHIABNLNHG(NNKEEFGPNIM);
		}
	}

	private void OPCPCNHNKLF(MJHJCPICCOD KDHJIKGODKG, uint CICBJAGANKJ)
	{
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB >= dataById.BNMOFKOHMOO && Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA / dataById.HNJKBGPGMCB >= 1)
		{
			Singleton<AFAFONNFOPA>.Instance.OOOFIFJDEME(Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeExtra, checked((int ret) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (int)(byte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC5*/;
				}
				_ = 3;
				/*Error near IL_0013: Unknown opcode: 0xE5*/;
			}));
		}
		else
		{
			HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
			NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	private void LPMCMFDHGIG()
	{
		APDOHIJMLCD aPDOHIJMLCD = new APDOHIJMLCD();
		aPDOHIJMLCD._003C_003E4__this = this;
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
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
		IIELBLPBLKC.SetBool("CurrentLevel", Singleton<AFAFONNFOPA>.Instance.NLDIEBOKMDP.Count == JDFKIAJKFMN);
		ALECGJNLLNK.text = $"{JDFKIAJKFMN:D2}";
		aPDOHIJMLCD.hasRewardLevelInfo = Singleton<AFAFONNFOPA>.Instance.NLDIEBOKMDP.TryGetValue((uint)JDFKIAJKFMN, out var _);
		if (OMEPAANIMOH != null)
		{
			foreach (KeyValuePair<uint, uint> item in dataById2.INIJCFJPPFG)
			{
				HKCBFMNHNGB CS_0024_003C_003E8__locals16 = new HKCBFMNHNGB();
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1 = aPDOHIJMLCD;
				uint key = item.Key;
				int value2 = (int)item.Value;
				CS_0024_003C_003E8__locals16.isGet = Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: true, (uint)JDFKIAJKFMN);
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
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		if (OEOEAENPJGB != null)
		{
			foreach (KeyValuePair<uint, uint> item2 in dataById2.LCMNOPGILLF)
			{
				HGAONGAFKIB CS_0024_003C_003E8__locals19 = new HGAONGAFKIB();
				CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2 = aPDOHIJMLCD;
				uint key2 = item2.Key;
				int value3 = (int)item2.Value;
				CS_0024_003C_003E8__locals19.isGet = Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)JDFKIAJKFMN);
				CS_0024_003C_003E8__locals19.hasPaidRewardLevelInfo = CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.hasRewardLevelInfo && iNCOCGJCMFI != INCOCGJCMFI.Base && iNCOCGJCMFI != INCOCGJCMFI.None;
				OEOEAENPJGB.OEFDOBHINHI(key2, value3, 0L);
				OEOEAENPJGB.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
				{
					CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2._003C_003E4__this.CFHIPHDPNFF(commonItem, GMBJCDEDILC: false, CS_0024_003C_003E8__locals19.hasPaidRewardLevelInfo, CS_0024_003C_003E8__locals19.isGet);
				});
				bool jMIBAFKJDJF2 = HOMJKCMHFCE.OMFPOKKFHHO(key2).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
				OEOEAENPJGB.LIECKMJFODD(JMIBAFKJDJF: false);
				OEOEAENPJGB.EMEKLHGJJBL(jMIBAFKJDJF2);
				if (CS_0024_003C_003E8__locals19.hasPaidRewardLevelInfo)
				{
					OEOEAENPJGB.NEKENOLFAJM(OLNJLCGMCGL: false);
					OEOEAENPJGB.LIECKMJFODD(!CS_0024_003C_003E8__locals19.isGet);
				}
				else
				{
					OEOEAENPJGB.NEKENOLFAJM(OLNJLCGMCGL: true);
					OEOEAENPJGB.MMGENNMKPJJ();
				}
				OEOEAENPJGB.NKIFDEBDADN(NMBFAHLNFFF: false);
				OEOEAENPJGB.OEHACFHOMIH(CS_0024_003C_003E8__locals19.isGet);
			}
		}
		ABDALNLHEPI.gameObject.JMHGAPHAOEO(dataById2.INIJCFJPPFG.Count == 0);
		HLMNLFEDFHD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		if (OMEPAANIMOH != null)
		{
			OMEPAANIMOH.IGPGPFPFPKL().gameObject.JMHGAPHAOEO(dataById2.INIJCFJPPFG.Count != 0);
		}
		DGHAHCBFGPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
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
			PPHIKOMMHJB item = new PPHIKOMMHJB
			{
				HFECNFHCGGM = KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ,
				BAGOAGCKDPI = GMBJCDEDILC,
				CBLHHMLLKCE = JDFKIAJKFMN
			};
			CBLGHACLOKH.BIKEAGGNKOO = PNNKLEKEGNE.BpSingle;
			GGPDEHLKGJJ gGPDEHLKGJJ = new GGPDEHLKGJJ();
			gGPDEHLKGJJ.LFMDPFKOOMA.Add(item);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassRewardBoxDialog, gGPDEHLKGJJ);
			return;
		}
		if (GMBJCDEDILC)
		{
			Singleton<AFAFONNFOPA>.Instance.OOOFIFJDEME(INCOCGJCMFI.Base, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeNone, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
					});
				}
			});
			return;
		}
		Singleton<AFAFONNFOPA>.Instance.OOOFIFJDEME(Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF, (uint)JDFKIAJKFMN, HBDLCJFLECG.GetTypeNone, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				});
			}
		});
	}

	public ABOKPIAFEON(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOOKBGAOKPC = IIHMKDNGOAA.gameObject;
		BKLNOBHICGJ();
	}

	private void KGDGPBMKNGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Invalid branch target*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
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

	private void PAFNHFJBOAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JDFKIAJKFMN > Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)(JDFKIAJKFMN - (CBLGHACLOKH.DFOKDAMPGLB - 10)) * 0.05f, (object BPNAMLNEDMJ) =>
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(OEOEAENPJGB.IGPGPFPFPKL()))
			{
				OEOEAENPJGB.KJHJBEKMLPC();
			}
		});
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1184u, CONFGLFGPBC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1185u, GGHONFHHLKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1186u, PAFNHFJBOAP);
	}

	private void CONFGLFGPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void FHIHMBLEPHE(object BPNAMLNEDMJ)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(JINIKNFIPEA))
		{
			OEOEAENPJGB = new MJHJCPICCOD(JINIKNFIPEA.transform, OCGOGGDCOFE: true);
			OEOEAENPJGB.NKIFDEBDADN(NMBFAHLNFFF: false);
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
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1184u, CONFGLFGPBC);
		Singleton<MessageSystemEx>.Instance.AddListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.AddListener(1185u, GGHONFHHLKP);
		Singleton<MessageSystemEx>.Instance.AddListener(1186u, PAFNHFJBOAP);
	}

	private void GGHONFHHLKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(EKGBLKIFPMA) && JDFKIAJKFMN > Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			FHKCPKOGPPN();
		}
	}
}
