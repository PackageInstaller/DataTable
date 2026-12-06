using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJEFIGAIOPB : LAFHHMMEIFI
{
	private GameObject PGEDIBINFDB;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Image JFNCFPMGOMF;

	private Animator IIELBLPBLKC;

	private Button CLGCPGOHAND;

	private Button MFOACPGPPMN;

	private Text JLANDIPLNBF;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ALCCIMHJKAJ;

	private RectTransform BIADDINIJDP;

	private Text PCDAIGGMDHP;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void ALCICBNCEED(GameObject ILBHDFODPJI)
	{
		EEMGOEADEHD eEMGOEADEHD = new EEMGOEADEHD
		{
			HADLJHNHFNC = FNGJOOCFPDL,
			ONICPOLHFEP = DFENLGALDEA,
			INGKKACELNO = NILKLGIPNMI
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrChallengeMainBPanel, eEMGOEADEHD);
	}

	private void JMIMJLGFKGJ()
	{
		if (PGEDIBINFDB == null)
		{
			PGEDIBINFDB = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject;
		}
		PGEDIBINFDB.SetActive(Singleton<JEFAJDDPMFO>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JMIMJLGFKGJ();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		JFNCFPMGOMF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_KVBg");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALCCIMHJKAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelContent");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		MONHCAFLHEC();
		JMIMJLGFKGJ();
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = ALCICBNCEED;
	}

	private void MONHCAFLHEC()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		for (int i = 0; i < array.Length; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < JHDGFPINPLC.Count)
			{
				mJHJCPICCOD = JHDGFPINPLC.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI(array[i], 0, 0L);
			mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		for (int j = array.Length; j < JHDGFPINPLC.Count; j++)
		{
			JHDGFPINPLC.get_Item(j).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < JHDGFPINPLC.Count; i++)
		{
			JHDGFPINPLC.get_Item(i).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = null;
	}

	public DJEFIGAIOPB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
