using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDBAGPGEFNN
{
	private BMPCFFFHKGM FCCAIMEGIKH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	public KDBAGPGEFNN(Transform IIHMKDNGOAA, BMPCFFFHKGM EHABFNNFGBO)
	{
		FCCAIMEGIKH = EHABFNNFGBO;
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FCCAIMEGIKH.PFOEHPGCBIO();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!Singleton<MHJIIPMGNOD>.Instance.NPMDDBAIDMP())
			{
				FCCAIMEGIKH.PFOEHPGCBIO();
			}
		};
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject PJIBLJBPEAO)
	{
		FCCAIMEGIKH.PFOEHPGCBIO();
	}

	[CompilerGenerated]
	private void KCACKFJIAME(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<MHJIIPMGNOD>.Instance.NPMDDBAIDMP())
		{
			FCCAIMEGIKH.PFOEHPGCBIO();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
	}

	public void MHEEICBDOEE()
	{
	}
}
