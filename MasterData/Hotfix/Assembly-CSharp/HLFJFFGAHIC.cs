using System;
using UnityEngine;

public class HLFJFFGAHIC : AGGEPOIHAFN
{
	private KLEJAKJNEKA DNCPDCJEAIG;

	private CMHOPOPCEID NLECEJHHELB;

	private Action<CMHOPOPCEID> EPCPOHKIGEJ;

	private IJPNCIHDICH JHHEOGBAOCE;

	public override void GCOIBHGFMOC()
	{
	}

	public IDisposable HKCDNOJILOK()
	{
		if (JHHEOGBAOCE == null)
		{
			JHHEOGBAOCE = new IJPNCIHDICH(this, DNCPDCJEAIG);
		}
		return JHHEOGBAOCE.BNMIMODLHDJ(NLECEJHHELB);
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		NLECEJHHELB = new CMHOPOPCEID(LLJMDMEOLKJ);
		EPCPOHKIGEJ?.Invoke(NLECEJHHELB);
		JHHEOGBAOCE?.CGMFELPHILE(NLECEJHHELB);
	}

	public override void LPGHBBNLIFA()
	{
	}

	public HLFJFFGAHIC(KLEJAKJNEKA PNAGOABKCNC)
	{
		DNCPDCJEAIG = PNAGOABKCNC;
		JLKJNEGGAFK = false;
	}

	protected override void MHEEICBDOEE()
	{
		JHHEOGBAOCE?.GGMBBFPLMHH();
		if (DNCPDCJEAIG.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			WeaponAssembler component = BPNAMLNEDMJ.GetComponent<WeaponAssembler>();
			foreach (WeaponAssembler.POIBENOKFPE value in Enum.GetValues(typeof(WeaponAssembler.POIBENOKFPE)))
			{
				if (!value.Equals(WeaponAssembler.POIBENOKFPE.Body))
				{
					component.ODEHKDABMHB(value);
				}
			}
		}
		if (NLECEJHHELB != null)
		{
			NLECEJHHELB.GGMBBFPLMHH();
			NLECEJHHELB = null;
		}
	}

	public void JKJCPBBEJII(Action<CMHOPOPCEID> JJKNCOLEFOO)
	{
		EPCPOHKIGEJ = JJKNCOLEFOO;
	}
}
