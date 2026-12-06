using System.Collections.Generic;

public class NNLGHKEADFJ : KJHCBGLKHPJ, DAOMBDEIFKC
{
	private bool OLNJLCGMCGL;

	private Queue<JHBBJCFBLBE> HPJNLIECIBL;

	public const float MALEDDHAOED = 10f;

	public float MGDKBABICII = 15f;

	public async void NBJJHOBMGMO(float BCCOMGADDLN = -1f)
	{
		LPKECGBIBPP.GMBACJEEACH<CFGKJIDFFLN>().MCPDFPIEPHO(OLNJLCGMCGL: true);
		if (BCCOMGADDLN <= 0f)
		{
			MGDKBABICII = 10f;
		}
		else
		{
			MGDKBABICII = BCCOMGADDLN;
		}
		await DIMLPEDMIBI.OLAIIDGLFLO(15f);
	}

	public bool EOILNEPGHDJ(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		if (OLNJLCGMCGL)
		{
			HPJNLIECIBL.Enqueue(IPGDKGJKDNO);
			return true;
		}
		return false;
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public NNLGHKEADFJ()
	{
		HPJNLIECIBL = new Queue<JHBBJCFBLBE>();
	}

	public void GBEEMHKFFGJ()
	{
		LPKECGBIBPP.GMBACJEEACH<CFGKJIDFFLN>().MCPDFPIEPHO(OLNJLCGMCGL: false);
		if (!DIMLPEDMIBI.HKIAHPPIIPP)
		{
			HPJNLIECIBL.Clear();
		}
		else if (HPJNLIECIBL.Count > 0)
		{
			while (HPJNLIECIBL.Count > 0)
			{
				JHBBJCFBLBE IPGDKGJKDNO = HPJNLIECIBL.Dequeue();
				DIMLPEDMIBI.HGFIAPNJGNE(ref IPGDKGJKDNO);
			}
		}
	}

	public new void Destroy()
	{
		HPJNLIECIBL?.Clear();
	}

	public override void Init()
	{
		LPKECGBIBPP.DGNOIAMIIEE<CFGKJIDFFLN>();
	}

	public void FFELNPNDJNC()
	{
		GBEEMHKFFGJ();
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (MGDKBABICII > 0f)
		{
			MGDKBABICII -= PHLIBECGKMO;
			if (MGDKBABICII <= 0f)
			{
				FFELNPNDJNC();
			}
		}
	}
}
