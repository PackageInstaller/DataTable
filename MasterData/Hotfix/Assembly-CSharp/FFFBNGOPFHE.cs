using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FFFBNGOPFHE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint OHDGDMBFBBD;

	private int CIJLHHNOLOJ;

	private List<uint> MLMGHLKFFEB = new List<uint>();

	private List<uint> NEFJKCDJLCG = new List<uint>();

	private LMAIIFAKIDH.GHEONPMNLGE CLPGHNLANOI = LMAIIFAKIDH.GHEONPMNLGE.SpotOne;

	private List<AODFIJKINIM> NBGOAEMHLJN = new List<AODFIJKINIM>();

	private Dictionary<uint, AODFIJKINIM> DJHIEIMOALF = new Dictionary<uint, AODFIJKINIM>();

	private Dictionary<int, AAAPLMCDAAL> NPOBCBMNMNG = new Dictionary<int, AAAPLMCDAAL>();

	private List<DDBDMKCGECO> GIDNCJBLDNI = new List<DDBDMKCGECO>();

	private LMAIIFAKIDH LJNJDFJIAPE;

	private CILOMMIAMEI EIPDDCPKJAF;

	private AJOBBGAJAJP HMABEFBEEAP;

	private List<JAIIDGDGLME> MOCOFLCGLPK = new List<JAIIDGDGLME>();

	private JOHPPPCJJGA MHFLMALGHHC;

	private KittyCafeStaffUIDragHelper JLDJPJODAJN;

	private bool KAKLDOEMKAD;

	private bool KOKEKJAEJKP;

	private uint BDCEPLJGLDL;

	private int HIBFMKBMEIG = -1;

	private int KHPJCMFIPBM = -1;

	private LMAIIFAKIDH.CAIGMFBNPEB LKEPOLCMELE;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OEHLALKJKGD;

	private Text PCDHOAEIDJD;

	private GFButton BMJIEFINFDM;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private RectTransform JEMNDLFGFGI;

	private RectTransform OAOCMFFPLNK;

	private RectTransform NNDBJLHDKLG;

	private RectTransform HFKJCFGNNGM;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KLMDGFJHELA;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform PMABDJPOHOI;

	private Animator LFIKMMGOFBF;

	private RectTransform KLINPGCDKGO;

	private RectTransform NFKIDPLLFGA;

	private ScrollListChild MPFOFCMGOAE;

	private RectTransform CKEEHPKNMKG;

	private Text LIIMNHLMDFK;

	private RectTransform GFNMJACNJMA;

	private Image OFCECPJGGLA;

	private Text NAFLIFAOEFC;

	private RectTransform GKIKCOIODJO;

	private Image IIFOGNJODMD;

	private Text MOEDAPCIJMG;

	private Text MGLFKEDAMFA;

	private Button FDKEONHMMEA;

	private RectTransform FPAAHPEGGEP;

	private ScrollListChild NHJPHNBANII;

	private Button GDAFPBPJKPG;

	public RectTransform NMJFPCFJLAD => PMABDJPOHOI;

	private void FOOICOPJICC()
	{
		OEHLALKJKGD.text = JIJPKODOOEP.ENLOBLFMNKM(LKEPOLCMELE);
		KLINPGCDKGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(BMJIEFINFDM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
			GDAFPBPJKPG.KJKHOEOBEPE(KLINPGCDKGO.gameObject.activeSelf);
			if (KLINPGCDKGO.gameObject.activeSelf)
			{
				AIKOOBOIANL();
			}
		};
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.EELCMEKGKPH = true;
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.JIGCNEFAKAO(JLDANEKNAAH: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.NMEJDNMKMGP(JMIBAFKJDJF: false);
		EKCPBMIFPIA();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.OCHEEHEMFOP(DOPNDNCHIAB: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.COMMCIFKOFA(JLDANEKNAAH: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.JEDMLNAMCIJ(OHDGDMBFBBD);
		BHCBPJOLBCL();
		DHOJJELCFNL();
		FNDNJIKCIIA(LJNJDFJIAPE.LJJECFHMOJO());
		CCKAAAFJGBK();
		FOOICOPJICC();
		FNGDCPEHPNC();
		NMHIDDFHJCH();
	}

	private void MIEADLCCNCL(DDBDMKCGECO.FGMOBPBKGEF BLBAOLKJKLI)
	{
		int gMOECIFONLL = BLBAOLKJKLI.GMOECIFONLL;
		for (int i = 0; i < GIDNCJBLDNI.Count; i++)
		{
			if (i == gMOECIFONLL)
			{
				GIDNCJBLDNI.get_Item(i).NKKEJDKGIKJ(JGOFOKFGDKI: true);
			}
			else
			{
				GIDNCJBLDNI.get_Item(i).NKKEJDKGIKJ(JGOFOKFGDKI: false);
			}
		}
		LKEPOLCMELE = BLBAOLKJKLI.IGMMJGIAPCA;
		OEHLALKJKGD.text = JIJPKODOOEP.ENLOBLFMNKM(LKEPOLCMELE);
		KLINPGCDKGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		NBGOAEMHLJN.Clear();
		foreach (AODFIJKINIM item in LJNJDFJIAPE.PLALBBOFEGL(LJNJDFJIAPE.PICIEEPDBKE))
		{
			if (LKEPOLCMELE == LMAIIFAKIDH.CAIGMFBNPEB.None)
			{
				NBGOAEMHLJN.Add(item);
			}
			else if (item.NCDOFJMKNEO.LPJIPKBBGEL == (uint)LKEPOLCMELE)
			{
				NBGOAEMHLJN.Add(item);
			}
		}
		CCKAAAFJGBK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OEHLALKJKGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DropdownName");
		PCDHOAEIDJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftTopCatNum");
		BMJIEFINFDM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dropdown");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JEMNDLFGFGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_BtnLeft");
		OAOCMFFPLNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_BtnRight");
		NNDBJLHDKLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HFKJCFGNNGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint0");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KLMDGFJHELA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SortContent");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		PMABDJPOHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineRoot");
		LFIKMMGOFBF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Dropdown");
		KLINPGCDKGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreenList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		MPFOFCMGOAE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FunctionRoot");
		CKEEHPKNMKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCatLevel");
		LIIMNHLMDFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CatLevel");
		GFNMJACNJMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWorkInfo");
		OFCECPJGGLA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WorkIcon");
		NAFLIFAOEFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WorkTitle");
		GKIKCOIODJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkillInfo");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		MGLFKEDAMFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillDes");
		FDKEONHMMEA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnMarket");
		FPAAHPEGGEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkill");
		NHJPHNBANII = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_JobIconRoot");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	private void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		int num = 0;
		Transform transform = KLMDGFJHELA.transform;
		foreach (LMAIIFAKIDH.CAIGMFBNPEB value in Enum.GetValues(typeof(LMAIIFAKIDH.CAIGMFBNPEB)))
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? KLMDGFJHELA.GHHMGPGKEBD() : transform.GetChild(num));
			DDBDMKCGECO dDBDMKCGECO = null;
			if (num < GIDNCJBLDNI.Count)
			{
				dDBDMKCGECO = GIDNCJBLDNI.get_Item(num);
			}
			else
			{
				dDBDMKCGECO = new DDBDMKCGECO(transform2);
				GIDNCJBLDNI.Add(dDBDMKCGECO);
			}
			dDBDMKCGECO.PKBKGFGNFBL(new DDBDMKCGECO.FGMOBPBKGEF(num, value));
			dDBDMKCGECO.JPDDHOHOPGN(MIEADLCCNCL);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			dDBDMKCGECO.NKKEJDKGIKJ(LKEPOLCMELE == value);
			num++;
		}
	}

	private void FOOEFFHPPCG(AAAPLMCDAAL IPOMEKGGGFE, AAAPLMCDAAL.ICOONMLEEPF BLBAOLKJKLI)
	{
		uint kAKAJIGLLGO = BLBAOLKJKLI.KAKAJIGLLGO.ODOOGKNMLHD;
		int JFDBEBMJNEE = 0;
		uint num = 0u;
		KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NDEJJOKFJNM(BLBAOLKJKLI.KAKAJIGLLGO.ODOOGKNMLHD, out JFDBEBMJNEE);
		if (JFDBEBMJNEE >= 0)
		{
			num = kAFBGFFKCBA.OGBHEEJGMBK;
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NKEGLMEHJNH(num, JFDBEBMJNEE, JMIBAFKJDJF: false);
		}
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.CGHHBJJFPDF(JFDBEBMJNEE, num);
		int gELGOBKOBBK = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.OFFIFMGLMGL;
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.JDPNFJIFNHE(kAKAJIGLLGO, FJLFIANPFOD: false, gELGOBKOBBK);
	}

	private void BKLNOBHICGJ()
	{
		EAIELJDFLDI();
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnCatStaffDragEnd, GBDNKNBFOEN);
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnStaffChanged, MIKNHDDHGFG);
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnSelectedSpotChanged, CDKCHFFKMNO);
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnGetNewCat, FEOKGDDIPBL);
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnUpdatedStaffsInfo, KBLIICDJFNJ);
	}

	private unsafe void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((/*Error near IL_0004: Stack underflow*/ ^ /*Error near IL_0004: Stack underflow*/) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_000a: Stack underflow*/ - /*Error near IL_000a: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LuaBindingNew component = FDKEONHMMEA.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<RectTransform>("mObj_RedPoint").KJKHOEOBEPE(Singleton<LMAIIFAKIDH>.Instance.LEBODLAGEDD() != 0);
		component.GMBACJEEACH<Animator>("mAnimator_KittyCafeMainFunctionItem").SetBool("Bool", value: true);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IFCJOCBBOOK(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (MHFLMALGHHC == null || !KAKLDOEMKAD || BDCEPLJGLDL == 0)
		{
			return;
		}
		MHFLMALGHHC.EOGHFFGOFGL(GPAMMKPMLML, BDCEPLJGLDL, HIBFMKBMEIG);
		KAKLDOEMKAD = false;
		foreach (KeyValuePair<int, AAAPLMCDAAL> item in NPOBCBMNMNG)
		{
			item.Value.KOLCBCMFNIL(EKPLKIGMJEJ: false);
		}
	}

	private void KBLIICDJFNJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FNDNJIKCIIA(LJNJDFJIAPE.LJJECFHMOJO());
		HPLJKDLAOKH();
		CCKAAAFJGBK();
		NMHIDDFHJCH();
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= NBGOAEMHLJN.Count || !(OIAPNLFMIFI.DMLAAAJAFLL is AAAPLMCDAAL aAAPLMCDAAL))
		{
			return;
		}
		aAAPLMCDAAL.PKBKGFGNFBL(new AAAPLMCDAAL.ICOONMLEEPF(JFDBEBMJNEE, NBGOAEMHLJN.get_Item(JFDBEBMJNEE)));
		aAAPLMCDAAL.ALADKDLOJDL(NEFJKCDJLCG.Contains(NBGOAEMHLJN.get_Item(JFDBEBMJNEE).ODOOGKNMLHD));
		aAAPLMCDAAL.ADJNHKNABFA(MHFLMALGHHC);
		aAAPLMCDAAL.NAKFNBKDFAF(FOOEFFHPPCG);
		aAAPLMCDAAL.LPDEKKCGLHO(JGOFOKFGDKI: false);
		aAAPLMCDAAL.MDOEDBDCJHN(KGJJGMKFINB: false);
		List<uint> list = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NOKBOAGLEMF();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == aAAPLMCDAAL.ODOOGKNMLHD)
			{
				aAAPLMCDAAL.LPDEKKCGLHO(JGOFOKFGDKI: true);
				if (CLPGHNLANOI == (LMAIIFAKIDH.GHEONPMNLGE)(i + 1))
				{
					aAAPLMCDAAL.MDOEDBDCJHN(KGJJGMKFINB: true);
					break;
				}
			}
		}
		if (aAAPLMCDAAL.ODOOGKNMLHD == BDCEPLJGLDL)
		{
			aAAPLMCDAAL.KOLCBCMFNIL(EKPLKIGMJEJ: true);
		}
		else
		{
			aAAPLMCDAAL.KOLCBCMFNIL(EKPLKIGMJEJ: false);
		}
		KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.CPKGGHJKGHF(CLPGHNLANOI);
		if (kAFBGFFKCBA != null)
		{
			uint num = ((kAFBGFFKCBA != null && kAFBGFFKCBA.FDNLGHNFDLP()) ? kAFBGFFKCBA.ODOOGKNMLHD : 0u);
			foreach (KeyValuePair<int, AAAPLMCDAAL> item in NPOBCBMNMNG)
			{
				item.Value.MDOEDBDCJHN(KGJJGMKFINB: false);
				if (item.Value.ODOOGKNMLHD == num)
				{
					item.Value.MDOEDBDCJHN(KGJJGMKFINB: true);
				}
			}
		}
		NPOBCBMNMNG.set_Item(JFDBEBMJNEE, aAAPLMCDAAL);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(HKOJPDINBFE).onClick = (GameObject go) =>
		{
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject go) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(LKPKEOCIFAI.FJHELPGOLFH(275066).NHIJNFCHPLL.EFBNCCHMFCE);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.BFNAMCGKHPL();
		};
		MHCKECCEIAH.DCCGIKDBLPO(FDKEONHMMEA).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMarketDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
			GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		};
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void HPLJKDLAOKH()
	{
		NBGOAEMHLJN.Clear();
		NEFJKCDJLCG.Clear();
		uint num = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.DHDHEPFNCHH.get_Item(OHDGDMBFBBD).get_Item((int)(CLPGHNLANOI - 1));
		JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(num);
		if (dataById != null)
		{
			NEFJKCDJLCG.AddRange(dataById.NKFDEMCELGA);
		}
		foreach (AODFIJKINIM item in LJNJDFJIAPE.PICIEEPDBKE)
		{
			item.JNPPEMAIADP(NEFJKCDJLCG.Contains(item.ODOOGKNMLHD));
			item.BPEEIDIBBHL(num == item.JMPIDLEGGNB);
		}
		foreach (AODFIJKINIM item2 in LJNJDFJIAPE.PLALBBOFEGL(LJNJDFJIAPE.PICIEEPDBKE))
		{
			if (LKEPOLCMELE == LMAIIFAKIDH.CAIGMFBNPEB.None)
			{
				NBGOAEMHLJN.Add(item2);
			}
			else if (item2.NCDOFJMKNEO.LPJIPKBBGEL == (uint)LKEPOLCMELE)
			{
				NBGOAEMHLJN.Add(item2);
			}
		}
	}

	private void DHOJJELCFNL()
	{
		if (HMABEFBEEAP == null)
		{
			HMABEFBEEAP = new AJOBBGAJAJP(MPFOFCMGOAE.GHHMGPGKEBD());
		}
	}

	private void EKCPBMIFPIA()
	{
		MHFLMALGHHC = new JOHPPPCJJGA();
		JLDJPJODAJN = KittyCafeStaffUIDragHelper.GMBACJEEACH(PMABDJPOHOI.gameObject);
		JLDJPJODAJN.FreeDrag = false;
		JLDJPJODAJN.onBeginDrag = BJBFLKCMOIG;
		JLDJPJODAJN.onDrag = OnDrag;
		JLDJPJODAJN.onEndDrag = IFCJOCBBOOK;
		JLDJPJODAJN.onMouseClick = FENKJDHGBJE;
		JLDJPJODAJN.onCancelDrag = JBHPCMHNAGL;
	}

	private void KMGFANILDFM(uint PJMBHGEABBN, uint IEHCKDJIKOF)
	{
		GFNMJACNJMA.KJKHOEOBEPE(IEHCKDJIKOF != 0);
		if (IEHCKDJIKOF == 0)
		{
			return;
		}
		JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(IEHCKDJIKOF);
		if (dataById == null)
		{
			return;
		}
		OFCECPJGGLA.sprite = APCFNMEIDEM.MACCCIEPAOO("Icon_KittyCafeJob_" + dataById.HLEPGNIEJEC);
		NAFLIFAOEFC.text = dataById.GOHECCOMGAD.EFBNCCHMFCE;
		AODFIJKINIM aODFIJKINIM = Singleton<LMAIIFAKIDH>.Instance.KBAIHFBPCEL(PJMBHGEABBN);
		if (aODFIJKINIM != null)
		{
			if (aODFIJKINIM.NCDOFJMKNEO.NPHIFIMDPEA == dataById.MJGMHOHPELL)
			{
				FPAAHPEGGEP.KJKHOEOBEPE(JLDANEKNAAH: true);
				FPAAHPEGGEP.GetComponent<Animator>().SetTrigger("FadeIn");
				IIFOGNJODMD.sprite = APCFNMEIDEM.MACCCIEPAOO(aODFIJKINIM.NCDOFJMKNEO.MBLGFAHCJKB);
				MOEDAPCIJMG.text = aODFIJKINIM.NCDOFJMKNEO.DKONGDENPIF.EFBNCCHMFCE;
				MGLFKEDAMFA.text = string.Format(aODFIJKINIM.NCDOFJMKNEO.FLEDMCFELLE.EFBNCCHMFCE, aODFIJKINIM.NCDOFJMKNEO.MJBGOAHCLND);
			}
			else
			{
				FPAAHPEGGEP.KJKHOEOBEPE(JLDANEKNAAH: false);
				MGLFKEDAMFA.text = dataById.KMHPIHHPOOO.EFBNCCHMFCE;
			}
		}
		else
		{
			FPAAHPEGGEP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MGLFKEDAMFA.text = HOMJKCMHFCE.OEFJKLGKDEC(275118);
		}
	}

	private void BHCBPJOLBCL()
	{
		JEMNDLFGFGI.KJKHOEOBEPE(MLMGHLKFFEB.Count > 1);
		OAOCMFFPLNK.KJKHOEOBEPE(MLMGHLKFFEB.Count > 1);
		CIJLHHNOLOJ = 0;
		for (int i = 0; i < MLMGHLKFFEB.Count; i++)
		{
			if (MLMGHLKFFEB.get_Item(i) == OHDGDMBFBBD)
			{
				CIJLHHNOLOJ = i;
			}
		}
		JEMNDLFGFGI.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MHLBNNHMPOG(-1);
		});
		OAOCMFFPLNK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MHLBNNHMPOG(1);
		});
		NNDBJLHDKLG.gameObject.GetComponent<UIContainer>().BAELAHFIHKD();
		HFKJCFGNNGM.gameObject.GetComponent<UIContainer>().BAELAHFIHKD();
	}

	private void ENPJEABOBJO()
	{
		Transform transform = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.GIDAGEDOODM();
		if (!(transform == null))
		{
			HMABEFBEEAP.JGANLFBOMEB(transform.position + new Vector3(0f, 1f, 0f));
			HMABEFBEEAP.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void MIKNHDDHGFG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		List<uint> list = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NOKBOAGLEMF();
		foreach (KeyValuePair<int, AAAPLMCDAAL> item in NPOBCBMNMNG)
		{
			AAAPLMCDAAL value = item.Value;
			value.LPDEKKCGLHO(JGOFOKFGDKI: false);
			if (list.Contains(value.ODOOGKNMLHD))
			{
				value.LPDEKKCGLHO(JGOFOKFGDKI: true);
			}
		}
		FNDNJIKCIIA(list.Count);
		KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.CPKGGHJKGHF(CLPGHNLANOI);
		if (kAFBGFFKCBA == null)
		{
			foreach (KeyValuePair<int, AAAPLMCDAAL> item2 in NPOBCBMNMNG)
			{
				item2.Value.MDOEDBDCJHN(KGJJGMKFINB: false);
			}
			return;
		}
		uint num = ((kAFBGFFKCBA != null && kAFBGFFKCBA.FDNLGHNFDLP()) ? kAFBGFFKCBA.ODOOGKNMLHD : 0u);
		foreach (KeyValuePair<int, AAAPLMCDAAL> item3 in NPOBCBMNMNG)
		{
			item3.Value.MDOEDBDCJHN(KGJJGMKFINB: false);
			if (item3.Value.ODOOGKNMLHD == num)
			{
				item3.Value.MDOEDBDCJHN(KGJJGMKFINB: true);
			}
		}
		uint iEHCKDJIKOF = kAFBGFFKCBA?.JMPIDLEGGNB ?? 0;
		KMGFANILDFM(num, iEHCKDJIKOF);
	}

	[CompilerGenerated]
	private void BEJDDGEHIMK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void OHJKAHELGBJ(GameObject PJIBLJBPEAO)
	{
		KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
		GDAFPBPJKPG.KJKHOEOBEPE(KLINPGCDKGO.gameObject.activeSelf);
		if (KLINPGCDKGO.gameObject.activeSelf)
		{
			AIKOOBOIANL();
		}
	}

	private bool GPFDKDDBBIK(int DAPLHMPBLLP)
	{
		for (int i = DAPLHMPBLLP + 1; i < MLMGHLKFFEB.Count; i++)
		{
			if (Singleton<LMAIIFAKIDH>.Instance.HCCMACEGMII(MLMGHLKFFEB.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void NMHIDDFHJCH()
	{
		NNDBJLHDKLG.KJKHOEOBEPE(LPLFHAGOJHM(CIJLHHNOLOJ));
		HFKJCFGNNGM.KJKHOEOBEPE(GPFDKDDBBIK(CIJLHHNOLOJ));
		Singleton<LMAIIFAKIDH>.Instance.JOMAMAIMPMH(MLMGHLKFFEB.get_Item(CIJLHHNOLOJ));
	}

	public FFFBNGOPFHE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		OHDGDMBFBBD = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.ELFLDCHCOHB(OHDGDMBFBBD);
	}

	private void CDKCHFFKMNO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		CLPGHNLANOI = (LMAIIFAKIDH.GHEONPMNLGE)(num + 1);
		KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.CPKGGHJKGHF(CLPGHNLANOI);
		uint pJMBHGEABBN = ((kAFBGFFKCBA != null && kAFBGFFKCBA.FDNLGHNFDLP()) ? kAFBGFFKCBA.ODOOGKNMLHD : 0u);
		HPLJKDLAOKH();
		CCKAAAFJGBK();
		ENPJEABOBJO();
		uint iEHCKDJIKOF = kAFBGFFKCBA?.JMPIDLEGGNB ?? 0;
		KMGFANILDFM(pJMBHGEABBN, iEHCKDJIKOF);
	}

	[CompilerGenerated]
	private void PAKAICGGPLE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.EELCMEKGKPH = false;
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.GINODNNHDCA();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.LCOHFEMFHJC(AEGBDPPNNHC: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.JIGCNEFAKAO(JLDANEKNAAH: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.NMEJDNMKMGP(JMIBAFKJDJF: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.OCHEEHEMFOP(DOPNDNCHIAB: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.COMMCIFKOFA(JLDANEKNAAH: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.JEDMLNAMCIJ(0u);
		base.FALCDMCOLAO();
		MODICEEOPPK();
		KMGFANILDFM(0u, 0u);
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NBMOCKPCHGI();
		if (HMABEFBEEAP != null)
		{
			HMABEFBEEAP.MHEEICBDOEE();
		}
		HMABEFBEEAP = null;
		foreach (DDBDMKCGECO item in GIDNCJBLDNI)
		{
			item.MHEEICBDOEE();
		}
		GIDNCJBLDNI.Clear();
		foreach (JAIIDGDGLME item2 in MOCOFLCGLPK)
		{
			item2.MHEEICBDOEE();
		}
		MOCOFLCGLPK.Clear();
	}

	[CompilerGenerated]
	private void PDJDLNKANHD(GameObject PJIBLJBPEAO)
	{
		MHLBNNHMPOG(1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LJNJDFJIAPE = Singleton<LMAIIFAKIDH>.Instance;
		MLMGHLKFFEB.Clear();
		foreach (uint item in LKPKEOCIFAI.GEPANKBOLHN.GetDataById(3L).KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (dataById != null && Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(item) && !MLMGHLKFFEB.Contains(dataById.MEADJEFAKLH))
			{
				MLMGHLKFFEB.Add(dataById.MEADJEFAKLH);
			}
		}
		MLMGHLKFFEB.Sort((uint a, uint b) =>
		{
			FFMJLJNIILJ fFMJLJNIILJ = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FPGCGIIPGLI(a);
			FFMJLJNIILJ fFMJLJNIILJ2 = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FPGCGIIPGLI(b);
			if (fFMJLJNIILJ != null && fFMJLJNIILJ2 != null)
			{
				if (!(fFMJLJNIILJ.LKGKGNMHHPP < fFMJLJNIILJ2.LKGKGNMHHPP))
				{
					return 1;
				}
				return -1;
			}
			return (a >= b) ? 1 : (-1);
		});
		EIPDDCPKJAF = LJNJDFJIAPE.PLNHEHMGLFB;
		DJHIEIMOALF = LJNJDFJIAPE.PFCIHPPDEOL;
		HPLJKDLAOKH();
		BKLNOBHICGJ();
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (MHFLMALGHHC != null && KAKLDOEMKAD)
		{
			MHFLMALGHHC.HJLOFIINCIN(GPAMMKPMLML);
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnCatStaffDragEnd, GBDNKNBFOEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnStaffChanged, MIKNHDDHGFG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnSelectedSpotChanged, CDKCHFFKMNO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnGetNewCat, FEOKGDDIPBL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnUpdatedStaffsInfo, KBLIICDJFNJ);
	}

	private void FEOKGDDIPBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HPLJKDLAOKH();
		CCKAAAFJGBK();
	}

	private void GBDNKNBFOEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (Vector3)DKMPBDOFJNA.PGLIFEADPLM;
	}

	private void FENKJDHGBJE(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (MHFLMALGHHC != null && DMLAAAJAFLL.pointerId >= -1 && !KAKLDOEMKAD)
		{
			KAKLDOEMKAD = false;
			var (num, mFHHPFBJNNE) = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.DPDJKKMIPOF(GPAMMKPMLML);
			if (KOKEKJAEJKP && num != -1 && mFHHPFBJNNE != null)
			{
				KHPJCMFIPBM = num;
				MHFLMALGHHC.ACKHELIEMDB(KHPJCMFIPBM);
			}
		}
	}

	private bool LPLFHAGOJHM(int DAPLHMPBLLP)
	{
		for (int i = 0; i < DAPLHMPBLLP; i++)
		{
			if (Singleton<LMAIIFAKIDH>.Instance.HCCMACEGMII(MLMGHLKFFEB.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void BJBFLKCMOIG(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (MHFLMALGHHC == null || DMLAAAJAFLL.pointerId < -1 || KAKLDOEMKAD)
		{
			return;
		}
		KAKLDOEMKAD = false;
		KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.AEPDFFICABF(GPAMMKPMLML);
		if (!KOKEKJAEJKP || kAFBGFFKCBA == null)
		{
			return;
		}
		HIBFMKBMEIG = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.GKOFAEMBNIE(GPAMMKPMLML);
		BDCEPLJGLDL = kAFBGFFKCBA.ODOOGKNMLHD;
		KAKLDOEMKAD = MHFLMALGHHC.LPKLMNDLCLL(GPAMMKPMLML, BDCEPLJGLDL);
		foreach (KeyValuePair<int, AAAPLMCDAAL> item in NPOBCBMNMNG)
		{
			if (item.Value.ODOOGKNMLHD == BDCEPLJGLDL)
			{
				item.Value.KOLCBCMFNIL(EKPLKIGMJEJ: true);
			}
			else
			{
				item.Value.KOLCBCMFNIL(EKPLKIGMJEJ: false);
			}
		}
	}

	private void CCKAAAFJGBK()
	{
		if (NBGOAEMHLJN.Count == 0)
		{
			NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: true);
		CMKMNMPAKDE.NDHGHLJMJKB = NBGOAEMHLJN.Count;
		CMKMNMPAKDE.PMJBFFBCHJI = 0f;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void JBHPCMHNAGL()
	{
		if (MHFLMALGHHC != null)
		{
			KAKLDOEMKAD = false;
			BDCEPLJGLDL = 0u;
			HIBFMKBMEIG = -1;
			KHPJCMFIPBM = -1;
			MHFLMALGHHC.AIJNCAPLLCJ();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void FCGADPJIOJC(GameObject PJIBLJBPEAO)
	{
		KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void NLMONABDIDO()
	{
		List<MFHHPFBJNNE> list = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.FFCODNBGLKA();
		for (int i = 0; i < list.Count; i++)
		{
			JAIIDGDGLME jAIIDGDGLME;
			if (i < MOCOFLCGLPK.Count)
			{
				jAIIDGDGLME = MOCOFLCGLPK.get_Item(i);
			}
			else
			{
				jAIIDGDGLME = new JAIIDGDGLME(NHJPHNBANII.GHHMGPGKEBD());
				MOCOFLCGLPK.Add(jAIIDGDGLME);
			}
			uint iEHCKDJIKOF = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.DHDHEPFNCHH.get_Item(OHDGDMBFBBD).get_Item(i);
			jAIIDGDGLME.PKBKGFGNFBL(iEHCKDJIKOF, list.get_Item(i).JPOIOHNNLKN());
			jAIIDGDGLME.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	[CompilerGenerated]
	private void CECKBCBGGOD(GameObject PJIBLJBPEAO)
	{
		MHLBNNHMPOG(-1);
	}

	private void AGNGFGADEAF()
	{
		foreach (JAIIDGDGLME item in MOCOFLCGLPK)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void BFODLAFCLJK()
	{
		Transform transform = KLMDGFJHELA.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void FNGDCPEHPNC()
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.KAPJLLPOLPK();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.KJGKENPKIBL();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.FPDOBGLFOBB(OHDGDMBFBBD);
		ENPJEABOBJO();
		NLMONABDIDO();
		KOKEKJAEJKP = true;
	}

	private void MHLBNNHMPOG(int IMBDBDFDNLH)
	{
		if (KOKEKJAEJKP)
		{
			CIJLHHNOLOJ += IMBDBDFDNLH;
			if (CIJLHHNOLOJ < 0)
			{
				CIJLHHNOLOJ = MLMGHLKFFEB.Count - 1;
			}
			else if (CIJLHHNOLOJ >= MLMGHLKFFEB.Count)
			{
				CIJLHHNOLOJ = 0;
			}
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.GINODNNHDCA();
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.LCOHFEMFHJC(AEGBDPPNNHC: false);
			OHDGDMBFBBD = MLMGHLKFFEB.get_Item(CIJLHHNOLOJ);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.ELFLDCHCOHB(OHDGDMBFBBD);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.JEDMLNAMCIJ(OHDGDMBFBBD);
			FNDNJIKCIIA(LJNJDFJIAPE.LJJECFHMOJO());
			CCKAAAFJGBK();
			FOOICOPJICC();
			KMGFANILDFM(0u, 0u);
			AGNGFGADEAF();
			HMABEFBEEAP.AGHHMENBCAK(IDJOLHPECMD: false);
			FNGDCPEHPNC();
			NMHIDDFHJCH();
		}
	}

	private void FNDNJIKCIIA(int IKNKJODOIIB)
	{
		PCDHOAEIDJD.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(275064)}: {IKNKJODOIIB}/{LJNJDFJIAPE.FFEAJCCKPJG()}";
		CKEEHPKNMKG.KJKHOEOBEPE(JLDANEKNAAH: true);
		Dictionary<uint, uint> dictionary = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.GILPJFIKNKD();
		LIIMNHLMDFK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275152), LJNJDFJIAPE.HELKEBNONIB(dictionary));
		bool interactable = false;
		if (dictionary.Count == LJNJDFJIAPE.GIGDNNGFKHN.Count)
		{
			foreach (KeyValuePair<uint, uint> item in LJNJDFJIAPE.GIGDNNGFKHN)
			{
				if (!dictionary.ContainsKey(item.Key) || dictionary.get_Item(item.Key) != item.Value)
				{
					interactable = true;
					break;
				}
			}
		}
		else
		{
			interactable = true;
		}
		EKLHLCICAGO.interactable = interactable;
	}
}
