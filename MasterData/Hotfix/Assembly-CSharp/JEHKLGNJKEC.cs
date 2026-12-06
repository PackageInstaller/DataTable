using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class JEHKLGNJKEC
{
	[CompilerGenerated]
	private sealed class JPHFADFLJNC
	{
		public bool isOutOfDiamond;

		public double diff;

		public int num;

		public OIJFLKHENML costItemData;

		public MessageBoxAction OnCancel;

		public MessageBoxAction OnBuyDiamondCallback;

		public uint good_id;

		public MessageBoxAction OnBuyCallback;

		public Action _003C_003E9__3;

		public FPMEMJGMAJF _003C_003E9__4;

		public MessageBoxAction _003C_003E9__1;

		public FPMEMJGMAJF _003C_003E9__2;

		internal void PDOJMPKJNHM(int errorCode)
		{
			OnCancel(errorCode);
			if (OnBuyDiamondCallback != null)
			{
				OnBuyDiamondCallback(errorCode);
			}
		}

		internal void ODLLCHMHLKE(int errorCode)
		{
			OnBuyCallback(errorCode);
		}

		internal void EMOMHIBEJJD()
		{
			OnCancel?.Invoke(null);
		}

		public JPHFADFLJNC()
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

		internal void MGKMPMLNLEA(object o2)
		{
			if ((double)BNGMAKOMKFF.DLLEKFKKMOH < diff)
			{
				IJEJOMCEIAJ.OALOAIOFAPG(diff - (double)BNGMAKOMKFF.DLLEKFKKMOH, null, () =>
				{
					OnCancel?.Invoke(null);
				});
				return;
			}
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)diff, (int errorCode) =>
			{
				OnCancel(errorCode);
				if (OnBuyDiamondCallback != null)
				{
					OnBuyDiamondCallback(errorCode);
				}
			});
		}

		internal void DJLBBCGBOHL(object o1)
		{
			if (isOutOfDiamond)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107089), diff, num, costItemData.LOFOELMBDBM.EFBNCCHMFCE), null, (object obj) =>
				{
					if ((double)BNGMAKOMKFF.DLLEKFKKMOH < diff)
					{
						IJEJOMCEIAJ.OALOAIOFAPG(diff - (double)BNGMAKOMKFF.DLLEKFKKMOH, null, () =>
						{
							OnCancel?.Invoke(null);
						});
					}
					else
					{
						Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)diff, (int errorCode) =>
						{
							OnCancel(errorCode);
							if (OnBuyDiamondCallback != null)
							{
								OnBuyDiamondCallback(errorCode);
							}
						});
					}
				}, OnCancel);
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(good_id, (uint)num, (int errorCode) =>
				{
					OnBuyCallback(errorCode);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class JEGLOCBLJOM
	{
		public double totalPrice;

		public MessageBoxAction OnCancel;

		public uint good_id;

		public int num;

		public MessageBoxAction OnBuyCallback;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void COHBNGDEDCK(object obj)
		{
			if ((double)BNGMAKOMKFF.DLLEKFKKMOH < totalPrice)
			{
				IJEJOMCEIAJ.OALOAIOFAPG(totalPrice - (double)BNGMAKOMKFF.DLLEKFKKMOH);
				OnCancel(-1000001);
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(good_id, (uint)num, (int errorCode) =>
				{
					OnBuyCallback(errorCode);
				});
			}
		}

		public JEGLOCBLJOM()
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

		internal void MFEOLHJMKON(int errorCode)
		{
			OnBuyCallback(errorCode);
		}
	}

	public static void CGANAABKLNO(uint DEBKOKCKIOB, int INBEPFFJIJG, int MAGPNJMPFAA, MessageBoxAction KJLKDJOHGPB, MessageBoxAction JOLABLNNLPK, MessageBoxAction LDLNBGPNKMD = null)
	{
		JPHFADFLJNC CS_0024_003C_003E8__locals29 = new JPHFADFLJNC();
		CS_0024_003C_003E8__locals29.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals29.OnCancel = JOLABLNNLPK;
		CS_0024_003C_003E8__locals29.OnBuyDiamondCallback = LDLNBGPNKMD;
		CS_0024_003C_003E8__locals29.good_id = DEBKOKCKIOB;
		CS_0024_003C_003E8__locals29.OnBuyCallback = KJLKDJOHGPB;
		string text = "-";
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals29.good_id);
		if (lDLDDKKCPLH != null)
		{
			text = lDLDDKKCPLH.LJIKGLFJAPD.ToString();
			double num = Convert.ToDouble(text) * (double)CS_0024_003C_003E8__locals29.num;
			double num2 = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
			CS_0024_003C_003E8__locals29.isOutOfDiamond = num2 < num;
			CS_0024_003C_003E8__locals29.diff = num - num2;
			string format = HOMJKCMHFCE.OEFJKLGKDEC(107012);
			CS_0024_003C_003E8__locals29.costItemData = HOMJKCMHFCE.OMFPOKKFHHO(MAGPNJMPFAA);
			string fCMKJABEDAA = string.Format(format, num, HOMJKCMHFCE.OMFPOKKFHHO(1L).LOFOELMBDBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals29.num, CS_0024_003C_003E8__locals29.costItemData.LOFOELMBDBM.EFBNCCHMFCE);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object o1) =>
			{
				if (CS_0024_003C_003E8__locals29.isOutOfDiamond)
				{
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107089), CS_0024_003C_003E8__locals29.diff, CS_0024_003C_003E8__locals29.num, CS_0024_003C_003E8__locals29.costItemData.LOFOELMBDBM.EFBNCCHMFCE), null, (object obj) =>
					{
						if ((double)BNGMAKOMKFF.DLLEKFKKMOH < CS_0024_003C_003E8__locals29.diff)
						{
							IJEJOMCEIAJ.OALOAIOFAPG(CS_0024_003C_003E8__locals29.diff - (double)BNGMAKOMKFF.DLLEKFKKMOH, null, () =>
							{
								CS_0024_003C_003E8__locals29.OnCancel?.Invoke(null);
							});
						}
						else
						{
							Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)CS_0024_003C_003E8__locals29.diff, (int errorCode) =>
							{
								CS_0024_003C_003E8__locals29.OnCancel(errorCode);
								if (CS_0024_003C_003E8__locals29.OnBuyDiamondCallback != null)
								{
									CS_0024_003C_003E8__locals29.OnBuyDiamondCallback(errorCode);
								}
							});
						}
					}, CS_0024_003C_003E8__locals29.OnCancel);
				}
				else
				{
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(CS_0024_003C_003E8__locals29.good_id, (uint)CS_0024_003C_003E8__locals29.num, (int errorCode) =>
					{
						CS_0024_003C_003E8__locals29.OnBuyCallback(errorCode);
					});
				}
			}, CS_0024_003C_003E8__locals29.OnCancel);
		}
		else
		{
			LoggerHelper.Error("未知的商品ID：" + CS_0024_003C_003E8__locals29.good_id + "!!");
		}
	}

	public JEHKLGNJKEC()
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

	public static void ELHLCOFCDCO(uint DEBKOKCKIOB, int INBEPFFJIJG, int MAGPNJMPFAA, MessageBoxAction KJLKDJOHGPB, MessageBoxAction JOLABLNNLPK)
	{
		JEGLOCBLJOM CS_0024_003C_003E8__locals18 = new JEGLOCBLJOM();
		CS_0024_003C_003E8__locals18.OnCancel = JOLABLNNLPK;
		CS_0024_003C_003E8__locals18.good_id = DEBKOKCKIOB;
		CS_0024_003C_003E8__locals18.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals18.OnBuyCallback = KJLKDJOHGPB;
		string text = "-";
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals18.good_id);
		if (lDLDDKKCPLH != null)
		{
			text = lDLDDKKCPLH.LJIKGLFJAPD.ToString();
			CS_0024_003C_003E8__locals18.totalPrice = Convert.ToDouble(text) * (double)CS_0024_003C_003E8__locals18.num;
			string format = HOMJKCMHFCE.OEFJKLGKDEC(500025);
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(MAGPNJMPFAA);
			string fCMKJABEDAA = string.Format(format, CS_0024_003C_003E8__locals18.totalPrice, HOMJKCMHFCE.OMFPOKKFHHO(10L).LOFOELMBDBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals18.num, oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object obj) =>
			{
				if ((double)BNGMAKOMKFF.DLLEKFKKMOH < CS_0024_003C_003E8__locals18.totalPrice)
				{
					IJEJOMCEIAJ.OALOAIOFAPG(CS_0024_003C_003E8__locals18.totalPrice - (double)BNGMAKOMKFF.DLLEKFKKMOH);
					CS_0024_003C_003E8__locals18.OnCancel(-1000001);
				}
				else
				{
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(CS_0024_003C_003E8__locals18.good_id, (uint)CS_0024_003C_003E8__locals18.num, (int errorCode) =>
					{
						CS_0024_003C_003E8__locals18.OnBuyCallback(errorCode);
					});
				}
			}, CS_0024_003C_003E8__locals18.OnCancel);
		}
		else
		{
			LoggerHelper.Error("未知的商品ID：" + CS_0024_003C_003E8__locals18.good_id + "!!");
			CS_0024_003C_003E8__locals18.OnCancel(-1000001);
		}
	}
}
