using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPCPODCBMBL : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Text EANMNJCIKNF;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		foreach (MJHJCPICCOD item in JHDGFPINPLC)
		{
			item.MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		foreach (uint iHCHOJFOAAJ in array)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			FCOEJOLLIHD.LMADPDHOJNM lCHDHKPOFMB = new FCOEJOLLIHD.LMADPDHOJNM(FNGJOOCFPDL, DFENLGALDEA);
			switch (FNGJOOCFPDL)
			{
			case 60301u:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityFreeSkinPanel, lCHDHKPOFMB);
				break;
			case 60802u:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGiftFayeQuestPanel, lCHDHKPOFMB);
				break;
			default:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrGivePanel, lCHDHKPOFMB);
				break;
			}
		};
		Singleton<MMDKDKCBNDC>.Instance.GGDHHMDEAAP(FNGJOOCFPDL, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject.KLCJCELOAKB(Singleton<MMDKDKCBNDC>.Instance.MAIFJPCNBGP() != 0);
			}
		});
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void EECMOFLBBBE(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject.KLCJCELOAKB(Singleton<MMDKDKCBNDC>.Instance.MAIFJPCNBGP() != 0);
		}
	}

	[CompilerGenerated]
	private void GPPCFGEOPPG(GameObject BPHHALPPCME)
	{
		FCOEJOLLIHD.LMADPDHOJNM lCHDHKPOFMB = new FCOEJOLLIHD.LMADPDHOJNM(FNGJOOCFPDL, DFENLGALDEA);
		switch (FNGJOOCFPDL)
		{
		case 60301u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityFreeSkinPanel, lCHDHKPOFMB);
			break;
		case 60802u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGiftFayeQuestPanel, lCHDHKPOFMB);
			break;
		default:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrGivePanel, lCHDHKPOFMB);
			break;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void MHEEICBDOEE()
	{
	}

	public PPCPODCBMBL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
