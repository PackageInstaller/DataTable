using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using MiniGames.TpsShoot;
using UnityEngine;

public class KBGBKNKMMLE
{
	private uint CGCPOKBPJLJ;

	private DLBGLJBAPEH JBDNOGIDFGN;

	public Dictionary<uint, MILOOLGACKD> EJPEBFLLLEB = new Dictionary<uint, MILOOLGACKD>();

	private List<MILOOLGACKD> GEFMNLLNHLD = new List<MILOOLGACKD>();

	private List<uint> DNCKGAOPAKF = new List<uint>();

	private List<AAGFPNLJNJN> JAGKDBMPHOA = new List<AAGFPNLJNJN>();

	private AAGFPNLJNJN DHAIDAAJBPI;

	private Player FOKCCMBPPMC
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEB*/;
		}
	}

	public AAGFPNLJNJN NHKMMFFPIEP()
	{
		foreach (AAGFPNLJNJN item in JAGKDBMPHOA)
		{
			if (DHAIDAAJBPI == null || DHAIDAAJBPI.JJDBINEHHEK < item.JJDBINEHHEK)
			{
				return item;
			}
		}
		return null;
	}

	public void BAJAIPPOELF(uint MEBHIHDCFBO)
	{
		if (DHAIDAAJBPI != null && DHAIDAAJBPI.IHCHOJFOAAJ == MEBHIHDCFBO)
		{
			return;
		}
		AAGFPNLJNJN dataById = LKPKEOCIFAI.HPGFBCCHFHC.GetDataById(MEBHIHDCFBO);
		if (dataById != null)
		{
			if (DHAIDAAJBPI != null && DHAIDAAJBPI.MOELFJNGPDD != 0)
			{
				JDLJEPDMFNL(DHAIDAAJBPI.MOELFJNGPDD);
			}
			DHAIDAAJBPI = dataById;
			if (DHAIDAAJBPI.MOELFJNGPDD != 0)
			{
				JIOJFHNMHLF(DHAIDAAJBPI.MOELFJNGPDD);
			}
			FOKCCMBPPMC.NDPMJPLJBJF(dataById);
			Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnGunUpgrade, null, null);
			LoggerHelper.Info("获得AbilityBuff：" + MEBHIHDCFBO);
		}
	}

	public void NOJONEIBADF(out AAGFPNLJNJN DFGPLNFHAEB, out BNKDCBLCCDK HCPOADIFHII)
	{
		DFGPLNFHAEB = null;
		HCPOADIFHII = null;
		if (!PEOPKBBBGNM())
		{
			AAGFPNLJNJN aAGFPNLJNJN = NHKMMFFPIEP();
			if (aAGFPNLJNJN != null)
			{
				DFGPLNFHAEB = aAGFPNLJNJN;
				return;
			}
		}
		HCPOADIFHII = HJIMABEKEAC();
	}

	public bool PEOPKBBBGNM()
	{
		if (JAGKDBMPHOA.Count == 0)
		{
			return true;
		}
		if (DHAIDAAJBPI == null)
		{
			return false;
		}
		AAGFPNLJNJN aAGFPNLJNJN = JAGKDBMPHOA.get_Item(JAGKDBMPHOA.Count - 1);
		return DHAIDAAJBPI.JJDBINEHHEK >= aAGFPNLJNJN.JJDBINEHHEK;
	}

	public void LPGHBBNLIFA()
	{
		JBDNOGIDFGN = LKPKEOCIFAI.GLOBJCGKLAL.GetDataById(CGCPOKBPJLJ);
		uint num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gunData.BEDBACABAJI;
		NCPAKDMLEAM dataById = LKPKEOCIFAI.OJOIIKPMCHJ.GetDataById(num);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				AAGFPNLJNJN dataById2 = LKPKEOCIFAI.HPGFBCCHFHC.GetDataById(item);
				JAGKDBMPHOA.Add(dataById2);
			}
			JAGKDBMPHOA.Sort((AAGFPNLJNJN a, AAGFPNLJNJN b) => a.JJDBINEHHEK.CompareTo(b.JJDBINEHHEK));
		}
		else
		{
			LoggerHelper.Error("找不到GunAbilityByAbilityGroupData，ability_group=" + num);
		}
	}

	public void LLKMDLBHLIO(MILOOLGACKD HCPOADIFHII)
	{
		GEFMNLLNHLD.Add(HCPOADIFHII);
	}

	[CompilerGenerated]
	private bool EPECBGPEILA(uint JDIOPLGDMBD)
	{
		return !DNCKGAOPAKF.Contains(JDIOPLGDMBD);
	}

	public bool MHFOJBEMEEA()
	{
		foreach (KeyValuePair<uint, MILOOLGACKD> item in EJPEBFLLLEB)
		{
			if (item.Value.PAPJDGEPNMB == FJFPLIBNPEL.SkillExpire)
			{
				return true;
			}
		}
		return false;
	}

	public bool LOAEAAOELGI(FJFPLIBNPEL COMOPPJNCBP, uint HFBIOKMGGOK = 0u)
	{
		foreach (KeyValuePair<uint, MILOOLGACKD> item in EJPEBFLLLEB)
		{
			if (item.Key != HFBIOKMGGOK && item.Value.PAPJDGEPNMB == COMOPPJNCBP)
			{
				return true;
			}
		}
		return false;
	}

	private BNKDCBLCCDK HJIMABEKEAC()
	{
		if (JBDNOGIDFGN == null)
		{
			return null;
		}
		IEnumerable<uint> enumerable = JBDNOGIDFGN.BJHIGAPDGBP.Where((uint JDIOPLGDMBD) => !DNCKGAOPAKF.Contains(JDIOPLGDMBD));
		if (!enumerable.Any())
		{
			return null;
		}
		uint num = 0u;
		foreach (uint item in enumerable)
		{
			BNKDCBLCCDK dataById = LKPKEOCIFAI.LAEOHPCPPNO.GetDataById(item);
			num += dataById.HKBKMKOIBMD;
		}
		uint num2 = (uint)Random.Range(0f, num);
		uint num3 = 0u;
		BNKDCBLCCDK result = null;
		foreach (uint item2 in enumerable)
		{
			BNKDCBLCCDK dataById2 = LKPKEOCIFAI.LAEOHPCPPNO.GetDataById(item2);
			num3 += dataById2.HKBKMKOIBMD;
			if (num2 < num3)
			{
				result = dataById2;
				break;
			}
		}
		return result;
	}

	private void JDLJEPDMFNL(uint JDIOPLGDMBD)
	{
		if (EJPEBFLLLEB.TryGetValue(JDIOPLGDMBD, out var value))
		{
			JDLJEPDMFNL(value);
		}
	}

	public float OCNPCELJEEF()
	{
		float num = 1f;
		foreach (KeyValuePair<uint, MILOOLGACKD> item in EJPEBFLLLEB)
		{
			if (item.Value.PAPJDGEPNMB == FJFPLIBNPEL.EnemyDamageUp)
			{
				num += (float)item.Value.EAPDALGAFOH.BLBAOLKJKLI[0] / 100f;
			}
		}
		return num;
	}

	public bool LIAPGNOFBFO()
	{
		if (JBDNOGIDFGN == null)
		{
			return true;
		}
		return DNCKGAOPAKF.Count >= JBDNOGIDFGN.BJHIGAPDGBP.Length;
	}

	public void JIOJFHNMHLF(uint JDIOPLGDMBD)
	{
		if (EJPEBFLLLEB.ContainsKey(JDIOPLGDMBD))
		{
			EJPEBFLLLEB.get_Item(JDIOPLGDMBD).OOBMAFNFHCM();
			FOKCCMBPPMC.AMLNMHGGPGJ(EJPEBFLLLEB.get_Item(JDIOPLGDMBD), GGOAIPJMOHC: true);
			LoggerHelper.Info("刷新Buff：" + JDIOPLGDMBD);
		}
		else if (LKPKEOCIFAI.LAEOHPCPPNO.GetDataById(JDIOPLGDMBD) != null)
		{
			if (!DNCKGAOPAKF.Contains(JDIOPLGDMBD))
			{
				DNCKGAOPAKF.Add(JDIOPLGDMBD);
			}
			MILOOLGACKD mILOOLGACKD = new MILOOLGACKD();
			mILOOLGACKD.GMBACJEEACH(FOKCCMBPPMC, JDIOPLGDMBD);
			EJPEBFLLLEB.Add(JDIOPLGDMBD, mILOOLGACKD);
			FOKCCMBPPMC.AMLNMHGGPGJ(mILOOLGACKD, GGOAIPJMOHC: false);
			LoggerHelper.Info("获得NormalBuff：" + JDIOPLGDMBD);
		}
	}

	public bool ABAEAPPEPOK()
	{
		if (PEOPKBBBGNM())
		{
			return LIAPGNOFBFO();
		}
		return false;
	}

	public void LLKMDLBHLIO(uint JDIOPLGDMBD)
	{
		if (EJPEBFLLLEB.TryGetValue(JDIOPLGDMBD, out var value))
		{
			GEFMNLLNHLD.Add(value);
		}
	}

	public AAGFPNLJNJN MADNJMAPIHA()
	{
		return DHAIDAAJBPI;
	}

	public MILOOLGACKD AICJAMPBKNG(FJFPLIBNPEL COMOPPJNCBP)
	{
		if (COMOPPJNCBP == FJFPLIBNPEL.HitToFrozen)
		{
			int num = 0;
			int num2 = 0;
			MILOOLGACKD result = null;
			{
				foreach (KeyValuePair<uint, MILOOLGACKD> item in EJPEBFLLLEB)
				{
					if (item.Value.PAPJDGEPNMB == FJFPLIBNPEL.HitToFrozen)
					{
						MILOOLGACKD value = item.Value;
						if (value.EAPDALGAFOH.BLBAOLKJKLI[1] > num2)
						{
							result = value;
							num = value.EAPDALGAFOH.BLBAOLKJKLI[0];
							num2 = value.EAPDALGAFOH.BLBAOLKJKLI[1];
						}
						else if (value.EAPDALGAFOH.BLBAOLKJKLI[1] == num2 && value.EAPDALGAFOH.BLBAOLKJKLI[0] > num)
						{
							result = value;
							num = value.EAPDALGAFOH.BLBAOLKJKLI[0];
							num2 = value.EAPDALGAFOH.BLBAOLKJKLI[1];
						}
					}
				}
				return result;
			}
		}
		foreach (KeyValuePair<uint, MILOOLGACKD> item2 in EJPEBFLLLEB)
		{
			if (item2.Value.PAPJDGEPNMB == COMOPPJNCBP)
			{
				return item2.Value;
			}
		}
		return null;
	}

	public float IALIEBPEAHA()
	{
		float num = (float)LKPKEOCIFAI.ANBAOBPFKMD.ANHFMEKGDHK / 100f;
		foreach (KeyValuePair<uint, MILOOLGACKD> item in EJPEBFLLLEB)
		{
			if (item.Value.PAPJDGEPNMB == FJFPLIBNPEL.ShieldDamageUp)
			{
				num *= 1f + (float)item.Value.EAPDALGAFOH.BLBAOLKJKLI[0] / 100f;
			}
		}
		return num;
	}

	private void JDLJEPDMFNL(MILOOLGACKD HCPOADIFHII)
	{
		HCPOADIFHII.BPHECINOEEH();
		EJPEBFLLLEB.Remove(HCPOADIFHII.JDIOPLGDMBD);
		FOKCCMBPPMC.PAGEJLGANJH(HCPOADIFHII);
		LoggerHelper.Info("移除Buff：" + HCPOADIFHII.JDIOPLGDMBD);
	}

	public void Update()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState != PDHODOACMJP.Playing || FOKCCMBPPMC == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, MILOOLGACKD> item in EJPEBFLLLEB)
		{
			item.Value.Update();
		}
		if (GEFMNLLNHLD.Count <= 0)
		{
			return;
		}
		foreach (MILOOLGACKD item2 in GEFMNLLNHLD)
		{
			item2.BPHECINOEEH();
			EJPEBFLLLEB.Remove(item2.JDIOPLGDMBD);
			FOKCCMBPPMC.PAGEJLGANJH(item2);
			LoggerHelper.Info("移除Buff：" + item2.JDIOPLGDMBD);
		}
		GEFMNLLNHLD.Clear();
	}
}
