using System;
using UnityEngine;

namespace GF.DarKov;

public class DarKovPlayerGM : DarKovMonoDebugBase
{
	private const string JHKLPAJCPEK = "DarKovPlayerGM.MapClickTeleportEnabled";

	public float ChangePlayerMoveSpeedRate = 1f;

	public BagInteractionTuning PcInteraction = FNKNLBNHOAO.ODEHPMFAJML;

	public BagInteractionTuning MobileInteraction = FNKNLBNHOAO.KNFHPJFLPGG;

	public bool MoveIgnoreNavemeshSample;

	public bool IgnoreTanlent;

	public bool UseHeatBarOffset;

	public Vector3 HeatBarOffset = new Vector3(-0.75f, 1.8f, 0f);

	public bool SkillTestMode;

	private static bool CCEPLJJKIFD;

	public Vector3 TeleportTargetPos = Vector3.zero;

	private const float MNHJKIFNKJJ = 5f;

	private const int DBMCIIOJDLC = 1;

	private const float LEKMAGKIGPJ = 2000f;

	private const float HAGGLFEHLMG = -500f;

	private const float GNGAAANIKEG = 5f;

	public FOOADEGMAIJ RunMode = FOOADEGMAIJ.ClickChange;

	public bool DisableAnimationSpeedScale;

	public bool EnableAimMoveUpperBody;

	public bool BlockMouseInput;

	public bool ShowShootTarget;

	public static bool IIGNFHNKDEM => LMPEDABGEMK.AMMPLFAJLPB;

	public static bool CNLEKJJCLID
	{
		get
		{
			if (IIGNFHNKDEM)
			{
				return PlayerPrefs.GetInt("DarKovPlayerGM.MapClickTeleportEnabled", 0) != 0;
			}
			return false;
		}
	}

	public bool DDJAILADMLE
	{
		get
		{
			return CNLEKJJCLID;
		}
		set
		{
			MGBGFKJKDBK(value);
		}
	}

	public static bool HHJLNAPHCJA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool EFAPHDICKJN
	{
		get
		{
			return CCEPLJJKIFD;
		}
		set
		{
			CCEPLJJKIFD = value;
		}
	}

