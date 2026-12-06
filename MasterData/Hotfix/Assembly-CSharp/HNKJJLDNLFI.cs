using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class HNKJJLDNLFI : Singleton<HNKJJLDNLFI>
{
	private class AJHDCOJIOGH
	{
		public enum LEEKALAJGLG
		{
			None,
			NextLevel,
			Advance,
			NextGroup
		}

		public uint DONIJOKCEHD;

		public uint EGFHHKANAJM;

		public uint MLEEBIJAMKI;

		public LEEKALAJGLG MINFCOFMAHA;

		public AJHDCOJIOGH()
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

	public class HMMGIHBOJKC
	{
		public uint DONIJOKCEHD;

		public uint LLICGGDKHLL;

		private Dictionary<uint, uint> OJNFAHBHFGH = new Dictionary<uint, uint>();

		public bool GDOMAICOOFD(uint EGFHHKANAJM)
		{
			if (FGNCAOICLOF(EGFHHKANAJM, out var CCKEOLCCCJH) && CCKEOLCCCJH >= 1)
			{
				return true;
			}
			return false;
		}

		public bool JBCLJKHDFHI()
		{
			MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(DONIJOKCEHD);
			return Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= dataById?.JJDBINEHHEK;
		}

		public bool EPBBPHEJEBL()
		{
			bool result = true;
			uint lLICGGDKHLL = LLICGGDKHLL;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(lLICGGDKHLL)?.MKFKIGOPDGB;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				int eGFHHKANAJM = i + 1;
				if (FGNCAOICLOF((uint)eGFHHKANAJM, out var CCKEOLCCCJH))
				{
					if (CCKEOLCCCJH == 0)
					{
						result = false;
						break;
					}
					continue;
				}
				result = false;
				break;
			}
			return result;
		}

		public bool BBMICNKIMNE()
		{
			bool result = true;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(LLICGGDKHLL)?.FGFDEEDIBAO;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint eGFHHKANAJM = (uint)(i + 1);
				if (!GDOMAICOOFD(eGFHHKANAJM))
				{
					result = false;
					break;
				}
			}
			return result;
		}

		public uint OCOIMFNOPNJ(uint EGFHHKANAJM)
		{
			FGNCAOICLOF(EGFHHKANAJM, out var CCKEOLCCCJH);
			if (CCKEOLCCCJH == 0)
			{
				if (EGFHHKANAJM == 1)
				{
					return 1u;
				}
				if (GDOMAICOOFD(EGFHHKANAJM - 1))
				{
					return 1u;
				}
				return 0u;
			}
			return 3u;
		}

		public uint AGCONDHCNCA(uint EGFHHKANAJM)
		{
			if ((LKPKEOCIFAI.JLAIALLPIJH.GetDataById(LLICGGDKHLL)?.FGFDEEDIBAO)?.Length < EGFHHKANAJM)
			{
				return 0u;
			}
			return 1u;
		}

		public void ECCLOLDOONI(uint EGFHHKANAJM, uint IFDBPFNHFDD)
		{
			if (OJNFAHBHFGH.ContainsKey(EGFHHKANAJM))
			{
				OJNFAHBHFGH.set_Item(EGFHHKANAJM, IFDBPFNHFDD);
			}
			else
			{
				OJNFAHBHFGH.Add(EGFHHKANAJM, IFDBPFNHFDD);
			}
		}

		public int OFPDBKEFOMF()
		{
			return (LKPKEOCIFAI.JLAIALLPIJH.GetDataById(LLICGGDKHLL)?.FGFDEEDIBAO)?.Count ?? 0;
		}

		public bool FGNCAOICLOF(uint EGFHHKANAJM, out uint CCKEOLCCCJH)
		{
			return OJNFAHBHFGH.TryGetValue(EGFHHKANAJM, out CCKEOLCCCJH);
		}
	}

	public int AHMKPEHKCBN = -1;

	public int BFDDLMIANIM = -1;

	private Dictionary<uint, HMMGIHBOJKC> KEHBNDGCGEA = new Dictionary<uint, HMMGIHBOJKC>();

	private const uint OCDDCBDFKEE = 0u;

	private const uint JNOFNMMMCND = 1u;

	private const uint DBEJNMDPDNL = 2u;

	private const uint LKEBLKHNGNG = 3u;

	private const uint BABBKKPPNCI = 2u;

	private AJHDCOJIOGH CGDHAOHGHFF;

	private readonly string DDNNPPMHJIA = "TaskIsNewKey";

	private MapField<uint, bool> CCHNGGJPJDL = new MapField<uint, bool>();

	public int AOBHJHPOCAE(uint DONIJOKCEHD, uint GLFMPLKHPLO)
	{
		if (CGDHAOHGHFF != null && CGDHAOHGHFF.DONIJOKCEHD == DONIJOKCEHD && CGDHAOHGHFF.EGFHHKANAJM == GLFMPLKHPLO)
		{
			return (int)CGDHAOHGHFF.MINFCOFMAHA;
		}
		return 0;
	}

	public string FACFINBNJAK()
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.MGMFHBALOHL();
		MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
		uint num2 = Singleton<HNKJJLDNLFI>.Instance.IGDMBBHBHBE(num);
		if (num2 == 1)
		{
			if (num == 1)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(10014);
			}
			num--;
			dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			while (dataById.MOCPBJJIDNB == 1 && num > 1)
			{
				num--;
				dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			}
			num2 = Singleton<HNKJJLDNLFI>.Instance.IGDMBBHBHBE(num);
			uint num3 = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(dataById.AKFBPHIKGDJ[0]).MKFKIGOPDGB[(int)(num2 - 1)];
			HFIMOAAKHJO dataById2 = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num3);
			return $"{dataById.MLHNADDFDIM.EFBNCCHMFCE}·{dataById2.MOMHFEJGMIF.EFBNCCHMFCE}";
		}
		int num4 = Singleton<HNKJJLDNLFI>.Instance.APILMIFFMIL(num);
		if (num4 > -1)
		{
			num2 = (uint)num4;
		}
		uint num5 = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(dataById.AKFBPHIKGDJ[0]).MKFKIGOPDGB[(int)num2];
		HFIMOAAKHJO dataById3 = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num5);
		return $"{dataById.MLHNADDFDIM.EFBNCCHMFCE}·{dataById3.MOMHFEJGMIF.EFBNCCHMFCE}";
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GACFGNMHEFH>(AFKDMDMGOAJ.MsgScSimCombatMythicInfo, JPHNCEMNKMF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ICHFBMMJMAJ>(AFKDMDMGOAJ.MsgScSimCombatMythicUpdate, BDGFDACLGDD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IKJIENGNFBI>(AFKDMDMGOAJ.MsgCsSimCombatMythicClaimLevelReward, POCFLGONIDA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HMIELNMIGPC>(AFKDMDMGOAJ.MsgCsSimCombatMythicConfirmNewPass, JBOOIHEOIGN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JDACPDNJKDH>(AFKDMDMGOAJ.MsgScSimCombatMythicWeekRefresh, ILMELONGEGH);
	}

	public uint MGHMCBPAOEH(uint NEGDFCHNILB, uint EGFHHKANAJM, uint MLEEBIJAMKI)
	{
		uint num = EHOILFELLKJ(NEGDFCHNILB, EGFHHKANAJM);
		if (num == 0)
		{
			if (OCOIMFNOPNJ(NEGDFCHNILB, EGFHHKANAJM) == 0)
			{
				return 0u;
			}
			return 1u;
		}
		if (MLEEBIJAMKI <= num)
		{
			return 2u;
		}
		return 1u;
	}

	private List<uint> HDAIBDPLNDN()
	{
		List<uint> list = new List<uint>();
		for (uint num = 1u; num < 100 && LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num, ignoreEmpty: true) != null; num++)
		{
			list.Add(num);
		}
		return list;
	}

	public uint HEOMKHKAJHD()
	{
		return (uint)PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "MythicTimestamp", 0);
	}

	private void BPPCGADLHGI(object BPNAMLNEDMJ)
	{
		NACJGGANEDF();
	}

	public void IGPBLIDGOEC(List<uint> OBCJHIGJIFL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OBCJHIGJIFL.Count > 0)
		{
			CKGDJDAIJBP cKGDJDAIJBP = new CKGDJDAIJBP();
			for (int i = 0; i < OBCJHIGJIFL.Count; i++)
			{
				cKGDJDAIJBP.JKKINPFEHHB.Add(OBCJHIGJIFL.get_Item(i));
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cKGDJDAIJBP, JJKNCOLEFOO);
		}
	}

	public string PNBBLGNOHGC()
	{
		if (CGDHAOHGHFF.MINFCOFMAHA == AJHDCOJIOGH.LEEKALAJGLG.NextLevel)
		{
			if (KEHBNDGCGEA.TryGetValue(CGDHAOHGHFF.DONIJOKCEHD, out var value))
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(value.LLICGGDKHLL)?.FGFDEEDIBAO;
				if (repeatedField == null || repeatedField.Length <= CGDHAOHGHFF.EGFHHKANAJM)
				{
					return "";
				}
				uint num = repeatedField[(int)CGDHAOHGHFF.EGFHHKANAJM];
				string arg = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num)?.KFJCBOOLFIP.EFBNCCHMFCE;
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103122), arg);
			}
		}
		else if (CGDHAOHGHFF.MINFCOFMAHA == AJHDCOJIOGH.LEEKALAJGLG.NextGroup)
		{
			if (LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(CGDHAOHGHFF.DONIJOKCEHD).GKKGIDAEMFK == 1)
			{
				return "";
			}
			uint num2 = CGDHAOHGHFF.DONIJOKCEHD + 1;
			MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num2);
			if (dataById == null)
			{
				return "";
			}
			while (dataById.GKKGIDAEMFK == 1)
			{
				num2++;
				dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num2);
				if (dataById == null)
				{
					return "";
				}
			}
			string arg2 = JPKBLHJDOAI.MEKONCAOKFG(dataById.KLBBPLLAAOO);
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103114), arg2);
		}
		return "";
	}

	public List<uint> EKPNKIHFBKA()
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = HDAIBDPLNDN();
		for (int i = 0; i < list2.Count; i++)
		{
			if (LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(list2.get_Item(i)).GKKGIDAEMFK == 1 || !KEHBNDGCGEA.TryGetValue(list2.get_Item(i), out var value))
			{
				continue;
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(value.LLICGGDKHLL)?.MKFKIGOPDGB;
			for (int j = 0; j < repeatedField.Count; j++)
			{
				int eGFHHKANAJM = j + 1;
				if (value.FGNCAOICLOF((uint)eGFHHKANAJM, out var CCKEOLCCCJH) && CCKEOLCCCJH == 2)
				{
					list.Add(repeatedField[j]);
				}
			}
		}
		return list;
	}

	public int ADJNNOBOIIP()
	{
		return (int)CGDHAOHGHFF.DONIJOKCEHD;
	}

	public bool MNBACKNPDMH(List<JKPHDKCBFJB> OBCJHIGJIFL)
	{
		for (int i = 0; i < OBCJHIGJIFL.Count; i++)
		{
			if (CCHNGGJPJDL.TryGetValue(OBCJHIGJIFL.get_Item(i).KJCIKGFCDEP, out var value))
			{
				if (!value)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	public uint EHOILFELLKJ(uint NEGDFCHNILB, uint EGFHHKANAJM)
	{
		if (KEHBNDGCGEA.TryGetValue(NEGDFCHNILB, out var value) && value.FGNCAOICLOF(EGFHHKANAJM, out var CCKEOLCCCJH))
		{
			return CCKEOLCCCJH;
		}
		return 0u;
	}

	public string KKBLKNFHPLO(uint DONIJOKCEHD, uint EGFHHKANAJM)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(value.LLICGGDKHLL)?.FGFDEEDIBAO;
			if (EGFHHKANAJM >= 1 && EGFHHKANAJM <= repeatedField.Count)
			{
				string text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(value.DONIJOKCEHD).KLBBPLLAAOO);
				uint num = repeatedField[(int)(EGFHHKANAJM - 1)];
				HFIMOAAKHJO dataById = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num);
				return text + "·" + dataById.KFJCBOOLFIP.EFBNCCHMFCE;
			}
		}
		return "";
	}

	public bool JELOKIPGJIL(uint NEGDFCHNILB, uint EGFHHKANAJM)
	{
		if (KEHBNDGCGEA.TryGetValue(NEGDFCHNILB, out var value))
		{
			return value.GDOMAICOOFD(EGFHHKANAJM);
		}
		return false;
	}

	private void AMGPNCNNNLI(List<uint> LIIPPFLBKCJ, MapField<uint, EDBNJANLCMB> MONCOKKDLHA)
	{
		KEHBNDGCGEA.Clear();
		for (int i = 0; i < LIIPPFLBKCJ.Count; i++)
		{
			HMMGIHBOJKC hMMGIHBOJKC = new HMMGIHBOJKC();
			hMMGIHBOJKC.DONIJOKCEHD = LIIPPFLBKCJ.get_Item(i);
			uint lLICGGDKHLL = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(hMMGIHBOJKC.DONIJOKCEHD).OHOBGIGFMNL[0];
			hMMGIHBOJKC.LLICGGDKHLL = lLICGGDKHLL;
			if (MONCOKKDLHA.ContainsKey(hMMGIHBOJKC.DONIJOKCEHD))
			{
				foreach (KeyValuePair<uint, uint> item in MONCOKKDLHA[hMMGIHBOJKC.DONIJOKCEHD].CBLHHMLLKCE)
				{
					hMMGIHBOJKC.ECCLOLDOONI(item.Key, item.Value);
				}
			}
			KEHBNDGCGEA.Add((uint)(i + 1), hMMGIHBOJKC);
		}
	}

	public string LNNAIBKJDME()
	{
		uint num = MGMFHBALOHL();
		if (KEHBNDGCGEA.TryGetValue(num, out var value))
		{
			string text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(value.DONIJOKCEHD).KLBBPLLAAOO);
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(value.LLICGGDKHLL)?.FGFDEEDIBAO;
			for (int num2 = repeatedField.Count - 1; num2 >= 0; num2--)
			{
				if (OCOIMFNOPNJ(num, (uint)(num2 + 1)) != 0)
				{
					uint num3 = repeatedField[num2];
					HFIMOAAKHJO dataById = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num3);
					return text + "·" + dataById.KFJCBOOLFIP.EFBNCCHMFCE;
				}
			}
		}
		return "";
	}

	public List<JKPHDKCBFJB> BIDJLCEIJEI(List<JKPHDKCBFJB> GIBENIAFBNJ)
	{
		List<JKPHDKCBFJB> list = new List<JKPHDKCBFJB>();
		List<JKPHDKCBFJB> list2 = new List<JKPHDKCBFJB>();
		List<JKPHDKCBFJB> list3 = new List<JKPHDKCBFJB>();
		for (int i = 0; i < GIBENIAFBNJ.Count; i++)
		{
			HMMGIHBOJKC value2;
			if (CCHNGGJPJDL.TryGetValue(GIBENIAFBNJ.get_Item(i).KJCIKGFCDEP, out var value))
			{
				if (value)
				{
					list.Add(GIBENIAFBNJ.get_Item(i));
				}
				else
				{
					list2.Add(GIBENIAFBNJ.get_Item(i));
				}
			}
			else if (KEHBNDGCGEA.TryGetValue(GIBENIAFBNJ.get_Item(i).NIGNAOPNOIE, out value2))
			{
				value2.FGNCAOICLOF(GIBENIAFBNJ.get_Item(i).JGHOMMNALCB, out var CCKEOLCCCJH);
				if (CCKEOLCCCJH == 0)
				{
					list3.Add(GIBENIAFBNJ.get_Item(i));
				}
				else
				{
					list2.Add(GIBENIAFBNJ.get_Item(i));
				}
			}
		}
		list2.AddRange(list3);
		list2.AddRange(list);
		return list2;
	}

	public uint BJEMOCPHBKI(uint DONIJOKCEHD, uint GLFMPLKHPLO)
	{
		if (CGDHAOHGHFF != null && CGDHAOHGHFF.DONIJOKCEHD == DONIJOKCEHD && CGDHAOHGHFF.EGFHHKANAJM == GLFMPLKHPLO)
		{
			return CGDHAOHGHFF.MLEEBIJAMKI;
		}
		return 0u;
	}

	public bool DNHBPGGHDGD(uint DONIJOKCEHD)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(DONIJOKCEHD);
			if (!value.JBCLJKHDFHI())
			{
				return false;
			}
			if (DONIJOKCEHD == 1)
			{
				return true;
			}
			uint num = DONIJOKCEHD - 1;
			if (dataById.GKKGIDAEMFK == 1)
			{
				if (DONIJOKCEHD != AHMKPEHKCBN)
				{
					return false;
				}
				num = 0u;
				for (int i = 0; i < LKPKEOCIFAI.DIIIDJKAMAD.Count && LKPKEOCIFAI.DIIIDJKAMAD[i].GKKGIDAEMFK != 1; i++)
				{
					num = ((LKPKEOCIFAI.DIIIDJKAMAD[i].BJHIGAPDGBP > num) ? LKPKEOCIFAI.DIIIDJKAMAD[i].BJHIGAPDGBP : num);
				}
			}
			MOHIIAGNJIK dataById2 = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			while (num != 0 && dataById2.GKKGIDAEMFK == 1)
			{
				num--;
				dataById2 = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			}
			if (KEHBNDGCGEA.TryGetValue(num, out var value2) && value2.JBCLJKHDFHI() && value2.BBMICNKIMNE())
			{
				return true;
			}
		}
		return false;
	}

	private void ILMELONGEGH(JDACPDNJKDH LDMHEHEFKNL)
	{
		CCHNGGJPJDL.Clear();
		Singleton<MessageSystemEx>.Instance.SendMessage(1856u, null);
	}

	private void BDGFDACLGDD(ICHFBMMJMAJ CBJNHMPKKCN)
	{
		uint num = CBJNHMPKKCN.MLFAJAPNCIG;
		uint num2 = CBJNHMPKKCN.CBLHHMLLKCE;
		uint num3 = CBJNHMPKKCN.ILHHEBJIMJJ;
		CGDHAOHGHFF.DONIJOKCEHD = num;
		CGDHAOHGHFF.EGFHHKANAJM = num2;
		CGDHAOHGHFF.MLEEBIJAMKI = num3;
		if (KEHBNDGCGEA.TryGetValue(num, out var value))
		{
			value.FGNCAOICLOF(num2, out var CCKEOLCCCJH);
			if (CCKEOLCCCJH == 0 && num3 != 0)
			{
				if (value.OFPDBKEFOMF() == num2)
				{
					if (num < KEHBNDGCGEA.Count)
					{
						CGDHAOHGHFF.MINFCOFMAHA = AJHDCOJIOGH.LEEKALAJGLG.NextGroup;
					}
				}
				else
				{
					CGDHAOHGHFF.MINFCOFMAHA = AJHDCOJIOGH.LEEKALAJGLG.NextLevel;
				}
			}
			value.ECCLOLDOONI(num2, num3);
		}
		uint num4 = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num).AKFBPHIKGDJ[0];
		uint key = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(num4).MKFKIGOPDGB[(int)(num2 - 1)];
		CCHNGGJPJDL[key] = false;
	}

	public void GIOFIBNHHNH()
	{
		if (CGDHAOHGHFF != null)
		{
			CGDHAOHGHFF.MLEEBIJAMKI = 0u;
		}
	}

	public string OOIIANCJLMP()
	{
		return GAFMDCEAGHO();
	}

	public string GAFMDCEAGHO()
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(38L, ignoreEmpty: true);
		string[] array = dataById.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int num = int.Parse(dataById.MIPEEHACPHH);
		int num2 = 0;
		int dayOfWeek = (int)dateTime.DayOfWeek;
		if (dayOfWeek > num)
		{
			num2 = 7 - dayOfWeek + num;
		}
		else
		{
			num2 = ((dayOfWeek < num) ? (num - dayOfWeek) : ((dateTime.Hour >= int.Parse(array[0]) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute >= int.Parse(array[1])) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute != int.Parse(array[1]) || dateTime.Second >= 0)) ? 7 : 0));
		}
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0).AddDays(num2);
		TimeSpan timeSpan = dateTime2 - dateTime;
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(10005), NJLJGIPKOMP.DPNHHMCGAOC((long)((double)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + timeSpan.TotalSeconds)));
	}

	public void JCHINEKLPOO(List<uint> OBCJHIGJIFL)
	{
		for (int i = 0; i < OBCJHIGJIFL.Count; i++)
		{
			CCHNGGJPJDL[OBCJHIGJIFL.get_Item(i)] = true;
		}
	}

	public bool BEJMJAJHKFM()
	{
		return NJDMPAIDLJC();
	}

	public uint DOGIOPEPMAN(uint DONIJOKCEHD, uint HIAOAPEBEFG)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			value.FGNCAOICLOF(HIAOAPEBEFG, out var CCKEOLCCCJH);
			return CCKEOLCCCJH + 1;
		}
		return 1u;
	}

	private void JBOOIHEOIGN(HMIELNMIGPC IFNKOGPEFBM)
	{
	}

	public void HHDMAGFKILB()
	{
		List<uint> list = HDAIBDPLNDN();
		for (int i = 0; i < list.Count; i++)
		{
			if (!KEHBNDGCGEA.TryGetValue(list.get_Item(i), out var value))
			{
				continue;
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(value.LLICGGDKHLL)?.MKFKIGOPDGB;
			for (int j = 0; j < repeatedField.Count; j++)
			{
				int eGFHHKANAJM = j + 1;
				if (value.FGNCAOICLOF((uint)eGFHHKANAJM, out var CCKEOLCCCJH) && CCKEOLCCCJH == 2)
				{
					value.ECCLOLDOONI((uint)eGFHHKANAJM, 1u);
				}
			}
		}
	}

	public uint MGMFHBALOHL()
	{
		uint num = 1u;
		foreach (KeyValuePair<uint, HMMGIHBOJKC> item in KEHBNDGCGEA)
		{
			if (DNHBPGGHDGD(item.Value.DONIJOKCEHD) && num < item.Value.DONIJOKCEHD)
			{
				num = item.Value.DONIJOKCEHD;
			}
		}
		return num;
	}

	public int EOHADGLFNDF()
	{
		if (BFDDLMIANIM > 0)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(BFDDLMIANIM);
			if (dataById != null)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (dataById.INGKKACELNO <= num && dataById.ONICPOLHFEP > num)
				{
					return (int)(dataById.ONICPOLHFEP - num);
				}
			}
		}
		return 0;
	}

	public int BBKDKLLFKHB()
	{
		List<JKPHDKCBFJB> list = OICPBKIPBCP();
		List<JKPHDKCBFJB> list2 = new List<JKPHDKCBFJB>();
		for (int i = 0; i < list.Count; i++)
		{
			if (CCHNGGJPJDL.TryGetValue(list.get_Item(i).KJCIKGFCDEP, out var value) && value)
			{
				list2.Add(list.get_Item(i));
			}
		}
		return list2.Count;
	}

	private int HOIDLEKJLPN(uint DONIJOKCEHD, uint EGFHHKANAJM)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			return (int)value.AGCONDHCNCA(EGFHHKANAJM);
		}
		return 0;
	}

	public bool GGJPGDPDKMI(uint DONIJOKCEHD, uint EGFHHKANAJM, uint MLEEBIJAMKI)
	{
		int num = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + DDNNPPMHJIA + (DONIJOKCEHD * 100 + EGFHHKANAJM), 0);
		return MLEEBIJAMKI > num;
	}

	public int DLJNBHIBLEC()
	{
		return OICPBKIPBCP().Count;
	}

	public void OIFKIDKIFMF()
	{
		if (CGDHAOHGHFF != null)
		{
			CGDHAOHGHFF.DONIJOKCEHD = 0u;
			CGDHAOHGHFF.EGFHHKANAJM = 0u;
			CGDHAOHGHFF.MLEEBIJAMKI = 0u;
			CGDHAOHGHFF.MINFCOFMAHA = AJHDCOJIOGH.LEEKALAJGLG.None;
		}
	}

	private void POCFLGONIDA(IKJIENGNFBI AGIAEBKPEIM)
	{
	}

	public GACFENELOFN GAKKDBFIDEK(JKPHDKCBFJB DMLAAAJAFLL)
	{
		if (CCHNGGJPJDL.TryGetValue(DMLAAAJAFLL.KJCIKGFCDEP, out var value))
		{
			if (value)
			{
				return GACFENELOFN.Received;
			}
			return GACFENELOFN.CanReceive;
		}
		if (KEHBNDGCGEA.TryGetValue(DMLAAAJAFLL.NIGNAOPNOIE, out var value2))
		{
			value2.FGNCAOICLOF(DMLAAAJAFLL.JGHOMMNALCB, out var CCKEOLCCCJH);
			if (CCKEOLCCCJH == 0)
			{
				return GACFENELOFN.NotFinish;
			}
			return GACFENELOFN.CanReceive;
		}
		return GACFENELOFN.NotFinish;
	}

	public int DCIMJCHPEIG()
	{
		return (int)CGDHAOHGHFF.MINFCOFMAHA;
	}

	public void MKJABHMNHKH()
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "MythicTimestamp", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public void EBAIGFFIGCK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JOIMELBGHDJ dKMPBDOFJNA = new JOIMELBGHDJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool HLEACCBCPOG(uint DONIJOKCEHD)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			return value.BBMICNKIMNE();
		}
		return false;
	}

	public int PHNHEGJCKPL(uint NEGDFCHNILB)
	{
		if (KEHBNDGCGEA.TryGetValue(NEGDFCHNILB, out var value))
		{
			uint lLICGGDKHLL = value.LLICGGDKHLL;
			int num = 0;
			int num2 = 0;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(lLICGGDKHLL)?.MKFKIGOPDGB;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				int eGFHHKANAJM = i + 1;
				num++;
				if (value.FGNCAOICLOF((uint)eGFHHKANAJM, out var CCKEOLCCCJH))
				{
					num2 += ((CCKEOLCCCJH != 0) ? 1 : 0);
				}
			}
			if (num == 0)
			{
				return 0;
			}
			return Mathf.CeilToInt((float)num2 * 100f / (float)num);
		}
		return 0;
	}

	private DateTime EBLJILNIMAH(uint LMPKNNDBFFF)
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(38L, ignoreEmpty: true);
		string[] array = dataById.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(LMPKNNDBFFF);
		int num = int.Parse(dataById.MIPEEHACPHH);
		int num2 = 0;
		int dayOfWeek = (int)dateTime.DayOfWeek;
		if (dayOfWeek > num)
		{
			num2 = 7 - dayOfWeek + num;
		}
		else
		{
			num2 = ((dayOfWeek < num) ? (num - dayOfWeek) : ((dateTime.Hour >= int.Parse(array[0]) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute >= int.Parse(array[1])) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute != int.Parse(array[1]) || dateTime.Second >= 0)) ? 7 : 0));
		}
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0).AddDays(num2);
	}

	public void FAHMOGONHCG(List<uint> OBCJHIGJIFL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OBCJHIGJIFL.Count > 0)
		{
			CBCCOCOEEGB cBCCOCOEEGB = new CBCCOCOEEGB();
			for (int i = 0; i < OBCJHIGJIFL.Count; i++)
			{
				cBCCOCOEEGB.JKKINPFEHHB.Add(OBCJHIGJIFL.get_Item(i));
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cBCCOCOEEGB, JJKNCOLEFOO);
		}
	}

	private void JPHNCEMNKMF(GACFGNMHEFH CBJNHMPKKCN)
	{
		MapField<uint, EDBNJANLCMB> mONCOKKDLHA = CBJNHMPKKCN.GNFCOGGNDKE.LCKPJBPHNOJ;
		List<uint> lIIPPFLBKCJ = HDAIBDPLNDN();
		AMGPNCNNNLI(lIIPPFLBKCJ, mONCOKKDLHA);
		CCHNGGJPJDL = CBJNHMPKKCN.GNFCOGGNDKE.CFEKCFNGKHJ;
	}

	public List<JKPHDKCBFJB> OICPBKIPBCP()
	{
		List<JKPHDKCBFJB> list = new List<JKPHDKCBFJB>();
		List<uint> list2 = HDAIBDPLNDN();
		for (int i = 0; i < list2.Count; i++)
		{
			if (LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(list2.get_Item(i)).GKKGIDAEMFK != 1 && KEHBNDGCGEA.TryGetValue(list2.get_Item(i), out var value))
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(value.LLICGGDKHLL)?.MKFKIGOPDGB;
				for (int j = 0; j < repeatedField.Count; j++)
				{
					JKPHDKCBFJB item = new JKPHDKCBFJB
					{
						NIGNAOPNOIE = list2.get_Item(i),
						KJCIKGFCDEP = repeatedField[j],
						JGHOMMNALCB = (uint)(j + 1)
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	public bool OBAGNDJFAEB(uint LMPKNNDBFFF)
	{
		DateTime dateTime = EBLJILNIMAH(LMPKNNDBFFF);
		DateTime dateTime2 = EBLJILNIMAH(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return new DateTimeOffset(dateTime).ToUnixTimeMilliseconds() != new DateTimeOffset(dateTime2).ToUnixTimeMilliseconds();
	}

	public int APILMIFFMIL(uint DONIJOKCEHD)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			uint lLICGGDKHLL = value.LLICGGDKHLL;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(lLICGGDKHLL)?.FGFDEEDIBAO;
			int num = -1;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint eGFHHKANAJM = (uint)(i + 1);
				if (value.GDOMAICOOFD(eGFHHKANAJM))
				{
					num++;
					continue;
				}
				return num;
			}
			return num;
		}
		return -1;
	}

	public int OCPJFJMFHKN(uint DONIJOKCEHD)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			if (DONIJOKCEHD == 1)
			{
				if (!value.JBCLJKHDFHI())
				{
					return 2;
				}
				return 0;
			}
			uint key = DONIJOKCEHD - 1;
			if (KEHBNDGCGEA.TryGetValue(key, out var value2) && !value2.BBMICNKIMNE())
			{
				return 1;
			}
			if (!value.JBCLJKHDFHI())
			{
				return 2;
			}
			return 0;
		}
		return -1;
	}

	[CompilerGenerated]
	private void MIODLMBMPEM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001 && BFDDLMIANIM > 0)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(BFDDLMIANIM);
			if (dataById != null)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (dataById.INGKKACELNO <= num && dataById.ONICPOLHFEP > num)
				{
					Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(dataById.ONICPOLHFEP - num, BPPCGADLHGI);
				}
				if (AHMKPEHKCBN > 0 && AHMKPEHKCBN != (int)dataById.JJJJFNFNCAI[0])
				{
					AHMKPEHKCBN = (int)dataById.JJJJFNFNCAI[0];
					Singleton<MessageSystemEx>.Instance.SendMessage(1855u, null);
				}
				else
				{
					AHMKPEHKCBN = (int)dataById.JJJJFNFNCAI[0];
				}
				return;
			}
		}
		BFDDLMIANIM = -1;
		AHMKPEHKCBN = -1;
		Singleton<MessageSystemEx>.Instance.SendMessage(1855u, null);
	}

	public void JCLICCINMHO(uint DONIJOKCEHD, uint EGFHHKANAJM, uint MLEEBIJAMKI)
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + DDNNPPMHJIA + (DONIJOKCEHD * 100 + EGFHHKANAJM);
		if (PlayerPrefs.GetInt(key, 0) < MLEEBIJAMKI)
		{
			PlayerPrefs.SetInt(key, (int)MLEEBIJAMKI);
		}
	}

	public bool LLOAHBDIIBN(uint NEGDFCHNILB)
	{
		bool result = true;
		if (KEHBNDGCGEA.TryGetValue(NEGDFCHNILB, out var value))
		{
			uint lLICGGDKHLL = value.LLICGGDKHLL;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(lLICGGDKHLL)?.MKFKIGOPDGB;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				int eGFHHKANAJM = i + 1;
				if (value.FGNCAOICLOF((uint)eGFHHKANAJM, out var CCKEOLCCCJH))
				{
					if (CCKEOLCCCJH < 1)
					{
						result = false;
						break;
					}
					continue;
				}
				result = false;
				break;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	public void LPGHBBNLIFA()
	{
		CGDHAOHGHFF = new AJHDCOJIOGH();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GACFGNMHEFH>(AFKDMDMGOAJ.MsgScSimCombatMythicInfo, JPHNCEMNKMF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ICHFBMMJMAJ>(AFKDMDMGOAJ.MsgScSimCombatMythicUpdate, BDGFDACLGDD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IKJIENGNFBI>(AFKDMDMGOAJ.MsgCsSimCombatMythicClaimLevelReward, POCFLGONIDA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HMIELNMIGPC>(AFKDMDMGOAJ.MsgCsSimCombatMythicConfirmNewPass, JBOOIHEOIGN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JDACPDNJKDH>(AFKDMDMGOAJ.MsgScSimCombatMythicWeekRefresh, ILMELONGEGH);
	}

	public uint IDIGOAEHHMK(uint NEGDFCHNILB)
	{
		if (KEHBNDGCGEA.TryGetValue(NEGDFCHNILB, out var value))
		{
			return value.LLICGGDKHLL;
		}
		return 0u;
	}

	public uint IGDMBBHBHBE(uint DONIJOKCEHD)
	{
		if (KEHBNDGCGEA.TryGetValue(DONIJOKCEHD, out var value))
		{
			uint lLICGGDKHLL = value.LLICGGDKHLL;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(lLICGGDKHLL)?.FGFDEEDIBAO;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num = (uint)(i + 1);
				if (!value.GDOMAICOOFD(num))
				{
					return num;
				}
			}
			return (uint)repeatedField.Count;
		}
		return 1u;
	}

	public bool NJDMPAIDLJC()
	{
		List<JKPHDKCBFJB> gIBENIAFBNJ = OICPBKIPBCP();
		return BKMMKGFLCGJ(gIBENIAFBNJ).Count > 0;
	}

	public void NACJGGANEDF()
	{
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(12u, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001 && BFDDLMIANIM > 0)
			{
				FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(BFDDLMIANIM);
				if (dataById != null)
				{
					uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					if (dataById.INGKKACELNO <= num && dataById.ONICPOLHFEP > num)
					{
						Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(dataById.ONICPOLHFEP - num, BPPCGADLHGI);
					}
					if (AHMKPEHKCBN > 0 && AHMKPEHKCBN != (int)dataById.JJJJFNFNCAI[0])
					{
						AHMKPEHKCBN = (int)dataById.JJJJFNFNCAI[0];
						Singleton<MessageSystemEx>.Instance.SendMessage(1855u, null);
					}
					else
					{
						AHMKPEHKCBN = (int)dataById.JJJJFNFNCAI[0];
					}
					return;
				}
			}
			BFDDLMIANIM = -1;
			AHMKPEHKCBN = -1;
			Singleton<MessageSystemEx>.Instance.SendMessage(1855u, null);
		});
	}

	public void HIEEPMPIBJD()
	{
		KEHBNDGCGEA?.Clear();
	}

	public List<uint> BKMMKGFLCGJ(List<JKPHDKCBFJB> GIBENIAFBNJ)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < GIBENIAFBNJ.Count; i++)
		{
			HMMGIHBOJKC value2;
			if (CCHNGGJPJDL.TryGetValue(GIBENIAFBNJ.get_Item(i).KJCIKGFCDEP, out var value))
			{
				if (!value)
				{
					list.Add(GIBENIAFBNJ.get_Item(i).KJCIKGFCDEP);
				}
			}
			else if (KEHBNDGCGEA.TryGetValue(GIBENIAFBNJ.get_Item(i).NIGNAOPNOIE, out value2))
			{
				value2.FGNCAOICLOF(GIBENIAFBNJ.get_Item(i).JGHOMMNALCB, out var CCKEOLCCCJH);
				if (CCKEOLCCCJH != 0)
				{
					list.Add(GIBENIAFBNJ.get_Item(i).KJCIKGFCDEP);
				}
			}
		}
		return list;
	}

	public uint OCOIMFNOPNJ(uint NEGDFCHNILB, uint EGFHHKANAJM)
	{
		if (!DNHBPGGHDGD(NEGDFCHNILB))
		{
			return 0u;
		}
		if (KEHBNDGCGEA.TryGetValue(NEGDFCHNILB, out var value))
		{
			return value.OCOIMFNOPNJ(EGFHHKANAJM);
		}
		return 0u;
	}
}
