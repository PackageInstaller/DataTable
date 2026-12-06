using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class LFFAKIPOCCE
{
	private IJIDKEDBJCD DJNJAFJFIDM;

	private List<CIDDPPHIJKJ> DNANMCFBFDF;

	private List<CIDDPPHIJKJ> EABEONKMEFG;

	public void PIFEIJKJLJD(Bounds DFADCJIPDON)
	{
		DJNJAFJFIDM = new IJIDKEDBJCD(DFADCJIPDON);
		DNANMCFBFDF = new List<CIDDPPHIJKJ>(10);
		EABEONKMEFG = new List<CIDDPPHIJKJ>(10);
		DJNJAFJFIDM.OLAKCDFAFEP(MJJAINOHKDH);
	}

	public void Update()
	{
		DJNJAFJFIDM.IDEFFJOLGLN();
		if (DJNJAFJFIDM.MKBACBHADCP)
		{
			DJNJAFJFIDM.GOLHAONNBOF();
			GAJJOCELMNG();
			DJNJAFJFIDM.MKBACBHADCP = false;
		}
	}

	public void INAFBJKNNGD(CIDDPPHIJKJ BMIPNEPDLJL)
	{
		if (DJNJAFJFIDM == null)
		{
			LoggerHelper.Error("DzSpacePartitioner 节点树未初始化");
			return;
		}
		if (BMIPNEPDLJL.HNMCDKGMOMG)
		{
			DNANMCFBFDF.Add(BMIPNEPDLJL);
		}
		DJNJAFJFIDM.MDJGHELLFPI(BMIPNEPDLJL);
	}

	private void GAJJOCELMNG()
	{
		if (DNANMCFBFDF == null || DNANMCFBFDF.Count == 0)
		{
			return;
		}
		for (int num = DNANMCFBFDF.Count - 1; num >= 0; num--)
		{
			CIDDPPHIJKJ cIDDPPHIJKJ = DNANMCFBFDF.get_Item(num);
			if (cIDDPPHIJKJ.BPJPNHDIOGJ)
			{
				DNANMCFBFDF.RemoveAt(num);
			}
			else
			{
				if (EABEONKMEFG != null && EABEONKMEFG.Count > 0)
				{
					foreach (CIDDPPHIJKJ item in EABEONKMEFG)
					{
						cIDDPPHIJKJ.NEIDPFDFIKL(PIEJCMLCBBL: false, item);
					}
					EABEONKMEFG.Clear();
				}
				DJNJAFJFIDM.PJLCJGBJIFC(cIDDPPHIJKJ);
			}
		}
	}

	public void OEPGPPIDECH()
	{
		DJNJAFJFIDM?.OEPGPPIDECH();
	}

	public void BGEOHDGJPOC()
	{
		DJNJAFJFIDM?.BGEOHDGJPOC();
		DJNJAFJFIDM?.HOONCCIDKNB(MJJAINOHKDH);
	}

	private void MJJAINOHKDH(CIDDPPHIJKJ KILFPECINGN)
	{
		EABEONKMEFG.Add(KILFPECINGN);
	}

	public LFFAKIPOCCE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
