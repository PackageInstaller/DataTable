using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using GF2.Message;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.UI;

public class IJEJOMCEIAJ
{
	[CompilerGenerated]
	private sealed class COJIDJEEAOJ
	{
		public Action confirmCallback;

		internal void GIGMGMCMHEJ(object code)
		{
			confirmCallback?.Invoke();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
			if (mCCHHLJGDBF != null)
			{
				if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == LODPNJFOIBN.UIStorePanelV2.GetHashCode())
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1381u, null);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5102);
				}
			}
		}

		public COJIDJEEAOJ()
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
	private sealed class GFAAGINDMIL
	{
		public LDLDDKKCPLH good;

		public uint[] selectedItems;

		public int num;

		public FPMEMJGMAJF buyCallback;

		internal void DNGGKHJDECN(int errorCode)
		{
			if (errorCode == -1000001)
			{
				FPOHBKNOFAC(good, selectedItems, num, buyCallback);
			}
		}

		public GFAAGINDMIL()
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
	private sealed class AEEKAGMIPMB
	{
		public uint realPrice;

		public uint[] selectedItems;

		public LDLDDKKCPLH good;

		public int num;

		public FPMEMJGMAJF buyCallback;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void LKFPMJFMHAM()
		{
			FPOHBKNOFAC(good, selectedItems, num, buyCallback, (int)realPrice);
		}

		internal void LJLICMOGPDH(int errorCode)
		{
			if (errorCode == -1000001)
			{
				FPOHBKNOFAC(good, selectedItems, num, buyCallback, (int)realPrice);
			}
		}

		public AEEKAGMIPMB()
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
	private sealed class KHPMLBMHKCB
	{
		public double need;

		public AEEKAGMIPMB CS_0024_003C_003E8__locals1;

		public KHPMLBMHKCB()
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

		internal void EFCCOJIIFIN()
		{
			if (need < 0.0)
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(99u, CS_0024_003C_003E8__locals1.realPrice, (uint)Math.Abs(need), CS_0024_003C_003E8__locals1.selectedItems, (int errorCode) =>
				{
					if (errorCode == -1000001)
					{
						FPOHBKNOFAC(CS_0024_003C_003E8__locals1.good, CS_0024_003C_003E8__locals1.selectedItems, CS_0024_003C_003E8__locals1.num, CS_0024_003C_003E8__locals1.buyCallback, (int)CS_0024_003C_003E8__locals1.realPrice);
					}
				});
			}
			else
			{
				FPOHBKNOFAC(CS_0024_003C_003E8__locals1.good, CS_0024_003C_003E8__locals1.selectedItems, CS_0024_003C_003E8__locals1.num, CS_0024_003C_003E8__locals1.buyCallback, (int)CS_0024_003C_003E8__locals1.realPrice);
			}
		}
	}

	[CompilerGenerated]
	private sealed class BAFCNPJBAHC
	{
		public FPMEMJGMAJF buyCallback;

		internal void DJOLKPPGDPH(int errorCode)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		}

		internal void MEEAMKPHKAB(int errorCode)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		}

		public BAFCNPJBAHC()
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
	private sealed class HAAGDFKNACD
	{
		public bool clearDrop;

		public uint clotheId;

		public Action callback;

		internal void OPEOFCFGHMH()
		{
			if (clearDrop)
			{
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(41601u, null);
			if (Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinDisplayPanel, new CNCEALCBMHN.BMIMLJOBMMN(clotheId, callback)) == null)
			{
				callback?.Invoke();
			}
		}

		public HAAGDFKNACD()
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

	public const int FJBHJALCDNG = 7;

	public const int EBIEJBCKNLN = 99;

	public const int KIBJIDBKAFG = 0;

	public const PJOKPBJCEIJ.IBHEFAGGOHF GLBOJFPEHPI = PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes;

	public static Color IHDJGPIMJDC = new Color(1f, 1f, 1f, 78f / 255f);

	public static Color CJMOIHGINBA = new Color(1f, 206f / 255f, 159f / 255f, 1f);

	private static void HOLNGGADBOO(LDLDDKKCPLH NLFIDFJFIHP, uint[] AMFONDPKKJB, int INBEPFFJIJG, FPMEMJGMAJF EPBOJJNFDEI, Action HIKJKHCOBPC, int LJIKGLFJAPD = -1)
	{
		GFAAGINDMIL CS_0024_003C_003E8__locals15 = new GFAAGINDMIL();
		CS_0024_003C_003E8__locals15.good = NLFIDFJFIHP;
		CS_0024_003C_003E8__locals15.selectedItems = AMFONDPKKJB;
		CS_0024_003C_003E8__locals15.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals15.buyCallback = EPBOJJNFDEI;
		KHLHEMECDPM kHLHEMECDPM = CS_0024_003C_003E8__locals15.good.NDNLKANMBJF();
		uint num = 0u;
		num = ((LJIKGLFJAPD >= 0) ? ((uint)LJIKGLFJAPD) : CS_0024_003C_003E8__locals15.good.LJIKGLFJAPD);
		if (kHLHEMECDPM.LCHJEDDDPLP == IBFNELNNCPO.CreditFree.GetHashCode())
		{
			if (BNGMAKOMKFF.DLLEKFKKMOH < num)
			{
				OALOAIOFAPG(num - BNGMAKOMKFF.DLLEKFKKMOH);
				return;
			}
			double num2 = BNGMAKOMKFF.DLJHOOHKDDC - num;
			if (num2 < 0.0)
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(99u, num, (uint)Math.Abs(num2), CS_0024_003C_003E8__locals15.selectedItems, (int errorCode) =>
				{
					if (errorCode == -1000001)
					{
						FPOHBKNOFAC(CS_0024_003C_003E8__locals15.good, CS_0024_003C_003E8__locals15.selectedItems, CS_0024_003C_003E8__locals15.num, CS_0024_003C_003E8__locals15.buyCallback);
					}
				});
				return;
			}
		}
		FPOHBKNOFAC(CS_0024_003C_003E8__locals15.good, CS_0024_003C_003E8__locals15.selectedItems, CS_0024_003C_003E8__locals15.num, CS_0024_003C_003E8__locals15.buyCallback, (int)num);
	}

	public static void MEIHNLPJNHI(Text JCKOGCADFHO, LDLDDKKCPLH AEMNBFLDPLA, bool OMKFBHMOIEK = true, bool CFOJHNMJGBJ = true)
	{
		JCKOGCADFHO.text = ICJLPMGJOLA(AEMNBFLDPLA, OMKFBHMOIEK, CFOJHNMJGBJ);
	}

	public static void IPEBKKMJKGB(LDLDDKKCPLH NLFIDFJFIHP, uint[] AMFONDPKKJB, int INBEPFFJIJG, FPMEMJGMAJF EPBOJJNFDEI, Action HIKJKHCOBPC = null, int LJIKGLFJAPD = -1)
	{
		KHLHEMECDPM kHLHEMECDPM = NLFIDFJFIHP.NDNLKANMBJF();
		if (LJIKGLFJAPD < 0)
		{
			LJIKGLFJAPD = (int)NLFIDFJFIHP.LJIKGLFJAPD;
		}
		if (kHLHEMECDPM.LCHJEDDDPLP == IBFNELNNCPO.CreditFree.GetHashCode() || kHLHEMECDPM.LCHJEDDDPLP == IBFNELNNCPO.Diamond.GetHashCode() || (kHLHEMECDPM.LCHJEDDDPLP == IBFNELNNCPO.CreditPay.GetHashCode() && LJIKGLFJAPD != 0))
		{
			if (LKPKEOCIFAI.MBKHPJMFDEC.EPNBCNNBCHI != 0)
			{
				JGNNLCAJHFF(NLFIDFJFIHP, AMFONDPKKJB, INBEPFFJIJG, EPBOJJNFDEI, HIKJKHCOBPC, LJIKGLFJAPD);
			}
			else
			{
				HOLNGGADBOO(NLFIDFJFIHP, AMFONDPKKJB, INBEPFFJIJG, EPBOJJNFDEI, HIKJKHCOBPC, LJIKGLFJAPD);
			}
		}
		else if (kHLHEMECDPM.LCHJEDDDPLP == 0)
		{
			Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(kHLHEMECDPM.IHCHOJFOAAJ, checked((int errorCode) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC1*/;
			}));
		}
		else
		{
			FPOHBKNOFAC(NLFIDFJFIHP, AMFONDPKKJB, INBEPFFJIJG, EPBOJJNFDEI, LJIKGLFJAPD);
		}
	}

	public static string ICJLPMGJOLA(LDLDDKKCPLH AEMNBFLDPLA, bool OMKFBHMOIEK = true, bool CFOJHNMJGBJ = true)
	{
		string text = "";
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			text = (OMKFBHMOIEK ? HOMJKCMHFCE.OEFJKLGKDEC(600010) : "");
			if (OMKFBHMOIEK & CFOJHNMJGBJ)
			{
				string text2 = (AEMNBFLDPLA.JOPFAHLGKHJ ? AEMNBFLDPLA.KDGKKGHHEIN : AEMNBFLDPLA.BNHKCGFHEPN);
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + "(" + text2 + ")";
				}
			}
		}
		else
		{
			text = $"-{LHLGKEEAPFJ(AEMNBFLDPLA)}%";
			if (CFOJHNMJGBJ)
			{
				string text3 = (AEMNBFLDPLA.JOPFAHLGKHJ ? AEMNBFLDPLA.KDGKKGHHEIN : AEMNBFLDPLA.BNHKCGFHEPN);
				if (!string.IsNullOrEmpty(text3))
				{
					text = text + "(" + text3 + ")";
				}
			}
		}
		return text;
	}

	public static uint LHLGKEEAPFJ(LDLDDKKCPLH AEMNBFLDPLA)
	{
		uint num = 0u;
		uint num2 = 0u;
		if (AEMNBFLDPLA.JOPFAHLGKHJ && AEMNBFLDPLA.LJIKGLFJAPD != AEMNBFLDPLA.KLKBGNEDFOE)
		{
			num = (AEMNBFLDPLA.KLKBGNEDFOE - AEMNBFLDPLA.LJIKGLFJAPD) * 100 / AEMNBFLDPLA.KLKBGNEDFOE;
		}
		if (AEMNBFLDPLA.OBEKMJGNOBK && AEMNBFLDPLA.PEADMHHFIIH != AEMNBFLDPLA.MLOBLCNLMEO())
		{
			num2 = (AEMNBFLDPLA.MLOBLCNLMEO() - AEMNBFLDPLA.PEADMHHFIIH) * 100 / AEMNBFLDPLA.MLOBLCNLMEO();
		}
		if (num <= num2)
		{
			return num2;
		}
		return num;
	}

	public static void GOPHIEEKEKN(Action OHGNMLCHPAA = null)
	{
		COJIDJEEAOJ CS_0024_003C_003E8__locals2 = new COJIDJEEAOJ();
		CS_0024_003C_003E8__locals2.confirmCallback = OHGNMLCHPAA;
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(106023), null, (object code) =>
		{
			CS_0024_003C_003E8__locals2.confirmCallback?.Invoke();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
			if (mCCHHLJGDBF != null)
			{
				if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == LODPNJFOIBN.UIStorePanelV2.GetHashCode())
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1381u, null);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5102);
				}
			}
		});
	}

	public IJEJOMCEIAJ()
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

	public static bool DOBIOMLKJKE(uint IAILEOGEMGE)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IAILEOGEMGE);
		if (dataById == null || dataById.KKGGKKJLEFG < 5)
		{
			return false;
		}
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.AHIMLLJCLLP) == null)
		{
			return false;
		}
		return Singleton<NMNOFEHKGAE>.Instance.GCKEKIHDCJN;
	}

	public static void GBIJOANOOKI(uint CABMHIFLLGP, Action JJKNCOLEFOO = null)
	{
		if (Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITeamDisplayPanel, new ILNNNFPNALP.FCNMJKKKEGJ
		{
			CABMHIFLLGP = CABMHIFLLGP,
			JJKNCOLEFOO = JJKNCOLEFOO
		}) == null)
		{
			JJKNCOLEFOO?.Invoke();
		}
	}

	private static void FPOHBKNOFAC(LDLDDKKCPLH MONHIAFDPBF, uint[] AMFONDPKKJB, int INBEPFFJIJG, FPMEMJGMAJF EPBOJJNFDEI, int LJIKGLFJAPD = -1)
	{
		BAFCNPJBAHC CS_0024_003C_003E8__locals1 = new BAFCNPJBAHC();
		CS_0024_003C_003E8__locals1.buyCallback = EPBOJJNFDEI;
		uint mJBHKKOHIMM = MONHIAFDPBF.NDNLKANMBJF().IHCHOJFOAAJ;
		if (LJIKGLFJAPD < 0)
		{
			LJIKGLFJAPD = (int)MONHIAFDPBF.LJIKGLFJAPD;
		}
		if (AMFONDPKKJB != null)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(mJBHKKOHIMM, AMFONDPKKJB, (int errorCode) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (short)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			});
			return;
		}
		uint iNBEPFFJIJG = ((INBEPFFJIJG < 1) ? 1u : ((uint)INBEPFFJIJG));
		Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(mJBHKKOHIMM, (uint)LJIKGLFJAPD, iNBEPFFJIJG, null, (int errorCode) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		});
	}

	private static void JGNNLCAJHFF(LDLDDKKCPLH NLFIDFJFIHP, uint[] AMFONDPKKJB, int INBEPFFJIJG, FPMEMJGMAJF EPBOJJNFDEI, Action HIKJKHCOBPC, int LJIKGLFJAPD = -1)
	{
		AEEKAGMIPMB CS_0024_003C_003E8__locals39 = new AEEKAGMIPMB();
		CS_0024_003C_003E8__locals39.selectedItems = AMFONDPKKJB;
		CS_0024_003C_003E8__locals39.good = NLFIDFJFIHP;
		CS_0024_003C_003E8__locals39.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals39.buyCallback = EPBOJJNFDEI;
		KHLHEMECDPM kHLHEMECDPM = CS_0024_003C_003E8__locals39.good.NDNLKANMBJF();
		CS_0024_003C_003E8__locals39.realPrice = 0u;
		if (LJIKGLFJAPD < 0)
		{
			CS_0024_003C_003E8__locals39.realPrice = CS_0024_003C_003E8__locals39.good.LJIKGLFJAPD;
		}
		else
		{
			CS_0024_003C_003E8__locals39.realPrice = (uint)LJIKGLFJAPD;
		}
		if (kHLHEMECDPM.LCHJEDDDPLP == IBFNELNNCPO.CreditFree.GetHashCode())
		{
			KHPMLBMHKCB CS_0024_003C_003E8__locals44 = new KHPMLBMHKCB();
			CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals39;
			if (BNGMAKOMKFF.DLLEKFKKMOH < CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice)
			{
				OALOAIOFAPG(CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice - BNGMAKOMKFF.DLLEKFKKMOH);
				return;
			}
			CS_0024_003C_003E8__locals44.need = BNGMAKOMKFF.DLJHOOHKDDC - CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice;
			Action lCFOKDFLPPJ = () =>
			{
				if (CS_0024_003C_003E8__locals44.need < 0.0)
				{
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(99u, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice, (uint)Math.Abs(CS_0024_003C_003E8__locals44.need), CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.selectedItems, (int errorCode) =>
					{
						if (errorCode == -1000001)
						{
							FPOHBKNOFAC(CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.good, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.selectedItems, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.num, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.buyCallback, (int)CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice);
						}
					});
				}
				else
				{
					FPOHBKNOFAC(CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.good, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.selectedItems, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.num, CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.buyCallback, (int)CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice);
				}
			};
			PILPKCJKOIJ.NBGBLNJCFAK lCHDHKPOFMB = new PILPKCJKOIJ.NBGBLNJCFAK((int)CS_0024_003C_003E8__locals44.CS_0024_003C_003E8__locals1.realPrice, (int)kHLHEMECDPM.LCHJEDDDPLP, lCFOKDFLPPJ);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIJapanCreditConsumeDialog, lCHDHKPOFMB);
		}
		else if (kHLHEMECDPM.LCHJEDDDPLP == IBFNELNNCPO.CreditPay.GetHashCode())
		{
			if (BNGMAKOMKFF.NGDOPHJFNLO < CS_0024_003C_003E8__locals39.realPrice)
			{
				OALOAIOFAPG(CS_0024_003C_003E8__locals39.realPrice - BNGMAKOMKFF.DLLEKFKKMOH);
				return;
			}
			Action lCFOKDFLPPJ2 = () =>
			{
				FPOHBKNOFAC(CS_0024_003C_003E8__locals39.good, CS_0024_003C_003E8__locals39.selectedItems, CS_0024_003C_003E8__locals39.num, CS_0024_003C_003E8__locals39.buyCallback, (int)CS_0024_003C_003E8__locals39.realPrice);
			};
			PILPKCJKOIJ.NBGBLNJCFAK lCHDHKPOFMB2 = new PILPKCJKOIJ.NBGBLNJCFAK((int)CS_0024_003C_003E8__locals39.realPrice, (int)kHLHEMECDPM.LCHJEDDDPLP, lCFOKDFLPPJ2);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIJapanCreditConsumeDialog, lCHDHKPOFMB2);
		}
		FPOHBKNOFAC(CS_0024_003C_003E8__locals39.good, CS_0024_003C_003E8__locals39.selectedItems, CS_0024_003C_003E8__locals39.num, CS_0024_003C_003E8__locals39.buyCallback, (int)CS_0024_003C_003E8__locals39.realPrice);
	}

	public static void CKJIKODGJLJ(uint IAILEOGEMGE, bool MBHBBBGOJGC = true, Action JJKNCOLEFOO = null)
	{
		HAAGDFKNACD CS_0024_003C_003E8__locals11 = new HAAGDFKNACD();
		CS_0024_003C_003E8__locals11.clearDrop = MBHBBBGOJGC;
		CS_0024_003C_003E8__locals11.clotheId = IAILEOGEMGE;
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		if (Singleton<EEDEOLNDCFF>.Instance.EEBEKJOMPBJ)
		{
			Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals11.clotheId);
		if (dataById == null)
		{
			CS_0024_003C_003E8__locals11.OPEOFCFGHMH();
			return;
		}
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.AHIMLLJCLLP);
		if (dataById.KKGGKKJLEFG >= 5 && dataById2 != null)
		{
			Singleton<NMNOFEHKGAE>.Instance.CBFJKKCOHHG(CS_0024_003C_003E8__locals11.clotheId, dataById2.FBCJAAKEGHB, () =>
			{
				if (CS_0024_003C_003E8__locals11.clearDrop)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(41601u, null);
				if (Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinDisplayPanel, new CNCEALCBMHN.BMIMLJOBMMN(CS_0024_003C_003E8__locals11.clotheId, CS_0024_003C_003E8__locals11.callback)) == null)
				{
					CS_0024_003C_003E8__locals11.callback?.Invoke();
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals11.OPEOFCFGHMH();
		}
	}

	public static void NNHGDPLJMAL(LDLDDKKCPLH GPJBALPHBNG)
	{
		CPEANGDIOIJ.KMBOGDLLDLA lCHDHKPOFMB = new CPEANGDIOIJ.KMBOGDLLDLA(GPJBALPHBNG);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearanceFeaturesDialog, lCHDHKPOFMB);
	}

	public static void OALOAIOFAPG(double CCFNJIAIHMB, Action OHGNMLCHPAA = null, Action BIOOPLBMKHE = null)
	{
		PMJEBOGJCPO.NFDGOHKDOIB nFDGOHKDOIB = new PMJEBOGJCPO.NFDGOHKDOIB(CCFNJIAIHMB);
		nFDGOHKDOIB.HMICNONLKOM = OHGNMLCHPAA;
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreCreditPointBuyDialog, nFDGOHKDOIB);
			return;
		}
		bool flag = false;
		if (KBEBLHEANKM.LHPJEEKKJCE() && Singleton<OverseaManager>.Instance.LMBKDOPMMJF())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreCreditPointBuyDialog, nFDGOHKDOIB);
			flag = true;
		}
		if (!flag)
		{
			PlaystationSDKBridge.IMEHFOJFKKB.OBBFGHGHGON(PlaystationSDKBridge.BMFIDNPKPBC.Ok, HOMJKCMHFCE.OEFJKLGKDEC(60087));
			BIOOPLBMKHE?.Invoke();
		}
	}
}
