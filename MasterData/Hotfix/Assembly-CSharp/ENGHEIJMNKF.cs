using System.Collections.Generic;

public class ENGHEIJMNKF : JIIDFEPFEID
{
	private List<BDMBBEEBBJP> AMKEIJDJJBB = new List<BDMBBEEBBJP>();

	private void FENIDDBOAPF(Queue<OKFDNLAHEJO> FIDGEPOLCAH)
	{
		if (FIDGEPOLCAH.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("aoe没有移除单位的事件");
		}
		else
		{
			if (!(FIDGEPOLCAH.Peek() is BHNOALIIEFJ bHNOALIIEFJ))
			{
				return;
			}
			bHNOALIIEFJ.BCAPDAOGDPO();
			foreach (BDMBBEEBBJP item in bHNOALIIEFJ.DPAMBCHCEKO())
			{
				PLPFJHHHODC.NGKDOHBKJGJ(HPEIKBOCHAI, item);
				PLPFJHHHODC.JLHIHPCCPAD(item);
			}
			FIDGEPOLCAH.Dequeue();
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		foreach (BDMBBEEBBJP item in AMKEIJDJJBB)
		{
			PLPFJHHHODC.HDKLOGKOANF(item);
		}
	}

	private void DBLNNIPKDPJ(Queue<OKFDNLAHEJO> FIDGEPOLCAH)
	{
		if (FIDGEPOLCAH.Count == 0 || !(FIDGEPOLCAH.Peek() is DPIFPDOEDEP dPIFPDOEDEP))
		{
			return;
		}
		foreach (BDMBBEEBBJP item in dPIFPDOEDEP.DPAMBCHCEKO())
		{
			PLPFJHHHODC.NGKDOHBKJGJ(HPEIKBOCHAI, item);
			PLPFJHHHODC.JLHIHPCCPAD(item);
		}
		FIDGEPOLCAH.Dequeue();
		dPIFPDOEDEP.BCAPDAOGDPO();
	}

	private void EKFKNLBCFBL(Queue<OKFDNLAHEJO> FIDGEPOLCAH)
	{
		if (FIDGEPOLCAH.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("aoe没有属性变化移除单位的事件");
		}
		else
		{
			if (!(FIDGEPOLCAH.Peek() is AIAHGAOHOON aIAHGAOHOON))
			{
				return;
			}
			if (aIAHGAOHOON.BFNMHCFDELN == IGGNGIGKCGC.Wait)
			{
				aIAHGAOHOON.BCAPDAOGDPO();
			}
			AMKEIJDJJBB.Clear();
			AMKEIJDJJBB.AddRange(aIAHGAOHOON.DPAMBCHCEKO());
			foreach (BDMBBEEBBJP item in aIAHGAOHOON.DPAMBCHCEKO())
			{
				PLPFJHHHODC.NGKDOHBKJGJ(HPEIKBOCHAI, item);
			}
			FIDGEPOLCAH.Dequeue();
		}
	}

	protected override void BAGIIONBDNB(Queue<OKFDNLAHEJO> FIDGEPOLCAH)
	{
		int num = 0;
		while (num <= 3)
		{
			num++;
			if (FIDGEPOLCAH.Count == 0)
			{
				break;
			}
			OKFDNLAHEJO oKFDNLAHEJO = FIDGEPOLCAH.Peek();
			if (oKFDNLAHEJO == null)
			{
				continue;
			}
			if (!(oKFDNLAHEJO is AIAHGAOHOON))
			{
				if (!(oKFDNLAHEJO is BHNOALIIEFJ))
				{
					if (oKFDNLAHEJO is DPIFPDOEDEP)
					{
						DBLNNIPKDPJ(FIDGEPOLCAH);
					}
				}
				else
				{
					FENIDDBOAPF(FIDGEPOLCAH);
				}
			}
			else
			{
				EKFKNLBCFBL(FIDGEPOLCAH);
			}
		}
	}
}
