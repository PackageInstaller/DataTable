using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBNECFCFNOB : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		OCICJHHLMIN(null);
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42050u, OCICJHHLMIN);
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		string platformUrl = ClientConfig.GetPlatformUrl("wmxn_dgg_web_url");
		if (platformUrl == null)
		{
			LoggerHelper.Info("周年回顾的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singleton<MDHHALCJLON>.Instance.MALBFOGMGEN());
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void OCICJHHLMIN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool jLDANEKNAAH = Singleton<MDHHALCJLON>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0;
		MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH);
	}

	public LBNECFCFNOB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(42050u, OCICJHHLMIN);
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

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		FFOIIHJFIBC();
		LIHHJCPLELN();
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
	}
}
