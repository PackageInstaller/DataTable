using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class DEICMNMFPHG : EJFAGBGLCJM
{
	private AJKNCHEJGEA DIDKOCFPCGN;

	private List<AMIGGMHLNCB> PBNPHDDDOHB = new List<AMIGGMHLNCB>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild COJOFOCAAJL;

	public override void MHEEICBDOEE()
	{
		foreach (AMIGGMHLNCB item in PBNPHDDDOHB)
		{
			item.MHEEICBDOEE();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		COJOFOCAAJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC");
	}

	public DEICMNMFPHG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PBNPHDDDOHB.Add(new AMIGGMHLNCB(COJOFOCAAJL.GHHMGPGKEBD(), EFKMOICAEIN.Stamina));
		PBNPHDDDOHB.Add(new AMIGGMHLNCB(COJOFOCAAJL.GHHMGPGKEBD(), EFKMOICAEIN.Resource));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void DBBPPHOCLEC()
	{
		AGHHMENBCAK(HJPAABGGOED == OCIEHHIFJED.ControlRoom);
		if (HJPAABGGOED != OCIEHHIFJED.ControlRoom)
		{
			return;
		}
		foreach (AMIGGMHLNCB item in PBNPHDDDOHB)
		{
			item.GKHIABNLNHG();
		}
	}
}
