using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EFHEIDHAOFO
{
	private IILCJCLDEJN OFAHCOCAELB;

	private List<EOICOPLMKAL> FBHBLKOIGLC;

	private int IEODKCDMCJI;

	private int APAMINMHHOE;

	private Dictionary<int, MFGDPCEMNDN> AIEICOCKJLG = new Dictionary<int, MFGDPCEMNDN>();

	private Dictionary<int, GameObject> LOFEBOKHPIE = new Dictionary<int, GameObject>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform GKDDENBLEGI;

	private ScrollListChild KFEEKDJCKGC;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform DLABECIBKKA;

	private RectTransform ABDALNLHEPI;

	private RectTransform LOJMHDNCGNO;

	private RectTransform MNIMDPJAEFF;

	private Image LCCKDFFNCED;

	private Text NHJNAOAPJAI;

	private GFButton LALOIPJEIPO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		KFEEKDJCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Item");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		LOJMHDNCGNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QualityCor");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		LCCKDFFNCED = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BottomLine");
		NHJNAOAPJAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumSupport");
		LALOIPJEIPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SupprotItem");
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

	private void NNLPNCLMJMN()
	{
		ALFOOBAFOFO gBHGCBDFLID = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(APAMINMHHOE);
		uint num = gBHGCBDFLID.EPHBNLKMEBI();
		bool flag = num != 0;
		DLABECIBKKA.KJKHOEOBEPE(flag);
		LOJMHDNCGNO.KJKHOEOBEPE(flag);
		MNIMDPJAEFF.KJKHOEOBEPE(flag);
		ABDALNLHEPI.KJKHOEOBEPE(!flag);
		if (flag)
		{
			uint num2 = 0u;
			for (int i = 1; i <= 3; i++)
			{
				num2 += gBHGCBDFLID.IIHAMKCMNFB(i);
			}
			NHJNAOAPJAI.text = num2.ToString();
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.BOABFBBLJKB.GetDataById(num).GOHLAPNFOGC);
			LCCKDFFNCED.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
		}
	}

	private uint NIANBOONIEK(int HGBKGKIJFCN)
	{
		uint num = ((HGBKGKIJFCN <= 0) ? OFAHCOCAELB.FGFDEEDIBAO : OFAHCOCAELB.DBDMHNGGMGH);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		if (dataById == null)
		{
			return 5u;
		}
		HHJMIOFNAOC hHJMIOFNAOC = HOMJKCMHFCE.JPIBJONFMDH(dataById.DABMILPHGHA);
		if (hHJMIOFNAOC == null || hHJMIOFNAOC.BMHPKCIODBM == 0)
		{
			return 5u;
		}
		return hHJMIOFNAOC.BMHPKCIODBM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(IILCJCLDEJN GIFBOJLAMLE, int HGBKGKIJFCN, List<EOICOPLMKAL> EJDMAAJBFCM, uint PFNPEEJGDCC, int EOJEPMCEHJF = 0)
	{
		OFAHCOCAELB = GIFBOJLAMLE;
		IEODKCDMCJI = HGBKGKIJFCN;
		FBHBLKOIGLC = EJDMAAJBFCM;
		APAMINMHHOE = ((EOJEPMCEHJF > 0) ? EOJEPMCEHJF : (HGBKGKIJFCN + 1));
		ALECGJNLLNK.text = "{0:d2}".LDCKJACLBFO(HGBKGKIJFCN + 1);
		GKDDENBLEGI.KJKHOEOBEPE(HGBKGKIJFCN < PFNPEEJGDCC);
		LALOIPJEIPO.interactable = false;
		HNEJCFMCMNB();
		NNLPNCLMJMN();
	}

	public EFHEIDHAOFO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
