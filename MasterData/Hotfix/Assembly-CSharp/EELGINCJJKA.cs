using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EELGINCJJKA : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Text EANMNJCIKNF;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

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

	[CompilerGenerated]
	private void GPPCFGEOPPG(GameObject BPHHALPPCME)
	{
		IHLOHLNFGJO.HBOJNJBHOCC lCHDHKPOFMB = new IHLOHLNFGJO.HBOJNJBHOCC(DFENLGALDEA);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivitySevenQuestPanel, lCHDHKPOFMB);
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

	public EELGINCJJKA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	[CompilerGenerated]
	private void EECMOFLBBBE(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject.KLCJCELOAKB(Singleton<JGFHCLCHJPI>.Instance.MAIFJPCNBGP() != 0);
		}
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
			IHLOHLNFGJO.HBOJNJBHOCC lCHDHKPOFMB = new IHLOHLNFGJO.HBOJNJBHOCC(DFENLGALDEA);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivitySevenQuestPanel, lCHDHKPOFMB);
		};
		Singleton<JGFHCLCHJPI>.Instance.IFAAEIKJDBG(FNGJOOCFPDL, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject.KLCJCELOAKB(Singleton<JGFHCLCHJPI>.Instance.MAIFJPCNBGP() != 0);
			}
		});
	}
}
