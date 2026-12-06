using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EGOMOPIGNMJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LMAIIFAKIDH HMJCAHFPKIP = Singleton<LMAIIFAKIDH>.Instance;

	private LMAIIFAKIDH.HCOCHLLPMMM FDAMOBAPCLI = LMAIIFAKIDH.HCOCHLLPMMM.SpotOne;

	private List<PMCEDEAKFAN> MCPKMOPBJFD = new List<PMCEDEAKFAN>();

	private Dictionary<int, NLLHCJIDGGK> BMEHADJGDOK = new Dictionary<int, NLLHCJIDGGK>();

	private uint MAMPJIILABA;

	private AODFIJKINIM DKMPBJMMCAM;

	private AODFIJKINIM NKCENCHAGEP;

	private Dictionary<uint, MGEBOGFNPFB> LCKFKCHFLJA = new Dictionary<uint, MGEBOGFNPFB>();

	private Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, EKLGPJFIFEA> EABIJIEJCMK = new Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, EKLGPJFIFEA>();

	private Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, List<MGEBOGFNPFB>> EOFDLAOIPKE = new Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, List<MGEBOGFNPFB>>
	{
		{
			LMAIIFAKIDH.HCOCHLLPMMM.SpotOne,
			new List<MGEBOGFNPFB>
			{
				new MGEBOGFNPFB(0u)
			}
		},
		{
			LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo,
			new List<MGEBOGFNPFB>
			{
				new MGEBOGFNPFB(0u)
			}
		},
		{
			LMAIIFAKIDH.HCOCHLLPMMM.SpotThree,
			new List<MGEBOGFNPFB>
			{
				new MGEBOGFNPFB(0u)
			}
		}
	};

	private Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, List<MGEBOGFNPFB>> OLMAHOBMNCI = new Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, List<MGEBOGFNPFB>>
	{
		{
			LMAIIFAKIDH.HCOCHLLPMMM.SpotOne,
			new List<MGEBOGFNPFB>()
		},
		{
			LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo,
			new List<MGEBOGFNPFB>()
		},
		{
			LMAIIFAKIDH.HCOCHLLPMMM.SpotThree,
			new List<MGEBOGFNPFB>()
		}
	};

	private bool OKPOPFMACJK;

	private bool MFKKEAGIFLC;

	private Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, bool> LEIBKBFDMPC = new Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, bool>();

	private bool IOINEFBMIFJ;

	private RectTransform CAMHANDDCHL;

	private bool KKLMLNDKKEL;

	private uint FNCHLPBPLNE;

	private bool BJEAMFEHHOM;

	private int IPOJEBHGBGJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HDPPBCBKKMA;

	private GFButton FCMMDMGJCJB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button PHKOHPDLHAE;

	private Button EKLHLCICAGO;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild HELHNKHPJAG;

	private ScrollListChild KAJIADBBMCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text MDBOIIFEBFO;

	private RectTransform OKPKDFCMEJJ;

	private Text FHNPCCMGGCN;

	private RectTransform NOKNHKMALPF;

	private RectTransform FJADGODFCCE;

	private RectTransform HAOKHINDNBO;

	private Animator EJMOPLNPLEK;

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JIMPIPMBHGD(JMIBAFKJDJF: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.BOENPBDPBGH();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.JIGCNEFAKAO(JLDANEKNAAH: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.NMEJDNMKMGP(JMIBAFKJDJF: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.OCHEEHEMFOP(DOPNDNCHIAB: true);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.COMMCIFKOFA(JLDANEKNAAH: true);
		if (IOINEFBMIFJ)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.BKNOIINGGHK(2u);
		}
		else
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.JEDMLNAMCIJ(0u);
		}
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.LJJAJMIBOAI();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.CBOAIJBBDEC();
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NBMOCKPCHGI();
		PHKOHPDLHAE.onClick.RemoveAllListeners();
		EKLHLCICAGO.onClick.RemoveAllListeners();
		OKPOPFMACJK = false;
		MFKKEAGIFLC = false;
		MAMPJIILABA = 0u;
		LCKFKCHFLJA.Clear();
		EOFDLAOIPKE.Clear();
		foreach (PMCEDEAKFAN item in MCPKMOPBJFD)
		{
			item.MHEEICBDOEE();
		}
		MCPKMOPBJFD.Clear();
		foreach (KeyValuePair<int, NLLHCJIDGGK> item2 in BMEHADJGDOK)
		{
			item2.Value.MHEEICBDOEE();
		}
		BMEHADJGDOK.Clear();
		EABIJIEJCMK.Clear();
		DKMPBJMMCAM = null;
		NKCENCHAGEP = null;
		IPOJEBHGBGJ = 0;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.JEDMLNAMCIJ(1u);
		JIMPIPMBHGD(JMIBAFKJDJF: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CameraManager.ELDHDNJLIIJ();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.JIGCNEFAKAO(JLDANEKNAAH: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.NMEJDNMKMGP(JMIBAFKJDJF: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.OCHEEHEMFOP(DOPNDNCHIAB: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.COMMCIFKOFA(JLDANEKNAAH: false);
		FHNPCCMGGCN.text = LKPKEOCIFAI.FJHELPGOLFH(275069).EIMFKKINHMG.EFBNCCHMFCE;
		GCBFIAJIJFO();
		MFEHBAJCBHP();
		EEBDGNBKAHC();
		if (MCPKMOPBJFD.Count > 0)
		{
			MCPKMOPBJFD.get_Item(0).GCHPNANEPAO();
		}
		IPOJEBHGBGJ = 0;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < EOFDLAOIPKE.get_Item(FDAMOBAPCLI).Count && OIAPNLFMIFI.DMLAAAJAFLL is NLLHCJIDGGK nLLHCJIDGGK)
		{
			MGEBOGFNPFB mGEBOGFNPFB = EOFDLAOIPKE.get_Item(FDAMOBAPCLI).get_Item(JFDBEBMJNEE);
			nLLHCJIDGGK.PKBKGFGNFBL(new NLLHCJIDGGK.PJKOEMJOPBP(JFDBEBMJNEE, mGEBOGFNPFB, FDAMOBAPCLI));
			nLLHCJIDGGK.KKJPAEBEJIP(AMMGGECKAHE);
			BMEHADJGDOK.set_Item(JFDBEBMJNEE, nLLHCJIDGGK);
			nLLHCJIDGGK.JINJIGPGHJA(JLDANEKNAAH: true);
			_ = FNCHLPBPLNE;
			if (mGEBOGFNPFB.HFECNFHCGGM == FNCHLPBPLNE)
			{
				nLLHCJIDGGK.JINJIGPGHJA(JLDANEKNAAH: false);
			}
			MPPHJMBANPC(nLLHCJIDGGK, nLLHCJIDGGK.IAPCEFLIAHD.NBCKKKBHCKK);
		}
	}

	private void OHBCJDJDILK()
	{
		LCKFKCHFLJA = HMJCAHFPKIP.PNIEHEKJKOD.ToDictionary((KeyValuePair<uint, MGEBOGFNPFB> entry) => entry.Key, (KeyValuePair<uint, MGEBOGFNPFB> entry) => entry.Value);
		foreach (KeyValuePair<uint, MGEBOGFNPFB> item in LCKFKCHFLJA)
		{
			LMAIIFAKIDH.HCOCHLLPMMM key = (LMAIIFAKIDH.HCOCHLLPMMM)item.Value.IOEKNJMJJPD.BBAEMGFFILK;
			if (EOFDLAOIPKE.ContainsKey(key))
			{
				EOFDLAOIPKE.get_Item(key).Add(item.Value);
			}
		}
	}

	private void EEBDGNBKAHC()
	{
		foreach (KeyValuePair<LMAIIFAKIDH.HCOCHLLPMMM, EKLGPJFIFEA> item in HMJCAHFPKIP.AMGAEAOMKOD)
		{
			EABIJIEJCMK.set_Item(item.Key, new EKLGPJFIFEA(item.Key));
			EABIJIEJCMK.get_Item(item.Key).IDAGOFHHMCK(0u);
			LEIBKBFDMPC.set_Item(item.Key, true);
		}
		Transform transform = HELHNKHPJAG.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (LMAIIFAKIDH.HCOCHLLPMMM value in Enum.GetValues(typeof(LMAIIFAKIDH.HCOCHLLPMMM)))
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num + 1) ? HELHNKHPJAG.GHHMGPGKEBD() : transform.GetChild(num + 1));
			PMCEDEAKFAN pMCEDEAKFAN = null;
			if (num >= MCPKMOPBJFD.Count)
			{
				pMCEDEAKFAN = new PMCEDEAKFAN(transform2);
				MCPKMOPBJFD.Add(pMCEDEAKFAN);
			}
			else
			{
				pMCEDEAKFAN = MCPKMOPBJFD.get_Item(num);
			}
			pMCEDEAKFAN.PKBKGFGNFBL(new PMCEDEAKFAN.HOGNBNBABFN(value, num));
			pMCEDEAKFAN.DCPJBDCKODF(HANJDDONHJK);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		foreach (LMAIIFAKIDH.HCOCHLLPMMM value2 in Enum.GetValues(typeof(LMAIIFAKIDH.HCOCHLLPMMM)))
		{
			HDBHKJKNAJI(value2);
			NANDDEADDKK(value2);
			JPPGPOGJGKO(value2);
		}
	}

	private void HANJDDONHJK(PMCEDEAKFAN.HOGNBNBABFN HDGPKOPOEAA)
	{
		KKLMLNDKKEL = true;
		FNCHLPBPLNE = 0u;
		FDAMOBAPCLI = HDGPKOPOEAA.CEIDLMNPHOJ;
		foreach (PMCEDEAKFAN item in MCPKMOPBJFD)
		{
			item.JINJIGPGHJA(JLDANEKNAAH: true);
		}
		MCPKMOPBJFD.get_Item(HDGPKOPOEAA.NDOEMGDEDKM).JINJIGPGHJA(JLDANEKNAAH: false);
		ACBCHLGHOPM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HDPPBCBKKMA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftBtnNum");
		FCMMDMGJCJB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Handbook");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		PHKOHPDLHAE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Decorate");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HELHNKHPJAG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		MDBOIIFEBFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftBtnTitle");
		OKPKDFCMEJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftBtnRedPoint");
		FHNPCCMGGCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NewCatTip");
		NOKNHKMALPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewCat");
		FJADGODFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Decorate");
		HAOKHINDNBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Confirm");
		EJMOPLNPLEK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_New");
	}

	private void GCBFIAJIJFO()
	{
		var (value, value2, value3) = HMJCAHFPKIP.FFFHAEOGGNI(EOFDLAOIPKE.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne), EOFDLAOIPKE.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo), EOFDLAOIPKE.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree));
		OLMAHOBMNCI.set_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne, value);
		OLMAHOBMNCI.set_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo, value2);
		OLMAHOBMNCI.set_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree, value3);
		HINJCHBCLPP();
	}

	private void DHKANLEIBBF()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (DKMPBJMMCAM == null)
		{
			if (NKCENCHAGEP != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(275076));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(275075));
			}
			return;
		}
		IPOJEBHGBGJ++;
		int item = 0;
		int item2 = 0;
		int item3 = 0;
		if (EABIJIEJCMK.ContainsKey(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne))
		{
			item = (int)EABIJIEJCMK.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne).KLKCBNIDKIC.HFECNFHCGGM;
		}
		if (EABIJIEJCMK.ContainsKey(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo))
		{
			item2 = (int)EABIJIEJCMK.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo).KLKCBNIDKIC.HFECNFHCGGM;
		}
		if (EABIJIEJCMK.ContainsKey(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree))
		{
			item3 = (int)EABIJIEJCMK.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree).KLKCBNIDKIC.HFECNFHCGGM;
		}
		HMJCAHFPKIP.EIAIOPDOEBN(DKMPBJMMCAM.ODOOGKNMLHD, new List<int> { item, item2, item3 });
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new NLLHCJIDGGK(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private void FPCIJEDIHCP(bool JMIBAFKJDJF)
	{
		if (CAMHANDDCHL != null)
		{
			CAMHANDDCHL.KJKHOEOBEPE(JMIBAFKJDJF);
		}
		if (BJEAMFEHHOM != JMIBAFKJDJF)
		{
			if (JMIBAFKJDJF)
			{
				if (!NOKNHKMALPF.gameObject.activeSelf)
				{
					NOKNHKMALPF.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				else
				{
					EJMOPLNPLEK.SetTrigger("FadeIn");
				}
			}
			else
			{
				EJMOPLNPLEK.SetTrigger("FadeOut");
			}
		}
		BJEAMFEHHOM = JMIBAFKJDJF;
	}

	private void JPPGPOGJGKO(LMAIIFAKIDH.HCOCHLLPMMM CADAPICFEHC)
	{
		PMCEDEAKFAN pMCEDEAKFAN = MCPKMOPBJFD.get_Item((int)(CADAPICFEHC - 1));
		pMCEDEAKFAN.KOLLOHEBLOO(JMIBAFKJDJF: false);
		pMCEDEAKFAN.ENEEFKIHGAH(JMIBAFKJDJF: false);
		if (OLMAHOBMNCI.ContainsKey(CADAPICFEHC))
		{
			foreach (MGEBOGFNPFB item in OLMAHOBMNCI.get_Item(CADAPICFEHC))
			{
				if (item.HFECNFHCGGM != 0 && item.IGDJIDFKLLN)
				{
					pMCEDEAKFAN.ENEEFKIHGAH(JMIBAFKJDJF: true);
					break;
				}
			}
		}
		if (!EOFDLAOIPKE.ContainsKey(CADAPICFEHC))
		{
			return;
		}
		foreach (MGEBOGFNPFB item2 in EOFDLAOIPKE.get_Item(CADAPICFEHC))
		{
			if (item2.NJDMPAIDLJC())
			{
				pMCEDEAKFAN.KOLLOHEBLOO(JMIBAFKJDJF: true);
				break;
			}
		}
	}

	private void AMMGGECKAHE(NLLHCJIDGGK.PJKOEMJOPBP PPKFBMGCGIP, bool OMLNPAOMJBO)
	{
		if (!OMLNPAOMJBO && !LEIBKBFDMPC.get_Item(FDAMOBAPCLI))
		{
			return;
		}
		MAMPJIILABA = PPKFBMGCGIP.NBCKKKBHCKK.HFECNFHCGGM;
		EABIJIEJCMK.get_Item(FDAMOBAPCLI).IDAGOFHHMCK(MAMPJIILABA);
		if (!OMLNPAOMJBO || KKLMLNDKKEL)
		{
			DGMLCANGGEB();
			KKLMLNDKKEL = false;
		}
		foreach (KeyValuePair<int, NLLHCJIDGGK> item in BMEHADJGDOK)
		{
			if (item.Value.IAPCEFLIAHD.NBCKKKBHCKK.HFECNFHCGGM == PPKFBMGCGIP.NBCKKKBHCKK.HFECNFHCGGM)
			{
				item.Value.JINJIGPGHJA(JLDANEKNAAH: false);
				FNCHLPBPLNE = item.Value.IAPCEFLIAHD.NBCKKKBHCKK.HFECNFHCGGM;
			}
			else
			{
				item.Value.JINJIGPGHJA(JLDANEKNAAH: true);
			}
			MPPHJMBANPC(item.Value, item.Value.IAPCEFLIAHD.NBCKKKBHCKK);
		}
		if (!OMLNPAOMJBO)
		{
			HENLEOGHKEI();
		}
		if (!OMLNPAOMJBO)
		{
			NODHMDHAAHI(PPKFBMGCGIP);
		}
		foreach (LMAIIFAKIDH.HCOCHLLPMMM value in Enum.GetValues(typeof(LMAIIFAKIDH.HCOCHLLPMMM)))
		{
			HDBHKJKNAJI(value);
			JPPGPOGJGKO(value);
		}
	}

	private void JIMPIPMBHGD(bool JMIBAFKJDJF)
	{
		ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FDNIBPPDOOK(103u);
		if (!(activityKittycafe2ArticleModel == null))
		{
			activityKittycafe2ArticleModel.AKDDMOLDNOI().GBNCDMBLKMC().transform.KJKHOEOBEPE(JMIBAFKJDJF);
		}
	}

	private void HINJCHBCLPP()
	{
		if (EOFDLAOIPKE.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<LMAIIFAKIDH.HCOCHLLPMMM, List<MGEBOGFNPFB>> item in OLMAHOBMNCI)
		{
			LMAIIFAKIDH.HCOCHLLPMMM key = item.Key;
			List<MGEBOGFNPFB> value = item.Value;
			if (!EOFDLAOIPKE.ContainsKey(key))
			{
				continue;
			}
			foreach (MGEBOGFNPFB item2 in EOFDLAOIPKE.get_Item(key))
			{
				item2.PPGPGKPDDNJ(EELENKHFHHC: false);
				foreach (MGEBOGFNPFB item3 in value)
				{
					item3.PPGPGKPDDNJ(EELENKHFHHC: true);
					if (item3.HFECNFHCGGM == item2.HFECNFHCGGM)
					{
						item2.PPGPGKPDDNJ(EELENKHFHHC: true);
						break;
					}
				}
			}
		}
	}

	private void IEDPLGKKKJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IOINEFBMIFJ = true;
	}

	protected unsafe override float JOAAKFCOFED()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between I4 and Unknown
		//IL_0012: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)checked((short)unchecked((nint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 8)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (5 < (int)/*Error near IL_000c: ldarga 28 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0014: Stack underflow*/ > ((float[])/*Error near IL_0012: Stack underflow*/)[*(float*)(nint)/*Error near IL_0011: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override bool HCDKEKMLENA()
	{
		bool flag = IPOJEBHGBGJ <= 0;
		if (flag)
		{
			IPOJEBHGBGJ = 0;
		}
		return flag;
	}

	public EGOMOPIGNMJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	private void MFEHBAJCBHP()
	{
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		OKPKDFCMEJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (AODFIJKINIM item in HMJCAHFPKIP.PICIEEPDBKE)
		{
			if (item.NJDMPAIDLJC())
			{
				HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: true);
				OKPKDFCMEJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
		}
		MDBOIIFEBFO.text = HOMJKCMHFCE.OEFJKLGKDEC(275059);
		HDPPBCBKKMA.text = $"{HMJCAHFPKIP.MPFLCGONHCP()}/{HMJCAHFPKIP.BNAAJIMDNFG}";
	}

	private void MBECDEMCAJP()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			HMJCAHFPKIP.FJHNFOBCJCG(EABIJIEJCMK);
			PDOCNHDPILG.DBMKKEFBMDF(string.Format(LKPKEOCIFAI.FJHELPGOLFH(275053).NHIJNFCHPLL.EFBNCCHMFCE));
		}
	}

	private void HENLEOGHKEI()
	{
		(DKMPBJMMCAM, NKCENCHAGEP) = HMJCAHFPKIP.KMGHJBPIEOB(EABIJIEJCMK);
		if (DKMPBJMMCAM != null)
		{
			OKPOPFMACJK = true;
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.NNGNKBKJBEJ(DKMPBJMMCAM);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.DNCLGOMHABB(JLDANEKNAAH: true);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.BDFLGNPDBEC(MGAENHIMKNK: true);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.JMLGINOHNMJ(MGAENHIMKNK: false);
			FPCIJEDIHCP(JMIBAFKJDJF: true);
		}
		else if (NKCENCHAGEP != null)
		{
			OKPOPFMACJK = false;
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.NNGNKBKJBEJ(NKCENCHAGEP);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.DNCLGOMHABB(JLDANEKNAAH: true);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.BDFLGNPDBEC(MGAENHIMKNK: false);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.JMLGINOHNMJ(MGAENHIMKNK: true);
			FPCIJEDIHCP(JMIBAFKJDJF: false);
		}
		else
		{
			OKPOPFMACJK = false;
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.NNGNKBKJBEJ(0u);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.DNCLGOMHABB(JLDANEKNAAH: false);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.BDFLGNPDBEC(MGAENHIMKNK: false);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.JMLGINOHNMJ(MGAENHIMKNK: true);
			FPCIJEDIHCP(JMIBAFKJDJF: false);
		}
	}

	private void FEOKGDDIPBL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<uint> list = IHIJNGMLPPK.NGKDJOAJPGD as List<uint>;
		if (list.Count == 0)
		{
			return;
		}
		OKPOPFMACJK = false;
		NJIAKKDOEAB.OGILPHFFEEF lCHDHKPOFMB = new NJIAKKDOEAB.OGILPHFFEEF(list, MFKKEAGIFLC);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeCatGetDialog, lCHDHKPOFMB);
		if (MFKKEAGIFLC)
		{
			IPOJEBHGBGJ++;
		}
		MFKKEAGIFLC = false;
		MFEHBAJCBHP();
		foreach (LMAIIFAKIDH.HCOCHLLPMMM value in Enum.GetValues(typeof(LMAIIFAKIDH.HCOCHLLPMMM)))
		{
			HDBHKJKNAJI(value);
		}
	}

	private void FMCLMDEAEJG(GameObject PJIBLJBPEAO)
	{
	}

	private void NODHMDHAAHI(NLLHCJIDGGK.PJKOEMJOPBP PPKFBMGCGIP)
	{
		if (PPKFBMGCGIP != null)
		{
			if (PPKFBMGCGIP.NBCKKKBHCKK.HFECNFHCGGM != 0)
			{
				LEIBKBFDMPC.set_Item(FDAMOBAPCLI, false);
			}
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DecorationManager.JJGNOFILHPN(PPKFBMGCGIP.LHAIBOHNLMI, PPKFBMGCGIP.NBCKKKBHCKK);
		}
	}

	private void BMEGMOIFNIP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MFKKEAGIFLC = true;
	}

	private void ACBCHLGHOPM()
	{
		EOFDLAOIPKE.set_Item(FDAMOBAPCLI, HMJCAHFPKIP.BCFOHHJOMFI(EOFDLAOIPKE.get_Item(FDAMOBAPCLI)));
		CMKMNMPAKDE.NDHGHLJMJKB = EOFDLAOIPKE.get_Item(FDAMOBAPCLI).Count;
		CMKMNMPAKDE.CHHMMJAGMHA();
		uint num = EABIJIEJCMK.get_Item(FDAMOBAPCLI).KLKCBNIDKIC.HFECNFHCGGM;
		if (num == 0 && BMEHADJGDOK.Count > 0)
		{
			FNCHLPBPLNE = BMEHADJGDOK.get_Item(0).IAPCEFLIAHD.NBCKKKBHCKK.HFECNFHCGGM;
			BMEHADJGDOK.get_Item(0).GCHPNANEPAO(OMLNPAOMJBO: true);
		}
		else
		{
			if (num == 0)
			{
				return;
			}
			foreach (KeyValuePair<int, NLLHCJIDGGK> item in BMEHADJGDOK)
			{
				if (item.Value.IAPCEFLIAHD.NBCKKKBHCKK.HFECNFHCGGM == num)
				{
					FNCHLPBPLNE = num;
					item.Value.GCHPNANEPAO(OMLNPAOMJBO: true);
				}
			}
		}
	}

	protected unsafe override float GOHGCLHMAKJ()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between I4 and Unknown
		//IL_0012: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)checked((short)unchecked((nint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 8)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (5 < (int)/*Error near IL_000c: ldarga 28 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0014: Stack underflow*/ > ((float[])/*Error near IL_0012: Stack underflow*/)[*(float*)(nint)/*Error near IL_0011: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void HDBHKJKNAJI(LMAIIFAKIDH.HCOCHLLPMMM CADAPICFEHC)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OHBCJDJDILK();
		EAIELJDFLDI();
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		NOKNHKMALPF.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLMKNPCIAIB(IHNIGKKFKBL.OnKittyCafeUpgrade, BMEGMOIFNIP);
		MLMKNPCIAIB(IHNIGKKFKBL.OnGetNewCat, FEOKGDDIPBL);
		MLMKNPCIAIB(IHNIGKKFKBL.OnItemSpineLoaded, IKCCJOEAAPH);
		MLMKNPCIAIB(IHNIGKKFKBL.OnProsperToSpot, IEDPLGKKKJB);
	}

	private void IKCCJOEAAPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LMAIIFAKIDH.HCOCHLLPMMM key = (LMAIIFAKIDH.HCOCHLLPMMM)DKMPBDOFJNA.PGLIFEADPLM;
		if (LEIBKBFDMPC.ContainsKey(key))
		{
			LEIBKBFDMPC.set_Item(key, true);
		}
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
		UIContainer uIContainer = MHCKECCEIAH.KLMMJOECDIE(FJADGODFCCE);
		PHKOHPDLHAE = uIContainer.BAELAHFIHKD();
		PHKOHPDLHAE.onClick.RemoveAllListeners();
		PHKOHPDLHAE.onClick.AddListener(MBECDEMCAJP);
		UIContainer uIContainer2 = MHCKECCEIAH.KLMMJOECDIE(HAOKHINDNBO);
		EKLHLCICAGO = uIContainer2.BAELAHFIHKD();
		EKLHLCICAGO.onClick.RemoveAllListeners();
		EKLHLCICAGO.onClick.AddListener(DHKANLEIBBF);
		LuaBindingNew component = uIContainer2.HFMJBAMEBMN.GetComponent<LuaBindingNew>();
		CAMHANDDCHL = component.GMBACJEEACH<RectTransform>("mTrans_ImgTips");
		if (CAMHANDDCHL != null)
		{
			CAMHANDDCHL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(FCMMDMGJCJB).onClick = FMCLMDEAEJG;
	}

	private void DGMLCANGGEB()
	{
		MGEBOGFNPFB cBEPNEGIIAF = EABIJIEJCMK.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne).KLKCBNIDKIC;
		MGEBOGFNPFB lCFJLLIAECH = EABIJIEJCMK.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo).KLKCBNIDKIC;
		MGEBOGFNPFB dENHEJBBCAO = EABIJIEJCMK.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree).KLKCBNIDKIC;
		var (value, value2, value3) = HMJCAHFPKIP.MMFKDKGDLLP(cBEPNEGIIAF, lCFJLLIAECH, dENHEJBBCAO, EOFDLAOIPKE.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne), EOFDLAOIPKE.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo), EOFDLAOIPKE.get_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree));
		OLMAHOBMNCI.set_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotOne, value);
		OLMAHOBMNCI.set_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo, value2);
		OLMAHOBMNCI.set_Item(LMAIIFAKIDH.HCOCHLLPMMM.SpotThree, value3);
		HINJCHBCLPP();
	}

	private void MPPHJMBANPC(NLLHCJIDGGK MPAEEPBKAFK, MGEBOGFNPFB CBOHJKCHHDE)
	{
		MPAEEPBKAFK.ENEEFKIHGAH(JMIBAFKJDJF: false);
		foreach (MGEBOGFNPFB item in OLMAHOBMNCI.get_Item(FDAMOBAPCLI))
		{
			if (CBOHJKCHHDE.HFECNFHCGGM != 0 && item.HFECNFHCGGM == CBOHJKCHHDE.HFECNFHCGGM && item.IGDJIDFKLLN)
			{
				MPAEEPBKAFK.ENEEFKIHGAH(JMIBAFKJDJF: true);
				break;
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void MJHBKPKEOCC(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void NANDDEADDKK(LMAIIFAKIDH.HCOCHLLPMMM CPFAPHMPBIA)
	{
		NODHMDHAAHI(new NLLHCJIDGGK.PJKOEMJOPBP(0, new MGEBOGFNPFB(0u), CPFAPHMPBIA));
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MFKKEAGIFLC = false;
		LEIBKBFDMPC.Clear();
		DKMPBJMMCAM = null;
		NKCENCHAGEP = null;
		NOKNHKMALPF.KJKHOEOBEPE(JLDANEKNAAH: false);
		MFEHBAJCBHP();
		GCBFIAJIJFO();
		foreach (KeyValuePair<LMAIIFAKIDH.HCOCHLLPMMM, EKLGPJFIFEA> item in HMJCAHFPKIP.AMGAEAOMKOD)
		{
			EABIJIEJCMK.set_Item(item.Key, new EKLGPJFIFEA(item.Key));
			EABIJIEJCMK.get_Item(item.Key).IDAGOFHHMCK(0u);
			LEIBKBFDMPC.set_Item(item.Key, true);
		}
		foreach (LMAIIFAKIDH.HCOCHLLPMMM value in Enum.GetValues(typeof(LMAIIFAKIDH.HCOCHLLPMMM)))
		{
			HDBHKJKNAJI(value);
			NANDDEADDKK(value);
			JPPGPOGJGKO(value);
		}
		if (MCPKMOPBJFD.Count > 0)
		{
			MCPKMOPBJFD.get_Item(0).GCHPNANEPAO();
		}
		HENLEOGHKEI();
		IPOJEBHGBGJ--;
	}
}
