using System.Collections.Generic;
using System.Text;
using LogEngine;
using UnityEngine;

public class JEIHBJNCOMD
{
	private struct IHLGDMIKDFJ
	{
		public int PAPJDGEPNMB;

		public List<uint> FPNOOLFOEKD;
	}

	private JMOKJDAEOEH GHMHHCLNAGH;

	private uint PCDHJBLEKHL;

	private Dictionary<uint, uint> DMAPJMEHHJN = new Dictionary<uint, uint>();

	private Dictionary<uint, List<uint>> JOBJDLKFNBO = new Dictionary<uint, List<uint>>();

	private bool GPPNKKFHFIK(int KMOEEMLKOPC)
	{
		switch (KMOEEMLKOPC)
		{
		case 1:
			return PCDHJBLEKHL != 0;
		case 2:
		{
			for (int j = 0; j < GHMHHCLNAGH.APOHGKEDLBO.Count; j++)
			{
				IPHGNMLLIOO dataById = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(j));
				if (dataById.ONGNCEJOLOF == AHLIHGAKJPJ.ShopGetCoinEvent && dataById.ILGPMICBHJD != 0)
				{
					return true;
				}
			}
			return false;
		}
		case 3:
		{
			for (int m = 0; m < GHMHHCLNAGH.APOHGKEDLBO.Count; m++)
			{
				IPHGNMLLIOO dataById3 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(m));
				if (dataById3.ONGNCEJOLOF == AHLIHGAKJPJ.ShopRefreshPriceOffEvent)
				{
					uint num3 = dataById3.LLIBEEMIDDB;
					LNBAPPOCIFG dataById4 = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(num3);
					if (dataById4 != null && dataById4.BDNBLOEGKKA != 0)
					{
						return true;
					}
				}
				else
				{
					if (dataById3.ONGNCEJOLOF != AHLIHGAKJPJ.ShopRefreshPriceOffGoodsEvent)
					{
						continue;
					}
					foreach (KeyValuePair<uint, uint> item in dataById3.ENCKBCJBFGD)
					{
						LNBAPPOCIFG dataById5 = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(item.Value);
						if (dataById5 != null && dataById5.BDNBLOEGKKA != 0)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		case 4:
		{
			for (int n = 0; n < GHMHHCLNAGH.APOHGKEDLBO.Count; n++)
			{
				IPHGNMLLIOO dataById6 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(n));
				if (dataById6.ONGNCEJOLOF == AHLIHGAKJPJ.ShopAddGoodsEvent && dataById6.NBBICDGOOJE.Count > 0)
				{
					return true;
				}
				if (dataById6.ONGNCEJOLOF == AHLIHGAKJPJ.ShopRefreshPriceOffGoodsEvent && dataById6.ENCKBCJBFGD.Count > 0)
				{
					return true;
				}
			}
			return false;
		}
		case 5:
		{
			for (int l = 0; l < GHMHHCLNAGH.APOHGKEDLBO.Count; l++)
			{
				IPHGNMLLIOO dataById2 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(l));
				if (dataById2.ONGNCEJOLOF == AHLIHGAKJPJ.ShopRefreshPriceOffGoodsEvent && dataById2.ENCKBCJBFGD.Count > 0)
				{
					return true;
				}
			}
			return false;
		}
		case 6:
		{
			uint num = 0u;
			bool flag = true;
			foreach (KeyValuePair<uint, uint> item2 in DMAPJMEHHJN)
			{
				if (item2.Value > num)
				{
					num = item2.Value;
					flag = false;
				}
				else if (item2.Value == num)
				{
					flag = true;
				}
			}
			return !flag;
		}
		case 7:
		{
			int num4 = 0;
			bool flag3 = true;
			foreach (KeyValuePair<uint, List<uint>> item3 in JOBJDLKFNBO)
			{
				if (item3.Value.Count > num4)
				{
					num4 = item3.Value.Count;
					flag3 = false;
				}
				else if (item3.Value.Count == num4)
				{
					flag3 = true;
				}
			}
			return !flag3;
		}
		case 8:
		{
			uint num2 = 0u;
			bool flag2 = true;
			foreach (KeyValuePair<uint, uint> item4 in DMAPJMEHHJN)
			{
				if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item4.Key).LLHOLOLDGHL > 3)
				{
					if (item4.Value > num2)
					{
						num2 = item4.Value;
						flag2 = false;
					}
					else if (item4.Value == num2)
					{
						flag2 = true;
					}
				}
			}
			return !flag2;
		}
		case 9:
		{
			for (int k = 0; k < GHMHHCLNAGH.PCDGAKJNFKG.Count; k++)
			{
				if (GHMHHCLNAGH.PCDGAKJNFKG.get_Item(k).OMEBACNCLBF == 0)
				{
					return false;
				}
			}
			return true;
		}
		case 10:
		{
			for (int i = 0; i < GHMHHCLNAGH.PCDGAKJNFKG.Count; i++)
			{
				if (GHMHHCLNAGH.PCDGAKJNFKG.get_Item(i).OMEBACNCLBF != 0)
				{
					return false;
				}
			}
			return true;
		}
		default:
			return false;
		}
	}

	public static JEIHBJNCOMD JKBEJEAOKJA(JMOKJDAEOEH GHMHHCLNAGH)
	{
		JEIHBJNCOMD jEIHBJNCOMD = new JEIHBJNCOMD();
		jEIHBJNCOMD.GHMHHCLNAGH = GHMHHCLNAGH;
		for (int i = 0; i < GHMHHCLNAGH.PCDGAKJNFKG.Count; i++)
		{
			LHGNLLPIMOI lHGNLLPIMOI = GHMHHCLNAGH.PCDGAKJNFKG.get_Item(i);
			GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(lHGNLLPIMOI.MHLBFDCIHJG);
			uint num = 100u;
			if (lHGNLLPIMOI.OMEBACNCLBF != 0)
			{
				LNBAPPOCIFG dataById2 = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(lHGNLLPIMOI.OMEBACNCLBF);
				if (dataById2 != null)
				{
					num = 100 - dataById2.BDNBLOEGKKA;
				}
			}
			jEIHBJNCOMD.PCDHJBLEKHL += dataById.KLKBGNEDFOE * num / 100;
			if (jEIHBJNCOMD.DMAPJMEHHJN.ContainsKey(dataById.CICBJAGANKJ))
			{
				jEIHBJNCOMD.DMAPJMEHHJN.get_Item(dataById.CICBJAGANKJ) += dataById.KPLBBCMGMKJ;
			}
			else
			{
				jEIHBJNCOMD.DMAPJMEHHJN.Add(dataById.CICBJAGANKJ, dataById.KPLBBCMGMKJ);
			}
			if (!jEIHBJNCOMD.JOBJDLKFNBO.TryGetValue(lHGNLLPIMOI.IJDPPLOPAIJ, out var value))
			{
				value = new List<uint>();
				jEIHBJNCOMD.JOBJDLKFNBO.Add(lHGNLLPIMOI.IJDPPLOPAIJ, value);
			}
			value.Add(lHGNLLPIMOI.MHLBFDCIHJG);
		}
		return jEIHBJNCOMD;
	}

	public string AJGPDLIBPBH(List<uint> FPNOOLFOEKD)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < FPNOOLFOEKD.Count; i++)
		{
			LMDBDNCIKCM dataById = LKPKEOCIFAI.NBEIPBDJELL.GetDataById(FPNOOLFOEKD.get_Item(i));
			if (dataById != null)
			{
				stringBuilder.Append(AJGPDLIBPBH(dataById));
			}
		}
		return stringBuilder.ToString();
	}

	public void NGOEHPMPHGG(List<uint> FPNOOLFOEKD)
	{
		int num = (int)LKPKEOCIFAI.GJIEPIHKMFA.Count;
		List<IHLGDMIKDFJ> list = new List<IHLGDMIKDFJ>(num);
		for (int i = 0; i < num; i++)
		{
			LCLKOPLIJMF dataByIndex = LKPKEOCIFAI.GJIEPIHKMFA.GetDataByIndex(i);
			IHLGDMIKDFJ item = new IHLGDMIKDFJ
			{
				PAPJDGEPNMB = dataByIndex.FMDKCDIEPOO,
				FPNOOLFOEKD = new List<uint>()
			};
			for (int j = 0; j < dataByIndex.BJHIGAPDGBP.Count; j++)
			{
				LMDBDNCIKCM dataById = LKPKEOCIFAI.NBEIPBDJELL.GetDataById(dataByIndex.BJHIGAPDGBP[j]);
				if (GPPNKKFHFIK(dataById.PJKCOOPBFDN))
				{
					item.FPNOOLFOEKD.Add(dataById.IHCHOJFOAAJ);
				}
			}
			list.Add(item);
		}
		list.Sort((IHLGDMIKDFJ x, IHLGDMIKDFJ y) => x.PAPJDGEPNMB.CompareTo(y.PAPJDGEPNMB));
		FPNOOLFOEKD.Clear();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			List<uint> fPNOOLFOEKD = list.get_Item(num2).FPNOOLFOEKD;
			if (fPNOOLFOEKD.Count > 0)
			{
				int index = Random.Range(0, fPNOOLFOEKD.Count - 1);
				FPNOOLFOEKD.Add(fPNOOLFOEKD.get_Item(index));
			}
		}
	}

	private string AJGPDLIBPBH(LMDBDNCIKCM OHOBGIGFMNL)
	{
		switch (OHOBGIGFMNL.PJKCOOPBFDN)
		{
		case 1:
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, PCDHJBLEKHL);
		case 2:
		{
			uint num5 = 0u;
			for (int i = 0; i < GHMHHCLNAGH.APOHGKEDLBO.Count; i++)
			{
				IPHGNMLLIOO dataById4 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(i));
				if (dataById4.ONGNCEJOLOF == AHLIHGAKJPJ.ShopGetCoinEvent)
				{
					num5 += dataById4.ILGPMICBHJD;
				}
			}
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, num5);
		}
		case 3:
		{
			uint num12 = 0u;
			for (int l = 0; l < GHMHHCLNAGH.APOHGKEDLBO.Count; l++)
			{
				IPHGNMLLIOO dataById14 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(l));
				if (dataById14.ONGNCEJOLOF == AHLIHGAKJPJ.ShopRefreshPriceOffEvent)
				{
					uint num13 = dataById14.LLIBEEMIDDB;
					LNBAPPOCIFG dataById15 = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(num13);
					if (dataById15 != null && num12 < dataById15.BDNBLOEGKKA)
					{
						num12 = dataById15.BDNBLOEGKKA;
					}
				}
				else
				{
					if (dataById14.ONGNCEJOLOF != AHLIHGAKJPJ.ShopRefreshPriceOffGoodsEvent)
					{
						continue;
					}
					foreach (KeyValuePair<uint, uint> item in dataById14.ENCKBCJBFGD)
					{
						LNBAPPOCIFG dataById16 = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(item.Value);
						if (dataById16 != null && num12 < dataById16.BDNBLOEGKKA)
						{
							num12 = dataById16.BDNBLOEGKKA;
						}
					}
				}
			}
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, num12);
		}
		case 4:
		{
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			for (int j = 0; j < GHMHHCLNAGH.APOHGKEDLBO.Count; j++)
			{
				IPHGNMLLIOO dataById5 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(j));
				if (dataById5.ONGNCEJOLOF == AHLIHGAKJPJ.ShopAddGoodsEvent)
				{
					foreach (uint item2 in dataById5.NBBICDGOOJE)
					{
						GPADDNFBDPJ dataById6 = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(item2);
						if (dataById6 != null)
						{
							dictionary.TryGetValue(dataById6.CICBJAGANKJ, out var value);
							value += dataById6.KPLBBCMGMKJ;
							dictionary.set_Item(dataById6.CICBJAGANKJ, value);
						}
					}
				}
				if (dataById5.ONGNCEJOLOF != AHLIHGAKJPJ.ShopRefreshPriceOffGoodsEvent)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item3 in dataById5.ENCKBCJBFGD)
				{
					GPADDNFBDPJ dataById7 = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(item3.Key);
					if (dataById7 != null)
					{
						dictionary.TryGetValue(dataById7.CICBJAGANKJ, out var value2);
						value2 += dataById7.KPLBBCMGMKJ;
						dictionary.set_Item(dataById7.CICBJAGANKJ, value2);
					}
				}
			}
			uint num6 = 0u;
			uint num7 = 0u;
			float num8 = 2f;
			foreach (KeyValuePair<uint, uint> item4 in dictionary)
			{
				if (num6 == 0)
				{
					num6 = item4.Key;
					num7 = item4.Value;
					num8 = 2f;
				}
				if (num7 < item4.Value)
				{
					num6 = item4.Key;
					num7 = item4.Value;
					num8 = 2f;
				}
				if (num7 == item4.Value && Random.value < 1f / num8)
				{
					num6 = item4.Key;
					num7 = item4.Value;
					num8++;
				}
			}
			OIJFLKHENML dataById8 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num6);
			if (dataById8 != null)
			{
				return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, num7, dataById8.LOFOELMBDBM.EFBNCCHMFCE);
			}
			LoggerHelper.Error($"[Mayling]商品里面配置了一个不存在的道具id：{num6}");
			return string.Empty;
		}
		case 5:
		{
			uint num11 = 0u;
			GPADDNFBDPJ gPADDNFBDPJ = null;
			for (int k = 0; k < GHMHHCLNAGH.APOHGKEDLBO.Count; k++)
			{
				IPHGNMLLIOO dataById10 = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(GHMHHCLNAGH.APOHGKEDLBO.get_Item(k));
				if (dataById10.ONGNCEJOLOF != AHLIHGAKJPJ.ShopRefreshPriceOffGoodsEvent)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item5 in dataById10.ENCKBCJBFGD)
				{
					LNBAPPOCIFG dataById11 = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(item5.Value);
					if (dataById11 == null)
					{
						continue;
					}
					if (num11 < dataById11.BDNBLOEGKKA)
					{
						num11 = dataById11.BDNBLOEGKKA;
						gPADDNFBDPJ = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(item5.Key);
					}
					else if (num11 == dataById11.BDNBLOEGKKA)
					{
						GPADDNFBDPJ dataById12 = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(item5.Key);
						if (dataById12.BOOFDMCOLIB > gPADDNFBDPJ.BOOFDMCOLIB)
						{
							gPADDNFBDPJ = dataById12;
						}
						else if (dataById12.BOOFDMCOLIB == gPADDNFBDPJ.BOOFDMCOLIB && Random.value > 0.5f)
						{
							gPADDNFBDPJ = dataById12;
						}
					}
				}
			}
			if (gPADDNFBDPJ != null)
			{
				OIJFLKHENML dataById13 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(gPADDNFBDPJ.CICBJAGANKJ);
				if (dataById13 != null)
				{
					return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, num11, gPADDNFBDPJ.KPLBBCMGMKJ, dataById13.LOFOELMBDBM.EFBNCCHMFCE);
				}
				LoggerHelper.Error($"[Mayling]商品里面配置了一个不存在的道具id：{gPADDNFBDPJ.CICBJAGANKJ}");
				return string.Empty;
			}
			return string.Empty;
		}
		case 6:
		{
			uint num3 = 0u;
			uint num4 = 0u;
			foreach (KeyValuePair<uint, uint> item6 in DMAPJMEHHJN)
			{
				if (item6.Value > num4)
				{
					num3 = item6.Key;
					num4 = item6.Value;
				}
			}
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num3);
			if (dataById3 == null)
			{
				return string.Empty;
			}
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, num4, dataById3.LOFOELMBDBM.EFBNCCHMFCE);
		}
		case 7:
		{
			uint num9 = 0u;
			int num10 = 0;
			foreach (KeyValuePair<uint, List<uint>> item7 in JOBJDLKFNBO)
			{
				if (item7.Value.Count > num10)
				{
					num9 = item7.Key;
					num10 = item7.Value.Count;
				}
			}
			OHDGMEALJJP dataById9 = LKPKEOCIFAI.GBAKKJLPGPN.GetDataById(num9);
			if (dataById9 == null)
			{
				return string.Empty;
			}
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, dataById9.FKJKNOAMEEP.EFBNCCHMFCE, num10);
		}
		case 8:
		{
			uint num = 0u;
			uint num2 = 0u;
			foreach (KeyValuePair<uint, uint> item8 in DMAPJMEHHJN)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item8.Key);
				if (dataById.LLHOLOLDGHL > 3 && item8.Value > num2)
				{
					num = dataById.IHCHOJFOAAJ;
					num2 = item8.Value;
				}
			}
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById2 == null)
			{
				return string.Empty;
			}
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, dataById2.LOFOELMBDBM.EFBNCCHMFCE);
		}
		case 9:
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, GHMHHCLNAGH.PCDGAKJNFKG.Count);
		case 10:
			return string.Format(OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE, GHMHHCLNAGH.PCDGAKJNFKG.Count);
		default:
			return OHOBGIGFMNL.JOKHMAMFOPF.EFBNCCHMFCE;
		}
	}
}
