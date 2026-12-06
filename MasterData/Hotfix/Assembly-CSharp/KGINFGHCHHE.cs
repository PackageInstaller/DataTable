using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGINFGHCHHE
{
	private uint PJKJJMPGAJL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FDDLDACIDGD;

	private Text ALECGJNLLNK;

	private GFButton BHMBNPHKLKN;

	public void CNOJEBGJKCK()
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PJKJJMPGAJL, MDNIILLFDAD: false, 0L);
		ALECGJNLLNK.text = num.ToString();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	[CompilerGenerated]
	private void HJGMFFDGKHH(GameObject BPHHALPPCME)
	{
		ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
		{
			NGIAFEBEBLH = BHMBNPHKLKN.transform,
			ICEEOKIEEPA = new NJEDNGHNLKB
			{
				LPPNHNIELOA = PJKJJMPGAJL
			}
		});
	}

	private void HPOMOPFMMLA(GameObject PJIBLJBPEAO)
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject BPHHALPPCME) =>
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = BHMBNPHKLKN.transform,
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = PJKJJMPGAJL
				}
			});
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public KGINFGHCHHE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = HPOMOPFMMLA;
	}

	public void PKBKGFGNFBL(Dictionary<string, int> OEDJAIAEONJ)
	{
		PJKJJMPGAJL = (uint)OEDJAIAEONJ.get_Item("id");
		FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(PJKJJMPGAJL);
		CNOJEBGJKCK();
	}
}
