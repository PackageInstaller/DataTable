using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LFLIFMFLAFL
{
	private uint BGFFMIMABCB;

	private Action<uint> PMMLMLDAFPC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Image GAHGBGJKGFD;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NBKKGGLJIID(GameObject PJIBLJBPEAO)
	{
		if (PMMLMLDAFPC != null)
		{
			PMMLMLDAFPC.OIGDDKFNLFK(BGFFMIMABCB);
		}
	}

	private void BLNADMDHGNK()
	{
		GAHGBGJKGFD.sprite = APCFNMEIDEM.PHPJLEGEDAO($"Icon_ActivityTourMove_Point_{BGFFMIMABCB}");
	}

	public void MHEEICBDOEE()
	{
		FFMKONOGMHJ.HNHNMLLJGOI(null);
		PMMLMLDAFPC = null;
	}

	public LFLIFMFLAFL(Transform IIHMKDNGOAA, uint PLBJLNMMDCI, Action<uint> FAPMMFAGJFE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BGFFMIMABCB = PLBJLNMMDCI;
		PMMLMLDAFPC = FAPMMFAGJFE;
		BLNADMDHGNK();
		FFMKONOGMHJ.HNHNMLLJGOI(NBKKGGLJIID);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GAHGBGJKGFD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Point");
	}
}
