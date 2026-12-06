using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADOFCFAKJAM
{
	public HIEJIPNLGIL KHPNDKKKENF;

	private Action OBCBPFPFOEO;

	private bool MLAEJJNBIAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Component POLLHGLNHMB;

	private GFButton FFMKONOGMHJ;

	private Text AIANDFJBKDJ;

	private RectTransform OLNINAMODGP;

	private RectTransform BIADDINIJDP;

	private Image LAPLMAKOKHJ;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Type");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AIANDFJBKDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextType");
		OLNINAMODGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNone");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, Action BIFACKGDONA)
	{
		OBCBPFPFOEO = BIFACKGDONA;
		KHPNDKKKENF = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(GLMHFKJLMDP);
		if (KHPNDKKKENF != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(KHPNDKKKENF.OMNOBDPNEMM);
			LAPLMAKOKHJ.sprite = LAAOOEIGHKJ.CBCCOEEJCOB(KHPNDKKKENF.KNBCDLOOFGN);
			MLAEJJNBIAI = Singleton<JEJFJPOIEMN>.Instance.MIKGLDMEJFD(GLMHFKJLMDP);
			DCLHIBHKHKB.KJKHOEOBEPE(MLAEJJNBIAI);
			OLNINAMODGP.KJKHOEOBEPE(!MLAEJJNBIAI);
			BIADDINIJDP.KJKHOEOBEPE(!MLAEJJNBIAI);
		}
	}

	public void KBHKCIHMBBK(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = true;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public ADOFCFAKJAM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!MLAEJJNBIAI)
			{
				if (KHPNDKKKENF != null)
				{
					PDOCNHDPILG.LMNJKPJOPIG(596043);
				}
			}
			else
			{
				OBCBPFPFOEO?.Invoke();
			}
		};
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		if (!MLAEJJNBIAI)
		{
			if (KHPNDKKKENF != null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(596043);
			}
		}
		else
		{
			OBCBPFPFOEO?.Invoke();
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
