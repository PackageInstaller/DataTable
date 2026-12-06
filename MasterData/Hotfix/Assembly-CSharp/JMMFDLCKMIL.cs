using System.Collections.Generic;
using System.Globalization;
using GF2.Logic.Oversea;
using GF2.SDK;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using UnityEngine;

public class JMMFDLCKMIL : PAGPEAKEIPA
{
	private IEnumerable<OverseaManager.StoreInfoOversea> BANHIIHEJCI;

	private Dictionary<uint, KHODDFICOIP> ACFFEBGHOIM;

	private Dictionary<uint, KHODDFICOIP> PCOFLGGPONC;

	private static readonly OverseaManager.StoreInfoOversea MFFKLLAOMAO = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "razerVN_none-N.",
		displayPriceWoSymbol = "razerVN_none-N",
		isDiscount = false,
		storeId = 0u,
		productIdentifier = "razerVN_none",
		gf_symbol = "razerVN_none",
		gf_price = 999999u,
		price = "0.00",
		currencyCode = "VND"
	};

	private static readonly OverseaManager.StoreInfoOversea CNPIDPIKIKI = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "razerVN_none-D.",
		displayPriceWoSymbol = "razerVN_none-D",
		isDiscount = true,
		storeId = 0u,
		productIdentifier = "razerVN_none",
		gf_symbol = "razerVN_none",
		gf_price = 999999u,
		price = "0.00",
		currencyCode = "VND"
	};

	private void JOJKCAPENHB()
	{
		ACFFEBGHOIM = new Dictionary<uint, KHODDFICOIP>();
		PCOFLGGPONC = new Dictionary<uint, KHODDFICOIP>();
		foreach (KHODDFICOIP item in LKPKEOCIFAI.AILKEALDOHG.GetList())
		{
			if (item.DCPBEECDLMM != 0)
			{
				PCOFLGGPONC.set_Item(item.BBHADLCJJBB, item);
			}
			else
			{
				ACFFEBGHOIM.set_Item(item.BBHADLCJJBB, item);
			}
		}
	}

	private static string ONLNCAGAGAC(uint NOJLKDFCCEM)
	{
		return ((long)(NOJLKDFCCEM / 100)).ToString("#,##0");
	}

	private OverseaManager.StoreInfoOversea AHOLCDGAJHF(uint LBDGPDDJFGL, bool DLDPNDMADOL)
	{
		return KFILFPDBCPM(LBDGPDDJFGL, DLDPNDMADOL);
	}

	private KHODDFICOIP GGJFFOPALOJ(uint KMAEHLLIODO, bool DLDPNDMADOL)
	{
		if (ACFFEBGHOIM == null)
		{
			JOJKCAPENHB();
		}
		(DLDPNDMADOL ? PCOFLGGPONC : ACFFEBGHOIM).TryGetValue(KMAEHLLIODO, out var value);
		return value;
	}

	public OverseaManager.StoreInfoOversea HPAGLNPNMMP(uint LBDGPDDJFGL, bool DLDPNDMADOL)
	{
		if (BANHIIHEJCI == null)
		{
			string priceSymbolJson = Singlet<PlatformLoginManager>.Instance.GetPriceSymbolJson();
			if (string.IsNullOrEmpty(priceSymbolJson))
			{
				DPOANNKIAAH();
				LoggerHelper.Error("[RazerVN]商城信息缺失，正尝试重新获取，请稍后重试");
				return AHOLCDGAJHF(LBDGPDDJFGL, DLDPNDMADOL);
			}
			if (!MFOJJCADFLK.FNGCCMMKDEK(priceSymbolJson))
			{
				BANHIIHEJCI = JsonConvert.DeserializeObject<IEnumerable<OverseaManager.StoreInfoOversea>>(priceSymbolJson);
				foreach (OverseaManager.StoreInfoOversea item in BANHIIHEJCI)
				{
					if (string.IsNullOrEmpty(item.displayPrice))
					{
						LoggerHelper.Error("[RazerVN] SDK数据中displayPrice为空, productIdentifier:" + item.productIdentifier + ", price:" + item.price + ", currencyCode:" + item.currencyCode);
						item.displayPrice = "razerVN_empty-DP.";
						item.displayPriceWoSymbol = "razerVN_empty-DP";
						item.gf_symbol = "razerVN_empty-DP";
					}
					if (string.IsNullOrEmpty(item.price))
					{
						item.price = "0.00";
						item.gf_price = 0u;
					}
					KHODDFICOIP kHODDFICOIP = FOLGEKNEJGG(item.productIdentifier);
					if (kHODDFICOIP != null)
					{
						item.displayPriceWoSymbol = BNEOIOIEDFI(item.displayPrice);
						(uint, string) tuple = ILNIJADGLJI(item.displayPrice);
						item.gf_price = tuple.Item1;
						item.gf_symbol = tuple.Item2;
						item.storeId = kHODDFICOIP.NGLFBDAEJCB;
						item.isDiscount = kHODDFICOIP.DCPBEECDLMM != 0;
					}
					else
					{
						Debug.LogError("Could not find store_id for displayPrice:" + item.displayPrice + ", productIdentifier:" + item.productIdentifier);
					}
				}
			}
		}
		if (BANHIIHEJCI != null)
		{
			foreach (OverseaManager.StoreInfoOversea item2 in BANHIIHEJCI)
			{
				if (item2.storeId == LBDGPDDJFGL && item2.isDiscount == DLDPNDMADOL)
				{
					return item2;
				}
			}
		}
		LoggerHelper.Error($"razerVN 价格 无法找到商品ID = {LBDGPDDJFGL}， discount = {DLDPNDMADOL}");
		return AHOLCDGAJHF(LBDGPDDJFGL, DLDPNDMADOL);
	}

	public JMMFDLCKMIL()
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

	public bool FDMHALCOKAC()
	{
		return true;
	}

	public void KFGEEMDMHCO(params string[] AAIHONDHEGA)
	{
		Singlet<PlatformLoginManager>.Instance.AccountAgent?.Pay(AAIHONDHEGA);
	}

	private string BNEOIOIEDFI(string GILIHKEPKKB)
	{
		if (string.IsNullOrEmpty(GILIHKEPKKB))
		{
			return GILIHKEPKKB;
		}
		for (int i = 0; i < GILIHKEPKKB.Length; i++)
		{
			if (char.IsDigit(GILIHKEPKKB.get_Chars(i)))
			{
				return GILIHKEPKKB.Substring(i).Trim();
			}
		}
		return GILIHKEPKKB;
	}

	private OverseaManager.StoreInfoOversea KFILFPDBCPM(uint LBDGPDDJFGL, bool DLDPNDMADOL)
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		if (dataById == null)
		{
			LoggerHelper.Error($"[RazerVN] BuildFallback: StoreGoodData not found for goodsId={LBDGPDDJFGL}");
			return null;
		}
		uint num = 0u;
		if (dataById.LCHJEDDDPLP == 0)
		{
			num = dataById.MHHGJHNNILF;
			if (DLDPNDMADOL && dataById.ECCLNGMKJJM == 3 && dataById.LFCFKHMEFBE != null && dataById.LFCFKHMEFBE.Length > 0 && uint.TryParse(dataById.LFCFKHMEFBE[0], out var result) && result != 0)
			{
				num = result;
			}
		}
		else if (dataById.OLMPICICJNA == 0)
		{
			num = dataById.NOJDGBNOPFB;
			if (DLDPNDMADOL && dataById.NHNJCNKMKBO == 3 && dataById.LNIFAKCNHHG != null && dataById.LNIFAKCNHHG.Length > 0 && uint.TryParse(dataById.LNIFAKCNHHG[0], out var result2) && result2 != 0)
			{
				num = result2;
			}
		}
		if (num == 0)
		{
			LoggerHelper.Error($"[RazerVN] BuildFallback: no real-money price slot for goodsId={LBDGPDDJFGL}");
			return null;
		}
		PEOLMPPNEDF dataById2 = LKPKEOCIFAI.EHIKNANJDPB.GetDataById(num);
		if (dataById2 == null)
		{
			LoggerHelper.Error($"[RazerVN] BuildFallback: PriceRangeData not found for priceRangeId={num}");
			return null;
		}
		KHODDFICOIP kHODDFICOIP = GGJFFOPALOJ(LBDGPDDJFGL, DLDPNDMADOL);
		uint num2 = dataById2.IAFBGHFNOMM;
		string text = dataById2.HKPAHFPAMPI;
		string text2 = ONLNCAGAGAC(num2);
		return new OverseaManager.StoreInfoOversea
		{
			storeId = LBDGPDDJFGL,
			isDiscount = DLDPNDMADOL,
			productIdentifier = (kHODDFICOIP?.LNBOMMMIEAB ?? ""),
			gf_price = num2,
			gf_symbol = text,
			displayPrice = text + text2,
			displayPriceWoSymbol = text2,
			price = ((double)num2 * 0.01).ToString("F2"),
			currencyCode = "VND",
			razerPackageCode = kHODDFICOIP?.LNBOMMMIEAB,
			razerPackageName = ""
		};
	}

	public void DPOANNKIAAH()
	{
		NKPCJIMOOLG.GNFCOGGNDKE("[RazerVNPlatformStore HotFix]OpenCommanderCenterPanel QueryWithProducts ");
		Singlet<PlatformLoginManager>.Instance.AccountAgent?.QueryWithProducts("1");
	}

	public void HIEEPMPIBJD()
	{
		BANHIIHEJCI = null;
		ACFFEBGHOIM = null;
		PCOFLGGPONC = null;
	}

	private (uint price, string symbol) ILNIJADGLJI(string GILIHKEPKKB)
	{
		if (string.IsNullOrEmpty(GILIHKEPKKB))
		{
			return (price: 99999u, symbol: "undefine");
		}
		int num = -1;
		for (int i = 0; i < GILIHKEPKKB.Length; i++)
		{
			if (char.IsDigit(GILIHKEPKKB.get_Chars(i)))
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return (price: 99999u, symbol: GILIHKEPKKB);
		}
		string item = GILIHKEPKKB.Substring(0, num).Trim();
		string text = GILIHKEPKKB.Substring(num);
		string text2 = "";
		for (int j = 0; j < text.Length; j++)
		{
			char c = text.get_Chars(j);
			if (char.IsDigit(c) || c == '.')
			{
				text2 += c;
			}
		}
		if (decimal.TryParse(text2, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
		{
			return (price: (uint)(result * 100m), symbol: item);
		}
		return (price: 99999u, symbol: item);
	}

	private KHODDFICOIP FOLGEKNEJGG(string DECHHFIPCHA)
	{
		if (ACFFEBGHOIM == null)
		{
			JOJKCAPENHB();
		}
		foreach (KeyValuePair<uint, KHODDFICOIP> item in ACFFEBGHOIM)
		{
			if (item.Value.FPLAAHCJOOB == DECHHFIPCHA)
			{
				return item.Value;
			}
		}
		foreach (KeyValuePair<uint, KHODDFICOIP> item2 in PCOFLGGPONC)
		{
			if (item2.Value.FPLAAHCJOOB == DECHHFIPCHA)
			{
				return item2.Value;
			}
		}
		return null;
	}
}
