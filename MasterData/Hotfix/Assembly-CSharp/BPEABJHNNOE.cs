using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class BPEABJHNNOE
{
	[CompilerGenerated]
	private sealed class LFAMAIBCNKG
	{
		public Text text;

		internal void EPIPJBFBNBJ(float value)
		{
			text.text = Mathf.FloorToInt(value).ToString();
		}

		public LFAMAIBCNKG()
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

	private static int EGFILAMMODB = -1;

	public static uint OLHNGIBBFEO(Dictionary<uint, int> LFDMOFIHHII)
	{
		int num = 0;
		foreach (KeyValuePair<uint, int> item in LFDMOFIHHII)
		{
			num += item.Value;
		}
		int num2 = new System.Random((int)DateTime.Now.Ticks).Next(1, num);
		int num3 = 0;
		uint result = 0u;
		foreach (KeyValuePair<uint, int> item2 in LFDMOFIHHII)
		{
			num3 += item2.Value;
			if (num2 < num3)
			{
				result = item2.Key;
				break;
			}
		}
		return result;
	}

	public static uint[] FNHFFNCOGOI(List<uint> JILADMCBBCA, uint MFOCAAJJLOH, uint MAEBJFNGJKB, int FKDGPJPAIAP)
	{
		uint[] array = new uint[FKDGPJPAIAP];
		array[0] = MFOCAAJJLOH;
		array[FKDGPJPAIAP - 1] = MAEBJFNGJKB;
		EGFILAMMODB = 0;
		for (int i = 1; i < FKDGPJPAIAP - 1; i++)
		{
			int num = 0;
			int num2 = LNACOANGAAM(0, JILADMCBBCA.Count, (int)DateTime.Now.Ticks + i);
			while ((i != FKDGPJPAIAP - 2 && EGFILAMMODB == num2) || (i == FKDGPJPAIAP - 2 && (EGFILAMMODB == num2 || num2 == MAEBJFNGJKB)))
			{
				num++;
				num2 = LNACOANGAAM(0, JILADMCBBCA.Count, (int)DateTime.Now.Ticks + i + num);
			}
			EGFILAMMODB = num2;
			array[i] = JILADMCBBCA.get_Item(num2);
		}
		return array;
	}

	public unsafe static float HPKDBGFPNCM(uint ADGAEJOCILH)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unsupported input type for neg.
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002b->IL002b: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0004: Stack underflow*/ < (/*Error near IL_0002: Stack underflow*/ ^ 3))
		{
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				if (/*Error near IL_000d: Stack underflow*/ == /*Error near IL_000d: Stack underflow*/)
				{
					if (0 - /*Error near IL_000e: Stack underflow*/== 0)
					{
						/*Error: Invalid branch target*/;
					}
					_003F val = checked(/*Error near IL_0014: Stack underflow*/ + /*Error near IL_0014: Stack underflow*/);
					if (!float.IsFinite(val))
					{
						throw new ArithmeticException();
					}
					if (/*Error near IL_0017: Stack underflow*/ < val)
					{
						/*Error near IL_004a: Invalid field token*/;
					}
					if ((int)/*Error near IL_001c: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_001f: Stack underflow*/ <= -1)
					{
						if ((int)/*Error near IL_003b: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_003d: Stack underflow*/ != 0)
						{
							do
							{
								if (/*Error near IL_003b: Stack underflow*/ < /*Error near IL_003b: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
							}
							while ((int)/*Error near IL_003d: Stack underflow*/ != 0);
						}
						if (/*Error near IL_003f: Stack underflow*/ >= /*Error near IL_003f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_003f;
					}
					if (/*Error near IL_0021: Stack underflow*/ >= /*Error near IL_0021: Stack underflow*/)
					{
						if (/*Error near IL_005a: Stack underflow*/ < /*Error near IL_005a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_005c: Stack underflow*/ <= /*Error near IL_005c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
					if ((int)/*Error near IL_0026: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 1.3705856E+19f;
				}
				/*Error near IL_002b: Unknown opcode: 0xF7*/;
			}
			goto IL_003f;
		}
		_ = *(int*)(nint)/*Error near IL_0035: Stack underflow*/;
		/*Error near IL_0035: Invalid field token*/;
		IL_003f:
		*(_003F*)(nint)/*Error near IL_0040: Stack underflow*/ = /*Error near IL_0040: Stack underflow*/;
		/*Error near IL_0040: Unknown opcode: 0xF4*/;
	}

	public static void ABCLBDJBEIA(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			if (!NBMEBCOKFKN(out var BBADBPKMNDA, out var KJJJMFEFIBO, out var IMMJDDPMPDO))
			{
				LoggerHelper.Error("ActivityUIHint异常 没有获取到当前活动信息");
			}
			else
			{
				CPCHHGOFGPK.ALFGLFCAOLK(IIHMKDNGOAA, BBADBPKMNDA, 2u, KJJJMFEFIBO, IMMJDDPMPDO, MENKDFDENFL: true);
			}
		}
	}

	public static int BJAJAFCJOJB(List<int> LJPPCHPGGJF)
	{
		int num = LNACOANGAAM(0, LJPPCHPGGJF.Count, (int)DateTime.Now.Ticks);
		int num2 = 0;
		while (EGFILAMMODB == num)
		{
			num2++;
			num = LNACOANGAAM(0, LJPPCHPGGJF.Count, (int)DateTime.Now.Ticks + num2);
		}
		EGFILAMMODB = num;
		return LJPPCHPGGJF.get_Item(num);
	}

	public static void OPACLMJBNOH(Transform IIOABMACGMK, string DHJEGMGMDAF)
	{
		if (IIOABMACGMK == null)
		{
			return;
		}
		EGFPNOOBJKL eGFPNOOBJKL = Singleton<HNODGCDADKL>.Instance.MELLPIOJHIL(Singleton<HNODGCDADKL>.Instance.MMMLMLCMHGC);
		if (eGFPNOOBJKL != null)
		{
			string fIKLEEAPNAC = eGFPNOOBJKL.APOEHNJKFHL;
			if (DHJEGMGMDAF == "color2")
			{
				fIKLEEAPNAC = eGFPNOOBJKL.HMNLFBCDDPJ;
			}
			else if (DHJEGMGMDAF == "color3")
			{
				fIKLEEAPNAC = eGFPNOOBJKL.EIBDODNICIF;
			}
			UIReplaceSkin.OPACLMJBNOH(IIOABMACGMK, DHJEGMGMDAF, OGHFECDKBND.JPDCCPKBBJJ(fIKLEEAPNAC));
		}
	}

	public static uint[] HJKHDEGDDLL(uint KJINGCOFNIN)
	{
		uint[] array = new uint[2];
		List<uint> list = new List<uint>();
		for (uint num = 1u; num <= 6; num++)
		{
			if (KJINGCOFNIN - num != 0 && KJINGCOFNIN - num < 7)
			{
				list.Add(num);
			}
		}
		int index = new System.Random((int)DateTime.Now.Ticks).Next(0, list.Count);
		array[0] = list.get_Item(index);
		array[1] = KJINGCOFNIN - array[0];
		return array;
	}

	public static void JFHELBAHNIM(Transform IIOABMACGMK)
	{
		if (!(IIOABMACGMK == null))
		{
			OPACLMJBNOH(IIOABMACGMK, "color1");
			OPACLMJBNOH(IIOABMACGMK, "color2");
			OPACLMJBNOH(IIOABMACGMK, "color3");
			HIANLHCBBAF(IIOABMACGMK);
		}
	}

	public static void KEBCHGBMFBC(Text EFAOABPGIJN, int NCEOBKHILFF, float MKLGCENPBKL)
	{
		LFAMAIBCNKG CS_0024_003C_003E8__locals4 = new LFAMAIBCNKG();
		CS_0024_003C_003E8__locals4.text = EFAOABPGIJN;
		int result = 0;
		int.TryParse(CS_0024_003C_003E8__locals4.text.text, out result);
		if (NCEOBKHILFF == int.MaxValue)
		{
			CS_0024_003C_003E8__locals4.text.text = NCEOBKHILFF.ToString();
			return;
		}
		DOTween.To((float value) =>
		{
			CS_0024_003C_003E8__locals4.text.text = Mathf.FloorToInt(value).ToString();
		}, result, NCEOBKHILFF, MKLGCENPBKL);
	}

	public static bool DHPDEIPMLAB(uint AIJFCOCOIDE)
	{
		return new System.Random((int)DateTime.Now.Ticks).Next(1, 100) <= AIJFCOCOIDE;
	}

	public static int LNACOANGAAM(int AHODKMPDNEP, int HIDMHKCBMGC, int GIHANCHNOKE)
	{
		if (AHODKMPDNEP >= HIDMHKCBMGC)
		{
			return AHODKMPDNEP;
		}
		return new System.Random(GIHANCHNOKE).Next(AHODKMPDNEP, HIDMHKCBMGC);
	}

	public static int KBFGBBJPFCI(int MPDPCLPCCKI, int HIDMHKCBMGC, int DPCHLLKEMOG)
	{
		int num = LNACOANGAAM(2, HIDMHKCBMGC + 1, (int)DateTime.Now.Ticks + MPDPCLPCCKI);
		int num2 = 0;
		while (DPCHLLKEMOG == num)
		{
			num2++;
			num = LNACOANGAAM(2, HIDMHKCBMGC + 1, (int)DateTime.Now.Ticks + MPDPCLPCCKI + num2);
		}
		return num;
	}

	public static string NPEBKAIHMNJ()
	{
		string result = "";
		int num = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? 9999 : 9998);
		LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(num);
		if (dataById != null)
		{
			result = dataById.ENLMGGLOEFO;
		}
		return result;
	}

	public unsafe static float OCONKBEEGLO(uint ADGAEJOCILH)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unsupported input type for neg.
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002b->IL002b: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0004: Stack underflow*/ < (/*Error near IL_0002: Stack underflow*/ ^ 3))
		{
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				if (/*Error near IL_000d: Stack underflow*/ == /*Error near IL_000d: Stack underflow*/)
				{
					if (0 - /*Error near IL_000e: Stack underflow*/== 0)
					{
						/*Error: Invalid branch target*/;
					}
					_003F val = checked(/*Error near IL_0014: Stack underflow*/ + /*Error near IL_0014: Stack underflow*/);
					if (!float.IsFinite(val))
					{
						throw new ArithmeticException();
					}
					if (/*Error near IL_0017: Stack underflow*/ < val)
					{
						/*Error near IL_004a: Invalid field token*/;
					}
					if ((int)/*Error near IL_001c: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_001f: Stack underflow*/ <= -1)
					{
						if ((int)/*Error near IL_003b: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_003d: Stack underflow*/ != 0)
						{
							do
							{
								if (/*Error near IL_003b: Stack underflow*/ < /*Error near IL_003b: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
							}
							while ((int)/*Error near IL_003d: Stack underflow*/ != 0);
						}
						if (/*Error near IL_003f: Stack underflow*/ >= /*Error near IL_003f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_003f;
					}
					if (/*Error near IL_0021: Stack underflow*/ >= /*Error near IL_0021: Stack underflow*/)
					{
						if (/*Error near IL_005a: Stack underflow*/ < /*Error near IL_005a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_005c: Stack underflow*/ <= /*Error near IL_005c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
					if ((int)/*Error near IL_0026: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 1.3705856E+19f;
				}
				/*Error near IL_002b: Unknown opcode: 0xF7*/;
			}
			goto IL_003f;
		}
		_ = *(int*)(nint)/*Error near IL_0035: Stack underflow*/;
		/*Error near IL_0035: Invalid field token*/;
		IL_003f:
		*(_003F*)(nint)/*Error near IL_0040: Stack underflow*/ = /*Error near IL_0040: Stack underflow*/;
		/*Error near IL_0040: Unknown opcode: 0xF4*/;
	}

	public static string IKJIJPGMOGH()
	{
		string result = "";
		int num = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? 9999 : 9998);
		LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(num);
		if (dataById != null)
		{
			result = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		return result;
	}

	public static string NHGBACMLBKH(int KFHKDLHKMLC)
	{
		if (!NBMEBCOKFKN(out var BBADBPKMNDA, out var KJJJMFEFIBO, out var IMMJDDPMPDO))
		{
			LoggerHelper.Error("ActivityUIHint异常 没有获取到当前活动信息");
			return "ActivityUIHint异常 没有获取到当前活动信息";
		}
		return HOMJKCMHFCE.OHCJMPDJEOL(KFHKDLHKMLC, BBADBPKMNDA, 2u, KJJJMFEFIBO, IMMJDDPMPDO);
	}

	public BPEABJHNNOE()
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

	public static Color DLPGDOFJLML(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => BJELBPNBMGF.JPDCCPKBBJJ("417FD9"), 
			1 => BJELBPNBMGF.JPDCCPKBBJJ("D95D57"), 
			2 => BJELBPNBMGF.JPDCCPKBBJJ("CC903D"), 
			3 => BJELBPNBMGF.JPDCCPKBBJJ("3EB146"), 
			_ => BJELBPNBMGF.JPDCCPKBBJJ("9B9B9B"), 
		};
	}

	public static string GNGDKNOKNNP(uint MGHIEECMJPG)
	{
		if (MGHIEECMJPG == 0)
		{
			return HNIMOFIMLLL();
		}
		LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(MGHIEECMJPG);
		if (dataById != null)
		{
			return dataById.BBMNEBPFMPL;
		}
		return "";
	}

	public static Color JHHGFFKLCLA(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => BJELBPNBMGF.JPDCCPKBBJJ(LKPKEOCIFAI.MBLKDDCFCML.CBBJLFBEFGD), 
			1 => BJELBPNBMGF.JPDCCPKBBJJ(LKPKEOCIFAI.MBLKDDCFCML.KMOCKJACIFG), 
			2 => BJELBPNBMGF.JPDCCPKBBJJ(LKPKEOCIFAI.MBLKDDCFCML.EDFOOEIHENN), 
			3 => BJELBPNBMGF.JPDCCPKBBJJ(LKPKEOCIFAI.MBLKDDCFCML.PFHHGNLMBEA), 
			_ => BJELBPNBMGF.JPDCCPKBBJJ(LKPKEOCIFAI.MBLKDDCFCML.CBBJLFBEFGD), 
		};
	}

	public static Sprite LNMGKIINMHE()
	{
		return APCFNMEIDEM.LACOLGMKKAJ(HNIMOFIMLLL());
	}

	public static string CELGMLELLNG(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return IKJIJPGMOGH();
		}
		LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			return dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		return "";
	}

	public static bool NBMEBCOKFKN(out uint BBADBPKMNDA, out uint KJJJMFEFIBO, out uint IMMJDDPMPDO)
	{
		BBADBPKMNDA = 0u;
		KJJJMFEFIBO = 0u;
		IMMJDDPMPDO = 0u;
		EGFPNOOBJKL eGFPNOOBJKL = null;
		if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.RichMan)
		{
			eGFPNOOBJKL = Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL;
		}
		if (eGFPNOOBJKL == null)
		{
			LoggerHelper.Error("SetActivityHint异常，没有找到对应的MonopolyConfigData配置");
			return false;
		}
		DALANANJKPD dALANANJKPD = Singleton<MGAKAMGODCN>.Instance.GGIPCNNLFNO(Singleton<MGAKAMGODCN>.Instance.LMMFPLDEKON);
		if (dALANANJKPD == null)
		{
			LoggerHelper.Error("SetActivityHint异常，没有找到对应的ActivityConfigData配置");
			return false;
		}
		BBADBPKMNDA = dALANANJKPD.IHCHOJFOAAJ;
		IMMJDDPMPDO = eGFPNOOBJKL.IHCHOJFOAAJ;
		return true;
	}

	public static void HIANLHCBBAF(Transform IIOABMACGMK)
	{
		EGFPNOOBJKL eGFPNOOBJKL = Singleton<HNODGCDADKL>.Instance.MELLPIOJHIL(Singleton<HNODGCDADKL>.Instance.MMMLMLCMHGC);
		if (eGFPNOOBJKL != null)
		{
			UIReplaceSkin.HIANLHCBBAF(IIOABMACGMK, "image", "ActivityTour/" + eGFPNOOBJKL.HDKEKGOGKNC);
		}
	}

	public static LCKLPHAEICP FCHNAJMGHOK()
	{
		int num = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? 9999 : 9998);
		return LKPKEOCIFAI.LOLLALCNDDC.GetDataById(num);
	}

	public static string HNIMOFIMLLL()
	{
		string result = "";
		int num = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? 9999 : 9998);
		LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(num);
		if (dataById != null)
		{
			result = dataById.BBMNEBPFMPL;
		}
		return result;
	}

	public static void JFHELBAHNIM(GameObject IIOABMACGMK)
	{
		if (!(IIOABMACGMK == null))
		{
			JFHELBAHNIM(IIOABMACGMK.transform);
		}
	}
}
