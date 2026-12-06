using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public static class PMDFPGDNAMH
{
	[CompilerGenerated]
	private sealed class JEKNHIGBJLL
	{
		public Dictionary<int, int> weightMap;

		internal int CGLMHDFDGCB(int a, int b)
		{
			if (weightMap.get_Item(a) <= weightMap.get_Item(b))
			{
				return 1;
			}
			return -1;
		}

		public JEKNHIGBJLL()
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

	public static List<CCACJCMPLPE> EJNAADKAKNE = new List<CCACJCMPLPE>();

	public static bool OCHOENHGGDA(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD)
	{
		uint num = GBHGCBDFLID.AHMADCAGALK(KFFADGEBFCD);
		if (num >= 1)
		{
			for (uint num2 = 1u; num2 <= 4; num2++)
			{
				if (GBHGCBDFLID.EEHNFEMADHH(KFFADGEBFCD, num2))
				{
					return true;
				}
			}
		}
		if (num >= 2)
		{
			for (uint num3 = 5u; num3 <= 6; num3++)
			{
				if (GBHGCBDFLID.EEHNFEMADHH(KFFADGEBFCD, num3))
				{
					return true;
				}
			}
		}
		if (num >= 3)
		{
			for (uint num4 = 7u; num4 <= 7; num4++)
			{
				if (GBHGCBDFLID.EEHNFEMADHH(KFFADGEBFCD, num4))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static BGEEAGJOFJG OIFPOFOGNOK(this ALFOOBAFOFO GBHGCBDFLID, uint CABMHIFLLGP, bool GEKEBBMFKJH = false)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP, ignoreEmpty: true);
		if (dataById != null)
		{
			BGEEAGJOFJG bGEEAGJOFJG = null;
			JOMGLNKKGBO dataById2 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(dataById.AALAACBPIGA);
			if (dataById2 == null)
			{
				LoggerHelper.Error("配置或者数据错误,不存在技能组" + dataById.AALAACBPIGA);
				return null;
			}
			{
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					BGEEAGJOFJG dataById3 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
					bool flag = true;
					foreach (KeyValuePair<uint, uint> item2 in dataById3.AGMJEMCAGOH)
					{
						long num;
						if (GEKEBBMFKJH)
						{
							GBHGCBDFLID.OPPJLAANDMD.TryGetValue((int)item2.Key, out var value);
							num = value;
						}
						else
						{
							num = GBHGCBDFLID.JMJGDAGECHD(item2.Key);
						}
						flag = flag && num >= item2.Value;
					}
					if (flag && (bGEEAGJOFJG == null || dataById3.GMKDHNNCNDB > bGEEAGJOFJG.GMKDHNNCNDB))
					{
						bGEEAGJOFJG = dataById3;
					}
				}
				return bGEEAGJOFJG;
			}
		}
		return null;
	}

	public static RepeatedField<uint> BCOOJBANGLL(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD)
	{
		if (GBHGCBDFLID.EOGCOOPNJFA.ContainsKey(KFFADGEBFCD))
		{
			return GBHGCBDFLID.EOGCOOPNJFA[KFFADGEBFCD].MBGFAMDIEBJ;
		}
		return new RepeatedField<uint>();
	}

	public static void BBCCJFLDOBB(this ALFOOBAFOFO GBHGCBDFLID)
	{
		if (GBHGCBDFLID.OABOLLJOILE.Count < 3)
		{
			for (int i = GBHGCBDFLID.OABOLLJOILE.Count; i < 3; i++)
			{
				GBHGCBDFLID.OABOLLJOILE.Add(new EIMCGCHFEJM());
			}
		}
	}

	public static List<int> PPFBOPIACKP(this ALFOOBAFOFO GBHGCBDFLID)
	{
		JEKNHIGBJLL CS_0024_003C_003E8__locals5 = new JEKNHIGBJLL();
		List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };
		CS_0024_003C_003E8__locals5.weightMap = new Dictionary<int, int>();
		for (int i = 1; i <= 6; i++)
		{
			CS_0024_003C_003E8__locals5.weightMap.set_Item(i, 0);
		}
		for (int j = 1; j <= 3; j++)
		{
			JGBCBIELGPC jGBCBIELGPC = GBHGCBDFLID.GBAGPFHFPKB(j).INPCDELNIBI();
			if (jGBCBIELGPC == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item in jGBCBIELGPC.ODCBBFDGFHP)
			{
				CS_0024_003C_003E8__locals5.weightMap.get_Item((int)item.Key) += (int)item.Value;
			}
		}
		list.Sort((int a, int b) => (CS_0024_003C_003E8__locals5.weightMap.get_Item(a) <= CS_0024_003C_003E8__locals5.weightMap.get_Item(b)) ? 1 : (-1));
		return list;
	}

	public static uint AHJJPLPHEJN(this ALFOOBAFOFO GBHGCBDFLID)
	{
		uint num = 0u;
		for (uint num2 = 1u; num2 <= 6; num2++)
		{
			num += GBHGCBDFLID.ONHHFFHOHNO(num2);
		}
		return num;
	}

	public static BGEEAGJOFJG GIDFPLEKFMA(this BGEEAGJOFJG DMLAAAJAFLL)
	{
		foreach (uint item in LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(DMLAAAJAFLL.JNPDINAFDHC).BJHIGAPDGBP)
		{
			BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
			if (dataById.GMKDHNNCNDB == DMLAAAJAFLL.GMKDHNNCNDB + 1)
			{
				return dataById;
			}
		}
		return null;
	}

	public static uint IIHAMKCMNFB(this ALFOOBAFOFO GBHGCBDFLID, int CBJNDIILHBB)
	{
		BGEEAGJOFJG bGEEAGJOFJG = GBHGCBDFLID.HBDKGMAGHGP(CBJNDIILHBB);
		if (bGEEAGJOFJG == null)
		{
			return 0u;
		}
		uint num = bGEEAGJOFJG.BKDJLAHFHCI;
		foreach (KeyValuePair<uint, uint> item in bGEEAGJOFJG.DPLBCIFLIAJ)
		{
			num += GBHGCBDFLID.JMJGDAGECHD(item.Key) * item.Value / 1000;
		}
		return num;
	}

	public static uint EPHBNLKMEBI(this ALFOOBAFOFO GBHGCBDFLID)
	{
		uint result = 0u;
		for (int i = 1; i <= 3; i++)
		{
			EIMCGCHFEJM eIMCGCHFEJM = GBHGCBDFLID.GBAGPFHFPKB(i);
			if (eIMCGCHFEJM != null && eIMCGCHFEJM.HMLOCELPAKD != 0)
			{
				result = eIMCGCHFEJM.HMLOCELPAKD;
				break;
			}
		}
		return result;
	}

	public static bool FKEKNOKFDFG(uint KOKKEMABOMA, uint INBEPFFJIJG = 1u)
	{
		GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.OOKMHHBCBEI.OMLJOLDNBOE.Count; i++)
		{
			uint num = dataById.OOKMHHBCBEI.OMLJOLDNBOE[i];
			uint num2 = dataById.OOKMHHBCBEI.DNKINNAGKKE[i];
			uint num3 = INBEPFFJIJG * num2;
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) < num3 && !FKEKNOKFDFG(num, (uint)(num3 - Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L))))
			{
				return false;
			}
		}
		for (int j = 0; j < dataById.DNHKFKHNIAL.OMLJOLDNBOE.Count; j++)
		{
			uint iHCHOJFOAAJ = dataById.DNHKFKHNIAL.OMLJOLDNBOE[j];
			uint num4 = dataById.DNHKFKHNIAL.DNKINNAGKKE[j];
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < num4 * INBEPFFJIJG)
			{
				return false;
			}
		}
		return true;
	}

	public static List<uint> DHNKCLMLGLN(this EIMCGCHFEJM GBBGJIHLGHK)
	{
		List<uint> list = GBBGJIHLGHK.BBMCDCFNJII.ToList();
		if (GBBGJIHLGHK.HMLOCELPAKD != 0 && list.Count == 0)
		{
			uint num = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(GBBGJIHLGHK.HMLOCELPAKD).ILKDJLOJNFM;
			foreach (uint item in LKPKEOCIFAI.PGPCPBAKJCD.GetDataById(num).BJHIGAPDGBP)
			{
				list.Add(item);
			}
			list.Sort((uint a, uint b) =>
			{
				GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(a);
				GNJINIOPIKE dataById2 = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(b);
				return dataById.OFEAMDIDEMG.CompareTo(dataById2.OFEAMDIDEMG);
			});
		}
		return list;
	}

	public static bool EEHNFEMADHH(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD, uint CBJNDIILHBB)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.SupportBaseChip))
		{
			return false;
		}
		uint num = GBHGCBDFLID.AHMADCAGALK(KFFADGEBFCD);
		if (num < 2 && CBJNDIILHBB > 4)
		{
			return false;
		}
		if (num < 3 && CBJNDIILHBB > 6)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = GBHGCBDFLID.BCOOJBANGLL(KFFADGEBFCD);
		if (repeatedField.Count >= CBJNDIILHBB && repeatedField[(int)(CBJNDIILHBB - 1)] != 0)
		{
			return false;
		}
		IHLEIOAGHII dataById = LKPKEOCIFAI.PNGAGLFCDNH.GetDataById(CBJNDIILHBB);
		if (GBHGCBDFLID.GPINHMDCNHH() < dataById.HJIEKEMOAPE)
		{
			return false;
		}
		foreach (CCACJCMPLPE item in Singleton<CDKEAIBCBLG>.Instance.LLALBKHGJFJ(KFFADGEBFCD, dataById.HOGLEHGEDLB, null, EJNAADKAKNE))
		{
			bool flag = false;
			foreach (uint item2 in repeatedField)
			{
				if (item2 == item.BJHIGAPDGBP)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return true;
			}
		}
		return false;
	}

	public static bool KJAKFMDAHOP(this ALFOOBAFOFO GBHGCBDFLID, bool LNFCHLKALPB = false)
	{
		for (uint num = 1u; num <= 3; num++)
		{
			if (GBHGCBDFLID.PKANOIIHNKL(num, LNFCHLKALPB))
			{
				return true;
			}
		}
		return false;
	}

	public static uint ONHHFFHOHNO(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD)
	{
		uint num = 0u;
		if (GBHGCBDFLID.EOGCOOPNJFA.ContainsKey(KFFADGEBFCD))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.APNHMMDLGAO.GetDataById(KFFADGEBFCD).BJHIGAPDGBP;
			RepeatedField<uint> repeatedField2 = GBHGCBDFLID.BCOOJBANGLL(KFFADGEBFCD);
			foreach (uint item in repeatedField)
			{
				IHLEIOAGHII dataById = LKPKEOCIFAI.PNGAGLFCDNH.GetDataById(item);
				int num2 = (int)(dataById.LHCAEBKONEA - 1);
				if (repeatedField2.Count > num2 && repeatedField2[num2] != 0)
				{
					num += dataById.HJIEKEMOAPE;
				}
			}
		}
		return num;
	}

	public static uint AGICJADEOFP(this EIMCGCHFEJM GBBGJIHLGHK)
	{
		List<uint> list = GBBGJIHLGHK.DHNKCLMLGLN();
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(num, ignoreEmpty: true);
			if (dataById != null && (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) > 0 || dataById.JGAEACFOCNA == 0))
			{
				return num;
			}
			if (Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(num) && FKEKNOKFDFG(num))
			{
				return num;
			}
		}
		return 0u;
	}

	public static List<uint> CMKPHOGAMBI(this ALFOOBAFOFO GBHGCBDFLID)
	{
		List<uint> list = new List<uint>();
		for (uint num = 1u; num <= 6; num++)
		{
			list.Add(GBHGCBDFLID.ONHHFFHOHNO(num));
		}
		return list;
	}

	public static bool CGMDPKALIEO(this ALFOOBAFOFO GBHGCBDFLID, bool LNFCHLKALPB = false)
	{
		if (GBHGCBDFLID.IBGLBMPKGAB() || GBHGCBDFLID.KJAKFMDAHOP(LNFCHLKALPB))
		{
			return GBHGCBDFLID.EPHBNLKMEBI() != 0;
		}
		return false;
	}

	public static bool PKANOIIHNKL(this ALFOOBAFOFO GBHGCBDFLID, uint CBJNDIILHBB, bool LNFCHLKALPB = false)
	{
		PGGOGJLNCOD dataById = LKPKEOCIFAI.BBMLAIOMPGN.GetDataById(CBJNDIILHBB);
		if (dataById == null || dataById.DOOMPPCCIDO > Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK || dataById.KJBIJECCEMK == 0)
		{
			return false;
		}
		uint num = GBHGCBDFLID.FIIBMIKDFLK[(int)(CBJNDIILHBB - 1)];
		if (num == 0)
		{
			if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.SupportCoreChip))
			{
				return false;
			}
			foreach (KeyValuePair<uint, GFPDJEOLCMC> item in Singleton<CDKEAIBCBLG>.Instance.GDDOBNLKFIG)
			{
				bool flag = false;
				foreach (uint item2 in GBHGCBDFLID.FIIBMIKDFLK)
				{
					if (item2 != 0 && Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(item2).INPCDELNIBI().NLNIODAMACF == item.Value.INPCDELNIBI().NLNIODAMACF)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					return true;
				}
			}
			return false;
		}
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.SupportCoreChipBreak))
		{
			return false;
		}
		if (Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(num).BBPFCDMLLKF())
		{
			return !LNFCHLKALPB;
		}
		return false;
	}

	public static uint AHMADCAGALK(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD)
	{
		RepeatedField<uint> repeatedField = GBHGCBDFLID.BCOOJBANGLL(KFFADGEBFCD);
		for (int i = 1; i <= 7; i++)
		{
			if (repeatedField.Count < i || repeatedField[i - 1] == 0)
			{
				if (i <= 4)
				{
					return 1u;
				}
				if (i <= 6)
				{
					return 2u;
				}
			}
		}
		return 3u;
	}

	public static uint JBGAFOOPCJB(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD, uint CBJNDIILHBB)
	{
		if (GBHGCBDFLID.BCOOJBANGLL(KFFADGEBFCD).Count >= CBJNDIILHBB)
		{
			return GBHGCBDFLID.BCOOJBANGLL(KFFADGEBFCD)[(int)(CBJNDIILHBB - 1)];
		}
		return 0u;
	}

	public static JGBCBIELGPC INPCDELNIBI(this EIMCGCHFEJM CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.HMLOCELPAKD == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CBJNHMPKKCN.HMLOCELPAKD);
	}

	public static bool CJMNMOHHHIM(this BGEEAGJOFJG DMLAAAJAFLL)
	{
		foreach (uint item in LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(DMLAAAJAFLL.JNPDINAFDHC).BJHIGAPDGBP)
		{
			if (LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item).GMKDHNNCNDB > DMLAAAJAFLL.GMKDHNNCNDB)
			{
				return false;
			}
		}
		return true;
	}

	public static BGEEAGJOFJG HBDKGMAGHGP(this ALFOOBAFOFO GBHGCBDFLID, int CBJNDIILHBB)
	{
		EIMCGCHFEJM eIMCGCHFEJM = GBHGCBDFLID.GBAGPFHFPKB(CBJNDIILHBB);
		return GBHGCBDFLID.OIFPOFOGNOK(eIMCGCHFEJM.HMLOCELPAKD);
	}

	public static uint GPINHMDCNHH(this ALFOOBAFOFO GBHGCBDFLID)
	{
		uint num = Singleton<CHBCOICEBKF>.Instance.KLLHPLHJGPG();
		foreach (uint item in GBHGCBDFLID.CMKPHOGAMBI())
		{
			num -= item;
		}
		return num;
	}

	public static EIMCGCHFEJM GBAGPFHFPKB(this ALFOOBAFOFO GBHGCBDFLID, int CBJNDIILHBB)
	{
		if (GBHGCBDFLID.OABOLLJOILE.Count < 3)
		{
			for (int i = GBHGCBDFLID.OABOLLJOILE.Count; i < 3; i++)
			{
				GBHGCBDFLID.OABOLLJOILE.Add(new EIMCGCHFEJM());
			}
		}
		return GBHGCBDFLID.OABOLLJOILE[CBJNDIILHBB - 1];
	}

	public static string NFOHNMBCPAM(this ALFOOBAFOFO GBHGCBDFLID, int JFDBEBMJNEE = -1)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(GBHGCBDFLID.MOLMKCBPIAH))
		{
			foreach (EIMCGCHFEJM item in GBHGCBDFLID.OABOLLJOILE)
			{
				if (item.HMLOCELPAKD == 0)
				{
					continue;
				}
				int num = JFDBEBMJNEE;
				if (num == -1)
				{
					for (int i = 0; i < Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE.Count; i++)
					{
						if (Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE[i] == GBHGCBDFLID)
						{
							num = i + 1;
							break;
						}
					}
				}
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820044), num.ToString("D2"));
			}
			return HOMJKCMHFCE.OEFJKLGKDEC(820045);
		}
		return GBHGCBDFLID.MOLMKCBPIAH;
	}

	public static List<uint> FHONKOFAJOB(this ALFOOBAFOFO GBHGCBDFLID)
	{
		List<uint> list = new List<uint>();
		for (uint num = 1u; num <= 6; num++)
		{
			list.Add(GBHGCBDFLID.JMJGDAGECHD(num));
		}
		return list;
	}

	public static bool IBGLBMPKGAB(this ALFOOBAFOFO GBHGCBDFLID)
	{
		for (uint num = 1u; num <= 6; num++)
		{
			if (GBHGCBDFLID.OCHOENHGGDA(num))
			{
				return true;
			}
		}
		return false;
	}

	public static uint JMJGDAGECHD(this ALFOOBAFOFO GBHGCBDFLID, uint KFFADGEBFCD)
	{
		uint num = CHBCOICEBKF.IDKCKGPMFJI(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK, KFFADGEBFCD);
		foreach (KeyValuePair<uint, BJKMPACKABD> item in GBHGCBDFLID.EOGCOOPNJFA)
		{
			uint num2 = GBHGCBDFLID.AHMADCAGALK(item.Key);
			for (int i = 1; i <= 4; i++)
			{
				uint num3 = item.Value.MBGFAMDIEBJ[i - 1];
				if (num3 != 0)
				{
					CCACJCMPLPE aMHNIIGKHFH = Singleton<CDKEAIBCBLG>.Instance.ADOJKENBDPO.get_Item(num3);
					num += aMHNIIGKHFH.JMJGDAGECHD(KFFADGEBFCD);
				}
			}
			if (num2 >= 2)
			{
				for (int j = 5; j <= 6; j++)
				{
					uint num4 = item.Value.MBGFAMDIEBJ[j - 1];
					if (num4 != 0)
					{
						CCACJCMPLPE aMHNIIGKHFH2 = Singleton<CDKEAIBCBLG>.Instance.ADOJKENBDPO.get_Item(num4);
						num += aMHNIIGKHFH2.JMJGDAGECHD(KFFADGEBFCD);
					}
				}
			}
			if (num2 >= 3)
			{
				uint num5 = item.Value.MBGFAMDIEBJ[6];
				if (num5 != 0)
				{
					CCACJCMPLPE aMHNIIGKHFH3 = Singleton<CDKEAIBCBLG>.Instance.ADOJKENBDPO.get_Item(num5);
					num += aMHNIIGKHFH3.JMJGDAGECHD(KFFADGEBFCD);
				}
			}
		}
		return num;
	}

	public static void AECLAAADAIB(this EIMCGCHFEJM GBBGJIHLGHK, EIMCGCHFEJM FAGMGGJEEDO)
	{
		GBBGJIHLGHK.HMLOCELPAKD = FAGMGGJEEDO.HMLOCELPAKD;
		GBBGJIHLGHK.BBMCDCFNJII.Clear();
		GBBGJIHLGHK.BBMCDCFNJII.AddRange(FAGMGGJEEDO.BBMCDCFNJII);
		GBBGJIHLGHK.CFJOMFNGNMJ = FAGMGGJEEDO.CFJOMFNGNMJ;
	}
}