	public static bool HGFFOBFDMFG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public float GFIOFKBMBED
	{
		get
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
			if (nOIBENINIII == null)
			{
				return 0f;
			}
			return nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.FireRange) / 1000f;
		}
	}

	public void BGCINHLIINC(float GKJHILLGPPJ = 0.5f, float IAIHELLFFBM = 0.8f)
	{
		JJHNMCGOHAJ.PPNKEDODMOO = GKJHILLGPPJ;
		JJHNMCGOHAJ.AGCPHIOBLJK = IAIHELLFFBM;
	}

	public static float IAMABCBLOIB()
	{
		return 1f;
	}

	private static void GKOHIFJJGMH(string IPGDKGJKDNO)
	{
		LMPEDABGEMK.EFGJEDPMABF(IPGDKGJKDNO);
	}

	private void IDNADELCAGE()
	{
		if (NBIGHOPNEMG.HJDOGMMOIGF != null)
		{
			bool skillTestMode = SkillTestMode;
			int num = (SkillTestMode ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MFIOGNJJLCB.JOKJKBCBJAG(5004) : 5);
			uint num2 = NBIGHOPNEMG.HJDOGMMOIGF.NJPHIOHJBJJ;
			GKOHIFJJGMH("1#GMSetSkillNoCD@" + skillTestMode.ToString().ToLower());
			GKOHIFJJGMH($"1#GMSetAttribute@{num2}@[{2009}]@[{num}]");
			Debug.Log($"[DarKovPlayerGM] 技能测试模式={SkillTestMode} SkillNoCD={skillTestMode} EnergyNaturalTick={num}");
			PDOCNHDPILG.DLPJCGHFIBL((SkillTestMode ? "开启" : "关闭") + "技能测试模式");
		}
	}

	public static void MGBGFKJKDBK(bool DOPNDNCHIAB)
	{
		PlayerPrefs.SetInt("DarKovPlayerGM.MapClickTeleportEnabled", DOPNDNCHIAB ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static BagInteractionTuning MGHJJGELNHK(bool ONCHHGICJAE)
	{
		if (LMPEDABGEMK.AMMPLFAJLPB)
		{
			DarKovPlayerGM darKovPlayerGM = GEFOHDNPMNG.CNHHMFDDDEK<DarKovPlayerGM>();
			if (darKovPlayerGM != null)
			{
				if (!ONCHHGICJAE)
				{
					return darKovPlayerGM.MobileInteraction;
				}
				return darKovPlayerGM.PcInteraction;
			}
		}
		if (!ONCHHGICJAE)
		{
			return FNKNLBNHOAO.KNFHPJFLPGG;
		}
		return FNKNLBNHOAO.ODEHPMFAJML;
	}

	public override string NFOHNMBCPAM()
	{
		return "玩家快捷测试";
	}

	public void PBECKPIANPI()
	{
		AAIIHBPJDGB(TeleportTargetPos);
	}

	public static bool AAIIHBPJDGB(Vector3 MJKKFAGFKPA)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			Debug.LogWarning("[DarKovPlayerGM] 玩家未初始化，无法传送");
			return false;
		}
		if (!EMKDCEAOPID.FMGGODHBDBA(MJKKFAGFKPA, out var DPPELIBFEDH, 5f, 1, CJKIGPHMAKG: false))
		{
			Debug.LogWarning($"[DarKovPlayerGM] 目标点不可达(navmesh采样失败)，无法传送: {MJKKFAGFKPA}");
			return false;
		}
		float y = nOIBENINIII.COAJIAIFHLN.GKNDENADGJN.eulerAngles.y;
		if (!LMPEDABGEMK.EFGJEDPMABF($"1#ForceMove@{(int)(DPPELIBFEDH.x * 100f)}@{(int)(DPPELIBFEDH.y * 100f)}@{(int)(DPPELIBFEDH.z * 100f)}@{y}@1"))
		{
			Debug.LogWarning("[DarKovPlayerGM] 新暗区网络未连接，无法同步传送");
			return false;
		}
		nOIBENINIII.COAJIAIFHLN.EDIEEOPCNLN(DPPELIBFEDH, IDPCGPNFNAE.Client);
		DMAIBPDOCDD.GOCAFCKIFMO?.EGLEBKIEJDO();
		Debug.Log($"[DarKovPlayerGM] 已瞬间传送到: {DPPELIBFEDH}(服务器 ForceMove 已补发)");
		return true;
	}

	private void AAOGPAHNNHK(FOOADEGMAIJ GDOKHMHOCKH)
	{
		PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.HPMHAMDGPII.JMPFMEIHELG.JLMFMPLFJFL("RunModeKey", (int)GDOKHMHOCKH);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void CNMIIGPMJFL()
	{
		HMIIBBJDHCE hMIIBBJDHCE = DMAIBPDOCDD.FFKGBEPHKJP;
		if (hMIIBBJDHCE == null)
		{
			Debug.LogWarning("[DarKovPlayerGM] DarKovGameMapManager 未初始化，无法执行重置");
			return;
		}
		hMIIBBJDHCE.PJMAMFHNOPA();
		JCFBEKBMEJI.AFHDFIAFOOI?.KPBJKCGABCO();
		NBIGHOPNEMG nBIGHOPNEMG = DMAIBPDOCDD.NCNAIGCOEIB;
		if (nBIGHOPNEMG != null)
		{
			DMAIBPDOCDD.NCNAIGCOEIB.DJPEKFNGMPE();
			NOIBENINIII nOIBENINIII = nBIGHOPNEMG.GFNAAIIAOCK?.AGKLHECLKBL;
			if (nOIBENINIII != null)
			{
				nOIBENINIII.LGEIODCKPEC.GLBFHMAHIOA = false;
				IKGIAKKDHIC iKGIAKKDHIC = nOIBENINIII.HPMHAMDGPII.JMPFMEIHELG;
				iKGIAKKDHIC.HOFNHGOGACB("Dead", IMBDBDFDNLH: false);
				iKGIAKKDHIC.HOFNHGOGACB("Alive", IMBDBDFDNLH: true);
				nOIBENINIII.HFNOOMKJLOE();
				nOIBENINIII.DIMLPEDMIBI?.NNGDJJABHDA?.CCJBKIFNNGC(EADPGMDHEOC.Death);
				nOIBENINIII.LJLGPNJMHOH.LPPAJJGAGKC(MECPMNFJJNA.Alive);
				EPHDNKMPPMF.FKEECHEDEHH(nOIBENINIII);
				nOIBENINIII.HBGBMHBDPGK?.OKHHPCNMIAC();
			}
		}
		Debug.Log("[DarKovPlayerGM] 已重置：怪物复活、掉落物清除、背包清空、玩家血量及弹药恢复、状态机重置到Alive");
	}

	public static bool FJAJEFPCHNI(out bool DOPNDNCHIAB, out Vector3 OPADFCOKLIM)
	{
		DOPNDNCHIAB = false;
		OPADFCOKLIM = Vector3.zero;
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持角色无敌 GM");
		return false;
	}

	private static bool KLFDFGNCCED(Vector3 MJKKFAGFKPA, out Vector3 LJHGAILIIJB)
	{
		BCPEHIMIDCE bCPEHIMIDCE = BBENFPHBMDF.CLMHKIKNFKA;
		RaycastHit[] array = Physics.RaycastAll(new Vector3(MJKKFAGFKPA.x, 2000f, MJKKFAGFKPA.z), Vector3.down, 2500f, -1, QueryTriggerInteraction.Ignore);
		Array.Sort(array, (RaycastHit left, RaycastHit right) => left.distance.CompareTo(right.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			if (bCPEHIMIDCE.OFBICPGPCLK(raycastHit.point, 5f, 1, out LJHGAILIIJB))
			{
				return true;
			}
		}
		for (float num2 = 2000f; num2 >= -500f; num2 -= 5f)
		{
			Vector3 hIBJHKBGELE = new Vector3(MJKKFAGFKPA.x, num2, MJKKFAGFKPA.z);
			if (bCPEHIMIDCE.OFBICPGPCLK(hIBJHKBGELE, 5f, 1, out LJHGAILIIJB))
			{
				return true;
			}
		}
		LJHGAILIIJB = MJKKFAGFKPA;
		return false;
	}

	public static bool EHABHGICGBE(Vector3 MJKKFAGFKPA)
	{
		if (!CNLEKJJCLID)
		{
			return false;
		}
		if (DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL == null)
		{
			Debug.LogWarning("[DarKovPlayerGM] 玩家未初始化，无法传送");
			PDOCNHDPILG.DLPJCGHFIBL("玩家未初始化，无法传送");
			return true;
		}
		if (!KLFDFGNCCED(MJKKFAGFKPA, out var LJHGAILIIJB))
		{
			Debug.LogWarning($"[DarKovPlayerGM] 点击处整条竖直线上没有可走网格,无法传送: x={MJKKFAGFKPA.x} z={MJKKFAGFKPA.z}");
			PDOCNHDPILG.DLPJCGHFIBL("目标位置不可达，无法传送");
			return true;
		}
		DarKovPlayerGM darKovPlayerGM = GEFOHDNPMNG.CNHHMFDDDEK<DarKovPlayerGM>();
		if (darKovPlayerGM != null)
		{
			darKovPlayerGM.TeleportTargetPos = LJHGAILIIJB;
		}
		if (!AAIIHBPJDGB(LJHGAILIIJB))
		{
			PDOCNHDPILG.DLPJCGHFIBL("传送失败，详见日志");
		}
		return true;
	}
}
