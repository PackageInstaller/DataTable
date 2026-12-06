using UnityEngine;

public class BKGMHCPCPKN : global::INIEGHBPDLK<BKGMHCPCPKN>
{
	public bool HLLIDDOLGAA;

	public bool JNMPHCFPJFA;

	public void ACJOOGMJGKK(bool IJAKILHJNHJ)
	{
		JNMPHCFPJFA = IJAKILHJNHJ;
	}

	protected override void FAGHHFMMNLH()
	{
		HLLIDDOLGAA = false;
		JNMPHCFPJFA = false;
	}

	protected override void LKOLLIOIEBI()
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			HLLIDDOLGAA = false;
			if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
			{
				HLLIDDOLGAA = true;
			}
			JNMPHCFPJFA = false;
			if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
			{
				JNMPHCFPJFA = true;
			}
		}
	}

	public void NCDCGLEFJAB(bool IJAKILHJNHJ)
	{
		HLLIDDOLGAA = IJAKILHJNHJ;
	}

	protected override void MHEEICBDOEE()
	{
	}
}
