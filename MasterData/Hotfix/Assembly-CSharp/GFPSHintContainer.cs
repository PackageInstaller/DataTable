using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFPSHintContainer : UICommonContainer
{
	[NonSerialized]
	private NLANONOBGJO AICGEPHBLME;

	[NonSerialized]
	[JDIMOFDFJIA]
	public HIDInputBindMainPage mainPage;

	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputBindMainPage GDNGJGIJFAO;

	[NonSerialized]
	[JDIMOFDFJIA]
	public HIDInputBindPageBase page;

	private CFGPNIGDMFP KPJLAIDMCCE;

	[NonSerialized]
	[JDIMOFDFJIA]
	public GFPSSyncRoot syncRoot;

	private RectTransform FLOKCMFCIPF;

	[SerializeField]
	private bool onAwakeInit = true;

	[SerializeField]
	private int hintId;

	private int AHIMGPHOLEH;

	private Action PAOPGDHKLCP;

	private const string ELNJMOFJBIL = "Ani_Btn_PS_CanvsaGroup";

	private Button ILBHDFODPJI;

	private Image HJANMMINPGN;

	private Image FJBOHEJINPL;

	private Transform BPBEBOPMMGK;

	private Text BBLLPDPGICL;

	private TextMeshProUGUI FJKBNKJBNMD;

	[CompilerGenerated]
	private bool DAAMBNGHJCO__BackingField;

	public bool enableSoundController;

	public int soundID;

	public int toggleOnID;

	public int toggleOffID;

	public int pressID;

	public int eventClickID;

	public bool IgnoreAttachBind;

	[NonSerialized]
	private float NLCFBDJKIIB;

	[NonSerialized]
	private int DOOEDAJPFGP;

	[SerializeField]
	private PPMBNIEFEDN psHint;

	[NonSerialized]
	private Animator JODIKCJCEIP;

	[NonSerialized]
	private bool IMKHGCLFLPL;

	private bool EHOIDAJHBMG = true;

	public NLANONOBGJO PNHHGCJHKOE => AICGEPHBLME;

	private HIDInputActionBinding HMGLLIECKNC
	{
		get
		{
			if (KPJLAIDMCCE == null)
			{
				return null;
			}
			return KPJLAIDMCCE.GMINPLCJMIP();
		}
	}

	public int FIODGLHJMLJ => AHIMGPHOLEH;

	public int LOLLAHGMDOL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF2*/;
		}
	}

	private int DIMMCCCGNIA
	{
		get
		{
			if (AHIMGPHOLEH == 0)
			{
				return hintId;
			}
			return AHIMGPHOLEH;
		}
	}

	public bool GHLGOHAFBLD
	{
		[CompilerGenerated]
		get
		{
			return DAAMBNGHJCO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DAAMBNGHJCO__BackingField = value;
		}
	}

	private bool EJOACKGPDFH
	{
		get
		{
			if (IgnoreAttachBind)
			{
				return true;
			}
			if (KPJLAIDMCCE == null)
			{
				return false;
			}
			return KPJLAIDMCCE.GMINPLCJMIP()?.BindVisible ?? false;
		}
	}

	public PPMBNIEFEDN PGJJGGDDLEI => psHint;

	public bool NGADOECMJMP
	{
		get
		{
			return EHOIDAJHBMG;
		}
		set
		{
			if (value != EHOIDAJHBMG)
			{
				EHOIDAJHBMG = value;
				if (ILBHDFODPJI != null)
				{
					ILBHDFODPJI.interactable = EHOIDAJHBMG;
				}
			}
		}
	}

	public int MOMEFAKPFBL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF2*/;
		}
	}

	public new GameObject HFMJBAMEBMN
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldloc 0 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool FCBNHDKJMLK => EJOACKGPDFH;

	public bool GHBBPPICJHA
	{
		get
		{
			if (syncRoot != null)
			{
				if (IgnoreAttachBind)
				{
					if (FCBNHDKJMLK && syncRoot.gameObject.activeInHierarchy)
					{
						if (PNHHGCJHKOE != NLANONOBGJO.None)
						{
							return PNHHGCJHKOE == NLANONOBGJO.BindVisible;
						}
						return true;
					}
					return false;
				}
				if (FCBNHDKJMLK && syncRoot.gameObject.activeInHierarchy)
				{
					return PNHHGCJHKOE == NLANONOBGJO.None;
				}
				return false;
			}
			if (IgnoreAttachBind)
			{
				if (FCBNHDKJMLK)
				{
					if (PNHHGCJHKOE != NLANONOBGJO.None)
					{
						return PNHHGCJHKOE == NLANONOBGJO.BindVisible;
					}
					return true;
				}
				return false;
			}
			if (FCBNHDKJMLK)
			{
				return PNHHGCJHKOE == NLANONOBGJO.None;
			}
			return false;
		}
	}

	public bool OACDJAAPLHL
	{
		get
		{
			HIDInputActionBinding hIDInputActionBinding = HMGLLIECKNC;
			if (hIDInputActionBinding != null)
			{
				object bindRoot = hIDInputActionBinding.BindRoot;
				if (bindRoot is HIDInputBindPage hIDInputBindPage && hIDInputBindPage.RootPage != null)
				{
					if (hIDInputBindPage.RootPage.Status == MPHHOBGBBKB.Hooked)
					{
						return hIDInputBindPage.RootPage.GetEnableInput;
					}
					return false;
				}
				if (bindRoot is HIDInputBindMainPage hIDInputBindMainPage)
				{
					if (hIDInputBindMainPage.Status == MPHHOBGBBKB.Hooked)
					{
						return hIDInputBindMainPage.GetEnableInput;
					}
					return false;
				}
			}
			if (mainPage != null)
			{
				if (mainPage.Status == MPHHOBGBBKB.Hooked)
				{
					return mainPage.GetEnableInput;
				}
				return false;
			}
			return true;
		}
	}

	public RectTransform LCJPNLCNHMO => FLOKCMFCIPF;

	public void FODDKIJLOPH(NLANONOBGJO FMBDBEHMFPK, bool GAJGHGNPENJ = true)
	{
		AICGEPHBLME &= ~FMBDBEHMFPK;
		if (GAJGHGNPENJ)
		{
			HNPDKPBBNJF.BACMOOGONIK(this, EJOACKGPDFH);
		}
	}

	public void DMHCGNACDFI(string MLIFPOFBLAD, bool HOGGEDBAGDI = false)
	{
		if (HOGGEDBAGDI)
		{
			CBIPLGMGOHJ();
		}
		if ((BBLLPDPGICL == null && FJKBNKJBNMD == null) || LKPKEOCIFAI.GJBEGBIIAGH == null)
		{
			return;
		}
		if (BBLLPDPGICL != null)
		{
			BBLLPDPGICL.text = "";
		}
		if (FJKBNKJBNMD != null)
		{
			FJKBNKJBNMD.text = "";
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(MLIFPOFBLAD))
		{
			LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(DIMMCCCGNIA, ignoreEmpty: true);
			if ((bool)BBLLPDPGICL && dataById != null)
			{
				BBLLPDPGICL.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
			}
			if ((bool)FJKBNKJBNMD && dataById != null)
			{
				FJKBNKJBNMD.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
			}
		}
		else
		{
			if ((bool)BBLLPDPGICL)
			{
				BBLLPDPGICL.text = MLIFPOFBLAD;
			}
			if ((bool)FJKBNKJBNMD)
			{
				FJKBNKJBNMD.text = MLIFPOFBLAD;
			}
		}
	}

	private void HEJCAHKCBBE()
	{
		if (!(mainPage == null))
		{
			return;
		}
		page = GetComponentInParent<HIDInputBindPageBase>();
		if (!(page != null))
		{
			return;
		}
		if (page.IsSubPage)
		{
			mainPage = (page as HIDInputBindPage).RootPage;
			if (mainPage != null && page.gameObject == mainPage.gameObject)
			{
				page = mainPage;
			}
		}
		else if (page.IsRootPage)
		{
			mainPage = page as HIDInputBindMainPage;
		}
	}

	public void JNBOIMDIEJO(HIDInputBindMainPage EOJFGNOCFFG)
	{
		if (!(GDNGJGIJFAO == EOJFGNOCFFG))
		{
			if (GDNGJGIJFAO != null)
			{
				GDNGJGIJFAO.PEECEFBECNI(psHint, this);
			}
			GDNGJGIJFAO = EOJFGNOCFFG;
			GDNGJGIJFAO?.MGDLDJGOMJM(psHint, this);
		}
	}

	public bool OMJKEBNEKAA()
	{
		return gameObject.activeSelf;
	}

	public void AFDKCFEGPHO()
	{
		if (!IgnoreAttachBind)
		{
			bool flag = false;
			if (KPJLAIDMCCE != null && KPJLAIDMCCE.PLOJGEPEHHL > 0)
			{
				flag = KPJLAIDMCCE.GMINPLCJMIP() != null;
			}
			if (flag)
			{
				FODDKIJLOPH(NLANONOBGJO.BindVisible);
			}
			else
			{
				EJCDAKPPOKM(NLANONOBGJO.BindVisible);
			}
		}
		else
		{
			FODDKIJLOPH(NLANONOBGJO.BindVisible);
		}
		JHDOMOALBDG();
		CKBDCJHBDOP();
	}

	public void CKBDCJHBDOP()
	{
		_ = LCJPNLCNHMO == null;
	}

	protected override void OnDisable()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			base.OnDisable();
			DOOEDAJPFGP = Time.frameCount - 1;
			NLCFBDJKIIB = Time.time;
		}
	}

	public void BOJHPNFPCHH(Action EKKHGACDHMG)
	{
		PAOPGDHKLCP = EKKHGACDHMG;
	}

	private void OnDestroy()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			if (mainPage != null)
			{
				mainPage.PEECEFBECNI(psHint, this);
			}
			if (KPJLAIDMCCE != null)
			{
				EAHFCLCHNPL.MGBABOEPEIH(KPJLAIDMCCE);
				KPJLAIDMCCE = null;
			}
		}
	}

	public Button CBIPLGMGOHJ()
	{
		if (GHLGOHAFBLD)
		{
			return ILBHDFODPJI;
		}
		if (prefab == null)
		{
			return null;
		}
		LKIABHJKILA();
		KNACCEJCOMG = UnityEngine.Object.Instantiate(prefab, base.transform);
		KNACCEJCOMG.JMHGAPHAOEO(ECACABAAFDJ: true);
		KNACCEJCOMG.name = "Indicator_Content";
		JODIKCJCEIP = KNACCEJCOMG.GetComponent<Animator>();
		UITemplate component = KNACCEJCOMG.GetComponent<UITemplate>();
		if ((bool)component)
		{
			if (component.Texts.Length != 0 && (bool)component.Texts[0])
			{
				BBLLPDPGICL = component.Texts[0];
			}
			if (LKPKEOCIFAI.GJBEGBIIAGH != null)
			{
				LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(DIMMCCCGNIA, ignoreEmpty: true);
				if ((bool)BBLLPDPGICL)
				{
					BBLLPDPGICL.text = "";
				}
				if (component.Texts.Length != 0 && dataById != null && (bool)BBLLPDPGICL)
				{
					BBLLPDPGICL.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
		}
		UITemplateTextMeshPro component2 = KNACCEJCOMG.GetComponent<UITemplateTextMeshPro>();
		if ((bool)component2)
		{
			if (component2.Texts.Length != 0 && (bool)component2.Texts[0])
			{
				BBLLPDPGICL = component2.Texts[0];
			}
			if (component2.Tmps.Length != 0 && (bool)component2.Tmps[0])
			{
				FJKBNKJBNMD = component2.Tmps[0];
			}
			if (LKPKEOCIFAI.GJBEGBIIAGH != null)
			{
				LJKAONNAMOB dataById2 = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(DIMMCCCGNIA, ignoreEmpty: true);
				if (BBLLPDPGICL != null)
				{
					BBLLPDPGICL.text = "";
				}
				if (FJKBNKJBNMD != null)
				{
					FJKBNKJBNMD.text = "";
				}
				if (component2.Texts.Length != 0 && dataById2 != null && (bool)BBLLPDPGICL)
				{
					BBLLPDPGICL.text = dataById2.NHIJNFCHPLL.EFBNCCHMFCE;
				}
				if (component2.Tmps.Length != 0 && dataById2 != null && (bool)FJKBNKJBNMD)
				{
					FJKBNKJBNMD.text = dataById2.NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
		}
		if (enableSoundController)
		{
			ButtonSoundController buttonSoundController = KNACCEJCOMG.GetComponent<ButtonSoundController>();
			if (buttonSoundController == null)
			{
				buttonSoundController = KNACCEJCOMG.AddComponent<ButtonSoundController>();
			}
			buttonSoundController.soundID = soundID;
			buttonSoundController.toggleOnID = toggleOnID;
			buttonSoundController.toggleOffID = toggleOffID;
			buttonSoundController.pressID = pressID;
			buttonSoundController.eventClickID = eventClickID;
		}
		GHLGOHAFBLD = true;
		if (KNACCEJCOMG.TryGetComponent<Button>(out ILBHDFODPJI))
		{
			ILBHDFODPJI.navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
			ILBHDFODPJI.interactable = EHOIDAJHBMG;
		}
		LuaBindingNew component3 = KNACCEJCOMG.GetComponent<LuaBindingNew>();
		if (component3 != null)
		{
			HJANMMINPGN = component3.GMBACJEEACH<Image>("mImg_Icon");
			BPBEBOPMMGK = component3.GMBACJEEACH<RectTransform>("mTrans_IconAdd");
			FJBOHEJINPL = component3.GMBACJEEACH<Image>("mImg_CoIcon");
		}
		if (HJANMMINPGN == null)
		{
			HJANMMINPGN = KNACCEJCOMG.GetComponentInChildren<Image>();
		}
		if (ILBHDFODPJI != null)
		{
			ILBHDFODPJI.onClick.RemoveAllListeners();
			ILBHDFODPJI.onClick.AddListener(() =>
			{
				PAOPGDHKLCP?.Invoke();
			});
		}
		Transform transform = KNACCEJCOMG.transform.Find("Trans_RedPoint");
		if (transform != null)
		{
			ScrollListChild component4 = transform.GetComponent<ScrollListChild>();
			if (component4 != null)
			{
				component4.JBJILGPFMHJ();
				FLOKCMFCIPF = component4.GetComponent<RectTransform>();
			}
		}
		return ILBHDFODPJI;
	}

	private void JHDOMOALBDG()
	{
		KMKLIDFPBDC();
		HNPDKPBBNJF.BACMOOGONIK(this, EJOACKGPDFH);
	}

	public void NJBIJFDCNMA()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			HEJCAHKCBBE();
			if (mainPage != null)
			{
				mainPage.MGDLDJGOMJM(psHint, this);
			}
		}
	}

	public void AKCIHJCMECL(PPMBNIEFEDN IELMFHBLJPM, bool KOIOGLNOFPH = false)
	{
		if (KOIOGLNOFPH)
		{
			psHint = IELMFHBLJPM;
		}
		else if (IELMFHBLJPM != PPMBNIEFEDN.None)
		{
			psHint = IELMFHBLJPM;
		}
	}

	protected override void OnEnable()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return;
		}
		base.OnEnable();
		HEJCAHKCBBE();
		FOBNEBDAICI();
		if (!(JODIKCJCEIP != null))
		{
			return;
		}
		if (Time.frameCount == DOOEDAJPFGP + 1 || Time.frameCount == DOOEDAJPFGP)
		{
			JODIKCJCEIP.Play("Ani_Btn_PS_CanvsaGroup", 1, 1f);
		}
		else if (Time.time - NLCFBDJKIIB < 0.35f)
		{
			if (JODIKCJCEIP != null)
			{
				JODIKCJCEIP.Play("Ani_Btn_PS_CanvsaGroup", 1, Time.time - NLCFBDJKIIB);
			}
		}
		else
		{
			JODIKCJCEIP.Play("Ani_Btn_PS_CanvsaGroup", 1, 0f);
		}
	}

	public void COMIPBEGHNH()
	{
		IMKHGCLFLPL = true;
	}

	private void LKIABHJKILA()
	{
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			if (child.name.Equals("Indicator_Content"))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(child.gameObject);
				}
			}
		}
	}

	public void EJCDAKPPOKM(NLANONOBGJO FMBDBEHMFPK, bool GAJGHGNPENJ = true)
	{
		AICGEPHBLME |= FMBDBEHMFPK;
		if (GAJGHGNPENJ)
		{
			HNPDKPBBNJF.BACMOOGONIK(this, EJOACKGPDFH);
		}
	}

	public void LMOMIDJJELJ(HIDInputActionBinding KKABIANALPL)
	{
		if (KPJLAIDMCCE == null)
		{
			KPJLAIDMCCE = EAHFCLCHNPL.CPHAJOBJLKL<CFGPNIGDMFP>(EAHFCLCHNPL.PDGBGJBODJB.HashSet_HIDInputActionBinding);
		}
		KPJLAIDMCCE.LDLOOKIHCMO(KKABIANALPL);
		AFDKCFEGPHO();
		JHDOMOALBDG();
		if (KKABIANALPL != null && KKABIANALPL.hintId != 0)
		{
			AHIMGPHOLEH = KKABIANALPL.hintId;
			if (LKPKEOCIFAI.GJBEGBIIAGH != null)
			{
				LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(DIMMCCCGNIA, ignoreEmpty: true);
				if ((bool)BBLLPDPGICL)
				{
					BBLLPDPGICL.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				}
				if ((bool)FJKBNKJBNMD)
				{
					FJKBNKJBNMD.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
		}
		else
		{
			AHIMGPHOLEH = hintId;
		}
		if (AHIMGPHOLEH == 0)
		{
			if (BBLLPDPGICL != null)
			{
				BBLLPDPGICL.text = "";
			}
			if (FJKBNKJBNMD != null)
			{
				FJKBNKJBNMD.text = "";
			}
		}
		if (KKABIANALPL != null && KKABIANALPL.BindRoot != null)
		{
			if (KKABIANALPL.BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				JNBOIMDIEJO(hIDInputBindPage.RootPage);
			}
			else if (KKABIANALPL.BindRoot is HIDInputBindMainPage eOJFGNOCFFG)
			{
				JNBOIMDIEJO(eOJFGNOCFFG);
			}
		}
		FOBNEBDAICI();
	}

	public void FMLKAINNBHO(HIDInputActionBinding KKABIANALPL)
	{
		if (KKABIANALPL == null || KPJLAIDMCCE == null)
		{
			return;
		}
		KPJLAIDMCCE.BPHECINOEEH(KKABIANALPL);
		if (OMJKEBNEKAA() && KPJLAIDMCCE.PLOJGEPEHHL == 0)
		{
			EAHFCLCHNPL.MGBABOEPEIH(KPJLAIDMCCE);
			KPJLAIDMCCE = null;
		}
		if (HMGLLIECKNC != null && HMGLLIECKNC.hintId != 0)
		{
			AHIMGPHOLEH = HMGLLIECKNC.hintId;
			if (LKPKEOCIFAI.GJBEGBIIAGH != null)
			{
				LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(DIMMCCCGNIA, ignoreEmpty: true);
				if ((bool)BBLLPDPGICL)
				{
					BBLLPDPGICL.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				}
				if ((bool)FJKBNKJBNMD)
				{
					FJKBNKJBNMD.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
		}
		else
		{
			AHIMGPHOLEH = hintId;
		}
		if (AHIMGPHOLEH == 0)
		{
			if (BBLLPDPGICL != null)
			{
				BBLLPDPGICL.text = "";
			}
			if (FJKBNKJBNMD != null)
			{
				FJKBNKJBNMD.text = "";
			}
		}
		AFDKCFEGPHO();
	}

	public void PCBBDGAIFOF(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA)
		{
			FOBNEBDAICI();
		}
	}

	[CompilerGenerated]
	private void AJLKCDNONHO()
	{
		PAOPGDHKLCP?.Invoke();
	}

	public void APDLLBJIDFD(bool JBDIMCDFCIE)
	{
		if (KPJLAIDMCCE != null)
		{
			HIDInputActionBinding hIDInputActionBinding = KPJLAIDMCCE.GMINPLCJMIP();
			if (hIDInputActionBinding != null)
			{
				HACMGHNIMIE(hIDInputActionBinding.PrimaryAction, JBDIMCDFCIE);
			}
		}
	}

	public void DMHCGNACDFI(int JJEGCLOGKNF)
	{
		if (JJEGCLOGKNF == 0)
		{
			AHIMGPHOLEH = hintId;
		}
		else
		{
			AHIMGPHOLEH = JJEGCLOGKNF;
		}
		if ((!(BBLLPDPGICL == null) || !(FJKBNKJBNMD == null)) && LKPKEOCIFAI.GJBEGBIIAGH != null)
		{
			if (BBLLPDPGICL != null)
			{
				BBLLPDPGICL.text = "";
			}
			if (FJKBNKJBNMD != null)
			{
				FJKBNKJBNMD.text = "";
			}
			LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(DIMMCCCGNIA, ignoreEmpty: true);
			if ((bool)BBLLPDPGICL && dataById != null)
			{
				BBLLPDPGICL.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
			}
			if ((bool)FJKBNKJBNMD && dataById != null)
			{
				FJKBNKJBNMD.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
			}
		}
	}

	protected void Awake()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			CBIPLGMGOHJ();
			HEJCAHKCBBE();
			if (mainPage != null)
			{
				mainPage.MGDLDJGOMJM(psHint, this);
			}
		}
	}

	public void HAGNCFIKPLA()
	{
		AICGEPHBLME = NLANONOBGJO.None;
	}

	public Button JMMBMPEOOIA()
	{
		return ILBHDFODPJI;
	}

	public void KMKLIDFPBDC(bool GAJGHGNPENJ = false)
	{
		if (GHLGOHAFBLD)
		{
			if (!OACDJAAPLHL)
			{
				EJCDAKPPOKM(NLANONOBGJO.PageVisible, GAJGHGNPENJ);
			}
			else
			{
				FODDKIJLOPH(NLANONOBGJO.PageVisible, GAJGHGNPENJ);
			}
		}
	}

	public void HACMGHNIMIE(NDLPBGGFIIO.HACJFDKDGEB CIMCFIMFDIM, bool JBDIMCDFCIE)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			JBDIMCDFCIE = true;
		}
		if (!(HJANMMINPGN != null))
		{
			return;
		}
		if (NCLIFGJMABN.HKKFPBKMNLC(CIMCFIMFDIM))
		{
			Image fJBOHEJINPL = FJBOHEJINPL;
			if ((object)fJBOHEJINPL != null)
			{
				fJBOHEJINPL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			BPBEBOPMMGK.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (JBDIMCDFCIE)
			{
				if (FJBOHEJINPL != null)
				{
					FJBOHEJINPL.sprite = NCLIFGJMABN.BMHKADANLFI(CIMCFIMFDIM);
					HJANMMINPGN.sprite = NCLIFGJMABN.JCPIMDFMKCM(CIMCFIMFDIM);
				}
				else
				{
					HJANMMINPGN.sprite = NCLIFGJMABN.BMHKADANLFI(CIMCFIMFDIM);
				}
			}
			else if (FJBOHEJINPL != null)
			{
				FJBOHEJINPL.sprite = NCLIFGJMABN.FBDLJKIICHM(CIMCFIMFDIM);
				HJANMMINPGN.sprite = NCLIFGJMABN.MLBMOBAJKGE(CIMCFIMFDIM);
			}
			else
			{
				HJANMMINPGN.sprite = NCLIFGJMABN.FBDLJKIICHM(CIMCFIMFDIM);
			}
		}
		else if (NCLIFGJMABN.HKKFPBKMNLC(HMGLLIECKNC))
		{
			Image fJBOHEJINPL2 = FJBOHEJINPL;
			if ((object)fJBOHEJINPL2 != null)
			{
				fJBOHEJINPL2.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			BPBEBOPMMGK.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (JBDIMCDFCIE)
			{
				if (FJBOHEJINPL != null)
				{
					FJBOHEJINPL.sprite = NCLIFGJMABN.BMHKADANLFI(CIMCFIMFDIM);
					HJANMMINPGN.sprite = NCLIFGJMABN.BMHKADANLFI(HMGLLIECKNC.GGPAAANHPHK());
				}
				else
				{
					HJANMMINPGN.sprite = NCLIFGJMABN.BMHKADANLFI(CIMCFIMFDIM);
				}
			}
			else if (FJBOHEJINPL != null)
			{
				FJBOHEJINPL.sprite = NCLIFGJMABN.FBDLJKIICHM(CIMCFIMFDIM);
				HJANMMINPGN.sprite = NCLIFGJMABN.FBDLJKIICHM(HMGLLIECKNC.GGPAAANHPHK());
			}
			else
			{
				HJANMMINPGN.sprite = NCLIFGJMABN.FBDLJKIICHM(CIMCFIMFDIM);
			}
		}
		else if (JBDIMCDFCIE)
		{
			HJANMMINPGN.sprite = NCLIFGJMABN.BMHKADANLFI(CIMCFIMFDIM);
		}
		else
		{
			HJANMMINPGN.sprite = NCLIFGJMABN.FBDLJKIICHM(CIMCFIMFDIM);
		}
	}

	public void FOBNEBDAICI()
	{
		if (mainPage != null)
		{
			NDLPBGGFIIO.KGDMOFABKKB kGDMOFABKKB = mainPage.CurrentUseDevice;
			if (kGDMOFABKKB == 0)
			{
				kGDMOFABKKB = (((NDLPBGGFIIO.LNMKBCEGJEN & NDLPBGGFIIO.KGDMOFABKKB.PS_Controller) > (NDLPBGGFIIO.KGDMOFABKKB)0) ? NDLPBGGFIIO.KGDMOFABKKB.DualSense : NDLPBGGFIIO.KGDMOFABKKB.XInput);
			}
			APDLLBJIDFD((kGDMOFABKKB & NDLPBGGFIIO.KGDMOFABKKB.PS_Controller) > (NDLPBGGFIIO.KGDMOFABKKB)0);
		}
		else
		{
			NDLPBGGFIIO.KGDMOFABKKB kGDMOFABKKB2 = NDLPBGGFIIO.KGDMOFABKKB.Keyboard;
			if (NDLPBGGFIIO.GOMHEDIDMLM())
			{
				kGDMOFABKKB2 = (((NDLPBGGFIIO.LNMKBCEGJEN & NDLPBGGFIIO.KGDMOFABKKB.PS_Controller) > (NDLPBGGFIIO.KGDMOFABKKB)0) ? NDLPBGGFIIO.KGDMOFABKKB.DualSense : NDLPBGGFIIO.KGDMOFABKKB.XInput);
			}
			APDLLBJIDFD((kGDMOFABKKB2 & NDLPBGGFIIO.KGDMOFABKKB.PS_Controller) > (NDLPBGGFIIO.KGDMOFABKKB)0);
		}
	}
}
