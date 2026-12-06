using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class LOGJCPDNKFF : EJPIMCCPBIG
{
	private readonly List<JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM> LLGDLMNJPNO = new List<JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM>();

	protected override void JOHJGKBFNNJ()
	{
		foreach (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM item in LLGDLMNJPNO)
		{
			try
			{
				DMAIBPDOCDD.EEHCBCKHNHE.GNJDMBIIEBN(item.BJHIGAPDGBP[0], item.BJHIGAPDGBP[1]);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[DarKovRoomUpdate] SP event update failed: {arg}");
			}
		}
		LLGDLMNJPNO.Clear();
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM = OHLLHOPBMBI.KCAFHGDADMG;
		if (jIOIFEKFMOM == null || jIOIFEKFMOM.BJHIGAPDGBP == null || jIOIFEKFMOM.BJHIGAPDGBP.Count < 2)
		{
			Debug.LogWarning("sp_event_update 参数不足，至少需要 event_id 和 state");
			return false;
		}
		LLGDLMNJPNO.Add(jIOIFEKFMOM);
		return true;
	}

	protected override void JDNDCPNFJNA()
	{
		LLGDLMNJPNO.Clear();
	}
}
