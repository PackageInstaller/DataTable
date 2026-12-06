using UnityEngine;
using XLua.LuaUiBind;

public class HKJOCDCNCLB
{
	private GameObject LLJMDMEOLKJ;

	private LuaBindingNew GBHFPGOGBNO;

	private Transform AIAFGANGCJJ;

	private Transform BJOCDBNGOHD;

	public void JCCDMKFJOFF(bool GFDABLKFBKG)
	{
		AIAFGANGCJJ.KJKHOEOBEPE(!GFDABLKFBKG);
		BJOCDBNGOHD.KJKHOEOBEPE(GFDABLKFBKG);
	}

	public void BNMIMODLHDJ()
	{
		LLJMDMEOLKJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void GCOIBHGFMOC()
	{
		if (LLJMDMEOLKJ != null)
		{
			Object.Destroy(LLJMDMEOLKJ);
		}
	}

	public void FJCKNDEFDKB()
	{
		LLJMDMEOLKJ.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public HKJOCDCNCLB(GameObject CHBEHMCJIID, Transform NMMILDIJDLE)
	{
		if (!(CHBEHMCJIID == null) && !(NMMILDIJDLE == null))
		{
			LLJMDMEOLKJ = Object.Instantiate(CHBEHMCJIID, NMMILDIJDLE, worldPositionStays: false);
			GBHFPGOGBNO = LLJMDMEOLKJ.GetComponent<LuaBindingNew>();
			if (!(GBHFPGOGBNO == null))
			{
				AIAFGANGCJJ = GBHFPGOGBNO.GMBACJEEACH<Transform>("mTrans_Unselect");
				BJOCDBNGOHD = GBHFPGOGBNO.GMBACJEEACH<Transform>("mTrans_Select");
			}
		}
	}
}
