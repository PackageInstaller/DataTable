using System;
using System.Collections.Generic;
using GF2.Data;

public class OKBCGOIIBOO : IHNKINEJEML, GBGKODMIKAO, ODNDGNACLCE, CIIEOGNMMGP
{
	private Dictionary<long, NBMLPMNPIMG> FIAAPAIGPJA = new Dictionary<long, NBMLPMNPIMG>();

	public void DDEJBEKOHCL(uint DONIJOKCEHD, StageSide ECPLMNIMDGH, SpecialTargetTag LCHEENAAGGA, ref List<NBMLPMNPIMG> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, NBMLPMNPIMG> item in FIAAPAIGPJA)
		{
			NBMLPMNPIMG value = item.Value;
			if (((uint)value.AOONHPOCBBJ & (uint)LCHEENAAGGA) == (uint)LCHEENAAGGA && ((uint)value.HPMLIOLJFFH & (uint)ECPLMNIMDGH) == (uint)ECPLMNIMDGH && (value.ELOBPFBJANG.Contains(0) || value.ELOBPFBJANG.Contains((int)DONIJOKCEHD)))
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void OKKKJAOCHAI(NBMLPMNPIMG IEELGIJIDAL)
	{
		if (FIAAPAIGPJA.ContainsKey(IEELGIJIDAL.GPNEDNDNELJ))
		{
			throw new ArgumentException("此Target已经被加入过");
		}
		FIAAPAIGPJA.Add(IEELGIJIDAL.GPNEDNDNELJ, IEELGIJIDAL.Clone());
	}

	public void DDEJBEKOHCL(uint DONIJOKCEHD, ref List<NBMLPMNPIMG> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, NBMLPMNPIMG> item in FIAAPAIGPJA)
		{
			NBMLPMNPIMG value = item.Value;
			if (value.ELOBPFBJANG.Contains(0) || value.ELOBPFBJANG.Contains((int)DONIJOKCEHD))
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public HBLOAPNMMHD LFCIDFKKMFP(NBMLPMNPIMG IEELGIJIDAL, JPIBEPHOMCD IJIGNHJKKIC, PJMCJFAEDFP MCFCFONAKIL)
	{
		HBLOAPNMMHD result = default;
		IEELGIJIDAL.BBAGJIDGKCG(out FPLPDJEAEKI JEKCOIINPOA);
		if (JEKCOIINPOA != null)
		{
			result = new HBLOAPNMMHD((GEDOJPFMCMG)IJIGNHJKKIC.EPNMLFLMPJF(JEKCOIINPOA.EAPJMKIJJIM));
		}
		else
		{
			IEELGIJIDAL.BBAGJIDGKCG(out NPMMDLALJLL AAONILLNMLB);
			if (AAONILLNMLB != null)
			{
				result = new HBLOAPNMMHD(MCFCFONAKIL.EFNOKNLJFLE((uint)IEELGIJIDAL.NCNLJOAEJGK));
			}
			else
			{
				IEELGIJIDAL.BBAGJIDGKCG(out MBEGCDDEMGL KGDAFAKLEBI);
				if (KGDAFAKLEBI != null)
				{
					result = new HBLOAPNMMHD(MCFCFONAKIL.EFNOKNLJFLE((uint)IEELGIJIDAL.NCNLJOAEJGK));
				}
			}
		}
		return result;
	}

	public void PALECPPLLDJ(IReadOnlyList<NBMLPMNPIMG> FCCLKAPJDNH)
	{
		foreach (NBMLPMNPIMG item in FCCLKAPJDNH)
		{
			OKKKJAOCHAI(item);
		}
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		foreach (NBMLPMNPIMG item in MJCKAFAFJCH.CKDCNHBMADO)
		{
			OKKKJAOCHAI(item);
		}
	}

	public void Release()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public void HBHEFKAGHHB(long IHCHOJFOAAJ)
	{
		FIAAPAIGPJA.Remove(IHCHOJFOAAJ);
	}

	public void KOHMEOMPNGE(ref List<NBMLPMNPIMG> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, NBMLPMNPIMG> item in FIAAPAIGPJA)
		{
			NBMLPMNPIMG value;
			if ((value = item.Value) != null)
			{
				PLDNADKNAIA.Add(value);
			}
		}
	}

	public void AGOCBNJKFCJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public NBMLPMNPIMG KOHMEOMPNGE(long IHCHOJFOAAJ)
	{
		FIAAPAIGPJA.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}
}
