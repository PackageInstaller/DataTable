using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKKMDBGIBEP
{
	public Action<uint> LFOBCGNGCPB;

	private uint GEFNJDNCLFH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JLAOPHIJGLJ;

	private RectTransform BLDJJFDKDJN;

	private GFButton BHMBNPHKLKN;

	[CompilerGenerated]
	private void MEMKGJNDNJP()
	{
		ODECMFPJLIJ();
	}

	public void CFDCBILPOGN(uint MDGKPNMCALN)
	{
		BHMBNPHKLKN.interactable = GEFNJDNCLFH != MDGKPNMCALN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public GKKMDBGIBEP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CPCHHGOFGPK.JPPFKIJODAG(BHMBNPHKLKN.gameObject, () =>
		{
			ODECMFPJLIJ();
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MNCDGGGKNPH(uint EONGALBBLOO, uint MDGKPNMCALN)
	{
		GEFNJDNCLFH = EONGALBBLOO;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GEFNJDNCLFH);
		if (dataById != null)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.JJJJFNFNCAI[0]);
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.KDGEMOJPHDK(dataById2.CLPIBAHMDDP);
			CFDCBILPOGN(MDGKPNMCALN);
		}
	}

	private void ODECMFPJLIJ()
	{
		LFOBCGNGCPB?.Invoke(GEFNJDNCLFH);
	}
}
