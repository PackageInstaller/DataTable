using System;
using System.Collections.Generic;
using LogEngine;

internal sealed class NJFNMENLKMD
{
	private readonly Dictionary<uint, NOIBENINIII> CIOGHGKMNDC = new Dictionary<uint, NOIBENINIII>();

	private PEMFKELGDOC IOFDPFLDBPG;

	private GMHPHGGHCAL PPBHPDFMLKP;

	internal bool MFFKCLHGHJH => IOFDPFLDBPG != null;

	internal void NIJCKENBIHJ()
	{
		CIOGHGKMNDC.Clear();
		IOFDPFLDBPG = null;
		PPBHPDFMLKP = null;
	}

	internal bool DHNIOJOJAHK()
	{
		if (!MFFKCLHGHJH)
		{
			return true;
		}
		if (!IOFDPFLDBPG.FJIFOKPJBHA)
		{
			return false;
		}
		LPIDFFJBKED lPIDFFJBKED = IOFDPFLDBPG.BBFLBABAMJG;
		GMHPHGGHCAL pPBHPDFMLKP = PPBHPDFMLKP;
		List<KeyValuePair<uint, NOIBENINIII>> list = new List<KeyValuePair<uint, NOIBENINIII>>(CIOGHGKMNDC);
		NIJCKENBIHJ();
		if (lPIDFFJBKED == null)
		{
			return true;
		}
		foreach (KeyValuePair<uint, NOIBENINIII> item in list)
		{
			NOIBENINIII value = item.Value;
			if (lPIDFFJBKED.AMAABGFEOPB(item.Key, out var HLABJKKJEDK) && !HLABJKKJEDK.IMHEENIFJDM && !HLABJKKJEDK.LADOMFNPHAO && HLABJKKJEDK.IGIGMFBACPM && !value.PCEENLDJAOB && !value.OOKDOHDEFMC && pPBHPDFMLKP.FCADPJACLIC(item.Key) == value)
			{
				try
				{
					value.GPOLBJDHLIF?.NIKLCGEOCFO();
					value.BLLNJPPEOKF?.NIKLCGEOCFO();
				}
				catch (Exception arg)
				{
					LoggerHelper.Error($"[DarKovReconnect] Failed to reset monster skill runtime, serverId={HLABJKKJEDK.EJNJEKKMDMC}: {arg}");
				}
			}
		}
		return true;
	}

	internal void DPKIFEBIKEK(PEMFKELGDOC NMNFLDLGCFK, GMHPHGGHCAL IDNDCMENDDG)
	{
		NIJCKENBIHJ();
		if (NMNFLDLGCFK?.BBFLBABAMJG == null || IDNDCMENDDG == null)
		{
			return;
		}
		foreach (DEADNLFFIOM item in NMNFLDLGCFK.BBFLBABAMJG.BLHMOCIPJFB(PFOODOBIPBM.Monster))
		{
			if (item.EJNJEKKMDMC != 0)
			{
				NOIBENINIII nOIBENINIII = IDNDCMENDDG.FCADPJACLIC(item.DECAHODEMEC);
				if (nOIBENINIII != null)
				{
					CIOGHGKMNDC.set_Item(item.DECAHODEMEC, nOIBENINIII);
				}
			}
		}
		if (CIOGHGKMNDC.Count != 0)
		{
			IOFDPFLDBPG = NMNFLDLGCFK;
			PPBHPDFMLKP = IDNDCMENDDG;
		}
	}
}
