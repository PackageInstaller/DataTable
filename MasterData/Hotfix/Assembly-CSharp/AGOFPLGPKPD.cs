using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGOFPLGPKPD : EBPKBHDNPAA
{
	private Transform HOODHEPCCMM;

	private GFButton NFGNMPABMMI;

	private Text HEKKHOILICA;

	private Transform OHNGNGEKBBJ;

	private GFButton GKEKOPNILKH;

	private GFButton JGIIGCCJGMC;

	private Transform BKHAJADMFBI;

	private Transform ADPFDCANNLL;

	private Action<int> PMEDFLPAKNC;

	private int GBFDGLCHEBG;

	private FADFLBJMJCN NEEBPPIPBBP;

	public FADFLBJMJCN OEDJAIAEONJ => NEEBPPIPBBP;

	public void OHCIPMJEGKO(bool KGLHBNLBMMA)
	{
		if (BKHAJADMFBI.gameObject.activeSelf != KGLHBNLBMMA)
		{
			BKHAJADMFBI.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	private void FAGHHFMMNLH()
	{
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		NFGNMPABMMI = component.GMBACJEEACH<GFButton>("mBtn_ComTab1ItemV2");
		HEKKHOILICA = component.GMBACJEEACH<Text>("mText_Name");
		OHNGNGEKBBJ = component.GMBACJEEACH<Transform>("mTrans_Locked");
		GKEKOPNILKH = component.GMBACJEEACH<GFButton>("mBtn_Self");
		JGIIGCCJGMC = component.GMBACJEEACH<GFButton>("mBtn_Tab");
		BKHAJADMFBI = component.GMBACJEEACH<Transform>("mTrans_RedPoint");
		ADPFDCANNLL = component.GMBACJEEACH<Transform>("mTrans_Check");
		HEKKHOILICA.text = NEEBPPIPBBP.MOLMKCBPIAH;
		MHCKECCEIAH.DCCGIKDBLPO(NFGNMPABMMI).onClick = FAPMMFAGJFE;
	}

	public Transform PJAAFIACCHN()
	{
		return HOODHEPCCMM;
	}

	public int CMHGEDJMCAC()
	{
		return GBFDGLCHEBG;
	}

	public Selectable IEOCONCPBGK()
	{
		return NFGNMPABMMI;
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NFGNMPABMMI).onClick = null;
		NEEBPPIPBBP = null;
		UnityEngine.Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public void LNNKGPBOHMF(bool KGLHBNLBMMA)
	{
		if (ADPFDCANNLL.gameObject.activeSelf != KGLHBNLBMMA)
		{
			ADPFDCANNLL.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	public void CPLMKGKHOAA(bool KGLHBNLBMMA)
	{
		if (OHNGNGEKBBJ.gameObject.activeSelf != KGLHBNLBMMA)
		{
			OHNGNGEKBBJ.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	public void LIFGEAPPCNK(bool NGADOECMJMP)
	{
		NFGNMPABMMI.interactable = NGADOECMJMP;
	}

	public void FDCCAGAIPBJ(bool GFDABLKFBKG)
	{
		LIFGEAPPCNK(!GFDABLKFBKG);
	}

	public AGOFPLGPKPD(Transform IIHMKDNGOAA, FADFLBJMJCN DMLAAAJAFLL)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		NEEBPPIPBBP = DMLAAAJAFLL;
		PMEDFLPAKNC = DMLAAAJAFLL.BPNKIHNBAED;
		GBFDGLCHEBG = DMLAAAJAFLL.JGHOMMNALCB;
		FAGHHFMMNLH();
	}

	private void FAPMMFAGJFE(GameObject BPHHALPPCME)
	{
		PMEDFLPAKNC?.Invoke(GBFDGLCHEBG);
	}
}
