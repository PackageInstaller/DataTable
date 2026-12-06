using System;
using System.Collections.Generic;
using UnityEngine;

public class FOHJNJLNMFD : NIDNNLOIEEE, KHGLMFEDMKD
{
	private readonly Dictionary<uint, GLADPLIGBDG> DFADMILANGC = new Dictionary<uint, GLADPLIGBDG>(8);

	private readonly List<GLADPLIGBDG> HFHPJACNIJN = new List<GLADPLIGBDG>(8);

	private readonly List<GLADPLIGBDG> CGKOGNCDHDP = new List<GLADPLIGBDG>(8);

	private uint OHPAGLAFEGJ;

	public NOIBENINIII GIHKAGKCKEL => DNCPDCJEAIG;

	public override void GCOIBHGFMOC()
	{
		foreach (GLADPLIGBDG value in DFADMILANGC.Values)
		{
			value.MHMNHHGDGPL();
		}
		DFADMILANGC.Clear();
		HFHPJACNIJN.Clear();
		CGKOGNCDHDP.Clear();
		base.GCOIBHGFMOC();
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (HFHPJACNIJN.Count == 0)
		{
			return;
		}
		CGKOGNCDHDP.Clear();
		CGKOGNCDHDP.AddRange(HFHPJACNIJN);
		for (int i = 0; i < CGKOGNCDHDP.Count; i++)
		{
			GLADPLIGBDG gLADPLIGBDG = CGKOGNCDHDP.get_Item(i);
			if (DFADMILANGC.ContainsKey(gLADPLIGBDG.CINCEPAENNM.BJHIGAPDGBP))
			{
				if (!gLADPLIGBDG.JLLNDKCPGDC)
				{
					gLADPLIGBDG.CHJEEGJPFMN();
				}
				else
				{
					gLADPLIGBDG.LKOLLIOIEBI(PHLIBECGKMO);
				}
			}
		}
	}

	public void MODICEEOPPK(PEKJCKICBOP CBFDFEGPHDG)
	{
		if (CBFDFEGPHDG.AFFJPPPMDLD && DFADMILANGC.TryGetValue(CBFDFEGPHDG.BJHIGAPDGBP, out var value))
		{
			DFADMILANGC.Remove(CBFDFEGPHDG.BJHIGAPDGBP);
			if (value.IOGKIIDMBLJ)
			{
				HFHPJACNIJN.Remove(value);
			}
			value.MHMNHHGDGPL();
		}
	}

	public PEKJCKICBOP BKLNOBHICGJ(uint NBLKKEKGAGC, Action JJKNCOLEFOO, KCDEOJMLMNC BOEELJBBKPE = null)
	{
		if (JJKNCOLEFOO == null)
		{
			Debug.LogError($"TriggerComp.AddListener callback 为空, triggerId={NBLKKEKGAGC}");
			return PEKJCKICBOP.FMGDOJANIPK;
		}
		HNDKFHMLPJD dataById = LKPKEOCIFAI.CKELIBKPLMD.GetDataById(NBLKKEKGAGC);
		if (dataById == null)
		{
			Debug.LogError($"TriggerComp.AddListener 找不到触发配置 triggerId={NBLKKEKGAGC}");
			return PEKJCKICBOP.FMGDOJANIPK;
		}
		GLADPLIGBDG gLADPLIGBDG = GAEJGCELOJI.LCDPGLOIAGK(dataById, JJKNCOLEFOO);
		if (gLADPLIGBDG == null)
		{
			return PEKJCKICBOP.FMGDOJANIPK;
		}
		PEKJCKICBOP pEKJCKICBOP = new PEKJCKICBOP(++OHPAGLAFEGJ, gLADPLIGBDG);
		DFADMILANGC.Add(pEKJCKICBOP.BJHIGAPDGBP, gLADPLIGBDG);
		if (gLADPLIGBDG.IOGKIIDMBLJ)
		{
			HFHPJACNIJN.Add(gLADPLIGBDG);
		}
		gLADPLIGBDG.EGHPPCJIHKA(this, pEKJCKICBOP, BOEELJBBKPE);
		return pEKJCKICBOP;
	}

	internal void MBBKNMKKGNO()
	{
		foreach (GLADPLIGBDG value in DFADMILANGC.Values)
		{
			if (!value.JLLNDKCPGDC)
			{
				value.CHJEEGJPFMN();
			}
		}
	}
}
