using UnityEngine;

public static class KBGBHBHOCJB
{
	public static uint ECBPCPAMBCP(IPGGHNDFEAO JKLAMMCFAPA)
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return JKLAMMCFAPA?.DECAHODEMEC ?? 0;
		}
		uint num = gMHPHGGHCAL.CFJFMBIIPMN(JKLAMMCFAPA?.DECAHODEMEC ?? 0);
		if (JKLAMMCFAPA != null)
		{
			JKLAMMCFAPA.DECAHODEMEC = num;
		}
		return num;
	}

	private static bool JNBADBOIAPD(GAOIAFMJJNA PAPJDGEPNMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0x24*/;
	}

	public static NOIBENINIII CMJFHEKOJPB(IPGGHNDFEAO JKLAMMCFAPA, GAOIAFMJJNA PAPJDGEPNMB, params AEFLOOLGNPD[] NGDGGFHJOBH)
	{
		NOIBENINIII nOIBENINIII = null;
		if (JKLAMMCFAPA != null && JKLAMMCFAPA.DECAHODEMEC == 0)
		{
			ECBPCPAMBCP(JKLAMMCFAPA);
		}
		if ((uint)PAPJDGEPNMB <= 3u || (uint)(PAPJDGEPNMB - 5) <= 5u)
		{
			nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN.HPMADJIBNFD(PAPJDGEPNMB, JKLAMMCFAPA, NGDGGFHJOBH);
		}
		else
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Entity);
		}
		if (nOIBENINIII == null)
		{
			Debug.LogError($"[DarkovPOI] CreateUnit, Id:({JKLAMMCFAPA.EJNJEKKMDMC},{JKLAMMCFAPA.DECAHODEMEC}) 创建失败");
			return null;
		}
		nOIBENINIII.LPGHBBNLIFA();
		if (JNBADBOIAPD(PAPJDGEPNMB))
		{
			nOIBENINIII.HFNOOMKJLOE();
		}
		if (PAPJDGEPNMB != GAOIAFMJJNA.EnemyEntity)
		{
			nOIBENINIII.LJLGPNJMHOH?.LPPAJJGAGKC(MECPMNFJJNA.Born);
		}
		return nOIBENINIII;
	}
}
