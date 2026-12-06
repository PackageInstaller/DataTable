using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class CPEBOKAGMIK : Singleton<CPEBOKAGMIK>
{
	private Dictionary<uint, uint> ODCPLNILIDK = new Dictionary<uint, uint>();

	private HashSet<uint> DINKOCIMFDM = new HashSet<uint>();

	public void CHAPKGIJAJG(uint JACONMNICNN)
	{
		DINKOCIMFDM.Remove(JACONMNICNN);
	}

	public bool IGEOKNILOCF(uint JACONMNICNN)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			LoggerHelper.Error($"clothesData is null, clothesId: {JACONMNICNN}");
			return false;
		}
		return Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(13u, dataById.IHCHOJFOAAJ);
	}

	private void IBOBODEHACC(HGPBOPPFOMJ FJIJPJEHALB)
	{
		if (FJIJPJEHALB.NLCEOGLCJCH == 13)
		{
			DINKOCIMFDM.Add(FJIJPJEHALB.BJHIGAPDGBP);
		}
	}

	public bool PDAIDFFEFFF(uint GLMHFKJLMDP)
	{
		bool flag = false;
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP) == null)
		{
			return false;
		}
		foreach (uint item in EJICDILLFFL(GLMHFKJLMDP))
		{
			flag |= PDOLFJDIJLL(GLMHFKJLMDP, item);
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	private void ANOEJEOEOJD(MDIAONJKALM ODHNIPOCKJL)
	{
		Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(ODHNIPOCKJL.OMPKIALFHKL)?.AGCFMMANJAI(ODHNIPOCKJL.OKKOOLHAJIJ);
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MDIAONJKALM>(AFKDMDMGOAJ.MsgScGunCostume, ANOEJEOEOJD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HGPBOPPFOMJ>(AFKDMDMGOAJ.MsgScAddIndex, IBOBODEHACC);
	}

	public void HIEEPMPIBJD()
	{
		DINKOCIMFDM.Clear();
	}

	public List<uint> FLOOIGNMPFB()
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, bool> item in Singleton<BJMKLHLNMJL>.Instance.MFLEFIDAANF(13u).JPDMBBLKAOK)
		{
			uint key = item.Key;
			if (key % 100 != 0)
			{
				list.Add(key);
			}
		}
		return list;
	}

	public bool PDOLFJDIJLL(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunClothes))
		{
			return false;
		}
		bool flag = IGEOKNILOCF(JACONMNICNN);
		bool flag2 = CMLDNLDBJAK(JACONMNICNN);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		bool flag3 = Singleton<KDNAIFILDIH>.Instance.MGBKIILEOIM(JACONMNICNN);
		if (!((flag2 && eOICOPLMKAL.GOPBIHCCKAD.LOOJIMMPAKK != JACONMNICNN) & flag))
		{
			return flag & flag3;
		}
		return true;
	}

	public void LANGNMAKJLE(uint JACONMNICNN)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ClothesDormPreviewed" + JACONMNICNN, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public List<uint> EJICDILLFFL(uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		EJICDILLFFL(GLMHFKJLMDP, list);
		return list;
	}

	public void EJICDILLFFL(uint GLMHFKJLMDP, List<uint> COLKGFEGPGC)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.AAJCEDDLHAD.Count; i++)
		{
			uint num = dataById.AAJCEDDLHAD[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.Clothes))
			{
				COLKGFEGPGC.Add(num);
			}
		}
	}

	private bool AMMHDBBGKBJ(uint JACONMNICNN)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ClothesDormPreviewed" + JACONMNICNN, 0) == 0;
	}

	public int FOLOGJFHAJI()
	{
		return FLOOIGNMPFB().Count - DINKOCIMFDM.Count + 1;
	}

	public void PGGGNINONCD(uint GLMHFKJLMDP, uint JACONMNICNN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HAGPEHNBJFP dKMPBDOFJNA = new HAGPEHNBJFP
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			OKKOOLHAJIJ = JACONMNICNN
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool GPABBEAHOIL(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		bool flag = IGEOKNILOCF(JACONMNICNN);
		bool flag2 = AMMHDBBGKBJ(JACONMNICNN);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return (flag2 && eOICOPLMKAL.GOPBIHCCKAD.LOOJIMMPAKK != JACONMNICNN) & flag;
	}

	public uint ADIDLNLACOG(uint JACONMNICNN)
	{
		if (ODCPLNILIDK.TryGetValue(JACONMNICNN, out var value))
		{
			return value;
		}
		foreach (uint item in LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(13L).BJHIGAPDGBP)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item);
			if (dataById.FJOHFBDLKDH.Count >= 0 && dataById.FJOHFBDLKDH[0] == JACONMNICNN)
			{
				value = item;
				ODCPLNILIDK.Add(JACONMNICNN, value);
				return value;
			}
		}
		return 0u;
	}

	public void ILHGFCJCBCP(uint JACONMNICNN)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ClothesPreviewed" + JACONMNICNN, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public bool INAIFCABLOA(uint GLMHFKJLMDP)
	{
		bool flag = false;
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP) == null)
		{
			return false;
		}
		foreach (uint item in EJICDILLFFL(GLMHFKJLMDP))
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item);
			if (dataById == null || dataById.EEFGDPDICBM == 2)
			{
				flag |= GPABBEAHOIL(GLMHFKJLMDP, item);
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	private bool CMLDNLDBJAK(uint JACONMNICNN)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ClothesPreviewed" + JACONMNICNN, 0) == 0;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MDIAONJKALM>(AFKDMDMGOAJ.MsgScGunCostume, ANOEJEOEOJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HGPBOPPFOMJ>(AFKDMDMGOAJ.MsgScAddIndex, IBOBODEHACC);
	}
}
