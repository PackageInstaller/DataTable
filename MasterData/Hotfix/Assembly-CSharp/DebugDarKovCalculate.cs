using UnityEngine;

public class DebugDarKovCalculate : DarKovMonoDebugBase<DebugDarKovCalculate>
{
	private const string HIHIBMLOCGO = "显示详情";

	public static bool IsShowLog = false;

	public bool isShowLog;

	public static bool ShowCritical = true;

	public bool showCritical = true;

	public static bool ShowPenetrated = true;

	public bool showPenetrated = true;

	public static bool ShowDamageMultipliers = true;

	public bool showDamageMultipliers = true;

	public static bool ShowSkillDamage = true;

	public bool showSkillDamage = true;

	public static bool IsShowDamageSequence = false;

	public bool isShowDamageSequence;

	private void JOCGBAPAFDM()
	{
		IsShowLog = isShowLog;
	}

	public override string NFOHNMBCPAM()
	{
		return "伤害日志";
	}

	private void BAPKGIGFCAH()
	{
		ShowPenetrated = showPenetrated;
	}

	private void NGGNBGLKBIB()
	{
		IsShowDamageSequence = isShowDamageSequence;
	}

	private void HIPEIECBOBJ()
	{
		ShowCritical = showCritical;
	}

	public static void FAGIEJBBLFA(uint OHIEAEDCIGB, uint IHCHOJFOAAJ, int HDEFMMIODJO, int LOKMLJIFKIO, int APBHEJJHDKD)
	{
		if (IsShowDamageSequence || IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Combat))
		{
			string message = $"[属性同步][伤害日志][帧{OHIEAEDCIGB}]受击者{IHCHOJFOAAJ}, 伤害前血量:{HDEFMMIODJO}, 伤害注入量:{LOKMLJIFKIO}, 伤害后血量:{APBHEJJHDKD}";
			if (IsShowDamageSequence)
			{
				Debug.LogError(message);
			}
			else
			{
				Debug.Log(message);
			}
		}
	}

	public static void HHKHLHJMOBH(NOIBENINIII NDAJIJLLPDN, string DKMPBDOFJNA)
	{
		if (IsShowLog)
		{
			Debug.LogError("[伤害日志]" + CHDOJHMJHEP(NDAJIJLLPDN) + " " + DKMPBDOFJNA);
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void BIEIIHFOPEA()
	{
		ShowDamageMultipliers = showDamageMultipliers;
	}

	private static string CHDOJHMJHEP(NOIBENINIII NDAJIJLLPDN)
	{
		if (NDAJIJLLPDN == null)
		{
			return "[攻击者:Type=Unknown,Uid=0]";
		}
		return $"[攻击者:{NDAJIJLLPDN.EOOGFICNNAN},Uid={NDAJIJLLPDN.EJNJEKKMDMC}]";
	}

	private void GBAKILBBKLF()
	{
		ShowSkillDamage = showSkillDamage;
	}
}
