using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJNMLNCAEKK : LAFHHMMEIFI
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

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		FFOIIHJFIBC();
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		MFOACPGPPMN.KJKHOEOBEPE(JLDANEKNAAH: true);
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
		Singleton<MDHHALCJLON>.Instance.IIGDMHNMBNP(FNGJOOCFPDL);
		OCICJHHLMIN(null);
		Singleton<MessageSystemEx>.Instance.AddListener(42050u, OCICJHHLMIN);
		Singleton<MessageSystemEx>.Instance.AddListener(42045u, OCICJHHLMIN);
	}

	private void NFAMDIMLLCC(GameObject BPNAMLNEDMJ)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<MDHHALCJLON>.Instance.IACAFPFHHCJ(FNGJOOCFPDL);
		string platformUrl = ClientConfig.GetPlatformUrl("commander_can_fly_web_url");
		if (platformUrl == null)
		{
			LoggerHelper.Info("commander_can_fly_web_url H5的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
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

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
	}

	public KJNMLNCAEKK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ScrollListChild component = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").GetComponent<ScrollListChild>();
		if (component != null && component.transform.childCount == 0)
		{
			component.JBJILGPFMHJ();
		}
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
	}

	private void OCICJHHLMIN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool jLDANEKNAAH = Singleton<MDHHALCJLON>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0;
		MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42050u, OCICJHHLMIN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42045u, OCICJHHLMIN);
	}
}
