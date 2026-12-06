using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using UnityEngine;

public class PDGJKNFBLCF : NPJHBDMNFLC
{
	private uint PBNJFGCIHND;

	private uint IIFPAENDPJE;

	public uint KAHENOIHBPM => PBNJFGCIHND;

	public uint AABOHNOOMCM => IIFPAENDPJE;

	public PDGJKNFBLCF(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		StageOther stageOther = IAFDJEGAPCB.CBPPBBIJIFP<StageOther>("StageOther");
		if (stageOther != null && stageOther.ControlFight != null)
		{
			PBNJFGCIHND = stageOther.ControlFight.NIGNAOPNOIE;
			IIFPAENDPJE = stageOther.ControlFight.AABOHNOOMCM;
		}
		else
		{
			Debug.LogError("ControlFightBattleStage StageData Error");
		}
		if (IIFBGFFANJH)
		{
			Singleton<JMFPODHBGBC>.Instance.CFFOIAHKENB();
		}
		Singleton<MessageSystemEx>.Instance.AddListener(695u, KKKLAOOHLDG);
	}

	protected override void ANBLLGBNHCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(PBNJFGCIHND);
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
	}

	protected override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		base.FKMNHDAJJEB(IHIJNGMLPPK);
		if (IHIJNGMLPPK.PGLIFEADPLM is PCOILLAMMGA { JIFHNBIEFDF: LBMCDLFGLAE.WinNotEnd })
		{
			Singleton<JMFPODHBGBC>.Instance.HACHKIGGMJN(PBNJFGCIHND);
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}
	}

	protected override void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		base.KPGMIPEDLLD(IHIJNGMLPPK);
		if ((int)IHIJNGMLPPK.PGLIFEADPLM != -1000001 || JMGIPECJDGI)
		{
			return;
		}
		JMFPODHBGBC jMFPODHBGBC = Singleton<JMFPODHBGBC>.Instance;
		if (!jMFPODHBGBC.KDGLAFBOEIK.TryGetValue(PBNJFGCIHND, out var value))
		{
			return;
		}
		if (!jMFPODHBGBC.JLJPADIMFKM.TryGetValue(PBNJFGCIHND, out var value2))
		{
			value2 = new MapField<uint, CIPEMAKOPIG>();
			jMFPODHBGBC.JLJPADIMFKM.Add(PBNJFGCIHND, value2);
		}
		foreach (KeyValuePair<uint, CIPEMAKOPIG> item in value)
		{
			value2[item.Key] = item.Value;
		}
	}

	protected unsafe void KKKLAOOHLDG(DNJBEJGCEKM IHIJNGMLPPK)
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
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		Singleton<MessageSystemEx>.Instance.RemoveListener(695u, KKKLAOOHLDG);
	}
}
