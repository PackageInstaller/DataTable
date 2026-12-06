using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCOHAMGGDAD
{
	private GHKPLONLHHN KJCFGIABAHB;

	private List<EOICOPLMKAL> FBHBLKOIGLC;

	private int IEODKCDMCJI;

	private Dictionary<int, MFGDPCEMNDN> AIEICOCKJLG = new Dictionary<int, MFGDPCEMNDN>();

	private Dictionary<int, GameObject> LOFEBOKHPIE = new Dictionary<int, GameObject>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform GKDDENBLEGI;

	private ScrollListChild KFEEKDJCKGC;

	private RectTransform OBOEPKHJEBJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		KFEEKDJCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Item");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
	}

	public FCOHAMGGDAD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void HNEJCFMCMNB()
	{
		if (FBHBLKOIGLC == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in AIEICOCKJLG)
		{
			item.Value.MHEEICBDOEE();
		}
		AIEICOCKJLG.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in LOFEBOKHPIE)
		{
			item2.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = NIANBOONIEK(IEODKCDMCJI);
		for (int i = 0; i < num; i++)
		{
			if (i < FBHBLKOIGLC.Count)
			{
				if (!AIEICOCKJLG.TryGetValue(i, out var value))
				{
					value = new MFGDPCEMNDN(KFEEKDJCKGC.GHHMGPGKEBD());
					AIEICOCKJLG.set_Item(i, value);
				}
				value.PKBKGFGNFBL(FBHBLKOIGLC.get_Item(i), (EOICOPLMKAL data) =>
				{
					//IL_0001: Invalid comparison between Unknown and I4
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0006: Stack underflow*/ >= 4)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
					/*Error near IL_0007: Unknown opcode: 0xAA*/;
				});
				value.IIOABMACGMK.SetAsLastSibling();
			}
			else
			{
				if (!LOFEBOKHPIE.TryGetValue(i, out var value2))
				{
					value2 = Object.Instantiate(OBOEPKHJEBJ.gameObject, KFEEKDJCKGC.transform);
					value2.transform.localPosition = Vector3.zero;
					LOFEBOKHPIE.set_Item(i, value2);
				}
				value2.KJKHOEOBEPE(JLDANEKNAAH: true);
				value2.transform.SetAsLastSibling();
			}
		}
	}

	private uint NIANBOONIEK(int HGBKGKIJFCN)
	{
		if (HGBKGKIJFCN >= KJCFGIABAHB.JACHDGHCHHO.Count)
		{
			return IAAFMLEAENM.CBNNOKDCFHE;
		}
		return KJCFGIABAHB.JACHDGHCHHO[HGBKGKIJFCN];
	}

	public void PKBKGFGNFBL(GHKPLONLHHN IJDMPPPNHAP, int HGBKGKIJFCN, List<EOICOPLMKAL> EJDMAAJBFCM, uint PFNPEEJGDCC)
	{
		KJCFGIABAHB = IJDMPPPNHAP;
		IEODKCDMCJI = HGBKGKIJFCN;
		FBHBLKOIGLC = EJDMAAJBFCM;
		ALECGJNLLNK.text = "{0:d2}".LDCKJACLBFO(HGBKGKIJFCN + 1);
		GKDDENBLEGI.KJKHOEOBEPE(HGBKGKIJFCN < PFNPEEJGDCC);
		HNEJCFMCMNB();
	}

	public void MHEEICBDOEE()
	{
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in AIEICOCKJLG)
		{
			item.Value.MHEEICBDOEE();
			if (item.Value.IIOABMACGMK != null && item.Value.IIOABMACGMK.gameObject != null)
			{
				Object.Destroy(item.Value.IIOABMACGMK.gameObject);
			}
		}
		AIEICOCKJLG.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in LOFEBOKHPIE)
		{
			if (item2.Value != null && item2.Value.gameObject != null)
			{
				Object.Destroy(item2.Value.gameObject);
			}
		}
		LOFEBOKHPIE.Clear();
	}
}
