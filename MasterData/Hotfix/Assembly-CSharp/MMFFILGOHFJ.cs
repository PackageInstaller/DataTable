using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMFFILGOHFJ : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private GameObject BAOHHJPDPNJ;

	private string OAHEFEAIDGI = string.Empty;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private Button CLGCPGOHAND;

	private RectTransform BEGAAGOCPOH;

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	private void IIJICHDKHPG(GameObject PJIBLJBPEAO)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and F4
		if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0002: Stack underflow*/ * 6))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/) >= 2.6461957E-09f)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6f;
		/*Error near IL_001a: Unknown opcode: 0xA8*/;
	}

	public void MHEEICBDOEE()
	{
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
		if (BAOHHJPDPNJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BAOHHJPDPNJ);
			BAOHHJPDPNJ = null;
			OAHEFEAIDGI = string.Empty;
		}
	}

	private void JIPEOGLNGFO()
	{
		FGIAAONABDG dataById = LKPKEOCIFAI.BGAFMBLCDIH.GetDataById(FNGJOOCFPDL, ignoreEmpty: true);
		if (dataById != null)
		{
			Transform transform = IIOABMACGMK.transform.Find("Root/GrpBg");
			if (!(transform != null) || string.IsNullOrEmpty(dataById.FDNJIPNIMCM))
			{
				return;
			}
			string text = $"Activity/RecentAcEnter/{dataById.FDNJIPNIMCM}.prefab";
			if (OAHEFEAIDGI == text)
			{
				return;
			}
			if (BAOHHJPDPNJ != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BAOHHJPDPNJ);
				BAOHHJPDPNJ = null;
				OAHEFEAIDGI = string.Empty;
			}
			BAOHHJPDPNJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(text);
			if (BAOHHJPDPNJ != null)
			{
				BAOHHJPDPNJ.transform.SetParent(transform);
				BAOHHJPDPNJ.transform.localPosition = Vector3.zero;
				BAOHHJPDPNJ.transform.localScale = Vector3.one;
				BAOHHJPDPNJ.transform.localRotation = Quaternion.identity;
				RectTransform component = BAOHHJPDPNJ.GetComponent<RectTransform>();
				if (component != null)
				{
					component.sizeDelta = Vector2.zero;
				}
				OAHEFEAIDGI = text;
			}
		}
		else if (BAOHHJPDPNJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BAOHHJPDPNJ);
			BAOHHJPDPNJ = null;
			OAHEFEAIDGI = string.Empty;
		}
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (HFGHFMJGDEH != null)
		{
			HFGHFMJGDEH.transform.localPosition = Vector3.zero;
		}
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PPLLHILLAJP();
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC))
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(dataById.BIHHIMKLKGC));
			}
		}
	}

	public MMFFILGOHFJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		BEGAAGOCPOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDetail");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OKCIDFPCPOB()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array != null)
		{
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
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		FFOIIHJFIBC();
		OKCIDFPCPOB();
		JIPEOGLNGFO();
		if (BEGAAGOCPOH != null)
		{
			HNPDKPBBNJF.FPNPPHIPMGF(BEGAAGOCPOH, !MFOJJCADFLK.FNGCCMMKDEK(dataById.ENJJKNKAPML.EFBNCCHMFCE));
			MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = IIJICHDKHPG;
		}
		HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, !MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC));
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}
}
