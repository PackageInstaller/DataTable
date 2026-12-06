using System;
using UnityEngine;

namespace HT.Framework;

public sealed class Gf2DebugManager : DebugModuleBase<Gf2DebugManager, FKPHFGDMIKM>
{
	public DHEJCBNJNOA debugPool;

	private static Gf2DebugManager IKJHJMPOCLD;

	[SerializeField]
	internal GUISkin DebuggerSkin;

	[SerializeField]
	internal bool IsChinese;

	public new static Gf2DebugManager NEHNHKGKEHF => IKJHJMPOCLD;

	public bool LGIEMJHPDII => GJGPDDAFGEK.JKLDDACAEPH();

	public int NBHAONPHDKD => PEGPEAJNLFF.NBHAONPHDKD;

	public static void ANGLPNEHDMB(UnityEngine.Object BPNAMLNEDMJ)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void FAGHHFMMNLH()
	{
		PEGPEAJNLFF = new DNOAOGHMHLE();
		PEGPEAJNLFF.EGFPHNGPKHJ = this;
		base.FAGHHFMMNLH();
		PEGPEAJNLFF.LNFPOAAIHMH(DebuggerSkin, IsChinese);
		debugPool = new DHEJCBNJNOA();
		IKJHJMPOCLD = this;
	}

	public void HOIKCAGFOLD(string LOFOELMBDBM = null)
	{
		PEGPEAJNLFF.HOIKCAGFOLD(LOFOELMBDBM);
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区Debug面板";
	}

	public FPGCICMEIBN FJEPMDBMOJE()
	{
		return PEGPEAJNLFF.FJEPMDBMOJE();
	}

	public FPGCICMEIBN ABNBNJCBBGN(Action EPCOOECJFFH, string LOFOELMBDBM = null)
	{
		return PEGPEAJNLFF.ABNBNJCBBGN(EPCOOECJFFH, LOFOELMBDBM);
	}

	private void OnGUI()
	{
		PEGPEAJNLFF.BEGKLNCAFOL();
	}

	public override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (useGUILayout != LGIEMJHPDII)
		{
			useGUILayout = LGIEMJHPDII;
		}
	}
}
