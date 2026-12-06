using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBNDBIJMGDD
{
	[CompilerGenerated]
	private sealed class OOLLPGBNDOA
	{
		public Action<int> onClick;

		public int index;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.OIGDDKFNLFK(index);
		}

		public OOLLPGBNDOA()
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

	[CompilerGenerated]
	private sealed class PFEBHJPKOMF
	{
		public EOICOPLMKAL gunData;

		public CBNDBIJMGDD _003C_003E4__this;

		public PFEBHJPKOMF()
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

		internal void OGLLFABKJGB(EOICOPLMKAL data)
		{
			_003C_003E4__this.BCHHDEDOKHG(gunData);
		}
	}

	private int COACHGFPJNP;

	private List<long> APPIJPOOIJD;

	private bool FPFBHDAGIHA;

	private NBKJCGBNLKP JMMCJJBJOOL;

	private Dictionary<int, MFGDPCEMNDN> MDHLDGBEPJB = new Dictionary<int, MFGDPCEMNDN>();

	private Dictionary<int, GameObject> LOFEBOKHPIE = new Dictionary<int, GameObject>();

	private Dictionary<int, GameObject> EJILDAOIFEO = new Dictionary<int, GameObject>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text ABMIGLKKMNK;

	private ScrollListChild BEBEPPMOMJE;

	private RectTransform NKCEDJACBCO;

	private RectTransform NFKIDPLLFGA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(NBKJCGBNLKP NFNJMCIOLPK, int JFDBEBMJNEE, List<long> BNFFOMANKLH, bool GFDABLKFBKG, Action<int> FAPMMFAGJFE)
	{
		OOLLPGBNDOA CS_0024_003C_003E8__locals6 = new OOLLPGBNDOA();
		CS_0024_003C_003E8__locals6.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		JMMCJJBJOOL = NFNJMCIOLPK;
		COACHGFPJNP = CS_0024_003C_003E8__locals6.index;
		APPIJPOOIJD = BNFFOMANKLH;
		ABMIGLKKMNK.text = "{0:d2}".LDCKJACLBFO(CS_0024_003C_003E8__locals6.index + 1);
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals6.onClick?.OIGDDKFNLFK(CS_0024_003C_003E8__locals6.index);
		});
		FDCCAGAIPBJ(GFDABLKFBKG);
		HNEJCFMCMNB();
	}

	private void HNEJCFMCMNB()
	{
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in MDHLDGBEPJB)
		{
			item.Value.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (KeyValuePair<int, GameObject> item2 in LOFEBOKHPIE)
		{
			item2.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		foreach (KeyValuePair<int, GameObject> item3 in EJILDAOIFEO)
		{
			item3.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = JMMCJJBJOOL.NIANBOONIEK(COACHGFPJNP);
		for (int i = 0; i < num; i++)
		{
			if (i < APPIJPOOIJD.Count)
			{
				PFEBHJPKOMF CS_0024_003C_003E8__locals5 = new PFEBHJPKOMF();
				CS_0024_003C_003E8__locals5._003C_003E4__this = this;
				if (!MDHLDGBEPJB.TryGetValue(i, out var value))
				{
					value = new MFGDPCEMNDN(BEBEPPMOMJE.GHHMGPGKEBD());
					MDHLDGBEPJB.set_Item(i, value);
				}
				CS_0024_003C_003E8__locals5.gunData = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(APPIJPOOIJD.get_Item(i));
				value.AGHHMENBCAK(IDJOLHPECMD: true);
				value.KOIJIFPHLHP(LHAKAMMMCHM: false);
				value.PKBKGFGNFBL(CS_0024_003C_003E8__locals5.gunData, (EOICOPLMKAL data) =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.BCHHDEDOKHG(CS_0024_003C_003E8__locals5.gunData);
				});
				value.IIOABMACGMK.SetAsLastSibling();
			}
			else
			{
				if (!LOFEBOKHPIE.TryGetValue(i, out var value2))
				{
					value2 = UnityEngine.Object.Instantiate(NKCEDJACBCO.gameObject, BEBEPPMOMJE.transform);
					LOFEBOKHPIE.set_Item(i, value2);
				}
				value2.transform.SetParent(BEBEPPMOMJE.transform);
				value2.transform.localPosition = Vector3.zero;
				value2.KJKHOEOBEPE(JLDANEKNAAH: true);
				value2.transform.SetAsLastSibling();
			}
		}
		if (num >= IAAFMLEAENM.CBNNOKDCFHE)
		{
			return;
		}
		for (int num2 = (int)num; num2 < IAAFMLEAENM.CBNNOKDCFHE; num2++)
		{
			if (!EJILDAOIFEO.TryGetValue(num2, out var value3))
			{
				value3 = UnityEngine.Object.Instantiate(NFKIDPLLFGA.gameObject, BEBEPPMOMJE.transform);
				EJILDAOIFEO.set_Item(num2, value3);
			}
			value3.KJKHOEOBEPE(JLDANEKNAAH: true);
			value3.transform.SetAsLastSibling();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		ABMIGLKKMNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamNum");
		BEBEPPMOMJE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_TeamList");
		NKCEDJACBCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CharNone");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
	}

	private void BCHHDEDOKHG(EOICOPLMKAL KHPNDKKKENF)
	{
		JMMCJJBJOOL?.PMKACOIDFOL(KHPNDKKKENF.IHCHOJFOAAJ);
	}

	public void FDCCAGAIPBJ(bool GFDABLKFBKG)
	{
		FPFBHDAGIHA = GFDABLKFBKG;
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in MDHLDGBEPJB)
		{
			item.Value.PMIBPHFKOAG(GFDABLKFBKG);
		}
	}

	public void MHEEICBDOEE()
	{
		foreach (KeyValuePair<int, MFGDPCEMNDN> item in MDHLDGBEPJB)
		{
			item.Value.MHEEICBDOEE();
			if (item.Value.IIOABMACGMK != null && item.Value.IIOABMACGMK.gameObject != null)
			{
				UnityEngine.Object.Destroy(item.Value.IIOABMACGMK.gameObject);
			}
		}
		MDHLDGBEPJB.Clear();
		JMMCJJBJOOL = null;
		foreach (KeyValuePair<int, GameObject> item2 in LOFEBOKHPIE)
		{
			if (item2.Value != null && item2.Value != null)
			{
				UnityEngine.Object.Destroy(item2.Value);
			}
		}
		LOFEBOKHPIE.Clear();
		foreach (KeyValuePair<int, GameObject> item3 in EJILDAOIFEO)
		{
			if (item3.Value != null && item3.Value != null)
			{
				UnityEngine.Object.Destroy(item3.Value);
			}
		}
		EJILDAOIFEO.Clear();
		if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public CBNDBIJMGDD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
