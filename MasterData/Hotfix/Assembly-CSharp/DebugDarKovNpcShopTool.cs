using System;
using CommonFrameWork;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovNpcShopTool : DarKovMonoDebugBase
{
	private const string NNOABMEPPBB = "NPC选择";

	private const string JKOHMMGBNLF = "商店操作";

	public uint targetInstanceId;

	[JDIMOFDFJIA]
	public string npcSummary = "未选择";

	[JDIMOFDFJIA]
	public string lastResult = "-";

	private NOIBENINIII NEBDDBIGPHJ;

	public override string NFOHNMBCPAM()
	{
		return "NPC商店测试";
	}

	private void OOGBNPNCPPN()
	{
		FLLMONOIHHD();
	}

	private void KJFBKFFEHOJ(string DKMPBDOFJNA, bool BDNEIAJJCCF)
	{
		lastResult = (BDNEIAJJCCF ? ("错误: " + DKMPBDOFJNA) : DKMPBDOFJNA);
	}

	private void FLLMONOIHHD()
	{
		if (!MMAHDHECNDE(out var CLJKOPMDEHI, out var PGJKIKKCAPJ))
		{
			NEBDDBIGPHJ = null;
			npcSummary = "未选择";
			KJFBKFFEHOJ(PGJKIKKCAPJ, BDNEIAJJCCF: true);
		}
		else
		{
			npcSummary = NHIENKKBAMK(NEBDDBIGPHJ, CLJKOPMDEHI);
			KJFBKFFEHOJ("NPC选择成功", BDNEIAJJCCF: false);
		}
	}

	private ValueDropdownList<uint> BFIKMGBJEFP()
	{
		return HEODGCFIIHL.IGKDFJBJCOP(new GAOIAFMJJNA[1] { GAOIAFMJJNA.NpcEntity }, false);
	}

	private void OnDestroy()
	{
		NEBDDBIGPHJ = null;
	}

	private bool MMAHDHECNDE(out uint CLJKOPMDEHI, out string PGJKIKKCAPJ)
	{
		CLJKOPMDEHI = 0u;
		if (!HEODGCFIIHL.JLJOLABANJN(targetInstanceId, out NEBDDBIGPHJ, out PGJKIKKCAPJ))
		{
			return false;
		}
		if (NEBDDBIGPHJ.EOOGFICNNAN != GAOIAFMJJNA.NpcEntity)
		{
			PGJKIKKCAPJ = $"选中实体不是 NPC: {NEBDDBIGPHJ.EOOGFICNNAN}";
			return false;
		}
		if (NEBDDBIGPHJ.ABFIBOMEJBN == null)
		{
			PGJKIKKCAPJ = $"NPC 缺少 NpcData，InstanceId={NEBDDBIGPHJ.DECAHODEMEC}";
			return false;
		}
		CLJKOPMDEHI = NEBDDBIGPHJ.ABFIBOMEJBN.OIOGIAAKIGN;
		if (CLJKOPMDEHI == 0)
		{
			PGJKIKKCAPJ = $"NPC 的 NpcId 无效，InstanceId={NEBDDBIGPHJ.DECAHODEMEC}";
			return false;
		}
		PGJKIKKCAPJ = null;
		return true;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private static string NHIENKKBAMK(NOIBENINIII LKLPMOHMOJM, uint CLJKOPMDEHI)
	{
		return $"[NPC] InstanceId={LKLPMOHMOJM.DECAHODEMEC} Uid={LKLPMOHMOJM.EJNJEKKMDMC} NpcId={CLJKOPMDEHI}";
	}

	private void KPNKPEHKDEH()
	{
		if (!MMAHDHECNDE(out var CLJKOPMDEHI, out var PGJKIKKCAPJ))
		{
			NEBDDBIGPHJ = null;
			npcSummary = "未选择或目标已失效";
			KJFBKFFEHOJ(PGJKIKKCAPJ, BDNEIAJJCCF: true);
			return;
		}
		npcSummary = NHIENKKBAMK(NEBDDBIGPHJ, CLJKOPMDEHI);
		if (Singleton<KOOODOBOGBA>.Instance == null)
		{
			KJFBKFFEHOJ("UISystem 未初始化，无法打开商店", BDNEIAJJCCF: true);
			return;
		}
		try
		{
			EEDOPBBPJBL.KHEKKIGBBLK lCHDHKPOFMB = EEDOPBBPJBL.KHEKKIGBBLK.PIPJGLEGJNE(CLJKOPMDEHI);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, lCHDHKPOFMB);
			KJFBKFFEHOJ($"已打开 NPC 商店，NpcId={CLJKOPMDEHI}", BDNEIAJJCCF: false);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			KJFBKFFEHOJ("打开 NPC 商店失败: " + ex.Message, BDNEIAJJCCF: true);
		}
	}
}
