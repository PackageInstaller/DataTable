using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public static class LBKIEKEGODH
{
	public enum FMNDKBHOFNI
	{
		None,
		Interact,
		POI,
		Quest
	}

	public const char OIIILPOILKN = ';';

	public const char HLOLKGCKOOO = ',';

	private static Dictionary<uint, HashSet<uint>> MMNCBLLOMEG;

	private static Dictionary<uint, HashSet<uint>> GBGFGJJNKKB;

	private static int[] CANHIGKLGJK;

	public static Camera CHOEKEBCMEL => DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;

	public static bool BCOCFAGENPN()
	{
		return JIJMPHDCPLJ() == DFBCCPBCCKC.ShootingRange;
	}

	private static int OPKFJHBGBDC(DDHEBFNDPKP DACDPDIJGNK, uint EINMGNCAAFE)
	{
		GDHAJEPMNOO();
		if (DACDPDIJGNK == null || !DACDPDIJGNK.CEHAHEPPPCC(out var DMLAAAJAFLL))
		{
			return 0;
		}
		if (!GBGFGJJNKKB.TryGetValue(EINMGNCAAFE, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"未处理的explorationId:{EINMGNCAAFE}");
			return 0;
		}
		GFPGADKMNJM dataById = LKPKEOCIFAI.HIDHLEPJIGK.GetDataById(EINMGNCAAFE);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"未获取到EsExplorationEnumData:{EINMGNCAAFE}");
			return 0;
		}
		int num = 0;
		uint num2 = dataById.PAPJDGEPNMB;
		switch (num2)
		{
		case 1u:
			foreach (uint item3 in DMLAAAJAFLL.KNHOKDHCILE)
			{
				if (DACDPDIJGNK.EBEJKKGNNME.KEDIMNPNALH(item3, out var DMLAAAJAFLL3))
				{
					uint item2 = DMLAAAJAFLL3.PLELINGNBKM;
					if (value.Contains(item2))
					{
						num++;
					}
				}
			}
			break;
		case 2u:
			foreach (uint item4 in DMLAAAJAFLL.PKHBLGBCBAF)
			{
				if (DACDPDIJGNK.EBEJKKGNNME.DNENLBEBKHP(item4, out var DMLAAAJAFLL2))
				{
					uint item = DMLAAAJAFLL2.PLELINGNBKM;
					if (value.Contains(item))
					{
						num++;
					}
				}
			}
			break;
		case 3u:
		{
			int count = DMLAAAJAFLL.HMLOHCPCIIP.Count;
			num += count;
			break;
		}
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"未处理的分支类型, explorationId:{EINMGNCAAFE}, type:{num2}");
			break;
		}
		return num;
	}

	public static int OFGDDLEBMDO(float ODLGJBEFNKN, float HIDMHKCBMGC, uint DONIJOKCEHD)
	{
		return (int)(OBJMONHGBBG(ODLGJBEFNKN, HIDMHKCBMGC, DONIJOKCEHD)?.GJKHENHIJBG ?? 0);
	}

	public static bool LNMHFNNNGJK()
	{
		return JIJMPHDCPLJ() == DFBCCPBCCKC.Endgame;
	}

	public static DEGGELNAKJC LOCLNBBMHPD()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(55L);
		DEGGELNAKJC dEGGELNAKJC = (DEGGELNAKJC)Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById);
		if ((uint)(dEGGELNAKJC - 13) <= 2u)
		{
			return dEGGELNAKJC;
		}
		return DEGGELNAKJC.EnableBoth;
	}

	public static int BAPAIHDFGJK(uint PAPNJOHELJJ)
	{
		uint cNIAKPFKFJF = Singleton<MHJIIPMGNOD>.Instance.HFNKKMCJFON;
		return JBBOBPOJMKO(DDHEBFNDPKP.JKJMIAJKDAM(PAPNJOHELJJ, (int)cNIAKPFKFJF));
	}

	public static bool COMBIDDODGM()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(60L);
		return Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById) != 23;
	}

	public static bool NNLPLAFNKEC()
	{
		NAOGBCEJCKK nAOGBCEJCKK = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE;
		if (nAOGBCEJCKK == null)
		{
			return false;
		}
		uint num = ((nAOGBCEJCKK.AIFCEJLKKGL != 0) ? nAOGBCEJCKK.AIFCEJLKKGL : nAOGBCEJCKK.HJIANIHGBOK);
		return ((num != 0) ? LKPKEOCIFAI.DJINGMJOLJH.GetDataById(num) : null)?.PHAFHENDFBE ?? false;
	}

	public static Vector3 HIPJNIIEDNK(Vector2 AEBBPCIEGDJ)
	{
		if (AEBBPCIEGDJ == Vector2.zero)
		{
			return Vector3.zero;
		}
		Vector3 vector = new Vector3(AEBBPCIEGDJ.x, 0f, AEBBPCIEGDJ.y);
		float y = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC.transform.eulerAngles.y;
		return Quaternion.Euler(0f, y, 0f) * vector;
	}

	public static bool BCOCFAGENPN(uint PAPNJOHELJJ)
	{
		return BPDGNFDDCNE(PAPNJOHELJJ) == DFBCCPBCCKC.ShootingRange;
	}

	public static uint OHNNAHEMAEK(uint GLMHFKJLMDP, uint MFEDIPDEJIO)
	{
		if (MFEDIPDEJIO != 0)
		{
			uint num = 0u;
			for (int i = 1; i <= MFEDIPDEJIO; i++)
			{
				uint num2 = (uint)(GLMHFKJLMDP * 100 + i);
				OFILAKCDFLK dataById = LKPKEOCIFAI.DFIIBJCBHNH.GetDataById(num2, ignoreEmpty: true);
				if (dataById != null && dataById.NOBCKOBEGNG != 0)
				{
					num = dataById.NOBCKOBEGNG;
				}
			}
			if (num != 0)
			{
				return num;
			}
		}
		return LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP).PAICNDDONKG;
	}

	public static bool HJHMIHPAPJK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static HLFHJEOKGDE NFKBNPBFPFJ()
	{
		uint num = HJKFFNNFHFH();
		if (num == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.DJINGMJOLJH.GetDataById(num);
	}

	private static void GDHAJEPMNOO()
	{
		if (MMNCBLLOMEG != null)
		{
			return;
		}
		MMNCBLLOMEG = new Dictionary<uint, HashSet<uint>>();
		MMNCBLLOMEG.Add(1u, new HashSet<uint>());
		MMNCBLLOMEG.Add(2u, new HashSet<uint>());
		MMNCBLLOMEG.Add(3u, new HashSet<uint>());
		GBGFGJJNKKB = new Dictionary<uint, HashSet<uint>>();
		LKPKEOCIFAI.HIDHLEPJIGK.ForcePreLoadAll();
		foreach (GFPGADKMNJM item in LKPKEOCIFAI.HIDHLEPJIGK.GetList())
		{
			uint num = item.PAPJDGEPNMB;
			if (!MMNCBLLOMEG.TryGetValue(num, out var value))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"未处理的type:{num}, Id:{item.IHCHOJFOAAJ}");
				continue;
			}
			HashSet<uint> hashSet = new HashSet<uint>();
			foreach (uint item2 in item.BLBAOLKJKLI)
			{
				value.Add(item2);
				hashSet.Add(item2);
			}
			uint key = item.IHCHOJFOAAJ;
			GBGFGJJNKKB.Add(key, hashSet);
		}
	}

	public static bool LJAIDJCGCNF()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(9L);
		return Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById) switch
		{
			8u => true, 
			9u => false, 
			_ => true, 
		};
	}

	public static bool MCNFHOPPNKA()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(58L);
		return Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById) switch
		{
			22u => true, 
			21u => false, 
			_ => true, 
		};
	}

	public static bool KMHEGCCLJAO()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(59L);
		return Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById) != 23;
	}

	public static bool NOBFGCHEGGH()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(57L);
		if (Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById) == 5)
		{
			return true;
		}
		return false;
	}

	private static AFGHFJBCMNJ OBJMONHGBBG(float GOGJIKLCEGG, float HELEKOAGNHP, uint DONIJOKCEHD)
	{
		if (DONIJOKCEHD == 0)
		{
			return null;
		}
		if (HELEKOAGNHP <= 0f)
		{
			return null;
		}
		FAJCNDCKCCA dataById = LKPKEOCIFAI.KCEMLCBOLPA.GetDataById(DONIJOKCEHD);
		if (dataById == null)
		{
			return null;
		}
		float num = Mathf.Ceil(GOGJIKLCEGG / HELEKOAGNHP * 100f);
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			AFGHFJBCMNJ dataById2 = LKPKEOCIFAI.DDAELCMFCIE.GetDataById(item);
			int num2 = dataById2.NPJDNDKOGMG[0];
			int num3 = dataById2.NPJDNDKOGMG[1];
			if (num >= (float)num2 && num <= (float)num3)
			{
				return dataById2;
			}
		}
		return null;
	}

	public static int KJPHGIKBMNC(int ODLGJBEFNKN, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("GetExploreProgress的配置 count 为 0");
			return 0;
		}
		return (ODLGJBEFNKN * 100 + CCFNJIAIHMB - 1) / CCFNJIAIHMB;
	}

	public static int OLMEJPNJNKM()
	{
		return JBBOBPOJMKO(DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.AHHCAKFFEEB);
	}

	public static uint HJKFFNNFHFH()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xF8*/;
	}

	public static int BHMFFFOAFPP(uint EINMGNCAAFE)
	{
		return OPKFJHBGBDC(DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.AHHCAKFFEEB, EINMGNCAAFE);
	}

	public static bool KPBAMJJPMJB(uint PAPNJOHELJJ)
	{
		return BPDGNFDDCNE(PAPNJOHELJJ) == DFBCCPBCCKC.Prologue;
	}

	private static int JBBOBPOJMKO(DDHEBFNDPKP DACDPDIJGNK)
	{
		GDHAJEPMNOO();
		int num = 0;
		if (DACDPDIJGNK == null || !DACDPDIJGNK.CEHAHEPPPCC(out var DMLAAAJAFLL))
		{
			return num;
		}
		MMNCBLLOMEG.TryGetValue(1u, out var value);
		if (value.Count > 0)
		{
			foreach (uint item3 in DMLAAAJAFLL.KNHOKDHCILE)
			{
				if (DACDPDIJGNK.EBEJKKGNNME.KEDIMNPNALH(item3, out var DMLAAAJAFLL2))
				{
					uint item = DMLAAAJAFLL2.PLELINGNBKM;
					if (value.Contains(item))
					{
						num++;
					}
				}
			}
		}
		MMNCBLLOMEG.TryGetValue(2u, out var value2);
		if (value2.Count > 0)
		{
			foreach (uint item4 in DMLAAAJAFLL.PKHBLGBCBAF)
			{
				if (DACDPDIJGNK.EBEJKKGNNME.DNENLBEBKHP(item4, out var DMLAAAJAFLL3))
				{
					uint item2 = DMLAAAJAFLL3.PLELINGNBKM;
					if (value2.Contains(item2))
					{
						num++;
					}
				}
			}
		}
		int count = DMLAAAJAFLL.HMLOHCPCIIP.Count;
		return num + count;
	}

	public static int EJCGNPBBADP(int IMBDBDFDNLH)
	{
		if (CANHIGKLGJK == null)
		{
			string[] array = LKPKEOCIFAI.PBKDJDIEMAG.CBNCDKDJLOL.Split(',');
			CANHIGKLGJK = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out CANHIGKLGJK[i]);
			}
		}
		bool flag = IMBDBDFDNLH > 0;
		int num = Math.Abs(IMBDBDFDNLH);
		for (int j = 0; j < CANHIGKLGJK.Length; j++)
		{
			if (num < CANHIGKLGJK[j])
			{
				if (!flag)
				{
					return -j;
				}
				return j;
			}
		}
		if (!flag)
		{
			return -CANHIGKLGJK.Length;
		}
		return CANHIGKLGJK.Length;
	}

	public static uint LKLNGGJLHLK(uint PAPNJOHELJJ)
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML;
		MJJODONJACA dataById = LKPKEOCIFAI.GJOIKHGDLOC.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			FLBDFPNCIFI dataById2 = LKPKEOCIFAI.NGIJFJJIBCI.GetDataById(item, ignoreEmpty: true);
			if (dataById2.AKLDKDNDKIP == PAPNJOHELJJ)
			{
				return dataById2.JBCIIOFOBAC;
			}
		}
		return 0u;
	}

	public static bool PMOFAPMNOPN(uint EGKGCKCLHHJ)
	{
		return DMAIBPDOCDD.NCNAIGCOEIB?.IGJOOMEGGMC(EGKGCKCLHHJ) ?? false;
	}

	public static DFBCCPBCCKC BPDGNFDDCNE(uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ == 0)
		{
			return DFBCCPBCCKC.None;
		}
		return (DFBCCPBCCKC)(LKPKEOCIFAI.DJINGMJOLJH.GetDataById(PAPNJOHELJJ)?.AKCFCEBEBLD ?? 0);
	}

	public static int DAEEPAMHGCC(uint PAPNJOHELJJ, int GFBACICECDP = 1)
	{
		return JBBOBPOJMKO(DDHEBFNDPKP.JKJMIAJKDAM(PAPNJOHELJJ, GFBACICECDP));
	}

	public static bool KAKGOBDGHCI()
	{
		if (!HNPDKPBBNJF.FFAMNNKKNJD())
		{
			return HNPDKPBBNJF.HCFFOKPHEBK();
		}
		return true;
	}

	public static int NEKBICIOECD(uint PAPNJOHELJJ, uint EINMGNCAAFE, int GFBACICECDP = 1)
	{
		return OPKFJHBGBDC(DDHEBFNDPKP.JKJMIAJKDAM(PAPNJOHELJJ, GFBACICECDP), EINMGNCAAFE);
	}

	public static bool ODOJILNEDEL(string BLBAOLKJKLI, out Vector3 HIBJHKBGELE)
	{
		bool result = true;
		string[] array = BLBAOLKJKLI.Split(',');
		float result2 = 0f;
		float result3 = 0f;
		float result4 = 0f;
		if (array.Length < 1 || !float.TryParse(array[0], out result2))
		{
			result = false;
		}
		if (array.Length < 2 || !float.TryParse(array[1], out result3))
		{
			result = false;
		}
		if (array.Length < 3 || !float.TryParse(array[2], out result4))
		{
			result = false;
		}
		HIBJHKBGELE = new Vector3(result2, result3, result4);
		return result;
	}

	public static DFBCCPBCCKC JIJMPHDCPLJ()
	{
		return BPDGNFDDCNE(HJKFFNNFHFH());
	}

	public static LFFFNDMKMHG DKLNOPHLLNM(uint PAPNJOHELJJ, uint GFBACICECDP)
	{
		NLNNEFFLPGD dataById = LKPKEOCIFAI.HNIOIPHKKDM.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.EEKPIJAHOFK)
		{
			LFFFNDMKMHG dataById2 = LKPKEOCIFAI.JICIPHMOIJC.GetDataById(item);
			if (dataById2 != null && dataById2.IHCHOJFOAAJ == PAPNJOHELJJ && dataById2.CNIAKPFKFJF == GFBACICECDP)
			{
				return dataById2;
			}
		}
		return null;
	}

	public static uint FBDIHPBMMOK(ELEOLIBIJJL BLFCFNNLCOJ)
	{
		uint result = 0u;
		if (JCFBEKBMEJI.AFHDFIAFOOI.BLLDDHKMOKE((int)BLFCFNNLCOJ, out var OEDJAIAEONJ))
		{
			uint iMMJDDPMPDO = OEDJAIAEONJ.IMMJDDPMPDO;
			result = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(iMMJDDPMPDO, ignoreEmpty: true)?.HPFPHIKHJDO ?? 0;
		}
		return result;
	}

	public static JAHHDNIMOIC JNAELIPFGOL(uint LMPKNNDBFFF)
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(LMPKNNDBFFF * 1000);
		LKPKEOCIFAI.OODILOLLFGA.ForcePreLoadAll();
		foreach (NBFHGAPMCPO item in LKPKEOCIFAI.OODILOLLFGA.GetList())
		{
			TimeSpan timeSpan2 = TimeSpan.Parse(item.ACFFDNHHDGH);
			TimeSpan timeSpan3 = TimeSpan.Parse(item.GINCOJIAGKC);
			if (timeSpan3 > timeSpan2)
			{
				if (timeSpan >= timeSpan2 && timeSpan < timeSpan3)
				{
					return (JAHHDNIMOIC)item.IHCHOJFOAAJ;
				}
			}
			else if (timeSpan >= timeSpan2 || timeSpan < timeSpan3)
			{
				return (JAHHDNIMOIC)item.IHCHOJFOAAJ;
			}
		}
		return JAHHDNIMOIC.None;
	}
}
