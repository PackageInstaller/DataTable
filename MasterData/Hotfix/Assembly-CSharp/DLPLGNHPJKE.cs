using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using MiniGames.Chess;
using UnityEngine;

public static class DLPLGNHPJKE
{
	private struct MCCKCIAAIDH
	{
		public uint CKAPODJLBBL;

		public double HKBKMKOIBMD;
	}

	public enum BLAINBENKLK
	{
		Start,
		EntitySelf,
		EntityTarget,
		BuffLayerSelf,
		BuffLayerTarget,
		BuffCountGlobal,
		SkillLevel,
		BuffCountSelf,
		BuffCountTarget,
		SelfBuffSource,
		TargetBuffSource,
		CardNum,
		CurrentCoin,
		SkillBonusFactor,
		InventoryLimit,
		ElementGunCount,
		EntitySelfBase,
		EntityTargetBase,
		Max
	}

	[CompilerGenerated]
	private sealed class AOIBPEPKEBP
	{
		public StringBuilder sb;

		internal void CNPNGNAFDLD(double e)
		{
			sb.Append($"{e},");
		}

		public AOIBPEPKEBP()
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
	private sealed class JAJNCEOMPNK
	{
		public object[] arrayObj;

		public Expression<Func<double[], double>> expression;

		internal double HJEGGBIJDHE(double[] t)
		{
			arrayObj[0] = t;
			return (double)OLJBIHLOEMG.OHPBGNFGAIO(expression, t);
		}

		public JAJNCEOMPNK()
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

	public static uint ONHOMJIEOLF = 1000u;

	private static readonly Dictionary<string, Func<double[], double>> JLJPAKNPBMK = new Dictionary<string, Func<double[], double>>();

	public static Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> EGCLFLMDNHH()
	{
		Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> dictionary = new Dictionary<uint, Dictionary<IDAHHPMGNIM, float>>();
		Dictionary<uint, Dictionary<IDAHHPMGNIM, float>>[] array = new Dictionary<uint, Dictionary<IDAHHPMGNIM, float>>[2]
		{
			Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI,
			Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF
		};
		for (int i = 0; i < array.Length; i++)
		{
			foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in array[i])
			{
				uint key = item.Key;
				Dictionary<IDAHHPMGNIM, float> value = item.Value;
				if (!dictionary.TryGetValue(key, out var value2))
				{
					value2 = new Dictionary<IDAHHPMGNIM, float>();
				}
				foreach (KeyValuePair<IDAHHPMGNIM, float> item2 in value)
				{
					if (value2.ContainsKey(item2.Key))
					{
						value2.get_Item(item2.Key) += item2.Value;
					}
					else
					{
						value2.Add(item2.Key, item2.Value);
					}
				}
				dictionary.set_Item(key, value2);
			}
		}
		return dictionary;
	}

	public static void PGOHMLMACIC()
	{
		IKLGPGLPCHM.ALKIPJHHIFC = true;
		Singleton<IKLGPGLPCHM>.Instance.IEJPEGDHOIF((int errCode) =>
		{
			if (errCode == -1000001)
			{
				Singleton<IKLGPGLPCHM>.Instance.PGOHMLMACIC();
			}
		});
	}

	public static void CEANNFDIDEK(MDOOOEFIHNC PNPIELOFPLM, string FCMKJABEDAA, OLCOOAIMEIK LACLPHACEFM)
	{
		BADGGBFHGKP.IMEHFOJFKKB.LIKDJPIGFAF(PNPIELOFPLM, FCMKJABEDAA, LACLPHACEFM);
	}

