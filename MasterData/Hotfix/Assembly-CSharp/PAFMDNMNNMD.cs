using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAFMDNMNNMD : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild FAALMOIFKAC;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, !MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC));
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		UIRedPointWatcher.FNHOIPPPNIL(MFOACPGPPMN.GetComponent<LuaBindingNew>().JOKJKBCBJAG("mTran_RedPoint") as RectTransform, "Main/Activity/FlipCard");
		HOEONJGOGON();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void HOEONJGOGON()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < JHDGFPINPLC.Count)
			{
				mJHJCPICCOD = JHDGFPINPLC.get_Item(i);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ());
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
			mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
		}
		for (int j = array.Length; j < JHDGFPINPLC.Count; j++)
		{
			JHDGFPINPLC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC))
			{
				uint num = uint.Parse(dataById.BIHHIMKLKGC);
				ANHGHCNDEMC.IPHFIIPCJCF = ANHGHCNDEMC.OPHKJCCLEPD.OperationActivity;
				ANHGHCNDEMC.IMEHFOJFKKB.KHKBLAPHDOF(FNGJOOCFPDL, num);
				DLBJPDDKJOM lCHDHKPOFMB = new DLBJPDDKJOM(FNGJOOCFPDL, num);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICardFlipEnterPanel, lCHDHKPOFMB);
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public PAFMDNMNNMD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
