using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public static class DNGPEKOHODC
{
	public enum CJDEBCFLJHG
	{
		L = 3,
		S = 1,
		M = 2
	}

	public struct CEENKLFNPAL
	{
		public uint HFECNFHCGGM;

		public uint MBDABOECGJH;

		public uint KJEOKHODGJG;
	}

	private static Dictionary<KeyCode, string> LACMPCDGMJL = new Dictionary<KeyCode, string>
	{
		{
			KeyCode.Escape,
			"Esc"
		},
		{
			KeyCode.M,
			"M"
		},
		{
			KeyCode.R,
			"R"
		},
		{
			KeyCode.Mouse0,
			"LMB"
		},
		{
			KeyCode.Mouse1,
			"RMB"
		},
		{
			KeyCode.LeftShift,
			"Shift"
		},
		{
			KeyCode.Space,
			"Space"
		},
		{
			KeyCode.E,
			"E"
		},
		{
			KeyCode.C,
			"C"
		},
		{
			KeyCode.V,
			"V"
		},
		{
			KeyCode.G,
			"G"
		},
		{
			KeyCode.F3,
			"F3"
		},
		{
			KeyCode.Tab,
			"Tab"
		},
		{
			KeyCode.X,
			"X"
		},
		{
			KeyCode.Alpha1,
			"1"
		},
		{
			KeyCode.Alpha2,
			"2"
		},
		{
			KeyCode.Alpha3,
			"3"
		},
		{
			KeyCode.F,
			"F"
		},
		{
			KeyCode.O,
			"O"
		},
		{
			KeyCode.T,
			"T"
		},
		{
			KeyCode.L,
			"L"
		},
		{
			KeyCode.I,
			"I"
		}
	};

	public static string AAPJLPPAOFN = "ff2d35";

	public static string CAPOIGIDCOH = "ffba17";

	public static string IBPMBHFBDDD = "dad9d5";

	public static bool EEJNBAKCHOO(uint MICLJJNHJEA, out CJDEBCFLJHG PIIGNABOKMA)
	{
		if (MICLJJNHJEA - 1 <= 2)
		{
			PIIGNABOKMA = (CJDEBCFLJHG)MICLJJNHJEA;
			return true;
		}
		PIIGNABOKMA = CJDEBCFLJHG.L;
		return false;
	}

	public static Vector3 MNMEJDLPJMH(Vector3 NMKNAJPAIIM, RectTransform NMMILDIJDLE)
	{
		Camera cam = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		Vector2 screenPoint = Singleton<KOOODOBOGBA>.Instance.IDIFDAKBCOE.WorldToScreenPoint(NMKNAJPAIIM);
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(NMMILDIJDLE, screenPoint, cam, out var worldPoint))
		{
			return worldPoint;
		}
		return Vector3.zero;
	}

	public static bool NFEJHKLDHKA(uint EAMGMDGOMEG, out CJDEBCFLJHG PIIGNABOKMA)
	{
		PIIGNABOKMA = CJDEBCFLJHG.L;
		if (!CBCFIGBJPLN(EAMGMDGOMEG, out var KELHCAPDOEJ))
		{
			return false;
		}
		return EEJNBAKCHOO(KELHCAPDOEJ.MICLJJNHJEA, out PIIGNABOKMA);
	}

	public static Color LPKFLHDINCD(float APNACCEHGFB = 1f)
	{
		return BJELBPNBMGF.JPDCCPKBBJJ("eb3a3a", APNACCEHGFB);
	}

	public static int DHJJAFMLIAN(CJDEBCFLJHG PIIGNABOKMA)
	{
		return PIIGNABOKMA switch
		{
			CJDEBCFLJHG.L => 0, 
			CJDEBCFLJHG.S => 1, 
			CJDEBCFLJHG.M => 2, 
			_ => 0, 
		};
	}

	public static void KOBKKHFICPO(this Text EFAOABPGIJN, KeyCode ENOPGNALLNL)
	{
		if (!(EFAOABPGIJN == null))
		{
			if (LNPJOBLDDJF.INDDMBILHMG.PJPFOHOGEGG && EFAOABPGIJN.gameObject.GetComponent<IgnoreFontReplace>() == null)
			{
				EFAOABPGIJN.gameObject.AddComponent<IgnoreFontReplace>();
				IgnoreFontReplace.PENGCMOONDB(EFAOABPGIJN);
			}
			EFAOABPGIJN.text = KMJHIGBEJON(ENOPGNALLNL);
		}
	}

	public static string KMJHIGBEJON(KeyCode ENOPGNALLNL)
	{
		GJHMGFHCJNA dataById = LKPKEOCIFAI.LEIACMPBMJO.GetDataById((long)ENOPGNALLNL, ignoreEmpty: true);
		if (dataById == null)
		{
			if (LACMPCDGMJL.TryGetValue(ENOPGNALLNL, out var value))
			{
				return value;
			}
			return string.Empty;
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public static bool CBCFIGBJPLN(uint EAMGMDGOMEG, out LNBLFBJABLJ KELHCAPDOEJ)
	{
		KELHCAPDOEJ = null;
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(EAMGMDGOMEG, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!uint.TryParse(dataById.BGHNGDJOPPC, out var result) || result == 0)
		{
			return false;
		}
		KELHCAPDOEJ = LKPKEOCIFAI.CAEPONNBGLL.GetDataById(result, ignoreEmpty: true);
		return KELHCAPDOEJ != null;
	}

	public static bool KBBBAHOEJDG(uint LBDGPDDJFGL, out uint KOKKEMABOMA)
	{
		KOKKEMABOMA = 0u;
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(LBDGPDDJFGL);
		if (dataById == null || dataById.KPLBBCMGMKJ == null || dataById.KPLBBCMGMKJ.OMLJOLDNBOE.Length == 0)
		{
			return false;
		}
		KOKKEMABOMA = dataById.KPLBBCMGMKJ.OMLJOLDNBOE.First();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		if (oIJFLKHENML.PAPJDGEPNMB != 340)
		{
			return false;
		}
		return true;
	}

	private static (int level, bool limitMaxLv, bool maxLv) EHJLMMGNALD(int GOLBJICPKEE)
	{
		LKPKEOCIFAI.HBDLHHPLNKP.ForcePreLoadAll();
		List<OMPPPPLGCLH> list = LKPKEOCIFAI.HBDLHHPLNKP.GetList();
		list.Sort((OMPPPPLGCLH a, OMPPPPLGCLH b) => (int)(a.IHCHOJFOAAJ - b.IHCHOJFOAAJ));
		int num = 0;
		foreach (OMPPPPLGCLH item in list)
		{
			if (item.LDGIGHCJCIM > GOLBJICPKEE)
			{
				break;
			}
			num = (int)item.IHCHOJFOAAJ;
		}
		int num2 = (int)LKPKEOCIFAI.PBKDJDIEMAG.PCMMOEJPPCC;
		uint num3 = Singleton<MHJIIPMGNOD>.Instance.PIOHALLEBPM();
		if (num >= num3 && num3 < num2)
		{
			return (level: (int)num3, limitMaxLv: true, maxLv: false);
		}
		if (num >= num2)
		{
			return (level: num2, limitMaxLv: false, maxLv: true);
		}
		return (level: num, limitMaxLv: false, maxLv: false);
	}

	public static bool PNLCNPLFCBN(uint LBDGPDDJFGL, out LNBLFBJABLJ KELHCAPDOEJ)
	{
		KELHCAPDOEJ = null;
		if (!KBBBAHOEJDG(LBDGPDDJFGL, out var KOKKEMABOMA))
		{
			return false;
		}
		return CBCFIGBJPLN(KOKKEMABOMA, out KELHCAPDOEJ);
	}

	public static bool LNNJCFNKHLO(uint LBDGPDDJFGL, out CJDEBCFLJHG PIIGNABOKMA)
	{
		PIIGNABOKMA = CJDEBCFLJHG.L;
		if (!PNLCNPLFCBN(LBDGPDDJFGL, out var KELHCAPDOEJ))
		{
			return false;
		}
		return EEJNBAKCHOO(KELHCAPDOEJ.MICLJJNHJEA, out PIIGNABOKMA);
	}

	public static (float ProbabilityCount, List<CEENKLFNPAL> DropParams) BMAJJCPKOII(uint CCMNCMPLPFJ)
	{
		KFBBEBCBADB dataById = LKPKEOCIFAI.NMIJAAJJOPB.GetDataById(CCMNCMPLPFJ);
		if (dataById == null)
		{
			return (ProbabilityCount: 0f, DropParams: null);
		}
		float num = 0f;
		List<CEENKLFNPAL> list = new List<CEENKLFNPAL>();
		string[] array = dataById.BLBAOLKJKLI.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length < 3 || !uint.TryParse(array2[0], out var result) || !uint.TryParse(array2[1], out var result2) || !uint.TryParse(array2[2], out var result3))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"解析EsDropItemData掉落参数时有误,id:{CCMNCMPLPFJ}, param:{dataById.BLBAOLKJKLI}");
				continue;
			}
			num += (float)result3;
			list.Add(new CEENKLFNPAL
			{
				HFECNFHCGGM = result,
				MBDABOECGJH = result2,
				KJEOKHODGJG = result3
			});
		}
		return (ProbabilityCount: num, DropParams: list);
	}

	public static (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) BPFMKFIILKJ(int GOLBJICPKEE)
	{
		(int, bool, bool) tuple = EHJLMMGNALD(GOLBJICPKEE);
		if (tuple.Item3)
		{
			return (level: tuple.Item1, limitMaxLv: tuple.Item2, maxLv: tuple.Item3, lvExp: 100, lvUpExp: 100);
		}
		int item = tuple.Item1;
		uint num = LKPKEOCIFAI.HBDLHHPLNKP.GetDataById(item).GOLBJICPKEE;
		int num2 = GOLBJICPKEE - (int)num;
		OMPPPPLGCLH dataById = LKPKEOCIFAI.HBDLHHPLNKP.GetDataById(item + 1);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"没有查找到下一等级的数据, exp:{GOLBJICPKEE}, curLevel :{item}");
			return (level: item, limitMaxLv: false, maxLv: false, lvExp: num2, lvUpExp: num2);
		}
		int num3 = (int)(dataById.GOLBJICPKEE - num);
		bool item2 = tuple.Item2 && num2 >= num3;
		return (level: item, limitMaxLv: item2, maxLv: false, lvExp: num2, lvUpExp: num3);
	}

	public static void GILONHJEIKJ(DBIADKJGBHE BHEKFOOEJFF)
	{
		MADPHEKFNMM.IMEHFOJFKKB?.CMDIPCEEPHO(HPJBDJAJMHL.Settlement);
		uint num = BHEKFOOEJFF.GICFPAGICGE;
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(num);
		bool flag = dataById.AKCFCEBEBLD == 4;
		if (flag)
		{
			Singleton<MHJIIPMGNOD>.Instance.ALOJNCDACGF(BHEKFOOEJFF.GICFPAGICGE, BHEKFOOEJFF.AJAHIPPEKMO);
		}
		bool num2 = flag && (BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin || BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishAbort);
		Singleton<FFCPJMPJBKK>.Instance.LGJHIEOCKKN = ((BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin) ? 1 : 2);
		Singleton<FFCPJMPJBKK>.Instance.LALHFCNFCFF = num;
		Singleton<FFCPJMPJBKK>.Instance.DCDNJLKAIBC = true;
		if (num2)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSettlementEndPanel, HDCOOGJKKBO.JEJOJMIPOLK.GHMPEKMPECH(BHEKFOOEJFF));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSettlementPanel, POFNLCEHAMH.GDPBDBFBLAM.GHMPEKMPECH(BHEKFOOEJFF, dataById.AKCFCEBEBLD == 6));
		}
	}
}