	public static HGMNBDLHGPF ENMFIDGAPCO(uint NLNIODAMACF, uint MGGLMBMIOLE)
	{
		FFOPFPEHAJF dataById = LKPKEOCIFAI.PPCNPJGCJBG.GetDataById(NLNIODAMACF);
		if (dataById == null)
		{
			LoggerHelper.Error($"没有属性模板组{NLNIODAMACF} 使用默认105201");
			return LKPKEOCIFAI.CKECPLAMPCM.GetDataById(105201L);
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		foreach (uint item in repeatedField)
		{
			HGMNBDLHGPF dataById2 = LKPKEOCIFAI.CKECPLAMPCM.GetDataById(item);
			if (dataById2.JJDBINEHHEK == MGGLMBMIOLE)
			{
				return dataById2;
			}
		}
		LoggerHelper.Error($"没有属性模板{NLNIODAMACF}-{MGGLMBMIOLE}");
		return LKPKEOCIFAI.CKECPLAMPCM.GetDataById(repeatedField[repeatedField.Count - 1]);
	}

	public static bool MOLNBGJGIPN(float HIEIONGJBHK)
	{
		return IKGGLHFGFJJ(0f, 1f) < Mathf.Clamp01(HIEIONGJBHK);
	}

	public static int EFIKCAKIOFO()
	{
		int num = 0;
		DECNAKOAMAE dECNAKOAMAE = null;
		LHLOIAGEOLL lHLOIAGEOLL = Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD;
		List<uint> list = new List<uint>();
		if (lHLOIAGEOLL != null)
		{
			list = new List<uint>(lHLOIAGEOLL.BJJKNIFBDJK);
			dECNAKOAMAE = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(lHLOIAGEOLL.GICFPAGICGE);
		}
		foreach (KeyValuePair<uint, uint> item in Singleton<IKLGPGLPCHM>.Instance.HACBDIIADKA)
		{
			if (!list.Contains(item.Key))
			{
				num++;
			}
		}
		if (dECNAKOAMAE != null && dECNAKOAMAE.MOELFJNGPDD.Count > 0)
		{
			foreach (uint item2 in dECNAKOAMAE.MOELFJNGPDD)
			{
				if (!list.Contains(item2))
				{
					num++;
				}
			}
		}
		return num;
	}

	public static uint ENHJBABFEPC(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		return MDLJCPCEJCM + JNMGEKPDOCF * ONHOMJIEOLF;
	}

	public static void JPMOODENECM(uint KPPMGLIFBPL, Vector3 ACCPPFCJFKG, List<uint> JPFCMHEDDEJ)
	{
		if (KPPMGLIFBPL != 0)
		{
			uint num = FMCKOCLLGIG(KPPMGLIFBPL, ACCPPFCJFKG);
			if (num != KPPMGLIFBPL)
			{
				JPFCMHEDDEJ.Add(num);
				JPMOODENECM(num, ACCPPFCJFKG, JPFCMHEDDEJ);
			}
		}
	}

	public static float IKGGLHFGFJJ(float AHODKMPDNEP = 0f, float HIDMHKCBMGC = 100f)
	{
		return UnityEngine.Random.Range(AHODKMPDNEP, HIDMHKCBMGC);
	}

	public static Sprite EKNGEJOEJBB(uint GLMHFKJLMDP)
	{
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP);
		return APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.HJANMMINPGN);
	}

