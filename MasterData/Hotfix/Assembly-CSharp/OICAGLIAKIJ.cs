using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Logic.Oversea;
using GF2.SDK;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using UnityEngine;

public class OICAGLIAKIJ : PAGPEAKEIPA
{
	[CompilerGenerated]
	private sealed class HOLMOEABENF
	{
		public OverseaManager.StoreInfoOversea storeInfo;

		public HOLMOEABENF()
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

		internal bool LDOIOIFDMBO(KHODDFICOIP s)
		{
			return s.FPLAAHCJOOB == storeInfo.productIdentifier;
		}
	}

	private IEnumerable<OverseaManager.StoreInfoOversea> BANHIIHEJCI;

	private static readonly OverseaManager.StoreInfoOversea KIPDMGCCEJO = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "haowan_none-R.",
		displayPriceWoSymbol = "haowan_none-R",
		isDiscount = false,
		storeId = 0u,
		productIdentifier = "haowan_none",
		gf_symbol = "haowan_none",
		gf_price = 999999u
	};

	private static readonly OverseaManager.StoreInfoOversea MFFKLLAOMAO = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "haowan_none-N.",
		displayPriceWoSymbol = "haowan_none-N",
		isDiscount = false,
		storeId = 0u,
		productIdentifier = "haowan_none",
		gf_symbol = "haowan_none",
		gf_price = 999999u
	};

	private static readonly OverseaManager.StoreInfoOversea CNPIDPIKIKI = new OverseaManager.StoreInfoOversea
	{
		displayPrice = "haowan_none-D.",
		displayPriceWoSymbol = "haowan_none-D",
		isDiscount = true,
		storeId = 0u,
		productIdentifier = "haowan_none",
		gf_symbol = "haowan_none",
		gf_price = 999999u
	};

	public void HIEEPMPIBJD()
	{
		BANHIIHEJCI = null;
	}

	public OICAGLIAKIJ()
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

	public OverseaManager.StoreInfoOversea HPAGLNPNMMP(uint LBDGPDDJFGL, bool DLDPNDMADOL)
	{
		if (BANHIIHEJCI == null)
		{
			string priceSymbolJson = Singlet<PlatformLoginManager>.Instance.GetPriceSymbolJson();
			if (!MFOJJCADFLK.FNGCCMMKDEK(priceSymbolJson))
			{
				BANHIIHEJCI = JsonConvert.DeserializeObject<IEnumerable<OverseaManager.StoreInfoOversea>>(priceSymbolJson);
				using IEnumerator<OverseaManager.StoreInfoOversea> enumerator = BANHIIHEJCI.GetEnumerator();
				while (enumerator.MoveNext())
				{
					HOLMOEABENF CS_0024_003C_003E8__locals11 = new HOLMOEABENF();
					CS_0024_003C_003E8__locals11.storeInfo = enumerator.Current;
					KHODDFICOIP kHODDFICOIP = LKPKEOCIFAI.AILKEALDOHG.GetList().Find((KHODDFICOIP s) => s.FPLAAHCJOOB == CS_0024_003C_003E8__locals11.storeInfo.productIdentifier);
					if (kHODDFICOIP != null)
					{
						CS_0024_003C_003E8__locals11.storeInfo.displayPriceWoSymbol = BNEOIOIEDFI(CS_0024_003C_003E8__locals11.storeInfo.displayPrice);
						(uint, string) tuple = ILNIJADGLJI(CS_0024_003C_003E8__locals11.storeInfo.displayPrice);
						CS_0024_003C_003E8__locals11.storeInfo.gf_price = tuple.Item1;
						CS_0024_003C_003E8__locals11.storeInfo.gf_symbol = tuple.Item2;
						CS_0024_003C_003E8__locals11.storeInfo.storeId = kHODDFICOIP.NGLFBDAEJCB;
						CS_0024_003C_003E8__locals11.storeInfo.isDiscount = kHODDFICOIP.DCPBEECDLMM != 0;
					}
					else
					{
						Debug.LogError("Could not find store_id for displayPrice:" + CS_0024_003C_003E8__locals11.storeInfo.displayPrice + ", productIdentifier:" + CS_0024_003C_003E8__locals11.storeInfo.productIdentifier);
					}
				}
			}
		}
		if (BANHIIHEJCI != null)
		{
			foreach (OverseaManager.StoreInfoOversea item in BANHIIHEJCI)
			{
				if (item.storeId == LBDGPDDJFGL && item.isDiscount == DLDPNDMADOL)
				{
					return item;
				}
			}
		}
		LoggerHelper.Error($"好玩平台 价格 无法找到商品ID = {LBDGPDDJFGL}， discount = {DLDPNDMADOL}");
		if (DLDPNDMADOL)
		{
			return CNPIDPIKIKI;
		}
		return MFFKLLAOMAO;
	}

	public void KFGEEMDMHCO(params string[] AAIHONDHEGA)
	{
		Singlet<PlatformLoginManager>.Instance.AccountAgent?.Pay(AAIHONDHEGA);
	}

	private string BNEOIOIEDFI(string GILIHKEPKKB)
	{
		int startIndex = -1;
		for (int i = 0; i < GILIHKEPKKB.Length; i++)
		{
			if (GILIHKEPKKB.get_Chars(i) >= '0' && GILIHKEPKKB.get_Chars(i) <= '9')
			{
				startIndex = i;
				break;
			}
		}
		return GILIHKEPKKB.Substring(startIndex);
	}

	public void DPOANNKIAAH()
	{
		NKPCJIMOOLG.GNFCOGGNDKE("[HaoSDK HotFix]OpenCommanderCenterPanel QueryWithProducts ");
		string storePayProductList = ReflectionTransfer.GetStorePayProductList();
		Singlet<PlatformLoginManager>.Instance.AccountAgent?.QueryWithProducts(storePayProductList);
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
		string item = GILIHKEPKKB.Substring(0, num);
		if (float.TryParse(GILIHKEPKKB.Substring(num), out var result))
		{
			return (price: (uint)(result * 100f), symbol: item);
		}
		return (price: 99999u, symbol: item);
	}

	public bool FDMHALCOKAC()
	{
		return true;
	}
}
