using System.Collections.Generic;
using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MOMECPNIJDH
{
	private const int NIIAHMNKLII = 5;

	private List<CIPNLKDAGCL> PHLKAPGMDJG = new List<CIPNLKDAGCL>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private TextImgColorList JFMOKIHMIPB;

	private ScrollListChild ENKEIEPIALD;

	private Text LDIMAGLOLCN;

	private Image IEEOMNNBPOD;

	private TextImgColorList OGIDBAPEEEP;

	private RectTransform OPMCAAFEACI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JFMOKIHMIPB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Icon");
		ENKEIEPIALD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProgress");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		IEEOMNNBPOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Up");
		OGIDBAPEEEP = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Trans_Up");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(DJPFBGFCPHG.LIKPMHEOGHO PAPJDGEPNMB)
	{
		string lOFOELMBDBM = Singleton<DJPFBGFCPHG>.Instance.JGELNMPEDIB(PAPJDGEPNMB);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.GNJPECGNGKP(lOFOELMBDBM);
		LDIMAGLOLCN.text = Singleton<DJPFBGFCPHG>.Instance.NECEHCIIHDC(PAPJDGEPNMB);
		bool flag = PAPJDGEPNMB == DJPFBGFCPHG.LIKPMHEOGHO.Monster;
		int index = ((!flag) ? 1 : 0);
		GCLAMIDCKEG.color = JFMOKIHMIPB.ImageColor.get_Item(index);
		IEEOMNNBPOD.color = OGIDBAPEEEP.ImageColor.get_Item(index);
		foreach (CIPNLKDAGCL item in PHLKAPGMDJG)
		{
			item.GCIPGCBGHKI(flag);
		}
	}

	private void ODJGJDFHHJC()
	{
		for (int i = 0; i < 5; i++)
		{
			CIPNLKDAGCL cIPNLKDAGCL = new CIPNLKDAGCL(ENKEIEPIALD.GHHMGPGKEBD());
			cIPNLKDAGCL.AGHHMENBCAK(IDJOLHPECMD: true);
			PHLKAPGMDJG.Add(cIPNLKDAGCL);
		}
	}

	public void ECBLHLCPHJH(float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = math.clamp(IMBDBDFDNLH, 0f, 1f);
		float num = 1f / (float)PHLKAPGMDJG.Count;
		foreach (CIPNLKDAGCL item in PHLKAPGMDJG)
		{
			item.EFNODPDPDBH(IMBDBDFDNLH / num);
			IMBDBDFDNLH = math.clamp(IMBDBDFDNLH - num, 0f, 1f);
		}
	}

	public void PJLLJJMAMCD(bool JJGCJDLBELD)
	{
		OPMCAAFEACI.KJKHOEOBEPE(JJGCJDLBELD);
	}

	public MOMECPNIJDH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ODJGJDFHHJC();
	}

	public void MHEEICBDOEE()
	{
		foreach (CIPNLKDAGCL item in PHLKAPGMDJG)
		{
			item.MHEEICBDOEE();
		}
		PHLKAPGMDJG.Clear();
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