	public static float CKAJGNACIPA(uint GLMHFKJLMDP, IDAHHPMGNIM PAPJDGEPNMB)
	{
		float num = 0f;
		float num2 = 0f;
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in EGCLFLMDNHH())
		{
			if (item.Key == GLMHFKJLMDP)
			{
				num2 = item.Value.get_Item(PAPJDGEPNMB);
			}
			num += item.Value.get_Item(PAPJDGEPNMB);
		}
		return (float)Math.Round(num2 / num * 100f, 2);
	}

	public static uint ENAGBDAAGFE(uint IHCHOJFOAAJ, ALCDBCBMEFF CKCBBEOJCDB)
	{
		uint mDLJCPCEJCM;
		uint jNMGEKPDOCF;
		if (CKCBBEOJCDB == ALCDBCBMEFF.M28)
		{
			mDLJCPCEJCM = (IHCHOJFOAAJ - 1) % 11 % 6 + 1;
			jNMGEKPDOCF = (IHCHOJFOAAJ - 1) / 11 * 2 + (IHCHOJFOAAJ - 1) % 11 / 6 + 1;
		}
		else
		{
			mDLJCPCEJCM = (IHCHOJFOAAJ - 1) % 13 % 7 + 1;
			jNMGEKPDOCF = (IHCHOJFOAAJ - 1) / 13 * 2 + (IHCHOJFOAAJ - 1) % 13 / 7 + 1;
		}
		return ENHJBABFEPC(mDLJCPCEJCM, jNMGEKPDOCF);
	}

	public static List<uint> MPCDNGJGEDE()
	{
		LHLOIAGEOLL lHLOIAGEOLL = Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD;
		if (lHLOIAGEOLL == null)
		{
			Debug.LogError("获取随机赐福错误，房间信息为空，检查");
			return new List<uint>();
		}
		List<uint> list = new List<uint>();
		List<MCCKCIAAIDH> list2 = new List<MCCKCIAAIDH>();
		foreach (KeyValuePair<uint, uint> item2 in Singleton<IKLGPGLPCHM>.Instance.HACBDIIADKA)
		{
			if (!lHLOIAGEOLL.BJJKNIFBDJK.Contains(item2.Key))
			{
				KFFHFBDADEM dataById = LKPKEOCIFAI.GEJHFGBDAHK.GetDataById(item2.Key);
				list2.Add(new MCCKCIAAIDH
				{
					CKAPODJLBBL = item2.Key,
					HKBKMKOIBMD = dataById.HKBKMKOIBMD
				});
			}
		}
		DECNAKOAMAE dataById2 = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(lHLOIAGEOLL.GICFPAGICGE);
		if (dataById2 != null && dataById2.MOELFJNGPDD.Count > 0)
		{
			foreach (uint item3 in dataById2.MOELFJNGPDD)
			{
				if (!lHLOIAGEOLL.BJJKNIFBDJK.Contains(item3))
				{
					KFFHFBDADEM dataById3 = LKPKEOCIFAI.GEJHFGBDAHK.GetDataById(item3);
					list2.Add(new MCCKCIAAIDH
					{
						CKAPODJLBBL = item3,
						HKBKMKOIBMD = dataById3.HKBKMKOIBMD * LKPKEOCIFAI.NOLHIAKOPNH.NGGJIAKIMDJ
					});
				}
			}
		}
		System.Random random = new System.Random();
		for (int i = 0; i < 3; i++)
		{
			if (list2.Count <= 0)
			{
				break;
			}
			double num = list2.Sum((MCCKCIAAIDH x) => x.HKBKMKOIBMD);
			if (num <= 0.0)
			{
				break;
			}
			double num2 = random.NextDouble() * num;
			double num3 = 0.0;
			MCCKCIAAIDH item = default;
			foreach (MCCKCIAAIDH item4 in list2)
			{
				num3 += item4.HKBKMKOIBMD;
				if (num2 <= num3)
				{
					item = item4;
					break;
				}
			}
			if (item.CKAPODJLBBL != 0)
			{
				list.Add(item.CKAPODJLBBL);
				list2.Remove(item);
			}
		}
		return list;
	}

	public static bool HBHPMJLBJMM(MDOOOEFIHNC ACCGGGPIHAM, MDOOOEFIHNC FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null || FMDHHEJLPML == null)
		{
			return false;
		}
		return (ACCGGGPIHAM is EGAEFMHBKFJ) ^ (FMDHHEJLPML is EGAEFMHBKFJ);
	}

	public static void MMCNLMIFAOE(uint KEPOLJPJNIN, int KKLLNAOJDIL, HashSet<uint> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (AKJAHNFLLBL item in Singleton<CCIBFPNNJGO>.Instance.LOPBDEJEINL())
		{
			if (NDBEAIKIAEE(item.JJHIEGJDPCP, KEPOLJPJNIN) <= KKLLNAOJDIL)
			{
				PLDNADKNAIA.Add(item.JJHIEGJDPCP);
			}
		}
	}

	public static bool JMHJBBHKEEC(uint HLJFONCEDPP, int FMDDONDECMJ)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		MMCNLMIFAOE(HLJFONCEDPP, FMDDONDECMJ, hashSet);
		foreach (uint item in hashSet)
		{
			AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(item);
			if (aKJAHNFLLBL != null && aKJAHNFLLBL.NMHPJGKAJGK == null && Singleton<CCIBFPNNJGO>.Instance.PEMGEEGLOHD(aKJAHNFLLBL.JJHIEGJDPCP))
			{
				return true;
			}
		}
		return false;
	}

	public static void ENBHNMMMHKA(IEnumerable JPFCMHEDDEJ)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[Dump BEG] >>>>>>>>>>>>>>>>>>");
		int num = 0;
		foreach (object item in JPFCMHEDDEJ)
		{
			stringBuilder.AppendLine(item.ToString());
			num++;
		}
		stringBuilder.AppendLine($"Total: [{num}]");
		stringBuilder.AppendLine("<<<<<<<<<<<<<<<<<<< [Dump END]");
		if (ChessDebug.DBGPrintCalculate)
		{
			LoggerHelper.Info(stringBuilder.ToString());
		}
	}

	public static string EPDFFHFCNMB(string MLLLHMMFCLJ)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(660189);
		string lOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(660143);
		EEEDIEHKNPC.BuffDetailInfo buffDetailInfo = new EEEDIEHKNPC.BuffDetailInfo(0u, lOFOELMBDBM, text, null, GKHIJJPDAGD: false, 0u, null, StageSide.Player1, 0u, 0L);
		buffDetailInfo.BuffDetailDes = text;
		buffDetailInfo.BuffSimpleDetailDes = text;
		List<EEEDIEHKNPC.BuffDetailInfo> list = new List<EEEDIEHKNPC.BuffDetailInfo> { buffDetailInfo };
		string format = "<keyword={1}>{0}</keyword>";
		List<string> list2 = new List<string>();
		foreach (EEEDIEHKNPC.BuffDetailInfo item in list)
		{
			string arg = Convert.ToBase64String(CIGNDCKJLMF.EEILOPOLBKL(item));
			list2.Add(string.Format(format, item.Name, arg));
		}
		string result = "";
		try
		{
			string format2 = MLLLHMMFCLJ.Replace("<intensify>", "{0}");
			object[] args = list2.ToArray();
			result = string.Format(format2, args);
		}
		catch (Exception value)
		{
			Debug.LogError("[Chess] 自走棋 效能强化超链接文本替换出错");
			Console.WriteLine(value);
		}
		return result;
	}

	public static Sprite CPIBOGHCJNB(uint GLMHFKJLMDP)
	{
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP);
		return APCFNMEIDEM.LLABCDOFIJG("Avatar", dataById.HJANMMINPGN);
	}

	public static double OBMBLPHCNOB(MDOOOEFIHNC IMJEPJKHLDA, MDOOOEFIHNC IEELGIJIDAL, string IKDEDMIPDBA)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(IKDEDMIPDBA) || !IKDEDMIPDBA.StartsWith("#"))
		{
			double.TryParse(IKDEDMIPDBA, out var result);
			return result;
		}
		uint num = KDBOBGFLJIM(IKDEDMIPDBA);
		if (num == 0)
		{
			return 0.0;
		}
		return OBMBLPHCNOB(IMJEPJKHLDA, IEELGIJIDAL, num);
	}

	public static uint MAFLJFGCOKI(MIDCHPOCOAJ DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ == null)
		{
			return 0u;
		}
		uint result = DKCCIKDMMLJ.KPPMGLIFBPL;
		float num = (DKCCIKDMMLJ.GKHFIMHFEOP.IIHMKDNGOAA.position - DKCCIKDMMLJ.IIHMKDNGOAA.position).sqrMagnitude;
		foreach (AKJAHNFLLBL item in Singleton<CCIBFPNNJGO>.Instance.LOPBDEJEINL())
		{
			if (item.JJHIEGJDPCP != DKCCIKDMMLJ.KPPMGLIFBPL && Singleton<CCIBFPNNJGO>.Instance.PEMGEEGLOHD(item.JJHIEGJDPCP))
			{
				float sqrMagnitude = (item.IIHMKDNGOAA.position - DKCCIKDMMLJ.IIHMKDNGOAA.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = item.JJHIEGJDPCP;
				}
			}
		}
		return result;
	}

	private static double AEFBLOOHDLJ(string AJKMGHMPGPO, params double[] FJOHFBDLKDH)
	{
		try
		{
			if (!JLJPAKNPBMK.TryGetValue(AJKMGHMPGPO, out var value))
			{
				JAJNCEOMPNK jAJNCEOMPNK = new JAJNCEOMPNK();
				string oCMDNBHCBEH = AJKMGHMPGPO.Replace("{", "args[").Replace('}', ']');
				jAJNCEOMPNK.expression = MKBJFJMJJPJ.MCJIKJFDIIN(oCMDNBHCBEH);
				jAJNCEOMPNK.arrayObj = new object[1];
				value = (double[] t) =>
				{
					jAJNCEOMPNK.arrayObj[0] = t;
					return (double)OLJBIHLOEMG.OHPBGNFGAIO(jAJNCEOMPNK.expression, t);
				};
				JLJPAKNPBMK.Add(AJKMGHMPGPO, value);
			}
			return value(FJOHFBDLKDH);
		}
		catch (Exception ex)
		{
			Debug.LogError(AJKMGHMPGPO + " 公式执行失败,抛出异常:" + ex.Message + Environment.NewLine + ex.StackTrace);
		}
		return 0.0;
	}

	public static uint HGALBLNPAHI()
	{
		float num = 0f;
		uint result = 0u;
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF)
		{
			if (num < item.Value.get_Item(IDAHHPMGNIM.Damage))
			{
				num = item.Value.get_Item(IDAHHPMGNIM.Damage);
				result = item.Key;
			}
		}
		return result;
	}

	public static void BLLBNFNCDLH()
	{
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		Singleton<IKLGPGLPCHM>.Instance.BFGKEJIHOAG();
		Singleton<IKLGPGLPCHM>.Instance.DAHCOEKPIMK();
		Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
	}

	public static uint JLNHEHFKHHJ()
	{
		float num = 0f;
		uint num2 = 0u;
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in EGCLFLMDNHH())
		{
			if (num < item.Value.get_Item(IDAHHPMGNIM.Damage))
			{
				num = item.Value.get_Item(IDAHHPMGNIM.Damage);
				num2 = item.Key;
			}
			list.Add(item.Key);
		}
		if (num2 == 0 && list.Count > 0)
		{
			num2 = list.get_Item(UnityEngine.Random.Range(0, list.Count));
		}
		return num2;
	}

	public static uint NDOBNNCLBEG(uint JJHIEGJDPCP, ALCDBCBMEFF DPHOOGGCOIN)
	{
		FNMGCMJEDGE(JJHIEGJDPCP, out var MDLJCPCEJCM, out var JNMGEKPDOCF);
		if (DPHOOGGCOIN == ALCDBCBMEFF.M28)
		{
			return (JNMGEKPDOCF - 1) * 5 + JNMGEKPDOCF / 2 + MDLJCPCEJCM;
		}
		return (JNMGEKPDOCF - 1) * 6 + JNMGEKPDOCF / 2 + MDLJCPCEJCM;
	}

	public static double OBMBLPHCNOB(MDOOOEFIHNC IMJEPJKHLDA, MDOOOEFIHNC IEELGIJIDAL, uint HGDBDBCMDGF)
	{
		AOIBPEPKEBP CS_0024_003C_003E8__locals4 = new AOIBPEPKEBP();
		if (ChessDebug.DBGPrintCalculate)
		{
			LoggerHelper.Info($"[ChessCalculate] 开始执行公式计算:source=[{IMJEPJKHLDA}], target=[{IEELGIJIDAL}], calculateId=[{HGDBDBCMDGF}]");
		}
		PDGNAHOECIL dataById = LKPKEOCIFAI.IMKGINGNFIM.GetDataById(HGDBDBCMDGF);
		if (dataById == null)
		{
			if (ChessDebug.DBGPrintCalculate)
			{
				LoggerHelper.Info($"[ChessCalculate] 获取公式静态数据失败！calculateId=[{HGDBDBCMDGF}]");
			}
			return 0.0;
		}
		string text = dataById.AJKMGHMPGPO;
		string[] array = dataById.BLBAOLKJKLI.Split('|');
		double[] array2 = new double[array.Length];
		int num = 1;
		string[] array3 = array;
		for (int i = 0; i < array3.Length; i++)
		{
			string[] array4 = array3[i].Split(',');
			if (array4.Length < 2)
			{
				bool flag = false;
				if (array4.Length >= 1 && int.TryParse(array4[0], out var result))
				{
					if (result == 12)
					{
						flag = true;
					}
					if (result == 14)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					if (ChessDebug.DBGPrintCalculate)
					{
						LoggerHelper.Info($"[ChessCalculate-ERROR] calculateId=[{HGDBDBCMDGF}] param第[{num}]个参数组个数错误,len=[{array4.Length}]");
					}
					continue;
				}
			}
			BLAINBENKLK bLAINBENKLK = (BLAINBENKLK)array4[0].BGEHJPHGIKO();
			List<int> list = new List<int>(array4.Length);
			string[] array5 = array4;
			foreach (string iNDFEGPJJLP in array5)
			{
				list.Add(iNDFEGPJJLP.BGEHJPHGIKO());
			}
			switch (bLAINBENKLK)
			{
			case BLAINBENKLK.EntitySelf:
				if (IMJEPJKHLDA == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = IMJEPJKHLDA.HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(list.get_Item(1)) ?? 0f;
				}
				break;
			case BLAINBENKLK.EntityTarget:
				if (IEELGIJIDAL == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = IEELGIJIDAL.HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(list.get_Item(1)) ?? 0f;
				}
				break;
			case BLAINBENKLK.BuffLayerSelf:
				if (IMJEPJKHLDA == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = ((double?)IMJEPJKHLDA.HFDJAMHIMAA<KOLKCGIIHIP>()?.JOKJKBCBJAG(list.get_Item(1))?.MPGDGALNHOB) ?? 0.0;
				}
				break;
			case BLAINBENKLK.BuffLayerTarget:
				if (IEELGIJIDAL == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = ((double?)IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>()?.JOKJKBCBJAG(list.get_Item(1))?.MPGDGALNHOB) ?? 0.0;
				}
				break;
			case BLAINBENKLK.BuffCountSelf:
				if (IMJEPJKHLDA == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = ((double?)IMJEPJKHLDA.HFDJAMHIMAA<KOLKCGIIHIP>()?.BFFGMMEHEDI(list.get_Item(1))) ?? 0.0;
				}
				break;
			case BLAINBENKLK.BuffCountTarget:
				if (IEELGIJIDAL == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = ((double?)IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>()?.BFFGMMEHEDI(list.get_Item(1))) ?? 0.0;
				}
				break;
			case BLAINBENKLK.BuffCountGlobal:
				array2[num - 1] = NDFEELKFOCD.JMLHOOGPOFB(list.get_Item(1));
				break;
			case BLAINBENKLK.SelfBuffSource:
				if (list.Count < 3 || IMJEPJKHLDA == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = ((double?)IMJEPJKHLDA.HFDJAMHIMAA<KOLKCGIIHIP>()?.JLDFADONOKJ(list.get_Item(1))?.FOGGPDJOKBP?.HFDJAMHIMAA<KOLKCGIIHIP>()?.BFFGMMEHEDI(list.get_Item(2))) ?? 0.0;
				}
				break;
			case BLAINBENKLK.TargetBuffSource:
				if (list.Count < 3 || IEELGIJIDAL == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = ((double?)IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>()?.JLDFADONOKJ(list.get_Item(1))?.FOGGPDJOKBP?.HFDJAMHIMAA<KOLKCGIIHIP>()?.BFFGMMEHEDI(list.get_Item(2))) ?? 0.0;
				}
				break;
			case BLAINBENKLK.CardNum:
				if (list.Count < 2)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.JAKAINHIGOB((uint)list.get_Item(1), FDGMNOCLCCI: true);
				}
				break;
			case BLAINBENKLK.CurrentCoin:
				array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ;
				break;
			case BLAINBENKLK.SkillBonusFactor:
				if (list.Count < 2)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.KLHCLMLMAKD((uint)list.get_Item(1));
				}
				break;
			case BLAINBENKLK.InventoryLimit:
				array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.HEHLNDFKNCN;
				break;
			case BLAINBENKLK.ElementGunCount:
				if (list.Count < 2)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.OJFPCBNLGGL((CNCMMPAFKON)list.get_Item(1));
				}
				break;
			case BLAINBENKLK.EntitySelfBase:
				if (IMJEPJKHLDA == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = IMJEPJKHLDA.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM((OAHBCEPFCAL)list.get_Item(1)) ?? 0f;
				}
				break;
			case BLAINBENKLK.EntityTargetBase:
				if (IEELGIJIDAL == null)
				{
					array2[num - 1] = 0.0;
				}
				else
				{
					array2[num - 1] = IEELGIJIDAL.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM((OAHBCEPFCAL)list.get_Item(1)) ?? 0f;
				}
				break;
			case BLAINBENKLK.SkillLevel:
			{
				if (!(IMJEPJKHLDA is EGAEFMHBKFJ { IMMJDDPMPDO: var iMMJDDPMPDO }))
				{
					array2[num - 1] = 0.0;
					break;
				}
				PICCAADLCED dataById2 = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(iMMJDDPMPDO);
				if (dataById2 == null)
				{
					array2[num - 1] = 0.0;
					break;
				}
				switch (list.get_Item(1))
				{
				case 0:
					array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.PHECDLHIPEJ(iMMJDDPMPDO, dataById2.EABIIIPHOIB);
					break;
				case 1:
					array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.PHECDLHIPEJ(iMMJDDPMPDO, dataById2.EDOPELMMMDO);
					break;
				case 2:
					if (Singleton<IKLGPGLPCHM>.Instance.MPMCPDFJFCF(iMMJDDPMPDO, dataById2.NLEDEMNNOGJ))
					{
						array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.PHECDLHIPEJ(iMMJDDPMPDO, dataById2.NLEDEMNNOGJ);
					}
					else
					{
						array2[num - 1] = 0.0;
					}
					break;
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				{
					int num2 = list.get_Item(1) - 3;
					if (dataById2.KNBHFLHNPHF.Count > num2)
					{
						if (Singleton<IKLGPGLPCHM>.Instance.MPMCPDFJFCF(iMMJDDPMPDO, dataById2.KNBHFLHNPHF[num2]))
						{
							array2[num - 1] = Singleton<IKLGPGLPCHM>.Instance.PHECDLHIPEJ(iMMJDDPMPDO, dataById2.KNBHFLHNPHF[num2]);
						}
						else
						{
							array2[num - 1] = 0.0;
						}
					}
					else
					{
						array2[num - 1] = 0.0;
					}
					break;
				}
				default:
					array2[num - 1] = 0.0;
					break;
				}
				break;
			}
			default:
				if (ChessDebug.DBGPrintCalculate)
				{
					LoggerHelper.Info($"[ChessCalculate-ERROR] calculateId=[{HGDBDBCMDGF}] 未知的参数类型type=[{(int)bLAINBENKLK}],请检查配置");
				}
				break;
			}
			num++;
		}
		CS_0024_003C_003E8__locals4.sb = new StringBuilder();
		CS_0024_003C_003E8__locals4.sb.Append($"Count[{array2.Length}]//");
		array2.ToList().ForEach((double e) =>
		{
			CS_0024_003C_003E8__locals4.sb.Append($"{e},");
		});
		if (ChessDebug.DBGPrintCalculate)
		{
			LoggerHelper.Info($"[ChessCalculate-Result] calculateId=[{HGDBDBCMDGF}] 公式参数整理完成:formula=[{text}] formulaParams=[{CS_0024_003C_003E8__locals4.sb}]");
		}
		double num3 = AEFBLOOHDLJ(text, array2);
		if (ChessDebug.DBGPrintCalculate)
		{
			LoggerHelper.Info($"[ChessCalculate-Result] calculateId=[{HGDBDBCMDGF}] 执行公式计算完成:result=[{num3}]");
		}
		return num3;
	}

	public static void HJKBGIBHMPG()
	{
		Singleton<CCIBFPNNJGO>.Instance.HJKBGIBHMPG();
	}

	public static int INILLKBDFCP(IDAHHPMGNIM PAPJDGEPNMB)
	{
		float num = 0f;
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in EGCLFLMDNHH())
		{
			num += item.Value.get_Item(PAPJDGEPNMB);
		}
		return Mathf.RoundToInt(num);
	}

	public static uint FMCKOCLLGIG(uint KPPMGLIFBPL, Vector3 ACCPPFCJFKG)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		MMCNLMIFAOE(KPPMGLIFBPL, 1, hashSet);
		AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(KPPMGLIFBPL);
		float num = float.MinValue;
		uint result = KPPMGLIFBPL;
		foreach (uint item in hashSet)
		{
			if (item != KPPMGLIFBPL)
			{
				Vector3 vector = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(item).IIHMKDNGOAA.position - aKJAHNFLLBL.IIHMKDNGOAA.position;
				float num2 = Vector3.Dot(ACCPPFCJFKG.normalized, vector.normalized);
				if (!(num2 <= num) && !(num2 <= 0f))
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public static bool GAGNHGHLALI(in PBNPENMLDMK FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.HJJJNIPEODD == null)
		{
			return false;
		}
		bool result = OJIGAJNBIOH.IMEHFOJFKKB.AMBMGOFJCBB(in FJOHFBDLKDH);
		List<uint> hJJJNIPEODD = FJOHFBDLKDH.HJJJNIPEODD;
		for (int i = 0; i < hJJJNIPEODD.Count; i++)
		{
			hJJJNIPEODD.set_Item(i, ENAGBDAAGFE(hJJJNIPEODD.get_Item(i), CCIBFPNNJGO.DPHOOGGCOIN));
		}
		return result;
	}

	public static uint NDBEAIKIAEE(uint FJIEFLGFHPN, uint LKPMNNJAEAN)
	{
		if (FJIEFLGFHPN > LKPMNNJAEAN)
		{
			uint num = LKPMNNJAEAN;
			uint num2 = FJIEFLGFHPN;
			FJIEFLGFHPN = num;
			LKPMNNJAEAN = num2;
		}
		FNMGCMJEDGE(FJIEFLGFHPN, out var MDLJCPCEJCM, out var JNMGEKPDOCF);
		FNMGCMJEDGE(LKPMNNJAEAN, out var MDLJCPCEJCM2, out var JNMGEKPDOCF2);
		int num3 = (int)(JNMGEKPDOCF2 - JNMGEKPDOCF);
		int num4 = 0;
		int num5 = 0;
		if (JNMGEKPDOCF % 2 == 0)
		{
			num4 = Math.Max(1, (int)MDLJCPCEJCM - num3 / 2);
			num5 = (int)MDLJCPCEJCM + (num3 + 1) / 2;
		}
		else
		{
			num4 = Math.Max(1, (int)MDLJCPCEJCM - (num3 + 1) / 2);
			num5 = (int)MDLJCPCEJCM + num3 / 2;
		}
		int num6 = 0;
		num6 = ((num4 > MDLJCPCEJCM2) ? (num4 - (int)MDLJCPCEJCM2) : ((num5 < MDLJCPCEJCM2) ? ((int)MDLJCPCEJCM2 - num5) : 0));
		return (uint)(num6 + num3);
	}

	public static void DGCOGCFCDML()
	{
		Singleton<CCIBFPNNJGO>.Instance.DGCOGCFCDML();
	}

	public static Color ALLDJLLEHHK(HOIDEJNGKPL CNIAKPFKFJF)
	{
		return CNIAKPFKFJF switch
		{
			HOIDEJNGKPL.Normal => BJELBPNBMGF.JPDCCPKBBJJ("606063"), 
			HOIDEJNGKPL.Hard => BJELBPNBMGF.JPDCCPKBBJJ("8b2f23"), 
			HOIDEJNGKPL.Mythic => BJELBPNBMGF.JPDCCPKBBJJ("b57528"), 
			_ => BJELBPNBMGF.JPDCCPKBBJJ("606063"), 
		};
	}

	public static string[] HJFGOCLCKNB(uint CMIJCFHPPEM, uint JJDBINEHHEK)
	{
		LJBNAAILHEL dataById = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return null;
		}
		string[] array = dataById.IMJEGDNPMOC.Split('|');
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split(',');
			if (array3.Length != 2)
			{
				array2[i] = string.Empty;
				continue;
			}
			uint num = uint.Parse(array3[0]);
			uint num2 = uint.Parse(array3[1]);
			array2[i] = (num + (JJDBINEHHEK - 1) * num2).ToString();
		}
		return array2;
	}

	public static uint KDBOBGFLJIM(string AOFIBJHNADB)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(AOFIBJHNADB))
		{
			return 0u;
		}
		if (!AOFIBJHNADB.StartsWith("#"))
		{
			return 0u;
		}
		AOFIBJHNADB = AOFIBJHNADB.Substring(1);
		if (!uint.TryParse(AOFIBJHNADB, out var result))
		{
			return 0u;
		}
		return result;
	}

	public static string DNGANLFDCFG(HOIDEJNGKPL CNIAKPFKFJF)
	{
		return CNIAKPFKFJF switch
		{
			HOIDEJNGKPL.Normal => HOMJKCMHFCE.OEFJKLGKDEC(660092), 
			HOIDEJNGKPL.Hard => HOMJKCMHFCE.OEFJKLGKDEC(660093), 
			HOIDEJNGKPL.Mythic => HOMJKCMHFCE.OEFJKLGKDEC(660094), 
			_ => string.Empty, 
		};
	}

	public static void FNMGCMJEDGE(uint JJHIEGJDPCP, out uint MDLJCPCEJCM, out uint JNMGEKPDOCF)
	{
		MDLJCPCEJCM = JJHIEGJDPCP % ONHOMJIEOLF;
		JNMGEKPDOCF = JJHIEGJDPCP / ONHOMJIEOLF;
	}

	public static void JLJLBADHDBO(string FCMKJABEDAA, string DAGKDNMBOKK, Action JJKNCOLEFOO)
	{
		if (GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{DAGKDNMBOKK}") == DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).Day)
		{
			JJKNCOLEFOO?.Invoke();
			return;
		}
		IAMIGALHEMK.ECIDGEFJMJI eCIDGEFJMJI = new IAMIGALHEMK.ECIDGEFJMJI
		{
			FCMKJABEDAA = FCMKJABEDAA,
			JJKNCOLEFOO = JJKNCOLEFOO,
			DAGKDNMBOKK = DAGKDNMBOKK
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessHintDialog, eCIDGEFJMJI);
	}

	public static List<(uint, PBLLDDPJBOL)> AMBFKBBFODB()
	{
		List<(uint, PBLLDDPJBOL)> list = new List<(uint, PBLLDDPJBOL)>();
		float num = LKPKEOCIFAI.NOLHIAKOPNH.LBJAMMAJCLN;
		Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA();
		List<((uint, uint), float)> list2 = new List<((uint, uint), float)>();
		float num2 = 0f;
		uint dBJDAGCJPHI = IKLGPGLPCHM.DBJDAGCJPHI;
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(dBJDAGCJPHI, ignoreEmpty: true);
		if (dataById == null)
		{
			LoggerHelper.Error($"[RandomFunction] 随机函数失败 =====> 未获取到当前 chapter data, id[{dBJDAGCJPHI}]");
			return list;
		}
		int length = Enum.GetValues(typeof(PBLLDDPJBOL)).Length;
		foreach (uint item2 in dataById.AHIMLLJCLLP)
		{
			uint[] array = new uint[length];
			uint[] array2 = new uint[length];
			float[] array3 = new float[length];
			uint num3 = Singleton<IKLGPGLPCHM>.Instance.LPGKJIIEAGP(item2);
			foreach (PBLLDDPJBOL value in Enum.GetValues(typeof(PBLLDDPJBOL)))
			{
				array[(int)value] = Singleton<IKLGPGLPCHM>.Instance.JNBAFCLLJKI(item2, value);
				uint num4 = $"{num3}{(int)(value + 1)}".KBPCOLMMOPB();
				array2[(int)value] = (uint)LKPKEOCIFAI.LIICHHLNFOP.GetDataById(num4).BJHIGAPDGBP.Count;
			}
			bool flag = array[0] == array2[0] && array[1] == array2[1];
			bool flag2 = array[2] != 0;
			for (int i = 0; i <= 1; i++)
			{
				array3[i] = num + (float)Math.Sqrt((double)num * LKPKEOCIFAI.NOLHIAKOPNH.BJJMFPLELLP * (double)array[i]);
			}
			array3[2] = (flag ? (array3[0] + array3[1]) : 0f);
			array3[3] = (flag2 ? (num / 2f) : 0f);
			for (int j = 0; j < length; j++)
			{
				if (array[j] >= array2[j])
				{
					array3[j] = 0f;
				}
			}
			for (int k = 0; k < length; k++)
			{
				if (array3[k] > 0f)
				{
					list2.Add(((item2, (uint)k), array3[k]));
					num2 += array3[k];
				}
			}
		}
		for (int l = 0; l < 3; l++)
		{
			float num5 = UnityEngine.Random.Range(0f, num2);
			if (list2.Count <= 0)
			{
				continue;
			}
			float num6 = 0f;
			for (int m = 0; m < list2.Count; m++)
			{
				((uint, uint), float) item = list2.get_Item(m);
				num6 += item.Item2;
				if (num6 >= num5)
				{
					list.Add((item.Item1.Item1, (PBLLDDPJBOL)item.Item1.Item2));
					num2 -= item.Item2;
					list2.Remove(item);
					break;
				}
			}
		}
		return list;
	}
}
