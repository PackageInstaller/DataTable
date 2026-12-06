using System.Collections.Generic;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;

public class LABFHGFDPHC : NPJHBDMNFLC
{
	protected List<PMLJBCEJODO> OAHMNJCKLGB;

	private uint KEGOALCBKDB;

	public uint FHIJJKLFAHG => KEGOALCBKDB;

	protected override void ANBLLGBNHCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(KEGOALCBKDB))
		{
			if (IHIJNGMLPPK.PGLIFEADPLM != null)
			{
				_ = (bool)IHIJNGMLPPK.PGLIFEADPLM;
			}
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}
	}

	protected unsafe override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(KEGOALCBKDB))
		{
			base.FKMNHDAJJEB(IHIJNGMLPPK);
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(270280), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	public LABFHGFDPHC(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		KEGOALCBKDB = IAFDJEGAPCB.CBPPBBIJIFP<uint>("MonopolyThemID");
	}

	protected override void IHNICLNKPGL()
	{
		StageOther stageOther = new StageOther();
		LCJIDBMFMDN lCJIDBMFMDN = new LCJIDBMFMDN();
		lCJIDBMFMDN.FHIJJKLFAHG = KEGOALCBKDB;
		stageOther.Monopoly = lCJIDBMFMDN;
		Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PLIAKPIMEOB.IHCHOJFOAAJ, HAEDHHEFILE: false, stageOther);
	}
}
