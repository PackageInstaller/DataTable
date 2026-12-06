using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ELBANEMMBKH
{
	[CompilerGenerated]
	private sealed class LEGIINAILBF
	{
		public ELBANEMMBKH _003C_003E4__this;

		public JAGEOLPKACM data;

		public LEGIINAILBF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void PDBCHIGAAGO(GameObject go)
		{
			_003C_003E4__this.EOMCDHBNGEH(data.EMGFEMFJGCG);
		}
	}

	[CompilerGenerated]
	private sealed class AGEPGBIGHPI
	{
		public int audioId;

		public AGEPGBIGHPI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IONALCKIEOG(GameObject go)
		{
			CGBMGEDJEOK.NKKGDLBIJJL(audioId);
		}
	}

	protected JAGEOLPKACM DMLAAAJAFLL;

	protected AVG3DEngine KABEFJGNOMD;

	protected Tween NPCHHNHDMCO;

	public RectTransform IKIPGIIPCHE;

	public RectTransform DNCPKPGEFGN;

	protected Button IGFOELMFLOP;

	protected Animator DLNKIOPGOIB;

	protected bool AMGCFDCLCIN;

	public AVG3DTextMeshProNovelText LPACDLGFNLH;

	public AVG3DTextMeshProNovelText ALHGLBNOJOA;

	private TMP_Text HHKHMBHECCI;

	private AVG3DUguiListView HBNJPCPBLKJ;

	private float MFDOOCGEHMM = 0.5f;

	private float PDOKHIIBNJL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IDELPIJMEEI;

	private GFButton FIMGLKGAPBB;

	private RectTransform PMDODLIHCME;

	private RectTransform BDPPCNAAPOA;

	private Animator NPIABCGPOOM;

	private RectTransform MIIFPHDAELG;

	private TextMeshProUGUI DJNBMAOHKBN;

	private TextMeshProUGUI FKCONAFFFJM;

	private AVG3DTextMeshProNovelText COFIDIMJLHP;

	private AVG3DTextMeshProNovelText LNOJMKPLJFM;

	public JAGEOLPKACM MDOEPDEILIN => DMLAAAJAFLL;

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		FIMGLKGAPBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sound");
		PMDODLIHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
		BDPPCNAAPOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSound");
		NPIABCGPOOM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Sound");
		MIIFPHDAELG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NameMask");
		DJNBMAOHKBN = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text_Name");
		FKCONAFFFJM = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text_Content");
		COFIDIMJLHP = EBPOFLJGDIC.GMBACJEEACH<AVG3DTextMeshProNovelText>("mAVG3DTextMeshProNovelText_Text_Name");
		LNOJMKPLJFM = EBPOFLJGDIC.GMBACJEEACH<AVG3DTextMeshProNovelText>("mAVG3DTextMeshProNovelText_Text_Content");
	}

	protected void JGPKGFJOCFE()
	{
		HHKHMBHECCI.text = " ";
		NPCHHNHDMCO = HHKHMBHECCI.DOText(DMLAAAJAFLL.ODABMLGKIBL, 2.5f).SetLoops(-1).SetEase(Ease.Linear)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	public void KHAECMJLOBC()
	{
		if (!AMGCFDCLCIN)
		{
			return;
		}
		if (Time.deltaTime + PDOKHIIBNJL >= MFDOOCGEHMM)
		{
			if (!CriWareAudioController.JGFCMPIDEGA())
			{
				KPCIBNFPOPH();
			}
		}
		else
		{
			PDOKHIIBNJL += Time.deltaTime;
		}
	}

	public void MHEEICBDOEE()
	{
		if (AMGCFDCLCIN)
		{
			KPCIBNFPOPH();
		}
		if (NPCHHNHDMCO != null)
		{
			NPCHHNHDMCO.Kill();
			NPCHHNHDMCO = null;
		}
		if (null != IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(NPMNHFOAPPF COFCCAJDLIP)
	{
		AGEPGBIGHPI CS_0024_003C_003E8__locals2 = new AGEPGBIGHPI();
		if (COFCCAJDLIP != null)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(COFCCAJDLIP.KOPEKKOAHAD);
			if (dataById != null)
			{
				ALHGLBNOJOA.MEGBENKDIPG(JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM));
				ALHGLBNOJOA.JGHIKIBDKHL();
			}
			LPACDLGFNLH.MEGBENKDIPG(JPKBLHJDOAI.MEKONCAOKFG(COFCCAJDLIP.OHMPBKJHAEB));
			LPACDLGFNLH.JGHIKIBDKHL();
			PMDODLIHCME.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals2.audioId = (int)COFCCAJDLIP.FCKECCJMLBP;
			MHCKECCEIAH.DCCGIKDBLPO(IGFOELMFLOP).onClick = (GameObject go) =>
			{
				CGBMGEDJEOK.NKKGDLBIJJL(CS_0024_003C_003E8__locals2.audioId);
			};
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ);
		if (!ECACABAAFDJ && NPCHHNHDMCO != null)
		{
			NPCHHNHDMCO.Kill();
			NPCHHNHDMCO = null;
		}
	}

	public void LPGHBBNLIFA(AVG3DEngine KABEFJGNOMD, JAGEOLPKACM DMLAAAJAFLL, AVG3DUguiListView HBNJPCPBLKJ)
	{
		LEGIINAILBF CS_0024_003C_003E8__locals13 = new LEGIINAILBF();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.data = DMLAAAJAFLL;
		this.HBNJPCPBLKJ = HBNJPCPBLKJ;
		this.KABEFJGNOMD = KABEFJGNOMD;
		this.DMLAAAJAFLL = CS_0024_003C_003E8__locals13.data;
		LPACDLGFNLH.MEGBENKDIPG(CS_0024_003C_003E8__locals13.data.ODABMLGKIBL);
		LPACDLGFNLH.JGHIKIBDKHL();
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			ALHGLBNOJOA.MEGBENKDIPG(CS_0024_003C_003E8__locals13.data.EIDKEHBHDLE.Replace("{}", Singleton<AccountNetCmdHandler>.Instance.GetName()));
		}
		else
		{
			ALHGLBNOJOA.MEGBENKDIPG(CS_0024_003C_003E8__locals13.data.EIDKEHBHDLE.Replace("{}", LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE));
		}
		DNCPKPGEFGN.gameObject.SetActive(CS_0024_003C_003E8__locals13.data.EIDKEHBHDLE.Equals(EGEKMMDHLGO.BHOLBPINDDN));
		ALHGLBNOJOA.gameObject.SetActive(!CS_0024_003C_003E8__locals13.data.EIDKEHBHDLE.Equals(EGEKMMDHLGO.BHOLBPINDDN));
		if (CS_0024_003C_003E8__locals13.data.CFIJIPDBBDK)
		{
			IKIPGIIPCHE.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMDODLIHCME.KJKHOEOBEPE(JLDANEKNAAH: true);
			IGFOELMFLOP.interactable = false;
		}
		else
		{
			PMDODLIHCME.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (CS_0024_003C_003E8__locals13.data.INALPFALKJN <= 0)
			{
				IKIPGIIPCHE.KJKHOEOBEPE(JLDANEKNAAH: false);
				IGFOELMFLOP.interactable = false;
			}
			else
			{
				DLNKIOPGOIB.ResetTrigger("Play");
				DLNKIOPGOIB.enabled = false;
				MHCKECCEIAH.DCCGIKDBLPO(IGFOELMFLOP).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.EOMCDHBNGEH(CS_0024_003C_003E8__locals13.data.EMGFEMFJGCG);
				};
			}
		}
		if (CS_0024_003C_003E8__locals13.data.ANLEPONDEMF)
		{
			JGPKGFJOCFE();
		}
		if (KABEFJGNOMD.IBLHFEPPAHI != null && KABEFJGNOMD.IBLHFEPPAHI.MetaData != null)
		{
			IKIPGIIPCHE.KJKHOEOBEPE(KABEFJGNOMD.IBLHFEPPAHI.MetaData.LOPKFJDJIAM);
		}
	}

	public ELBANEMMBKH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IKIPGIIPCHE = BDPPCNAAPOA;
		DNCPKPGEFGN = MIIFPHDAELG;
		IGFOELMFLOP = FIMGLKGAPBB;
		DLNKIOPGOIB = NPIABCGPOOM;
		LPACDLGFNLH = LNOJMKPLJFM;
		HHKHMBHECCI = LPACDLGFNLH.HHKHMBHECCI;
		ALHGLBNOJOA = COFIDIMJLHP;
	}

	protected void BDMJNEDNEBM(string JLJHBKBMGJD)
	{
		KABEFJGNOMD.EEIOAOJHJIA.LMDKMHLOAPB(JLJHBKBMGJD, null);
	}

	public void KPCIBNFPOPH()
	{
		AMGCFDCLCIN = false;
		DLNKIOPGOIB.enabled = true;
		DLNKIOPGOIB.SetBool("Play", value: false);
		if (DMLAAAJAFLL != null && DMLAAAJAFLL.EMGFEMFJGCG != "")
		{
			KABEFJGNOMD.EEIOAOJHJIA.OCNJLECMIPN(DMLAAAJAFLL.EMGFEMFJGCG, null);
		}
	}

	protected void EOMCDHBNGEH(string JLJHBKBMGJD)
	{
		if (string.IsNullOrEmpty(JLJHBKBMGJD))
		{
			return;
		}
		foreach (ELBANEMMBKH item in HBNJPCPBLKJ.OLDCFFCHHMK)
		{
			item.KPCIBNFPOPH();
		}
		AMGCFDCLCIN = true;
		DLNKIOPGOIB.enabled = true;
		DLNKIOPGOIB.SetBool("Play", value: true);
		BDMJNEDNEBM(JLJHBKBMGJD);
	}
}
