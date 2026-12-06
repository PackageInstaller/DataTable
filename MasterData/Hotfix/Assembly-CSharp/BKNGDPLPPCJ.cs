using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class BKNGDPLPPCJ : Singleton<BKNGDPLPPCJ>
{
	public class ODJEHAJLEDE
	{
		public string MOLMKCBPIAH;

		public string OAJJJDJFKIB;

		public List<int> PJDDHKEIKNC;

		public ODJEHAJLEDE(string LOFOELMBDBM, string DIALDAOMAIB, List<int> ADNFBCMANFE)
		{
			MOLMKCBPIAH = LOFOELMBDBM;
			OAJJJDJFKIB = DIALDAOMAIB;
			PJDDHKEIKNC = ADNFBCMANFE;
		}
	}

	public enum ONEFPBMJAHA
	{
		BattleMirage,
		BattleSummoned
	}

	public enum NLMMEHLGLOH
	{
		TalentKey = 1,
		TalentKeyWithLevel
	}

	public enum ACIPAIAKPLJ
	{
		SwordSoul = 20
	}

	public enum EOPCKOBCCPM
	{
		SwordSoul = 1
	}

	public Dictionary<uint, uint> HDIBKPKGPBM = new Dictionary<uint, uint>();

	public Dictionary<uint, List<HOOKCBGHHLC>> BFHCCBNMLAM = new Dictionary<uint, List<HOOKCBGHHLC>>();

	public static bool FEAMHEABEDL(uint CMIJCFHPPEM)
	{
		return CMIJCFHPPEM / 100 % 100 == 20;
	}

	private void GEFEAOOBINN()
	{
		List<LKPNLJGDFAE> list = LKPKEOCIFAI.DHEFIGIJJIA.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			uint key = list.get_Item(i).KCIPJFKDOHH;
			uint num = (uint)list.get_Item(i).GMKDHNNCNDB;
			HOOKCBGHHLC item = LKPKEOCIFAI.FHDAGNCLMFK(list.get_Item(i).AFOODPIFHKD[0]);
			if (HDIBKPKGPBM.ContainsKey(key))
			{
				HDIBKPKGPBM.set_Item(key, (uint)Mathf.Max(num, HDIBKPKGPBM.get_Item(key)));
				BFHCCBNMLAM.get_Item(key).Add(item);
			}
			else
			{
				HDIBKPKGPBM.set_Item(key, num);
				BFHCCBNMLAM.set_Item(key, new List<HOOKCBGHHLC>());
				BFHCCBNMLAM.get_Item(key).Add(item);
			}
		}
	}

	public uint BCPBDINOLDK(uint KCIPJFKDOHH)
	{
		if (HDIBKPKGPBM.Count == 0)
		{
			GEFEAOOBINN();
		}
		if (HDIBKPKGPBM.ContainsKey(KCIPJFKDOHH))
		{
			return HDIBKPKGPBM.get_Item(KCIPJFKDOHH);
		}
		LoggerHelper.Error("未知的group_id:" + KCIPJFKDOHH);
		return 0u;
	}

	public static bool DBPDMEELJPE(EOICOPLMKAL HFFBNOLPGEK)
	{
		return FJDCLFBNAJD(HFFBNOLPGEK).Count > 0;
	}

	public static bool EPACCFGHBMA(uint KKEKLOFIBOE)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(KKEKLOFIBOE, HOMJKCMHFCE.AMIMOHLAOML.SpecialSkillGunGrade);
	}

	public static bool LNNEDFDMFJH(EOICOPLMKAL HFFBNOLPGEK, uint MLBNGMNOKCF, ref uint CMIJCFHPPEM)
	{
		if (HFFBNOLPGEK == null)
		{
			return false;
		}
		if (!DGNEDLAGLHB((uint)HFFBNOLPGEK.CMJCEJMNODO))
		{
			return false;
		}
		if (MLBNGMNOKCF <= 1)
		{
			return false;
		}
		uint num = HFFBNOLPGEK.MFEDIPDEJIO * 100 + MLBNGMNOKCF - 1;
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num);
		if (dataById == null)
		{
			return false;
		}
		if (!EPACCFGHBMA(num))
		{
			return false;
		}
		uint num2 = HFFBNOLPGEK.MFEDIPDEJIO * 100 + MLBNGMNOKCF;
		INANBOKMMBD dataById2 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num2);
		if (dataById2 == null)
		{
			return false;
		}
		if (!EPACCFGHBMA(num2))
		{
			return false;
		}
		uint num3 = ((dataById.ACFKDCHBLPH.Count > 0) ? dataById.ACFKDCHBLPH[0] : 0);
		uint num4 = ((dataById2.ACFKDCHBLPH.Count > 0) ? dataById2.ACFKDCHBLPH[0] : 0u);
		if (num3 == num4)
		{
			return false;
		}
		if (!FEAMHEABEDL(num4))
		{
			return false;
		}
		CMIJCFHPPEM = num4;
		return true;
	}

	public static List<uint> KNFGLGCOEKF(EOICOPLMKAL HFFBNOLPGEK)
	{
		List<uint> list = new List<uint>();
		if (HFFBNOLPGEK == null)
		{
			return list;
		}
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(HFFBNOLPGEK.MIGNINMBJFH, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		if (!EPACCFGHBMA(HFFBNOLPGEK.MIGNINMBJFH))
		{
			return list;
		}
		for (int i = 0; i < dataById.ACFKDCHBLPH.Count; i++)
		{
			uint num = dataById.ACFKDCHBLPH[i];
			if (FEAMHEABEDL(num) && LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(num, ignoreEmpty: true) != null)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public static void MPOBCNOBMGC(EOICOPLMKAL KHPNDKKKENF, bool PHPFLNOOEMJ = false, bool FCHEBAHDBEJ = false, bool CBHFKMPCIDF = false, bool HOMPIEKPIOP = false, uint JIOKPHGKJFI = 0u, int MIGNINMBJFH = 0)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkillSummoningDialog, new HLFACBKMFOO.MHCNFNNJLIG
		{
			GOIGHHDIENL = KHPNDKKKENF,
			ANIFCIBIABP = FJDCLFBNAJD(KHPNDKKKENF),
			GCCPEFFEDGL = KNFGLGCOEKF(KHPNDKKKENF),
			IGOKDMINHEG = PHPFLNOOEMJ,
			IBBFCAAOENK = FCHEBAHDBEJ,
			PBAOLKMKCCB = CBHFKMPCIDF,
			IFEHGFHAKEA = HOMPIEKPIOP,
			AKHADBCJLLF = JIOKPHGKJFI,
			IKMMJOALFLE = MIGNINMBJFH
		});
	}

	public static bool DGNEDLAGLHB(uint GLMHFKJLMDP)
	{
		return (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP)?.BNCFMDCIBNK ?? 0) == 1;
	}

	public static List<ODJEHAJLEDE> FJDCLFBNAJD(EOICOPLMKAL HFFBNOLPGEK)
	{
		List<ODJEHAJLEDE> list = new List<ODJEHAJLEDE>();
		if (HFFBNOLPGEK == null)
		{
			return list;
		}
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(HFFBNOLPGEK.MIGNINMBJFH, ignoreEmpty: true);
		bool? flag;
		if (dataById == null)
		{
			flag = null;
		}
		else
		{
			string text = dataById.JAAKEFBENGD;
			flag = ((text != null) ? new bool?(MFOJJCADFLK.FNGCCMMKDEK(text)) : ((bool?)null));
		}
		if (flag ?? true)
		{
			return list;
		}
		string[] array = dataById.JAAKEFBENGD.Split(',');
		foreach (string text2 in array)
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(text2))
			{
				continue;
			}
			string[] array2 = text2.Split(':');
			if (array2.Length < 2 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2))
			{
				continue;
			}
			switch ((ONEFPBMJAHA)result)
			{
			case ONEFPBMJAHA.BattleMirage:
			{
				KPJEMJMDFLI dataById4 = LKPKEOCIFAI.GCKPKAJPLBG.GetDataById(result2);
				if (dataById4 != null)
				{
					list.Add(new ODJEHAJLEDE(dataById4.LOFOELMBDBM.EFBNCCHMFCE, dataById4.GECJANICDID, dataById4.FEKLPCDKDMD.ToList()));
				}
				break;
			}
			case ONEFPBMJAHA.BattleSummoned:
			{
				HFJGCOAAHHK dataById2 = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(result2);
				if (dataById2 == null)
				{
					break;
				}
				bool flag2 = true;
				LoggerHelper.Info($"[NetCmdGunSkillData] 开始解析 visible_condition:[{dataById2.FINENFDIKFP}]");
				foreach (string item in dataById2.FINENFDIKFP)
				{
					if (!flag2)
					{
						continue;
					}
					string[] array3 = item.Split(':');
					if (array3.Length == 0 || !uint.TryParse(array3[0], out var result3))
					{
						continue;
					}
					uint gLMHFKJLMDP = (uint)HFFBNOLPGEK.ABJMLBBDLJF;
					switch ((NLMMEHLGLOH)result3)
					{
					case NLMMEHLGLOH.TalentKey:
					{
						uint.TryParse(array3[1], out var result6);
						flag2 = Singleton<IPOOJMGOLIE>.Instance.NKJAMMFMEPK(HFFBNOLPGEK, result6);
						break;
					}
					case NLMMEHLGLOH.TalentKeyWithLevel:
					{
						uint.TryParse(array3[1], out var result4);
						if (Singleton<IPOOJMGOLIE>.Instance.NKJAMMFMEPK(HFFBNOLPGEK, result4))
						{
							uint num = Singleton<IPOOJMGOLIE>.Instance.ENLAACBENCG(gLMHFKJLMDP, 0L);
							bool flag3 = false;
							for (int j = 2; j < array3.Length; j++)
							{
								uint.TryParse(array3[j], out var result5);
								if (result5 + 1 == num)
								{
									flag3 = true;
									break;
								}
							}
							if (!flag3)
							{
								flag2 = false;
							}
						}
						else
						{
							flag2 = false;
						}
						break;
					}
					}
				}
				LoggerHelper.Info($"[NetCmdGunSkillData] condPass:[{flag2}]");
				if (!flag2)
				{
					break;
				}
				List<int> list2 = new List<int>();
				if (dataById2.LJCPPJIJHEC > 0)
				{
					list2.Add(dataById2.LJCPPJIJHEC);
				}
				List<GCBPHKHPKBE> list3 = new List<GCBPHKHPKBE>();
				foreach (int item2 in dataById2.DGEFDCAPALN)
				{
					GCBPHKHPKBE dataById3 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(item2, ignoreEmpty: true);
					if (dataById3 == null)
					{
						LoggerHelper.Info($"[StcTableDataMap][GF2.Data.BattleSkillDisplayData]表id:{item2}找不到");
					}
					else if (dataById3.LFPJDEMLLCC)
					{
						list3.Add(dataById3);
					}
				}
				list3.Sort((GCBPHKHPKBE a, GCBPHKHPKBE b) =>
				{
					if (!a.OMFMEJFDJAP.Equals(b.OMFMEJFDJAP))
					{
						if (a.OMFMEJFDJAP == 4 || b.OMFMEJFDJAP == 4)
						{
							if (a.OMFMEJFDJAP != 4)
							{
								return -1;
							}
							return 1;
						}
						if (a.OMFMEJFDJAP == 99 || b.OMFMEJFDJAP == 99)
						{
							if (a.OMFMEJFDJAP != 99)
							{
								return -1;
							}
							return 1;
						}
						return a.OMFMEJFDJAP.CompareTo(b.OMFMEJFDJAP);
					}
					return a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
				});
				foreach (GCBPHKHPKBE item3 in list3)
				{
					list2.Add((int)item3.IHCHOJFOAAJ);
				}
				list.Add(new ODJEHAJLEDE(dataById2.LOFOELMBDBM.EFBNCCHMFCE, dataById2.GECJANICDID, list2));
				break;
			}
			}
		}
		return list;
	}

	public static bool BKGMHLJLHHA(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (!DBPDMEELJPE(HFFBNOLPGEK))
		{
			return KHLOLLCLIFH(HFFBNOLPGEK);
		}
		return true;
	}

	public static bool KHLOLLCLIFH(EOICOPLMKAL HFFBNOLPGEK)
	{
		return KNFGLGCOEKF(HFFBNOLPGEK).Count > 0;
	}

	public List<HOOKCBGHHLC> IJEMJLGCHPM(uint KCIPJFKDOHH)
	{
		if (BFHCCBNMLAM.ContainsKey(KCIPJFKDOHH))
		{
			return BFHCCBNMLAM.get_Item(KCIPJFKDOHH);
		}
		LoggerHelper.Error("未知的group_id:" + KCIPJFKDOHH);
		return null;
	}
}
