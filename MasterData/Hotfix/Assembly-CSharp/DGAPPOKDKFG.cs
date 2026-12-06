using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LobbyMinigame.PlatformJump;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DGAPPOKDKFG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int BIKOKPIFGGN;

	private int CDEDAPAFMPH = AOGLCHJDKLP.CDEDAPAFMPH;

	private int CFPDINLKEEA;

	private bool IHODFFPEPLG;

	private bool JLBBPNCLMOE;

	private static readonly int MCHCBNJDIDL = Animator.StringToHash("FadeIn");

	private static readonly int LECKKOBJBPK = Animator.StringToHash("FadeOut");

	private static readonly int CMFFLGGDAAK = Animator.StringToHash("Light");

	private static readonly int GKJPMNAEEOP = Animator.StringToHash("Disabled");

	private AJKNCHEJGEA EKCAMALEPGF;

	private bool ECPOOEDNDJE;

	private List<JNOJKLHMDCC> LJFPCICDKAM = new List<JNOJKLHMDCC>();

	private AJKNCHEJGEA OANJDKHFIHP;

	private bool OMKONBELACA;

	private RectTransform BFCMMAENDLH;

	private Animator JFLKPCEJCDD;

	private RectTransform AOPMBJGEDCN;

	private RectTransform MEOGFMKBIIP;

	private List<Transform> IDMGJPKEJJL = new List<Transform>();

	private static readonly int PJNJABLDHBH = 5;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Button KPBJACDFIHO;

	private Button BFNCAAMGEJO;

	private RectTransform GDCLFGKKIAJ;

	private RectTransform PMLPNPNCOHM;

	private RectTransform NEPBLBJCOOK;

	private ScrollListChild MKOBPOBLFIB;

	private Text IKMIHKKMLFG;

	private GFButton PPEJLJCAKEJ;

	private Animator EILLHMAANLB;

	private Animator FBGANAJCDFB;

	private RectTransform BEIGJFKGGCI;

	private Canvas FJIHJNLPBKJ;

	private Animator IIKGEJODNGC;

	private ScrollListChild HEFMGEINOLK;

	private ScrollListChild GDOJCBACNAC;

	public uint KPMIMLNDNJN => MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.EJDPDLJHBNN;

	private static Camera CHDILGJOOFN
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ >= 3L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private void DKDAIAKCIAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ECPOOEDNDJE = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		if (!ECPOOEDNDJE)
		{
			for (int i = 0; i < LJFPCICDKAM.Count; i++)
			{
				LJFPCICDKAM.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
	}

	private void EFOBEEACFGC(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.PMOGJAMIGLD();
	}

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

	protected override void FALCDMCOLAO()
	{
		if (EKCAMALEPGF != null)
		{
			EKCAMALEPGF.OFCHJEBIIKP();
			EKCAMALEPGF = null;
		}
		if (OANJDKHFIHP != null)
		{
			OANJDKHFIHP.OFCHJEBIIKP();
			OANJDKHFIHP = null;
		}
		foreach (JNOJKLHMDCC item in LJFPCICDKAM)
		{
			item.MHEEICBDOEE();
		}
		LJFPCICDKAM.Clear();
		Object.Destroy(BFCMMAENDLH);
		IDMGJPKEJJL.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(JPPHILIDLOJ.doodleScore, NLAJPEPBMEL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(JPPHILIDLOJ.doodleBossApproach, OGJGIJFBOPK);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void DNHDBIPFCLM(object BPHHALPPCME)
	{
		EILLHMAANLB.ResetTrigger(MCHCBNJDIDL);
		EILLHMAANLB.SetTrigger(LECKKOBJBPK);
	}

	private void JKKCCKKHPFN(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.JNCFLLOHLFH();
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.ODOOMGNLDHG();
	}

	private void MHAGNHNCDIK(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.JNCFLLOHLFH();
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.BCADCFKMANG();
	}

	private void GKELJNLADJF()
	{
		BFCMMAENDLH = GDOJCBACNAC.AGKMMNILDEP();
		LuaBindingNew componentInChildren = BFCMMAENDLH.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFLKPCEJCDD = componentInChildren.GMBACJEEACH<Animator>("mAnimator_DoodleJumpBulletItem");
		AOPMBJGEDCN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpBullet");
		MEOGFMKBIIP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpBulletList");
		BFCMMAENDLH.SetParent(MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.transform);
		BFCMMAENDLH.localScale = new Vector3(0.015f, 0.015f, 0.015f);
		BFCMMAENDLH.localPosition = new Vector3(0f, 1f, 0f);
		IDMGJPKEJJL.Add(AOPMBJGEDCN.Find("Trans_ImgIcon"));
		for (int i = 1; i < PJNJABLDHBH; i++)
		{
			Transform transform = ((MEOGFMKBIIP.childCount > i) ? MEOGFMKBIIP.GetChild(i) : Object.Instantiate(AOPMBJGEDCN, MEOGFMKBIIP, worldPositionStays: true));
			IDMGJPKEJJL.Add(transform.Find("Trans_ImgIcon"));
		}
	}

	private void NLAJPEPBMEL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CFPDINLKEEA = Mathf.RoundToInt((int)IHIJNGMLPPK.PGLIFEADPLM);
		bool flag = BIKOKPIFGGN > 0 && CFPDINLKEEA > BIKOKPIFGGN;
		if (JLBBPNCLMOE != flag)
		{
			JLBBPNCLMOE = flag;
			if (JLBBPNCLMOE)
			{
				IIKGEJODNGC.ResetTrigger(LECKKOBJBPK);
				IIKGEJODNGC.SetTrigger(MCHCBNJDIDL);
			}
			else
			{
				IIKGEJODNGC.ResetTrigger(MCHCBNJDIDL);
				IIKGEJODNGC.SetTrigger(LECKKOBJBPK);
			}
		}
		if (CFPDINLKEEA > CDEDAPAFMPH)
		{
			CFPDINLKEEA = CDEDAPAFMPH;
		}
		ALECGJNLLNK.text = $"{CFPDINLKEEA}";
	}

	private void MHIFKEBDCJF(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.EBFOMAAHKMO();
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.NAPJPMMFFEP();
	}

	private void OHIMOEBFFBL(GameObject PJIBLJBPEAO)
	{
		if (KPMIMLNDNJN != 0)
		{
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.EKBNBEAODNN();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KPBJACDFIHO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnJumpLeft");
		BFNCAAMGEJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnJumpRight");
		GDCLFGKKIAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BossHint");
		PMLPNPNCOHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HighScore");
		NEPBLBJCOOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mobile");
		MKOBPOBLFIB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_PC");
		IKMIHKKMLFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddNum");
		PPEJLJCAKEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Aim");
		EILLHMAANLB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpAddNum");
		FBGANAJCDFB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Aim");
		BEIGJFKGGCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyDirectionContent");
		FJIHJNLPBKJ = EBPOFLJGDIC.GMBACJEEACH<Canvas>("mCanvas_EnemyDirectionContent");
		IIKGEJODNGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_NewScore");
		HEFMGEINOLK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_EnemyDirectionContent");
		GDOJCBACNAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBulle");
	}

	private void PJFPPKKDLBP()
	{
		if (KPMIMLNDNJN != 0)
		{
			FBGANAJCDFB.ResetTrigger(GKJPMNAEEOP);
			FBGANAJCDFB.SetTrigger(CMFFLGGDAAK);
			PPEJLJCAKEJ.interactable = true;
		}
		else
		{
			FBGANAJCDFB.ResetTrigger(CMFFLGGDAAK);
			FBGANAJCDFB.SetTrigger(GKJPMNAEEOP);
			PPEJLJCAKEJ.interactable = false;
		}
		CJJABCMBAHC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IHODFFPEPLG = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		NEPBLBJCOOK.gameObject.SetActive(!IHODFFPEPLG);
		MKOBPOBLFIB.gameObject.SetActive(IHODFFPEPLG);
		if (!IHODFFPEPLG)
		{
			MHCKECCEIAH.DCCGIKDBLPO(KPBJACDFIHO).onDown = MHIFKEBDCJF;
			MHCKECCEIAH.DCCGIKDBLPO(KPBJACDFIHO).onUp = JKKCCKKHPFN;
			MHCKECCEIAH.DCCGIKDBLPO(BFNCAAMGEJO).onDown = DGMMHPAIHCO;
			MHCKECCEIAH.DCCGIKDBLPO(BFNCAAMGEJO).onUp = MHAGNHNCDIK;
		}
		else
		{
			Transform oFMKLHPPIGG = MKOBPOBLFIB.GHHMGPGKEBD();
			LIBLJCNFOAD(oFMKLHPPIGG, "A", HOMJKCMHFCE.OEFJKLGKDEC(3220012));
			Transform oFMKLHPPIGG2 = MKOBPOBLFIB.GHHMGPGKEBD();
			LIBLJCNFOAD(oFMKLHPPIGG2, "D", HOMJKCMHFCE.OEFJKLGKDEC(3220013));
			Transform oFMKLHPPIGG3 = MKOBPOBLFIB.GHHMGPGKEBD();
			LIBLJCNFOAD(oFMKLHPPIGG3, "Space", HOMJKCMHFCE.OEFJKLGKDEC(3220014));
		}
		EILLHMAANLB.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		GKELJNLADJF();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LIKGPBPHAHE;
		MHCKECCEIAH.DCCGIKDBLPO(PPEJLJCAKEJ).onDown = OHIMOEBFFBL;
		MHCKECCEIAH.DCCGIKDBLPO(PPEJLJCAKEJ).onUp = EFOBEEACFGC;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, FFMKONOGMHJ);
		PJFPPKKDLBP();
	}

	private void EJHDBMEAJIN()
	{
		if (!ECPOOEDNDJE)
		{
			return;
		}
		List<LobbyPlatformJumpEnemy> listEnemy = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.listEnemy;
		for (int i = 0; i < listEnemy.Count; i++)
		{
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy = listEnemy.get_Item(0);
			JNOJKLHMDCC jNOJKLHMDCC;
			if (i < LJFPCICDKAM.Count)
			{
				jNOJKLHMDCC = LJFPCICDKAM.get_Item(i);
			}
			else
			{
				jNOJKLHMDCC = new JNOJKLHMDCC(HEFMGEINOLK.GHHMGPGKEBD());
				jNOJKLHMDCC.LPGHBBNLIFA(FJIHJNLPBKJ, BEIGJFKGGCI.rect);
				LJFPCICDKAM.Add(jNOJKLHMDCC);
			}
			jNOJKLHMDCC.OFNKIHNFOCO(lobbyPlatformJumpEnemy.transform.position);
		}
		for (int j = listEnemy.Count; j < LJFPCICDKAM.Count; j++)
		{
			LJFPCICDKAM.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void JEOHLELNDNK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = Mathf.RoundToInt((int)IHIJNGMLPPK.PGLIFEADPLM);
		IKMIHKKMLFG.text = $"+{num}";
		if (EKCAMALEPGF == null)
		{
			EILLHMAANLB.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			EKCAMALEPGF.OFCHJEBIIKP();
		}
		EILLHMAANLB.ResetTrigger(LECKKOBJBPK);
		EILLHMAANLB.SetTrigger(MCHCBNJDIDL);
		EKCAMALEPGF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.3f, (object BPHHALPPCME) =>
		{
			EILLHMAANLB.ResetTrigger(MCHCBNJDIDL);
			EILLHMAANLB.SetTrigger(LECKKOBJBPK);
		});
	}

	private void DGMMHPAIHCO(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.EBFOMAAHKMO();
		MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.DHAGIPEBMCK();
	}

	public DGAPPOKDKFG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NGHOELNANMG = true;
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CJJABCMBAHC()
	{
		uint num = KPMIMLNDNJN;
		OMKONBELACA = num != 0;
		if (OMKONBELACA)
		{
			BFCMMAENDLH.gameObject.SetActive(value: true);
			JFLKPCEJCDD.ResetTrigger(LECKKOBJBPK);
			JFLKPCEJCDD.SetTrigger(MCHCBNJDIDL);
			for (int i = 0; i < num; i++)
			{
				IDMGJPKEJJL.get_Item(i).gameObject.SetActive(value: true);
			}
			for (int j = (int)num; j < PJNJABLDHBH; j++)
			{
				IDMGJPKEJJL.get_Item(j).gameObject.SetActive(value: false);
			}
		}
		else
		{
			JFLKPCEJCDD.ResetTrigger(MCHCBNJDIDL);
			JFLKPCEJCDD.SetTrigger(LECKKOBJBPK);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JJHMDBNFLGB();
		Singleton<MessageSystemEx>.Instance.AddListener(JPPHILIDLOJ.doodleScore, NLAJPEPBMEL);
		Singleton<MessageSystemEx>.Instance.AddListener(JPPHILIDLOJ.doodleBossApproach, OGJGIJFBOPK);
		MLMKNPCIAIB(JPPHILIDLOJ.doodleItem, JEOHLELNDNK);
		MLMKNPCIAIB(JPPHILIDLOJ.doodleButtletCountChanged, NOCLFNCOANB);
		MLMKNPCIAIB(JPPHILIDLOJ.doodleShowEnemyPosition, DKDAIAKCIAB);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		EJHDBMEAJIN();
	}

	private void LIBLJCNFOAD(Transform OFMKLHPPIGG, string CEMJENOOJFB, string LOFOELMBDBM)
	{
		LuaBindingNew component = OFMKLHPPIGG.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<PCKeyComponent>("mPCKey").LPGHBBNLIFA().text = CEMJENOOJFB;
		component.GMBACJEEACH<Text>("mText_Show").text = LOFOELMBDBM;
	}

	private void NOCLFNCOANB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PJFPPKKDLBP();
	}

	private void JJHMDBNFLGB()
	{
		BIKOKPIFGGN = (int)Singleton<CELCHKNHOEB>.Instance.MGOPBLGIHCE;
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodlePause, true, null);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40057, CFPDINLKEEA);
	}

	private void OGJGIJFBOPK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GDCLFGKKIAJ.gameObject.SetActive(value: false);
		GDCLFGKKIAJ.gameObject.SetActive(value: true);
	}
}
