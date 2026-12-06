using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIOPEBOFDBC : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private Dictionary<uint, GameObject> FEFBGNBGFHF = new Dictionary<uint, GameObject>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private GFButton MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		HPEKGOLDKMC();
	}

	private void JOAAALMNCKA(GameObject PJIBLJBPEAO)
	{
		NJKEDFPFDIH.CBGJEAMDAKB();
		Singleton<GDBHHGIPIMC>.Instance.AIGAGFFKNFP(FNGJOOCFPDL);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(Singleton<GDBHHGIPIMC>.Instance.JCMFDADMGFG());
	}

	private void HPEKGOLDKMC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = JOAAALMNCKA;
		LPMLGGLNLLO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, !MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LPMLGGLNLLO()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		int num = array?.Length ?? 0;
		HFGHFMJGDEH.KJKHOEOBEPE(num > 0);
		for (int i = 0; i < num; i++)
		{
			if (i >= JHDGFPINPLC.Count)
			{
				JHDGFPINPLC.Add(new MJHJCPICCOD(HFGHFMJGDEH.transform, OCGOGGDCOFE: true));
			}
			JHDGFPINPLC.get_Item(i).GIPDDBFAEND(HOMJKCMHFCE.OMFPOKKFHHO(array[i]));
		}
	}

	public NIOPEBOFDBC(Transform IIHMKDNGOAA)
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public override void FALCDMCOLAO()
	{
		foreach (KeyValuePair<uint, GameObject> item in FEFBGNBGFHF)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		foreach (MJHJCPICCOD item2 in JHDGFPINPLC)
		{
			item2.MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		base.FALCDMCOLAO();
	}
}
