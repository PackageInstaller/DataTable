using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Logic.Oversea;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Playstation.SDKBridge;
using UnityEngine;

public class AFGOEKJJPGI : PAGPEAKEIPA
{
	private class EEOCAMDNFBG
	{
		public JKLCOKMEJKL IEPOAMOPBAG;

		public JKLCOKMEJKL KFEKJHOFHFK;

		public EEOCAMDNFBG()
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

	private class JKLCOKMEJKL
	{
		public string BJHIGAPDGBP;

		public OverseaManager.StoreInfoOversea LHCFIIAPLOE;

		public string CDDHFHBBCMD;

		public string JNKJGPLPKNN;

		public string GHBEKOGKNLI => LHCFIIAPLOE?.productIdentifier;

		public JKLCOKMEJKL()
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
	private sealed class IFIHMFEEMFE
	{
		public string[] para;

		public IFIHMFEEMFE()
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

		internal void JKDCKJMFHHI()
		{
			Singlet<PlatformLoginManager>.Instance.Pay(para);
		}
	}

	private static Dictionary<string, string> ODEPNMDLMED = new Dictionary<string, string>
	{
		{ "SAR", "ر.س.\u200f" },
		{ "BGN", "лв." },
		{ "EUR", "€" },
		{ "TWD", "$" },
		{ "CZK", "Kč" },
		{ "DKK", "kr." },
		{ "USD", "$" },
		{ "ILS", "₪" },
		{ "HUF", "Ft" },
		{ "ISK", "ISK" },
		{ "JPY", "￥" },
		{ "KRW", "₩" },
		{ "NOK", "kr" },
		{ "PLN", "zł" },
		{ "BRL", "R$" },
		{ "CHF", "CHF" },
		{ "RON", "RON" },
		{ "RUB", "₽" },
		{ "HRK", "HRK" },
		{ "ALL", "Lekë" },
		{ "SEK", "kr" },
		{ "THB", "THB" },
		{ "TRY", "₺" },
		{ "PKR", "Rs" },
		{ "IDR", "Rp" },
		{ "UAH", "₴" },
		{ "BYN", "Br" },
		{ "TJS", "сом" },
		{ "IRR", "ریال" },
		{ "VND", "₫" },
		{ "AMD", "֏" },
		{ "AZN", "₼" },
		{ "MKD", "ден" },
		{ "ZAR", "R" },
		{ "GEL", "₾" },
		{ "INR", "₹" },
		{ "MYR", "RM" },
		{ "KZT", "₸" },
		{ "KGS", "сом" },
		{ "KES", "Ksh" },
		{ "TMT", "TMT" },
		{ "UZS", "soʻm" },
		{ "MNT", "₮" },
		{ "CNY", "¥" },
		{ "GBP", "£" },
		{ "KHR", "៛" },
		{ "LAK", "₭" },
		{ "MMK", "K" },
		{ "LKR", "ර\u0dd4." },
		{ "ETB", "ብር" },
		{ "NPR", "न\u0947र\u0942" },
		{ "AFN", "؋" },
		{ "PHP", "₱" },
		{ "NGN", "₦" },
		{ "SOS", "S" },
		{ "RWF", "RF" },
		{ "IQD", "د.ع.\u200f" },
		{ "MXN", "$" },
		{ "MDL", "L" },
		{ "BWP", "P" },
		{ "BND", "$" },
		{ "BDT", "৳" },
		{ "ERN", "Nfk" },
		{ "EGP", "ج.م.\u200f" },
		{ "HKD", "HK$" },
		{ "AUD", "$" },
		{ "CAD", "$" },
		{ "LYD", "د.ل.\u200f" },
		{ "SGD", "$" },
		{ "GTQ", "Q" },
		{ "BAM", "KM" },
		{ "DZD", "د.ج.\u200f" },
		{ "MOP", "MOP$" },
		{ "NZD", "$" },
		{ "CRC", "₡" },
		{ "MAD", "د.م.\u200f" },
		{ "PAB", "B/." },
		{ "TND", "د.ت.\u200f" },
		{ "DOP", "RD$" },
		{ "OMR", "ر.ع.\u200f" },
		{ "JMD", "$" },
		{ "VEF", "Bs." },
		{ "YER", "ر.ي.\u200f" },
		{ "COP", "$" },
		{ "CDF", "FC" },
		{ "RSD", "RSD" },
		{ "SYP", "ل.س.\u200f" },
		{ "BZD", "$" },
		{ "PEN", "S/" },
		{ "XOF", "CFA" },
		{ "JOD", "د.أ.\u200f" },
		{ "TTD", "$" },
		{ "ARS", "$" },
		{ "XAF", "FCFA" },
		{ "LBP", "ل.ل.\u200f" },
		{ "KWD", "د.ك.\u200f" },
		{ "CLP", "$" },
		{ "AED", "د.إ.\u200f" },
		{ "UYU", "$" },
		{ "BHD", "د.ب.\u200f" },
		{ "PYG", "Gs." },
		{ "HTG", "G" },
		{ "QAR", "ر.ق.\u200f" },
		{ "BOB", "Bs" },
		{ "HNL", "L" },
		{ "NIO", "C$" },
		{ "CUP", "$" }
	};

