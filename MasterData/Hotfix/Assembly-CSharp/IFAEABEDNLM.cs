using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFAEABEDNLM
{
	private ECDKGCALJHN NEEBPPIPBBP;

	private List<MJHJCPICCOD> MOLLBAIAKEA = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild FAALMOIFKAC;

	public void PKBKGFGNFBL(ECDKGCALJHN DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		MDPHBEDHNFI.text = NEEBPPIPBBP.HPHDIBDIACK.EFBNCCHMFCE;
		List<(uint, int)> list = new List<(uint, int)>();
		string[] array = NEEBPPIPBBP.BAIGLBJKNNF.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length >= 2)
			{
				uint.TryParse(array2[0], out var result);
				int.TryParse(array2[1], out var result2);
				if (result != 0)
				{
					list.Add((result, result2));
				}
			}
		}
		foreach (var (iHCHOJFOAAJ, iNBEPFFJIJG) in list)
		{
			new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()).OEFDOBHINHI(iHCHOJFOAAJ, iNBEPFFJIJG, 0L);
		}
	}

	public void MHEEICBDOEE()
	{
		MOLLBAIAKEA.ForEach((MJHJCPICCOD item) =>
		{
			item.MHEEICBDOEE();
		});
		MOLLBAIAKEA.Clear();
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public IFAEABEDNLM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
