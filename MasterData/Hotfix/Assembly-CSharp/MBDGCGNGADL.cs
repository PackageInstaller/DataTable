using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MBDGCGNGADL : LAFHHMMEIFI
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

	private void ONBGOANEBAC()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		FFOIIHJFIBC();
		LIHHJCPLELN();
	}

	private void BMHGNAFGLNM(GameObject PJIBLJBPEAO)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JJCPCAMCGPJ.BJHIGAPDGBP);
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(260220), dataById.ENJJKNKAPML.EFBNCCHMFCE);
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			EEMGOEADEHD eEMGOEADEHD = new EEMGOEADEHD
			{
				HADLJHNHFNC = FNGJOOCFPDL,
				ONICPOLHFEP = DFENLGALDEA,
				INGKKACELNO = NILKLGIPNMI
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrChallengeMainPanel, eEMGOEADEHD);
		}
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		HFGHFMJGDEH.transform.localPosition = Vector3.zero;
	}

	private void LIHHJCPLELN()
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL).DCKHJEPAPOG))
		{
			uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
			for (int i = 0; i < array.Length; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
				mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
		}
	}

	private void NBDBBIJBEHB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
	}

	public MBDGCGNGADL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
	}

	private void JMIMJLGFKGJ()
	{
		if (PGEDIBINFDB == null)
		{
			PGEDIBINFDB = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject;
			PGEDIBINFDB.GetComponent<ScrollListChild>().GHHMGPGKEBD();
		}
		PGEDIBINFDB.SetActive(Singleton<JEFAJDDPMFO>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		LKPKEOCIFAI.NILAKOEJPDC.GetDataById(FNGJOOCFPDL, ignoreEmpty: true);
		ONBGOANEBAC();
		NBDBBIJBEHB();
		JMIMJLGFKGJ();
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

	public void MHEEICBDOEE()
	{
	}
}