	private Dictionary<uint, EEOCAMDNFBG> FCFNOPEMCNN = new Dictionary<uint, EEOCAMDNFBG>();

	private Dictionary<string, JKLCOKMEJKL> ENHOCOINAOI = new Dictionary<string, JKLCOKMEJKL>();

	private bool EFLEPENMEJC;

	private static readonly OverseaManager.StoreInfoOversea KIPDMGCCEJO = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "PSN_none-R.",
		displayPriceWoSymbol = "PSN_none-R",
		isDiscount = false,
		storeId = 0u,
		productIdentifier = "PSN_none",
		gf_symbol = "PSN_none",
		gf_price = 999999u
	};

	private static readonly OverseaManager.StoreInfoOversea MFFKLLAOMAO = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "PSN_none-N.",
		displayPriceWoSymbol = "PSN_none-N",
		isDiscount = false,
		storeId = 0u,
		productIdentifier = "PSN_none",
		gf_symbol = "PSN_none",
		gf_price = 999999u
	};

	private static readonly OverseaManager.StoreInfoOversea CNPIDPIKIKI = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "PSN_none-D.",
		displayPriceWoSymbol = "PSN_none-D",
		isDiscount = true,
		storeId = 0u,
		productIdentifier = "PSN_none",
		gf_symbol = "PSN_none",
		gf_price = 999999u
	};

	public OverseaManager.StoreInfoOversea HPAGLNPNMMP(uint LBDGPDDJFGL, bool DLDPNDMADOL)
	{
		if (FCFNOPEMCNN.Count <= 0)
		{
			LHDCGLDIEKL();
		}
		if (FCFNOPEMCNN.TryGetValue(LBDGPDDJFGL, out var value))
		{
			if (DLDPNDMADOL)
			{
				return value.KFEKJHOFHFK.LHCFIIAPLOE;
			}
			return value.IEPOAMOPBAG.LHCFIIAPLOE;
		}
		LoggerHelper.Error($"PSN平台 价格 无法找到商品ID = {LBDGPDDJFGL}， discount = {DLDPNDMADOL}");
		if (DLDPNDMADOL)
		{
			return CNPIDPIKIKI;
		}
		return MFFKLLAOMAO;
	}

	private void GKMHHMNNOHB(Dictionary<uint, EEOCAMDNFBG> LFDMOFIHHII, JKLCOKMEJKL DMLAAAJAFLL)
	{
		foreach (KHODDFICOIP item in LKPKEOCIFAI.AILKEALDOHG.GetList())
		{
			if (string.Equals(item.FPLAAHCJOOB, DMLAAAJAFLL.GHBEKOGKNLI))
			{
				DMLAAAJAFLL.LHCFIIAPLOE.isDiscount = item.DCPBEECDLMM != 0;
				DMLAAAJAFLL.LHCFIIAPLOE.storeId = item.BBHADLCJJBB;
				if (!LFDMOFIHHII.TryGetValue(item.BBHADLCJJBB, out var value))
				{
					value = new EEOCAMDNFBG();
					LFDMOFIHHII.Add(item.BBHADLCJJBB, value);
				}
				if (DMLAAAJAFLL.LHCFIIAPLOE.isDiscount)
				{
					value.KFEKJHOFHFK = DMLAAAJAFLL;
				}
				else
				{
					value.IEPOAMOPBAG = DMLAAAJAFLL;
				}
			}
		}
	}

	public void DPOANNKIAAH()
	{
		if (!EFLEPENMEJC)
		{
			EFLEPENMEJC = true;
		}
	}

	private void FPBHOONHOAI()
	{
		EFLEPENMEJC = false;
	}

	private JKLCOKMEJKL ALBIEDAMGCD(JsonData MCKHOKCGENJ)
	{
		try
		{
			JKLCOKMEJKL jKLCOKMEJKL = new JKLCOKMEJKL();
			jKLCOKMEJKL.BJHIGAPDGBP = MCKHOKCGENJ.get_Item("id").String;
			jKLCOKMEJKL.LHCFIIAPLOE = new OverseaManager.StoreInfoOversea();
			if (MCKHOKCGENJ.Contains("game_product_id"))
			{
				jKLCOKMEJKL.LHCFIIAPLOE.productIdentifier = MCKHOKCGENJ.get_Item("game_product_id").String;
			}
			else
			{
				jKLCOKMEJKL.LHCFIIAPLOE.productIdentifier = string.Empty;
				Debug.Log("[PSN]商品数据中不包含game_product_id字段，无法正常解析，收到的商品json数据为：\n" + MCKHOKCGENJ.ToJson());
			}
			if (MCKHOKCGENJ.Contains("displayName"))
			{
				jKLCOKMEJKL.CDDHFHBBCMD = MCKHOKCGENJ.get_Item("displayName").String;
			}
			else
			{
				jKLCOKMEJKL.CDDHFHBBCMD = string.Empty;
			}
			if (MCKHOKCGENJ.Contains("description"))
			{
				jKLCOKMEJKL.JNKJGPLPKNN = MCKHOKCGENJ.get_Item("description").String;
			}
			else
			{
				jKLCOKMEJKL.JNKJGPLPKNN = string.Empty;
			}
			JsonData jsonData = MCKHOKCGENJ.get_Item("skus").get_Item(0);
			if (jsonData != null)
			{
				string gILIHKEPKKB = jsonData.get_Item("displayPrice").String;
				BNEOIOIEDFI(gILIHKEPKKB, out var LDELLFNIHOL, out var IMBDBDFDNLH);
				jKLCOKMEJKL.LHCFIIAPLOE.displayPrice = LDELLFNIHOL + " " + IMBDBDFDNLH;
				jKLCOKMEJKL.LHCFIIAPLOE.displayPriceWoSymbol = LDELLFNIHOL;
				jKLCOKMEJKL.LHCFIIAPLOE.gf_price = (uint)jsonData.get_Item("price").Int;
				jKLCOKMEJKL.LHCFIIAPLOE.gf_symbol = jKLCOKMEJKL.LHCFIIAPLOE.displayPriceWoSymbol;
			}
			return jKLCOKMEJKL;
		}
		catch (Exception ex)
		{
			Debug.LogError("[PSN]Exception: " + ex.Message + "\n完整数据为:\n" + MCKHOKCGENJ.ToJson());
			return null;
		}
	}

	public bool FDMHALCOKAC()
	{
		if (FCFNOPEMCNN.Count <= 0 && !string.IsNullOrEmpty(Singlet<PlatformLoginManager>.Instance.GetPriceSymbolJson()))
		{
			LHDCGLDIEKL();
		}
		Debug.LogError($"是否是合法的Store: {ENHOCOINAOI.Count > 0} {EFLEPENMEJC}");
		return ENHOCOINAOI.Count > 0;
	}

	public void HIEEPMPIBJD()
	{
		FCFNOPEMCNN.Clear();
		ENHOCOINAOI.Clear();
		EFLEPENMEJC = false;
	}

	private void LHDCGLDIEKL()
	{
		FCFNOPEMCNN.Clear();
		string priceSymbolJson = Singlet<PlatformLoginManager>.Instance.GetPriceSymbolJson();
		if (string.IsNullOrEmpty(priceSymbolJson))
		{
			DPOANNKIAAH();
			LoggerHelper.Error("[PSN]商城信息缺失，正尝试重新获取，请稍后重试");
			return;
		}
		JsonData jsonData = JsonMapper.ToObject(priceSymbolJson);
		try
		{
			JsonData jsonData2 = jsonData.get_Item("list");
			if (jsonData2 == null)
			{
				return;
			}
			for (int i = 0; i < jsonData2.Count; i++)
			{
				JsonData jsonData3 = jsonData2.get_Item(i);
				if (!"category".Equals(jsonData3.get_Item("type").String))
				{
					continue;
				}
				JsonData jsonData4 = jsonData3.get_Item("children");
				if (jsonData4 == null || !jsonData4.IsArray)
				{
					continue;
				}
				for (int j = 0; j < jsonData4.Count; j++)
				{
					JsonData mCKHOKCGENJ = jsonData4.get_Item(j);
					JKLCOKMEJKL jKLCOKMEJKL = ALBIEDAMGCD(mCKHOKCGENJ);
					if (jKLCOKMEJKL != null)
					{
						ENHOCOINAOI.Add(jKLCOKMEJKL.GHBEKOGKNLI, jKLCOKMEJKL);
						GKMHHMNNOHB(FCFNOPEMCNN, jKLCOKMEJKL);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PSN]商城列表的json数据解析失败。\nException: " + ex.Message);
		}
	}

	private bool BNEOIOIEDFI(string GILIHKEPKKB, out string LDELLFNIHOL, out string IMBDBDFDNLH)
	{
		string pattern = "^(?<amount>[+-]?\\d+(?:\\.\\d+)?)(?<currency>[A-Z]{3})$";
		Match match = Regex.Match(GILIHKEPKKB, pattern);
		if (!match.Success)
		{
			LDELLFNIHOL = "undefine";
			IMBDBDFDNLH = "NaN";
			return false;
		}
		string value = match.Groups.get_Item("currency").Value;
		IMBDBDFDNLH = match.Groups.get_Item("amount").Value;
		if (ODEPNMDLMED.TryGetValue(value, out LDELLFNIHOL))
		{
			return true;
		}
		LDELLFNIHOL = "undefine";
		return false;
	}

	public void KFGEEMDMHCO(params string[] AAIHONDHEGA)
	{
		IFIHMFEEMFE CS_0024_003C_003E8__locals4 = new IFIHMFEEMFE();
		CS_0024_003C_003E8__locals4.para = AAIHONDHEGA;
		string text = CS_0024_003C_003E8__locals4.para[3];
		if (ENHOCOINAOI.TryGetValue(text, out var value))
		{
			BJMPNDLOEEC.DIMKBJHJAPF dIMKBJHJAPF = new BJMPNDLOEEC.DIMKBJHJAPF
			{
				GOLAOIABNFD = value.CDDHFHBBCMD,
				NGKDJOAJPGD = value.JNKJGPLPKNN,
				PNBKEKBEALL = () =>
				{
					Singlet<PlatformLoginManager>.Instance.Pay(CS_0024_003C_003E8__locals4.para);
				}
			};
			CS_0024_003C_003E8__locals4.para[3] = value.BJHIGAPDGBP;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDesDialog, dIMKBJHJAPF);
		}
		else
		{
			PlaystationSDKBridge.IMEHFOJFKKB.OBBFGHGHGON(PlaystationSDKBridge.BMFIDNPKPBC.Ok, HOMJKCMHFCE.OEFJKLGKDEC(60087));
			Debug.LogError("[PSN]尝试购买不存在于商品列表内的商品, ProductId: " + text);
		}
	}
}
