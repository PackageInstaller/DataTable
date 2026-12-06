using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DarKovBossHudGM : DarKovMonoDebugBase
{
	private const string NNOABMEPPBB = "目标选择";

	private const string GKJLOBDAHFE = "血量";

	private const string IEGOOEGCFHC = "护甲";

	private const string CKKPCIJJPKK = "分段";

	public uint TargetInstanceId;

	public int MaxHpValue = 10000;

	public int CurrentHpValue = 10000;

	public int MaxShieldValue = 2000;

	public int CurrentShieldValue = 2000;

	public int SegmentCountValue = 3;

	public string LNJJOGBBMDH
	{
		get
		{
			if (!BLIMPNHGACO(out var DKCCIKDMMLJ))
			{
				return "未选择 / 未找到";
			}
			return HEODGCFIIHL.LCIMILLLHCL(DKCCIKDMMLJ);
		}
	}

	public string NCEGKDFFIEH
	{
		get
		{
			if (!BLIMPNHGACO(out var DKCCIKDMMLJ))
			{
				return "-";
			}
			return $"{(int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.Hp)} / {(int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.MaxHp)}";
		}
	}

	public string KEKNKOOGAPJ
	{
		get
		{
			if (!BLIMPNHGACO(out var DKCCIKDMMLJ))
			{
				return "-";
			}
			return $"{(int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.SheildCurrent)} / {(int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.MaxSheild)}";
		}
	}

	public string KGIPHICBGKI
	{
		get
		{
			if (GGDAHCLOLLD.CPBCCELOMJJ == null)
			{
				return "无BOSS血条实例";
			}
			return "当前存在BOSS血条实例";
		}
	}

	private ValueDropdownList<uint> BDIGIOBGFFF()
	{
		ILIJIMKLBNC(out var HIBJHKBGELE);
		FPHGDKJCODL fPHGDKJCODL = new FPHGDKJCODL(HIBJHKBGELE, Vector3.zero, 300f);
		return HEODGCFIIHL.IGKDFJBJCOP(new GAOIAFMJJNA[1] { GAOIAFMJJNA.EnemyEntity }, false, fPHGDKJCODL);
	}

	private bool BLIMPNHGACO(out NOIBENINIII DKCCIKDMMLJ)
	{
		DKCCIKDMMLJ = ((TargetInstanceId == 0) ? null : DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(TargetInstanceId));
		return DKCCIKDMMLJ != null;
	}

	public void DHBAABHLKGK()
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			int num = (int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.MaxSheild);
			if (num <= 0)
			{
				Debug.LogWarning("[DarKovBossHudGM] 目标最大护甲为0，无法测试掉甲");
				return;
			}
			int iMBDBDFDNLH = Mathf.Clamp((int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.SheildCurrent) - Mathf.Max(1, num / 5), 0, num);
			DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.SheildCurrent, iMBDBDFDNLH);
			DOBOJEEJEPI();
		}
	}

	private void MPAOHPDDBHH(float CJKIMHCCNEJ)
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			int num = (int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.MaxHp);
			int num2 = (int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.Hp);
			int num3 = Mathf.Max(1, Mathf.Abs(Mathf.RoundToInt((float)num * CJKIMHCCNEJ))) * ((!(CJKIMHCCNEJ < 0f)) ? 1 : (-1));
			int iMBDBDFDNLH = Mathf.Clamp(num2 + num3, 0, num);
			DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.Hp, iMBDBDFDNLH);
			DOBOJEEJEPI();
		}
	}

	public void CKOIIDKOMCM()
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			int num = Mathf.Max(0, MaxShieldValue);
			DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.MaxSheild, num);
			int num2 = Mathf.Clamp(CurrentShieldValue, 0, num);
			DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.SheildCurrent, num2);
			DOBOJEEJEPI();
			Debug.Log($"[DarKovBossHudGM] 设置护甲 最大={num} 当前={num2}");
		}
	}

	private static bool ILIJIMKLBNC(out Vector3 HIBJHKBGELE)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			HIBJHKBGELE = Vector3.zero;
			return false;
		}
		HIBJHKBGELE = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		return true;
	}

	public override string NFOHNMBCPAM()
	{
		return "BOSS血条测试";
	}

	private static void DOBOJEEJEPI()
	{
		GGDAHCLOLLD.CPBCCELOMJJ?.LDPGFLGOMCL();
	}

	public void JKCBBBDCLOD()
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			int num = Mathf.Max(1, MaxHpValue);
			DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.MaxHp, num);
			if ((int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.Hp) > num)
			{
				DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.Hp, num);
			}
			DOBOJEEJEPI();
			Debug.Log($"[DarKovBossHudGM] 设置最大血量={num}");
		}
	}

	public void NACCPGNENKC()
	{
		MPAOHPDDBHH(0.1f);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void ABIPPHKHFCE()
	{
		MPAOHPDDBHH(-0.1f);
	}

	private bool HOAOCHJOAKC(out NOIBENINIII DKCCIKDMMLJ)
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out DKCCIKDMMLJ, out var PGJKIKKCAPJ))
		{
			Debug.LogWarning("[DarKovBossHudGM] " + PGJKIKKCAPJ);
			return false;
		}
		if (DKCCIKDMMLJ.CCGEDCMGLCK == null)
		{
			Debug.LogWarning("[DarKovBossHudGM] 目标缺少 AttributeComp，无法修改属性");
			return false;
		}
		return true;
	}

	public void CLPOHINJDPJ()
	{
		GGDAHCLOLLD gGDAHCLOLLD = GGDAHCLOLLD.CPBCCELOMJJ;
		if (gGDAHCLOLLD == null)
		{
			Debug.LogWarning("[DarKovBossHudGM] 当前无BOSS血条实例(先让BOSS进入视野)");
			return;
		}
		int num = Mathf.Max(1, SegmentCountValue);
		gGDAHCLOLLD.OJLCELPBBFO(num);
		Debug.Log($"[DarKovBossHudGM] BOSS血条分段数={num}");
	}

	public void NLGALCIOMGC()
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			Debug.LogWarning("[DarKovBossHudGM] DarKovEntityManager 未初始化");
			return;
		}
		List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();
		gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref PLDNADKNAIA);
		foreach (NOIBENINIII item in PLDNADKNAIA)
		{
			if (item?.LCJGEJKPIFD != null && item.LCJGEJKPIFD.JMOLKKOFLPL)
			{
				TargetInstanceId = item.DECAHODEMEC;
				Debug.Log($"[DarKovBossHudGM] 已选中BOSS Inst={item.DECAHODEMEC}");
				return;
			}
		}
		Debug.LogWarning("[DarKovBossHudGM] 未在场上找到BOSS");
	}

	public void LLDCOBBOALK()
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			int num = Mathf.Max(0, CurrentHpValue);
			if (num > (int)DKCCIKDMMLJ.EMNDFIBKDBE(KPNIDJECOML.MaxHp))
			{
				DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.MaxHp, num);
			}
			DKCCIKDMMLJ.CCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.Hp, num);
			DOBOJEEJEPI();
			Debug.Log($"[DarKovBossHudGM] 设置当前血量={num}");
		}
	}
}
