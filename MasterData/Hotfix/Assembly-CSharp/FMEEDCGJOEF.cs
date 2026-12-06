using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMEEDCGJOEF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class GGODFDOJIPN
	{
		public string _WeaknessPath;

		public FMEEDCGJOEF _003C_003E4__this;

		public GGODFDOJIPN()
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

		internal DEAENJKIFML LOLAHEANDMD()
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(_WeaknessPath);
			gameObject.transform.SetParent(_003C_003E4__this.OOMGHBBPAOJ);
			DEAENJKIFML dEAENJKIFML = new DEAENJKIFML(gameObject.transform, _003C_003E4__this.OOMGHBBPAOJ);
			dEAENJKIFML.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			dEAENJKIFML.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			dEAENJKIFML.IIOABMACGMK.transform.localScale = Vector3.one;
			dEAENJKIFML.AGHHMENBCAK(IDJOLHPECMD: true);
			return dEAENJKIFML;
		}
	}

	private Player FOKCCMBPPMC;

	private float KMOCPKNAJMC;

	private BHGLPFBJCGE PPPLKBHOBDO;

	private JBKHCNECBAE BFJBPDCANAE;

	private HMBEMCIMHAD JJNKLBGBJHP;

	private int OELJNLAFBFF;

	private float NLGDFFDEMPI = 10f;

	private bool GFBNAJPNPNK;

	private global::OEKGBMGBGED<DEAENJKIFML> IDCAJFMCBOB;

	private RectTransform OOMGHBBPAOJ;

	private List<PAJHHBEOKAA> OHIACPAJOMG = new List<PAJHHBEOKAA>();

	private uint CAFDLKHGGLG;

	private float[] MBLDCINPMPA = new float[2] { -220f, 220f };

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform CEIIDCLGEDH;

	private Text AEAEMNGPIFA;

	private Text GEABHAKNBNK;

	private Text NMKAEOOJCOO;

	private Text AMFPGGLMNAH;

	private Text JLANDIPLNBF;

	private Text GFDGICNIDEC;

	private GFButton FFMKONOGMHJ;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Button BPJDMFOAAJP;

	private ScrollListChild KAJIADBBMCL;

	private ScrollListChild BIJEGFPKCGO;

	private SmoothMask FPOCFCDCGFN;

	private RectTransform MLENOFHAEAG;

	private RectTransform CFELDGEBBLP;

	private RectTransform BPHOHGJFFDP;

	private RectTransform AOEMPFFGJGB;

	private Text MJMIPKLNPOA;

	private Text PHEINKKJJNB;

	private RectTransform LLBJLDPMPIC;

	private Animator LBFGINDOIDB;

	private Animator KNLOEPNJDIK;

	private RectTransform CJFGBEHPGAK;

	private Button MPOCBDBOELO;

	private Button GBKJDPBKHKK;

	private void COPMIECPJEM(GameObject PJIBLJBPEAO)
	{
		LoggerHelper.Info("===OnExitRight");
		OELJNLAFBFF = 0;
		GFBNAJPNPNK = false;
	}

	private void LJIPPOPFDJA()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Finish && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration != null && !MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.ILJLENLMHEA && Input.GetKeyUp(KeyCode.Escape))
		{
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Playing)
			{
				LIKGPBPHAHE(null);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DHKJKNJJDAA>(LODPNJFOIBN.UIMotorcyclePauseDialog)?.IAHHPJOPKEJ();
			}
		}
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Playing || !(FOKCCMBPPMC != null))
		{
			return;
		}
		if (Input.GetKeyUp(KeyCode.Q) && FOKCCMBPPMC.JNOLPIDOFGP() && !FOKCCMBPPMC.isCrashing)
		{
			FOKCCMBPPMC.JHPODMNBCBF();
		}
		if (Input.GetKeyUp(KeyCode.Space) || (GFInput.GetMouseButtonUp(0) && GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile))
		{
			FOKCCMBPPMC.NALHCDFIFHB();
		}
		if (Input.GetKeyUp(KeyCode.E) || (GFInput.GetMouseButtonUp(1) && GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile))
		{
			FOKCCMBPPMC.aircraft.attacker.FHNOPIJEJMA();
		}
		if (!GFBNAJPNPNK)
		{
			if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
			{
				OELJNLAFBFF = 1;
			}
			else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
			{
				OELJNLAFBFF = 2;
			}
			else
			{
				OELJNLAFBFF = 0;
			}
		}
	}

	private void FJPOOIEPCLP(GameObject PJIBLJBPEAO)
	{
		LoggerHelper.Info("===OnEnterRight");
		OELJNLAFBFF = 2;
		GFBNAJPNPNK = true;
	}

	protected override void ALOHINJCNFG()
	{
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		base.ALOHINJCNFG();
	}

	public DEAENJKIFML LAHKEDPGFHL()
	{
		return IDCAJFMCBOB.FFIDBACBGBP();
	}

	private void DPCLOLJANFO()
	{
		uint num = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.killEnemyScore + MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.collectedTokenScore;
		MJMIPKLNPOA.text = num.ToString();
		if (num > CAFDLKHGGLG)
		{
			NCCKANCBJDP(num - CAFDLKHGGLG);
		}
		CAFDLKHGGLG = num;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
		foreach (KeyValuePair<DEAENJKIFML, bool> item in IDCAJFMCBOB.BDOIMJIIIEI)
		{
			item.Key.MHEEICBDOEE();
		}
		foreach (PAJHHBEOKAA item2 in OHIACPAJOMG)
		{
			item2.MHEEICBDOEE();
		}
		PDAMNNPCIGP.IMKGPOMMNEO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB)
		{
			return;
		}
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Finish && !Cursor.visible)
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
		LJIPPOPFDJA();
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Playing)
		{
			return;
		}
		GLCCJLLDMAE();
		FCECADLGIDO();
		DPCLOLJANFO();
		if (FOKCCMBPPMC != null)
		{
			float eEIKNMOMHDJ = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.GPDEHJNMBHH();
			AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(530030), MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.JMFGPJIIGAC(eEIKNMOMHDJ));
			float num = FOKCCMBPPMC.curSpeed * (float)LKPKEOCIFAI.EHHLMFOMGHO.IKNIJCCFKDB;
			GFDGICNIDEC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(530032), num.ToString("F0"));
			if (FOKCCMBPPMC.isCrashing)
			{
				LBFGINDOIDB.SetInteger("Switch", 2);
			}
			else if (FOKCCMBPPMC.curSpeed < FOKCCMBPPMC.minNormalSpeed)
			{
				LBFGINDOIDB.SetInteger("Switch", 0);
			}
			else
			{
				LBFGINDOIDB.SetInteger("Switch", 1);
			}
			if (OELJNLAFBFF == 1)
			{
				LoggerHelper.Info("player.turnState = PlayerTurnState.Left;");
				FOKCCMBPPMC.turnState = NIMKFGGHHFI.Left;
			}
			else if (OELJNLAFBFF == 2)
			{
				LoggerHelper.Info("player.turnState = PlayerTurnState.Right;");
				FOKCCMBPPMC.turnState = NIMKFGGHHFI.Right;
			}
			else
			{
				LoggerHelper.Info("player.turnState = PlayerTurnState.Straight;");
				FOKCCMBPPMC.turnState = NIMKFGGHHFI.Straight;
			}
			float num2 = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.BCCCINBLGGG();
			FPOCFCDCGFN.FillAmount = num2;
			float x = Mathf.Lerp(MBLDCINPMPA[0], MBLDCINPMPA[1], num2);
			Vector3 localPosition = CJFGBEHPGAK.localPosition;
			localPosition.x = x;
			CJFGBEHPGAK.localPosition = localPosition;
		}
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			MLENOFHAEAG.KJKHOEOBEPE(JLDANEKNAAH: false);
			CFELDGEBBLP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			MLENOFHAEAG.KJKHOEOBEPE(JLDANEKNAAH: true);
			CFELDGEBBLP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PPPLKBHOBDO.LKOLLIOIEBI();
		BFJBPDCANAE.LKOLLIOIEBI();
		JJNKLBGBJHP.LKOLLIOIEBI();
	}

	public void NCCKANCBJDP(uint FNADCHOKJMC)
	{
		LLBJLDPMPIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		LLBJLDPMPIC.KJKHOEOBEPE(JLDANEKNAAH: true);
		PHEINKKJJNB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(530055), FNADCHOKJMC);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CEIIDCLGEDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NameplateRoot");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GEABHAKNBNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeAdd");
		NMKAEOOJCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Countdown");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GFDGICNIDEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Speed");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		BPJDMFOAAJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Crash");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		FPOCFCDCGFN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpProgress");
		MLENOFHAEAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PC");
		CFELDGEBBLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnMove");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		AOEMPFFGJGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimeAdd");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		PHEINKKJJNB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreAdd");
		LLBJLDPMPIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScoreAdd");
		LBFGINDOIDB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpSpeed");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		MPOCBDBOELO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RemoteAttack");
		GBKJDPBKHKK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BasicAttack");
	}

	private void LFHDFJCMPLB(GameObject PJIBLJBPEAO)
	{
		LoggerHelper.Info("===OnEnterLeft");
		OELJNLAFBFF = 1;
		GFBNAJPNPNK = true;
	}

	public void NJEHKMLKKHG(float HJGAABAMKDL)
	{
		AOEMPFFGJGB.KJKHOEOBEPE(JLDANEKNAAH: false);
		AOEMPFFGJGB.KJKHOEOBEPE(JLDANEKNAAH: true);
		GEABHAKNBNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(530033), (int)HJGAABAMKDL);
	}

	private void FCECADLGIDO()
	{
		float num = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.DPNHHMCGAOC();
		TimeSpan timeSpan = TimeSpan.FromSeconds(num);
		string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
		AEAEMNGPIFA.text = text;
		bool flag = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameModel == IIFPPDIEINH.Endless && num <= NLGDFFDEMPI;
		BPHOHGJFFDP.KJKHOEOBEPE(flag);
		if (flag)
		{
			NMKAEOOJCOO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(530031), (int)num);
		}
	}

	private void JCHPMADNODJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HCEENIKJHIC();
	}

	private void GLCCJLLDMAE()
	{
		if (!(KMOCPKNAJMC > 0f) || !(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - KMOCPKNAJMC < 1f))
		{
			KMOCPKNAJMC = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		}
	}

	public FMEEDCGJOEF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public void FDKIFBOMNDA()
	{
		FOKCCMBPPMC = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		HCEENIKJHIC();
		FPOCFCDCGFN.KJKHOEOBEPE(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameModel == IIFPPDIEINH.Normal);
	}

	protected override void FAGHHFMMNLH()
	{
		GGODFDOJIPN CS_0024_003C_003E8__locals5 = new GGODFDOJIPN();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(NDHJMEADGPD).onEnter = LFHDFJCMPLB;
		ButtonEventTriggerListener.GMBACJEEACH(NDHJMEADGPD).onExit = HOFAKHPFPDO;
		ButtonEventTriggerListener.GMBACJEEACH(NMLPJKFKOEG).onEnter = FJPOOIEPCLP;
		ButtonEventTriggerListener.GMBACJEEACH(NMLPJKFKOEG).onExit = COPMIECPJEM;
		MLMKNPCIAIB(DCEIPOEGDNK.OnAircraftLevelUp, JCHPMADNODJ);
		MLMKNPCIAIB(DCEIPOEGDNK.OnGameFinish, FOEBANLEGGM);
		GameObject gameObject = new GameObject("WeaknessRoot");
		OOMGHBBPAOJ = gameObject.AddComponent<RectTransform>();
		OOMGHBBPAOJ.SetParent(CEIIDCLGEDH);
		OOMGHBBPAOJ.MDCAEBBOIKK();
		CS_0024_003C_003E8__locals5._WeaknessPath = "ActivityMiniGame/Motorcycle/MotorcycleGameWeakness.prefab";
		IDCAJFMCBOB = new global::OEKGBMGBGED<DEAENJKIFML>(() =>
		{
			GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(CS_0024_003C_003E8__locals5._WeaknessPath);
			gameObject2.transform.SetParent(CS_0024_003C_003E8__locals5._003C_003E4__this.OOMGHBBPAOJ);
			DEAENJKIFML dEAENJKIFML = new DEAENJKIFML(gameObject2.transform, CS_0024_003C_003E8__locals5._003C_003E4__this.OOMGHBBPAOJ);
			dEAENJKIFML.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			dEAENJKIFML.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			dEAENJKIFML.IIOABMACGMK.transform.localScale = Vector3.one;
			dEAENJKIFML.AGHHMENBCAK(IDJOLHPECMD: true);
			return dEAENJKIFML;
		}, (DEAENJKIFML item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: true);
		}, (DEAENJKIFML item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		PPPLKBHOBDO = new BHGLPFBJCGE(BPJDMFOAAJP.transform);
		BFJBPDCANAE = new JBKHCNECBAE(GBKJDPBKHKK.transform);
		JJNKLBGBJHP = new HMBEMCIMHAD(MPOCBDBOELO.transform);
		for (int num = 0; num < 3; num++)
		{
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(BIJEGFPKCGO.GHHMGPGKEBD());
			switch (num)
			{
			case 0:
				pAJHHBEOKAA.NHAONKJBFNO("ESC");
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(530035));
				break;
			case 1:
				pAJHHBEOKAA.NHAONKJBFNO("A");
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(530038));
				break;
			case 2:
				pAJHHBEOKAA.NHAONKJBFNO("D");
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(530040));
				break;
			}
			OHIACPAJOMG.Add(pAJHHBEOKAA);
		}
		AOEMPFFGJGB.KJKHOEOBEPE(JLDANEKNAAH: false);
		LLBJLDPMPIC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void JCNGIGOJFHE(DEAENJKIFML OIAPNLFMIFI)
	{
		IDCAJFMCBOB.BCBFIPBDBGO(OIAPNLFMIFI);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FOEBANLEGGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void HOFAKHPFPDO(GameObject PJIBLJBPEAO)
	{
		LoggerHelper.Info("===OnExitLeft");
		OELJNLAFBFF = 0;
		GFBNAJPNPNK = false;
	}

	public void DMEDNFJOOPF(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcyclePauseDialog);
	}

	private void HCEENIKJHIC()
	{
	}
}
