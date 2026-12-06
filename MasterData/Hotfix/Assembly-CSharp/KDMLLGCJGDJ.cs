using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World.Model;
using LogEngine;
using UniRx;
using UnityEngine;

public class KDMLLGCJGDJ
{
	private enum OLBKPKFKEDE
	{
		Idle,
		StartingRun,
		Running,
		AligningRunStop,
		StoppingRun,
		Walking
	}

	private struct MFFIMGMJECB
	{
		public bool LKIANDNBKLM;

		public bool ILFNCMAGALK;
	}

	[CompilerGenerated]
	private sealed class PLEBDEBIFFP
	{
		public Animator animator;

		public AnimatorOverrideController overrideController;

		public AnimationClip idleClip;

		public AnimationClip runClip;

		public RuntimeAnimatorController animatorController;

		public PLEBDEBIFFP()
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

		internal void GKPOECPHHPL()
		{
			if (animator != null && animator.runtimeAnimatorController == overrideController)
			{
				animator.runtimeAnimatorController = null;
			}
			Object.Destroy(overrideController);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(idleClip);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(runClip);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(animatorController);
		}
	}

	private LobbyCharacterController LBMHMAJPAPD;

	private Animator IOLNINABNNA;

	private BGOHOLAGDDL AEMDBAEHJHI;

	private FILGEFGAMGE DDLGCIBHPKD;

	private int FONEHOPJFBB;

	private int HILCKJDIPLJ;

	private int EDJLGMEOFMK;

	private int GAPGODMLCLJ;

	private int EEHMMOBBOGI;

	private int NFNDMPHDIDP;

	private int HLCLDEAJEOO;

	private int BHAPKHDGKMJ;

	private int DNPINEOOOKK;

	private int ACEHKGNAHEM;

	private int HAHBDFDAHOD;

	private int OGFKNMCJNFI;

	private int HCAPLMJNFFE;

	private int CGCHDCIFFHC;

	private int MBNDGDKIEND;

	private int MKMAGOMAFLG;

	private float DIFMKGHNIHN;

	private bool KMPLMANCPNJ;

	private bool BLKOKNPKBCF;

	private float EJGHBKGNPLE;

	private float DBPKFCFOOFK;

	private Vector3 GBDEKABFKOE;

	private Vector3 FIPEINPAIOB;

	private bool EAMKIJBHBKD;

	private bool PPJCOFFEDEP;

	private bool IHEKANILAIL;

	private OLBKPKFKEDE JINELBDKIKA;

	private bool MEDHKJEKEDD;

	private float COGIMMINEAM;

	private bool LNHEDIJDJIF;

	private bool PAJNMOCLNBK;

	private bool BPGKHHFKNCA;

	private bool PLMPONJOMIF;

	private bool AKLMNGOKCKE;

	private float PLABDEIBFGE;

	private float PEJBBCCLNLA;

	private float CNEFMEDKKCE;

	private MFFIMGMJECB PCFNKAHNNCC;

	private RuntimeAnimatorController LODNPNOPBNK;

	private SerialDisposable CJFIBPODODD;

	private readonly EMIJDLKGHOF FPPKPBOODEM = new EMIJDLKGHOF();

	private float CKPJGNEDJNN(out bool EDGPKJLGHCH, out bool GFJLLMPNJAK)
	{
		EDGPKJLGHCH = false;
		GFJLLMPNJAK = false;
		float num = FPPKPBOODEM.JNBOMIBIFGK;
		if (num <= 0f)
		{
			return 0f;
		}
		GFJLLMPNJAK = MBMBJDIMEJK();
		float value = (GFJLLMPNJAK ? LBMHMAJPAPD.WalkQuickTapLeftLoopPhase : LBMHMAJPAPD.WalkQuickTapRightLoopPhase);
		EDGPKJLGHCH = true;
		return Mathf.Repeat(Mathf.Clamp01(value) * num - Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration), num);
	}

	private float AKAHIDLEFPJ(bool OIIDDNCOAHC)
	{
		if (!OIIDDNCOAHC || !AEMDBAEHJHI.JDFHBKJLFAC)
		{
			return LBMHMAJPAPD.AnimationBlendChangeRate;
		}
		return LBMHMAJPAPD.SprintStartAnimationBlendChangeRate;
	}

	private bool GEPIKNOLEOM()
	{
		return COGIMMINEAM > 0f;
	}

	private float DBLLLIKIDGF()
	{
		return Mathf.Max(0.05f, Mathf.Abs(LBMHMAJPAPD.SprintSpeed) * 0.02f);
	}

	private bool LLFPHJIMPJL(int JEKIDGCPMBD, string BJJOMCGHLOM)
	{
		return LLFPHJIMPJL(JEKIDGCPMBD, BJJOMCGHLOM, LBMHMAJPAPD.StartReleaseFadeDuration, 0f);
	}

	private bool LBCAODEEEOK(float JPJCJDLPNCF, out bool FIJBIOJDJDK)
	{
		bool flag = FPPKPBOODEM.NCPJDFJKEME;
		bool flag2 = FPPKPBOODEM.NAHLMFCGNHO;
		if (!flag && !flag2)
		{
			FIJBIOJDJDK = false;
			return false;
		}
		if (!flag)
		{
			FIJBIOJDJDK = false;
			return true;
		}
		if (!flag2)
		{
			FIJBIOJDJDK = true;
			return true;
		}
		float num = FJEFGJPNOBP(JPJCJDLPNCF, JKNEEILCFLJ(FIJBIOJDJDK: true));
		float num2 = FJEFGJPNOBP(JPJCJDLPNCF, JKNEEILCFLJ(FIJBIOJDJDK: false));
		FIJBIOJDJDK = num <= num2;
		return true;
	}

	private bool PBLFLMHKMGB()
	{
		if (!IOLNINABNNA.IsInTransition(0))
		{
			return IOLNINABNNA.GetCurrentAnimatorStateInfo(0).fullPathHash == OGFKNMCJNFI;
		}
		return false;
	}

	public void LPGHBBNLIFA(LobbyCharacterController OINGEAGOEFI, Animator JODIKCJCEIP, BGOHOLAGDDL CJEJGALPPKL, FILGEFGAMGE PLCPKFDFEGJ)
	{
		FJHGIAJKIMA(OINGEAGOEFI);
		LBMHMAJPAPD = OINGEAGOEFI;
		IOLNINABNNA = JODIKCJCEIP;
		AEMDBAEHJHI = CJEJGALPPKL;
		DDLGCIBHPKD = PLCPKFDFEGJ;
		DBPKFCFOOFK = LKPKEOCIFAI.IHMIGPPBMCB.APOHOLINDIN;
		IHEKANILAIL = false;
		JINELBDKIKA = OLBKPKFKEDE.Idle;
		MEDHKJEKEDD = false;
		COGIMMINEAM = 0f;
		LNHEDIJDJIF = false;
		PAJNMOCLNBK = false;
		BPGKHHFKNCA = false;
		PLMPONJOMIF = false;
		AKLMNGOKCKE = false;
		PLABDEIBFGE = 0f;
		PEJBBCCLNLA = 0f;
		PCFNKAHNNCC = default;
		PPJCOFFEDEP = false;
		if (IOLNINABNNA != null)
		{
			NGAMEMCGLLO();
			GIPEGNIDOID();
		}
	}

	private bool MBMBJDIMEJK()
	{
		if (PCFNKAHNNCC.LKIANDNBKLM)
		{
			return !PCFNKAHNNCC.ILFNCMAGALK;
		}
		return false;
	}

	private void EPDHOBCNGFO()
	{
		if (IHEKANILAIL)
		{
			return;
		}
		if (LBMHMAJPAPD.currentMoveState == ICFJNIIILKJ.FreeMove && !LBMHMAJPAPD.IFAEGHIGJOI() && PBLFLMHKMGB())
		{
			if (!KMPLMANCPNJ)
			{
				KMPLMANCPNJ = true;
				EJGHBKGNPLE = 0f;
			}
		}
		else if (KMPLMANCPNJ)
		{
			KMPLMANCPNJ = false;
			DBPKFCFOOFK = LKPKEOCIFAI.IHMIGPPBMCB.APOHOLINDIN;
		}
		if (!KMPLMANCPNJ)
		{
			return;
		}
		EJGHBKGNPLE += Time.deltaTime;
		if (EJGHBKGNPLE < DBPKFCFOOFK)
		{
			return;
		}
		IOLNINABNNA.SetTrigger(HILCKJDIPLJ);
		KMPLMANCPNJ = false;
		BLKOKNPKBCF = true;
		AnimatorOverrideController animatorOverrideController = IOLNINABNNA.runtimeAnimatorController as AnimatorOverrideController;
		if (animatorOverrideController == null)
		{
			return;
		}
		AnimationClip[] animationClips = animatorOverrideController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip != null && animationClip.name.Contains("_LongIdle"))
			{
				DBPKFCFOOFK = (float)LKPKEOCIFAI.IHMIGPPBMCB.APOHOLINDIN + animationClip.length;
				break;
			}
		}
	}

	private void CCAHBPHGONC()
	{
		DIFMKGHNIHN = 0f;
		IOLNINABNNA.SetFloat(FONEHOPJFBB, 0f);
		if (!LLFPHJIMPJL(OGFKNMCJNFI, "Idle", LBMHMAJPAPD.LocomotionReturnFadeDuration, 0f))
		{
			IOLNINABNNA.SetTrigger(BHAPKHDGKMJ);
		}
	}

	private void KNDNEIKHBBK()
	{
		IOLNINABNNA.ResetTrigger(EDJLGMEOFMK);
		IOLNINABNNA.ResetTrigger(GAPGODMLCLJ);
		IOLNINABNNA.ResetTrigger(EEHMMOBBOGI);
		LNHEDIJDJIF = false;
		PAJNMOCLNBK = false;
		PLMPONJOMIF = false;
		COGIMMINEAM = Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration);
		float fEKANJNJFLG = CKPJGNEDJNN(out var EDGPKJLGHCH, out var GFJLLMPNJAK);
		DIFMKGHNIHN = Mathf.Clamp01(0.5f * LBMHMAJPAPD.WalkAnimationSpeedScale);
		IOLNINABNNA.SetFloat(FONEHOPJFBB, DIFMKGHNIHN);
		if (!LLFPHJIMPJL(HAHBDFDAHOD, "Free Movement", LBMHMAJPAPD.StartReleaseFadeDuration, fEKANJNJFLG))
		{
			IOLNINABNNA.SetTrigger(NFNDMPHDIDP);
		}
		else if (EDGPKJLGHCH)
		{
			EEOKLMAFAEN(GFJLLMPNJAK);
		}
		OMEDIJBPLMH(OLBKPKFKEDE.Walking);
	}

	private bool LLFPHJIMPJL(int JEKIDGCPMBD, string BJJOMCGHLOM, float IKALFBEIPAJ, float FEKANJNJFLG)
	{
		if (!IOLNINABNNA.HasState(0, JEKIDGCPMBD))
		{
			LoggerHelper.Error("[LobbyCharacterAnimation] state not found: MainAction.Free Movement." + BJJOMCGHLOM);
			return false;
		}
		IOLNINABNNA.CrossFadeInFixedTime(JEKIDGCPMBD, Mathf.Max(0f, IKALFBEIPAJ), 0, Mathf.Max(0f, FEKANJNJFLG));
		return true;
	}

	private bool PEBJJPOFKBO(out bool FIJBIOJDJDK)
	{
		bool pLMPONJOMIF = PLMPONJOMIF;
		PLMPONJOMIF = false;
		if (NBCBBBFHCIK(out var GEGHENLENEF) && LBCAODEEEOK(GEGHENLENEF, out var FIJBIOJDJDK2) && FJEFGJPNOBP(GEGHENLENEF, JKNEEILCFLJ(FIJBIOJDJDK2)) <= BKCEBPODCFM())
		{
			FIJBIOJDJDK = FIJBIOJDJDK2;
		}
		else if (pLMPONJOMIF && NBCBBBFHCIK(out GEGHENLENEF))
		{
			FIJBIOJDJDK = KEBHJGOABAD(GEGHENLENEF, BPGKHHFKNCA);
		}
		else
		{
			FIJBIOJDJDK = (pLMPONJOMIF ? BPGKHHFKNCA : FHGLLOBCKCI());
		}
		if (FIJBIOJDJDK && !FPPKPBOODEM.NCPJDFJKEME && FPPKPBOODEM.NAHLMFCGNHO)
		{
			FIJBIOJDJDK = false;
		}
		else if (!FIJBIOJDJDK && !FPPKPBOODEM.NAHLMFCGNHO && FPPKPBOODEM.NCPJDFJKEME)
		{
			FIJBIOJDJDK = true;
		}
		PLABDEIBFGE = JKNEEILCFLJ(FIJBIOJDJDK);
		if (!(FIJBIOJDJDK ? FPPKPBOODEM.NCPJDFJKEME : FPPKPBOODEM.NAHLMFCGNHO))
		{
			return false;
		}
		return true;
	}

	private void APJGOCKBNFM()
	{
		bool flag = AEMDBAEHJHI.EIMGLKGHKFH;
		if (flag && !MEDHKJEKEDD)
		{
			COGIMMINEAM = Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration);
		}
		else
		{
			COGIMMINEAM = Mathf.Max(0f, COGIMMINEAM - Time.deltaTime);
		}
		MEDHKJEKEDD = flag;
	}

	public void Update()
	{
		if (!(IOLNINABNNA == null))
		{
			GIPEGNIDOID();
			if (LBMHMAJPAPD.currentMoveState == ICFJNIIILKJ.FreeMove)
			{
				IMHMPAFBGIC();
			}
			else
			{
				GGMBBFPLMHH();
			}
			EPDHOBCNGFO();
		}
	}

	public void ALODHPLDKMG(LobbyCharacterController OINGEAGOEFI, Animator JODIKCJCEIP, uint EFGNEKBGPIA)
	{
		PLEBDEBIFFP CS_0024_003C_003E8__locals20 = new PLEBDEBIFFP();
		CS_0024_003C_003E8__locals20.animator = JODIKCJCEIP;
		FJHGIAJKIMA(OINGEAGOEFI);
		LBMHMAJPAPD = OINGEAGOEFI;
		IOLNINABNNA = CS_0024_003C_003E8__locals20.animator;
		AEMDBAEHJHI = null;
		DDLGCIBHPKD = null;
		MKMAGOMAFLG = Animator.StringToHash("IsMoving");
		IHEKANILAIL = true;
		JINELBDKIKA = OLBKPKFKEDE.Idle;
		IOLNINABNNA.applyRootMotion = false;
		KEGGKOGGEIM dataById = LKPKEOCIFAI.HNGMNNBDMOL.GetDataById(EFGNEKBGPIA);
		CS_0024_003C_003E8__locals20.animatorController = Singleton<JIHMNDGPNMF>.Instance.POPHMBFOFKP();
		CS_0024_003C_003E8__locals20.idleClip = Singleton<JIHMNDGPNMF>.Instance.EEPNDPANCPK(dataById.PMDNIFEGFPI);
		CS_0024_003C_003E8__locals20.runClip = Singleton<JIHMNDGPNMF>.Instance.EEPNDPANCPK(dataById.JPOGOEFJAPA);
		CS_0024_003C_003E8__locals20.overrideController = new AnimatorOverrideController(CS_0024_003C_003E8__locals20.animatorController);
		CS_0024_003C_003E8__locals20.overrideController.set_Item("OtherIdle", CS_0024_003C_003E8__locals20.idleClip);
		CS_0024_003C_003E8__locals20.overrideController.set_Item("OtherRun", CS_0024_003C_003E8__locals20.runClip);
		IOLNINABNNA.runtimeAnimatorController = CS_0024_003C_003E8__locals20.overrideController;
		if (CJFIBPODODD == null)
		{
			CJFIBPODODD = new SerialDisposable().AddTo(OINGEAGOEFI);
		}
		CJFIBPODODD.Disposable = Disposable.Create(() =>
		{
			if (CS_0024_003C_003E8__locals20.animator != null && CS_0024_003C_003E8__locals20.animator.runtimeAnimatorController == CS_0024_003C_003E8__locals20.overrideController)
			{
				CS_0024_003C_003E8__locals20.animator.runtimeAnimatorController = null;
			}
			Object.Destroy(CS_0024_003C_003E8__locals20.overrideController);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals20.idleClip);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals20.runClip);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals20.animatorController);
		});
	}

	private void DAFGPANKLCN(bool LKCPJLLCGDE)
	{
		if (AEMDBAEHJHI.EIMGLKGHKFH)
		{
			if (LKCPJLLCGDE || JINELBDKIKA != OLBKPKFKEDE.Walking)
			{
				KNDNEIKHBBK();
			}
		}
		else if (JINELBDKIKA != OLBKPKFKEDE.StoppingRun && !GEPIKNOLEOM() && (JINELBDKIKA != OLBKPKFKEDE.Idle || (!IOLNINABNNA.IsInTransition(0) && IOLNINABNNA.GetCurrentAnimatorStateInfo(0).fullPathHash == HAHBDFDAHOD)))
		{
			CCAHBPHGONC();
			OMEDIJBPLMH(OLBKPKFKEDE.Idle);
		}
	}

	private bool NBCBBBFHCIK(out float GEGHENLENEF)
	{
		GEGHENLENEF = 0f;
		if (IOLNINABNNA.IsInTransition(0))
		{
			AnimatorStateInfo nextAnimatorStateInfo = IOLNINABNNA.GetNextAnimatorStateInfo(0);
			if (nextAnimatorStateInfo.fullPathHash == HAHBDFDAHOD)
			{
				GEGHENLENEF = Mathf.Repeat(nextAnimatorStateInfo.normalizedTime, 1f);
				return true;
			}
		}
		AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.fullPathHash != HAHBDFDAHOD)
		{
			return false;
		}
		GEGHENLENEF = Mathf.Repeat(currentAnimatorStateInfo.normalizedTime, 1f);
		return true;
	}

	private bool KEBHJGOABAD(float JPJCJDLPNCF, bool NFIADHDHNJO)
	{
		bool flag = FPPKPBOODEM.NCPJDFJKEME;
		bool flag2 = FPPKPBOODEM.NAHLMFCGNHO;
		if (!flag)
		{
			return false;
		}
		if (!flag2)
		{
			return true;
		}
		float lDHFKODFPEG = JKNEEILCFLJ(NFIADHDHNJO);
		float lDHFKODFPEG2 = JKNEEILCFLJ(!NFIADHDHNJO);
		float num = CJCLMBHLJCO(JPJCJDLPNCF, lDHFKODFPEG);
		float num2 = CJCLMBHLJCO(JPJCJDLPNCF, lDHFKODFPEG2);
		if (FJEFGJPNOBP(JPJCJDLPNCF, lDHFKODFPEG) <= BKCEBPODCFM())
		{
			return NFIADHDHNJO;
		}
		if (!(num <= num2))
		{
			return !NFIADHDHNJO;
		}
		return NFIADHDHNJO;
	}

	private float CAKKBMDEFLB(bool OIIDDNCOAHC)
	{
		if (!AEMDBAEHJHI.EIMGLKGHKFH)
		{
			return 0f;
		}
		if (OIIDDNCOAHC)
		{
			float num = Mathf.Clamp01(LBMHMAJPAPD.SprintAnimationSpeedScale);
			if (AEMDBAEHJHI.JDFHBKJLFAC)
			{
				float b = Mathf.Lerp(LBMHMAJPAPD.SprintStartAnimationMinBlend, 1f, Mathf.Clamp01(LBMHMAJPAPD.SprintStartAnimationBoost));
				num = Mathf.Max(num, b);
			}
			return num;
		}
		return Mathf.Clamp01(0.5f * LBMHMAJPAPD.WalkAnimationSpeedScale);
	}

	private void LINIACHPGAA()
	{
		AEMDBAEHJHI.HPGJKFLMCEB();
		if (JINELBDKIKA == OLBKPKFKEDE.AligningRunStop)
		{
			OMEDIJBPLMH(OLBKPKFKEDE.Running);
		}
		PEJBBCCLNLA = 0f;
	}

	private void CJIFFLLLLIF(bool FIJBIOJDJDK)
	{
		AEMDBAEHJHI.HPGJKFLMCEB();
		EEOKLMAFAEN(FIJBIOJDJDK);
		float fEKANJNJFLG = KCGPAAMIELH(FIJBIOJDJDK);
		if (FIJBIOJDJDK)
		{
			if (!LLFPHJIMPJL(CGCHDCIFFHC, "EndRunLeft", LBMHMAJPAPD.RunStopEnterFadeDuration, fEKANJNJFLG))
			{
				IOLNINABNNA.SetTrigger(GAPGODMLCLJ);
			}
		}
		else if (!LLFPHJIMPJL(MBNDGDKIEND, "EndRunRight", LBMHMAJPAPD.RunStopEnterFadeDuration, fEKANJNJFLG))
		{
			IOLNINABNNA.SetTrigger(EEHMMOBBOGI);
		}
		OMEDIJBPLMH(OLBKPKFKEDE.StoppingRun);
	}

	public void BNNMKONDEOI(float DHGMFPJDFNG)
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.SetFloat(DNPINEOOOKK, DHGMFPJDFNG);
			IOLNINABNNA.SetTrigger(ACEHKGNAHEM);
		}
	}

	private void IMHMPAFBGIC()
	{
		if (IHEKANILAIL)
		{
			IOLNINABNNA.SetBool(MKMAGOMAFLG, LBMHMAJPAPD.IFAEGHIGJOI());
			return;
		}
		if (AEMDBAEHJHI.EIMGLKGHKFH)
		{
			AKJKPDJIHLE();
		}
		bool flag = AEMDBAEHJHI.EIMGLKGHKFH && !MEDHKJEKEDD;
		bool flag2 = !AEMDBAEHJHI.EIMGLKGHKFH && MEDHKJEKEDD;
		if (flag)
		{
			LNHEDIJDJIF = false;
			PLMPONJOMIF = false;
			LINIACHPGAA();
		}
		else if (flag2)
		{
			LNHEDIJDJIF = AEMDBAEHJHI.ELOIOOHKJGL;
			if (LNHEDIJDJIF)
			{
				AEMDBAEHJHI.OAHCMLEPDHH();
			}
			PLMPONJOMIF = LNHEDIJDJIF && PAJNMOCLNBK && GEPIKNOLEOM();
		}
		APJGOCKBNFM();
		bool flag3 = AEMDBAEHJHI.FOMCHNDGCDG;
		float b = (KLKDOCPJHAF() ? DIFMKGHNIHN : CAKKBMDEFLB(flag3));
		float num = AKAHIDLEFPJ(flag3);
		DIFMKGHNIHN = Mathf.Lerp(DIFMKGHNIHN, b, Time.deltaTime * num);
		if (DIFMKGHNIHN < 0.01f)
		{
			DIFMKGHNIHN = 0f;
		}
		IOLNINABNNA.SetFloat(FONEHOPJFBB, DIFMKGHNIHN);
		if (AEMDBAEHJHI.EIMGLKGHKFH)
		{
			bool flag4 = (IOLNINABNNA.IsInTransition(0) ? (IOLNINABNNA.GetNextAnimatorStateInfo(0).fullPathHash == HAHBDFDAHOD) : (IOLNINABNNA.GetCurrentAnimatorStateInfo(0).fullPathHash == HAHBDFDAHOD));
			if ((!flag & flag4) && (JINELBDKIKA == OLBKPKFKEDE.Walking || JINELBDKIKA == OLBKPKFKEDE.Running || JINELBDKIKA == OLBKPKFKEDE.StartingRun))
			{
				OMEDIJBPLMH(flag3 ? OLBKPKFKEDE.Running : OLBKPKFKEDE.Walking);
			}
			else if (flag3)
			{
				MFLBKOLGEBE(flag);
			}
			else
			{
				DAFGPANKLCN(flag);
			}
		}
		else if (LNHEDIJDJIF || JINELBDKIKA == OLBKPKFKEDE.AligningRunStop || JINELBDKIKA == OLBKPKFKEDE.StoppingRun)
		{
			MFLBKOLGEBE(LKCPJLLCGDE: false);
		}
		else
		{
			DAFGPANKLCN(LKCPJLLCGDE: false);
		}
	}

	private void NGAMEMCGLLO()
	{
		FONEHOPJFBB = Animator.StringToHash("MoveSpeed");
		HILCKJDIPLJ = Animator.StringToHash("LongIdle");
		EDJLGMEOFMK = Animator.StringToHash("StartRun");
		GAPGODMLCLJ = Animator.StringToHash("EndRunLeft");
		EEHMMOBBOGI = Animator.StringToHash("EndRunRight");
		NFNDMPHDIDP = Animator.StringToHash("StartWalk");
		HLCLDEAJEOO = Animator.StringToHash("EndWalk");
		BHAPKHDGKMJ = Animator.StringToHash("Idle");
		DNPINEOOOKK = Animator.StringToHash("RotateAngle");
		ACEHKGNAHEM = Animator.StringToHash("Rotate");
		HAHBDFDAHOD = Animator.StringToHash("MainAction.Free Movement.Free Movement");
		OGFKNMCJNFI = Animator.StringToHash("MainAction.Free Movement.Idle");
		HCAPLMJNFFE = Animator.StringToHash("MainAction.Free Movement.RunStart");
		CGCHDCIFFHC = Animator.StringToHash("MainAction.Free Movement.EndRunLeft");
		MBNDGDKIEND = Animator.StringToHash("MainAction.Free Movement.EndRunRight");
	}

	private void ECLKNHPHDGF()
	{
		PEJBBCCLNLA += Time.deltaTime;
		bool flag = NBCBBBFHCIK(out var GEGHENLENEF);
		bool flag2 = PEJBBCCLNLA >= Mathf.Max(0f, LBMHMAJPAPD.RunStopPhaseAlignmentMaxDuration);
		bool flag3 = AEMDBAEHJHI.MCJPDMHCFAH <= DBLLLIKIDGF();
		if (!flag | flag2 | flag3)
		{
			if (flag && LBCAODEEEOK(GEGHENLENEF, out var FIJBIOJDJDK))
			{
				AKLMNGOKCKE = FIJBIOJDJDK;
			}
			CJIFFLLLLIF(AKLMNGOKCKE);
		}
		else
		{
			if (FLBKPGGJIPI(CNEFMEDKKCE, GEGHENLENEF, PLABDEIBFGE, BKCEBPODCFM()))
			{
				CJIFFLLLLIF(AKLMNGOKCKE);
			}
			CNEFMEDKKCE = GEGHENLENEF;
		}
	}

	private bool KLKDOCPJHAF()
	{
		if (AEMDBAEHJHI.EIMGLKGHKFH)
		{
			return false;
		}
		if (JINELBDKIKA != OLBKPKFKEDE.StartingRun && JINELBDKIKA != OLBKPKFKEDE.Running && JINELBDKIKA != OLBKPKFKEDE.AligningRunStop)
		{
			return JINELBDKIKA == OLBKPKFKEDE.StoppingRun;
		}
		return true;
	}

	private bool JOFLEEJJOGE()
	{
		if (PPJCOFFEDEP)
		{
			return EAMKIJBHBKD;
		}
		return GBDEKABFKOE.z >= FIPEINPAIOB.z;
	}

	private void EHKHMLCCJAO()
	{
		if (PEBJJPOFKBO(out var FIJBIOJDJDK))
		{
			CJIFFLLLLIF(FIJBIOJDJDK);
			return;
		}
		CCAHBPHGONC();
		OMEDIJBPLMH(OLBKPKFKEDE.Idle);
	}

	private void EEOKLMAFAEN(bool GFJLLMPNJAK)
	{
		PCFNKAHNNCC.LKIANDNBKLM = true;
		PCFNKAHNNCC.ILFNCMAGALK = GFJLLMPNJAK;
	}

	private void KEKEIDNOOKC()
	{
		if (LBMHMAJPAPD == null || DDLGCIBHPKD == null || LBMHMAJPAPD.currentMoveState != ICFJNIIILKJ.FreeMove || (!LBMHMAJPAPD.PPCOCNBAIKE() && JINELBDKIKA != OLBKPKFKEDE.StartingRun && JINELBDKIKA != OLBKPKFKEDE.Running && JINELBDKIKA != OLBKPKFKEDE.AligningRunStop))
		{
			return;
		}
		if (DDLGCIBHPKD.MELABMMKCFB != null)
		{
			GBDEKABFKOE = LBMHMAJPAPD.transform.InverseTransformPoint(DDLGCIBHPKD.MELABMMKCFB.solver.foot.transform.position);
		}
		if (DDLGCIBHPKD.FLENAPBJMKJ != null)
		{
			FIPEINPAIOB = LBMHMAJPAPD.transform.InverseTransformPoint(DDLGCIBHPKD.FLENAPBJMKJ.solver.foot.transform.position);
		}
		if (!(DDLGCIBHPKD.MELABMMKCFB == null) && !(DDLGCIBHPKD.FLENAPBJMKJ == null))
		{
			float num = GBDEKABFKOE.z - FIPEINPAIOB.z;
			if (!PPJCOFFEDEP || Mathf.Abs(num) >= Mathf.Max(0f, LBMHMAJPAPD.RunStopFootPhaseDeadZone))
			{
				EAMKIJBHBKD = num >= 0f;
				PPJCOFFEDEP = true;
			}
		}
	}

	private void ANHKJKILMIP()
	{
		IOLNINABNNA.ResetTrigger(NFNDMPHDIDP);
		IOLNINABNNA.ResetTrigger(HLCLDEAJEOO);
		IOLNINABNNA.ResetTrigger(GAPGODMLCLJ);
		IOLNINABNNA.ResetTrigger(EEHMMOBBOGI);
		LNHEDIJDJIF = false;
		PPJCOFFEDEP = false;
		PAJNMOCLNBK = false;
		BPGKHHFKNCA = false;
		PLMPONJOMIF = false;
		COGIMMINEAM = Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration);
		if (FPPKPBOODEM.ODBGJKLCNOG)
		{
			if (!LLFPHJIMPJL(HCAPLMJNFFE, "RunStart"))
			{
				IOLNINABNNA.SetTrigger(EDJLGMEOFMK);
			}
			OMEDIJBPLMH(OLBKPKFKEDE.StartingRun);
			return;
		}
		float fEKANJNJFLG = ALNBIGCHNJA();
		DIFMKGHNIHN = Mathf.Max(DIFMKGHNIHN, Mathf.Clamp01(LBMHMAJPAPD.SprintAnimationSpeedScale));
		IOLNINABNNA.SetFloat(FONEHOPJFBB, DIFMKGHNIHN);
		if (!LLFPHJIMPJL(HAHBDFDAHOD, "Free Movement", LBMHMAJPAPD.StartReleaseFadeDuration, fEKANJNJFLG))
		{
			PAJNMOCLNBK = false;
			IOLNINABNNA.SetTrigger(NFNDMPHDIDP);
		}
		else if (PAJNMOCLNBK)
		{
			EEOKLMAFAEN(BPGKHHFKNCA);
		}
		OMEDIJBPLMH(OLBKPKFKEDE.Running);
	}

	private float KCGPAAMIELH(bool FIJBIOJDJDK)
	{
		float value = (FIJBIOJDJDK ? LBMHMAJPAPD.RunStopLeftEntryNormalizedTime : LBMHMAJPAPD.RunStopRightEntryNormalizedTime);
		float num = (FIJBIOJDJDK ? FPPKPBOODEM.KNBJJHCPFDK : FPPKPBOODEM.HACMBALHJMN);
		return Mathf.Max(0f, num * Mathf.Clamp01(value));
	}

	private void AKJKPDJIHLE()
	{
		if (BLKOKNPKBCF)
		{
			IOLNINABNNA.ResetTrigger(HILCKJDIPLJ);
			CCAHBPHGONC();
			BLKOKNPKBCF = false;
			KMPLMANCPNJ = false;
		}
	}

	public void KBIEPEIGKDF()
	{
		KEKEIDNOOKC();
	}

	private float BKCEBPODCFM()
	{
		return Mathf.Clamp(LBMHMAJPAPD.RunStopPhaseMatchTolerance, 0f, 0.2f);
	}

	private bool FHGLLOBCKCI()
	{
		if (!NBCBBBFHCIK(out var GEGHENLENEF))
		{
			return JOFLEEJJOGE();
		}
		bool flag = FPPKPBOODEM.NCPJDFJKEME;
		bool flag2 = FPPKPBOODEM.NAHLMFCGNHO;
		if (!flag)
		{
			return false;
		}
		if (!flag2)
		{
			return true;
		}
		float num = CJCLMBHLJCO(GEGHENLENEF, JKNEEILCFLJ(FIJBIOJDJDK: true));
		float num2 = CJCLMBHLJCO(GEGHENLENEF, JKNEEILCFLJ(FIJBIOJDJDK: false));
		return num <= num2;
	}

	private void MFLBKOLGEBE(bool LKCPJLLCGDE)
	{
		if (AEMDBAEHJHI.EIMGLKGHKFH)
		{
			if (LKCPJLLCGDE || JINELBDKIKA == OLBKPKFKEDE.Idle || JINELBDKIKA == OLBKPKFKEDE.Walking)
			{
				ANHKJKILMIP();
			}
			else if (JINELBDKIKA == OLBKPKFKEDE.StartingRun && !IOLNINABNNA.IsInTransition(0) && IOLNINABNNA.GetCurrentAnimatorStateInfo(0).fullPathHash == HAHBDFDAHOD)
			{
				OMEDIJBPLMH(OLBKPKFKEDE.Running);
			}
		}
		else if (LNHEDIJDJIF && JINELBDKIKA != OLBKPKFKEDE.AligningRunStop && JINELBDKIKA != OLBKPKFKEDE.StoppingRun)
		{
			if (!GEPIKNOLEOM())
			{
				if (JINELBDKIKA == OLBKPKFKEDE.Running)
				{
					OAHCMLEPDHH();
				}
				else
				{
					EHKHMLCCJAO();
				}
			}
		}
		else if (JINELBDKIKA == OLBKPKFKEDE.AligningRunStop)
		{
			ECLKNHPHDGF();
		}
		else if (JINELBDKIKA == OLBKPKFKEDE.StoppingRun && PBLFLMHKMGB())
		{
			OMEDIJBPLMH(OLBKPKFKEDE.Idle);
		}
	}

	private void FJHGIAJKIMA(LobbyCharacterController OINGEAGOEFI)
	{
		if (CJFIBPODODD != null)
		{
			if (LBMHMAJPAPD != OINGEAGOEFI)
			{
				CJFIBPODODD.Dispose();
				CJFIBPODODD = null;
			}
			else
			{
				CJFIBPODODD.Disposable = null;
			}
		}
	}

	private float ALNBIGCHNJA()
	{
		float num = FPPKPBOODEM.KGLCGBLDEBO;
		if (num <= 0f)
		{
			return 0f;
		}
		float value;
		if (FPPKPBOODEM.NCPJDFJKEME && FPPKPBOODEM.NAHLMFCGNHO)
		{
			BPGKHHFKNCA = MBMBJDIMEJK();
			value = (BPGKHHFKNCA ? LBMHMAJPAPD.RunStopLeftLoopPhase : LBMHMAJPAPD.RunStopRightLoopPhase);
		}
		else if (FPPKPBOODEM.NAHLMFCGNHO)
		{
			BPGKHHFKNCA = false;
			value = LBMHMAJPAPD.RunStopRightLoopPhase;
		}
		else
		{
			if (!FPPKPBOODEM.NCPJDFJKEME)
			{
				return 0f;
			}
			BPGKHHFKNCA = true;
			value = LBMHMAJPAPD.RunStopLeftLoopPhase;
		}
		PAJNMOCLNBK = true;
		return Mathf.Repeat(Mathf.Clamp01(value) * num - Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration), num);
	}

	private static float FJEFGJPNOBP(float JPJCJDLPNCF, float LDHFKODFPEG)
	{
		return Mathf.Abs(Mathf.DeltaAngle(JPJCJDLPNCF * 360f, LDHFKODFPEG * 360f)) / 360f;
	}

	public void GGMBBFPLMHH()
	{
		if (!(IOLNINABNNA == null))
		{
			if (IHEKANILAIL)
			{
				IOLNINABNNA.SetBool(MKMAGOMAFLG, value: false);
				return;
			}
			DIFMKGHNIHN = 0f;
			KMPLMANCPNJ = false;
			EJGHBKGNPLE = 0f;
			JINELBDKIKA = OLBKPKFKEDE.Idle;
			MEDHKJEKEDD = false;
			COGIMMINEAM = 0f;
			LNHEDIJDJIF = false;
			PAJNMOCLNBK = false;
			BPGKHHFKNCA = false;
			PLMPONJOMIF = false;
			AKLMNGOKCKE = false;
			PLABDEIBFGE = 0f;
			PEJBBCCLNLA = 0f;
			PPJCOFFEDEP = false;
			AEMDBAEHJHI?.HPGJKFLMCEB();
			IOLNINABNNA.SetFloat(FONEHOPJFBB, 0f);
			IOLNINABNNA.ResetTrigger(EDJLGMEOFMK);
			IOLNINABNNA.ResetTrigger(GAPGODMLCLJ);
			IOLNINABNNA.ResetTrigger(EEHMMOBBOGI);
			IOLNINABNNA.ResetTrigger(NFNDMPHDIDP);
			IOLNINABNNA.ResetTrigger(HLCLDEAJEOO);
		}
	}

	private void GIPEGNIDOID()
	{
		RuntimeAnimatorController runtimeAnimatorController = IOLNINABNNA.runtimeAnimatorController;
		if ((object)LODNPNOPBNK != runtimeAnimatorController)
		{
			LODNPNOPBNK = runtimeAnimatorController;
			FPPKPBOODEM.OOBMAFNFHCM(LODNPNOPBNK);
			PCFNKAHNNCC = default;
			AEMDBAEHJHI?.NGGFJOAIIHF(!FPPKPBOODEM.ODBGJKLCNOG && FPPKPBOODEM.KGLCGBLDEBO > 0f && (FPPKPBOODEM.NCPJDFJKEME || FPPKPBOODEM.NAHLMFCGNHO), FPPKPBOODEM.JNBOMIBIFGK > 0f);
			LoggerHelper.Info("[LobbyCharacterAnimation] controller=" + LODNPNOPBNK?.name + ", " + $"runStart={FPPKPBOODEM.ODBGJKLCNOG}, " + $"runLoopDuration={FPPKPBOODEM.KGLCGBLDEBO:F3}, " + $"walkLoopDuration={FPPKPBOODEM.JNBOMIBIFGK:F3}, " + $"runStopLeft={FPPKPBOODEM.NCPJDFJKEME}, " + $"runStopRight={FPPKPBOODEM.NAHLMFCGNHO}");
		}
	}

	private static bool FLBKPGGJIPI(float PLCLFOBCJIF, float JPJCJDLPNCF, float LDHFKODFPEG, float MFFPMCGLOIO)
	{
		if (!(FJEFGJPNOBP(JPJCJDLPNCF, LDHFKODFPEG) <= MFFPMCGLOIO))
		{
			return CJCLMBHLJCO(PLCLFOBCJIF, LDHFKODFPEG) <= CJCLMBHLJCO(PLCLFOBCJIF, JPJCJDLPNCF);
		}
		return true;
	}

	private void OAHCMLEPDHH()
	{
		if (!PEBJJPOFKBO(out AKLMNGOKCKE))
		{
			CCAHBPHGONC();
			OMEDIJBPLMH(OLBKPKFKEDE.Idle);
			return;
		}
		PLABDEIBFGE = JKNEEILCFLJ(AKLMNGOKCKE);
		PEJBBCCLNLA = 0f;
		AEMDBAEHJHI.OAHCMLEPDHH();
		OMEDIJBPLMH(OLBKPKFKEDE.AligningRunStop);
		NBCBBBFHCIK(out CNEFMEDKKCE);
		ECLKNHPHDGF();
	}

	public void GHCJNBAFOOM()
	{
		if (IOLNINABNNA != null)
		{
			if (IHEKANILAIL)
			{
				IOLNINABNNA.SetBool(MKMAGOMAFLG, value: false);
			}
			else
			{
				CCAHBPHGONC();
			}
		}
	}

	private static float CJCLMBHLJCO(float JPJCJDLPNCF, float LDHFKODFPEG)
	{
		return Mathf.Repeat(LDHFKODFPEG - JPJCJDLPNCF, 1f);
	}

	private float JKNEEILCFLJ(bool FIJBIOJDJDK)
	{
		return Mathf.Repeat(FIJBIOJDJDK ? LBMHMAJPAPD.RunStopLeftLoopPhase : LBMHMAJPAPD.RunStopRightLoopPhase, 1f);
	}

	private void OMEDIJBPLMH(OLBKPKFKEDE OHBNHBNACFK)
	{
		JINELBDKIKA = OHBNHBNACFK;
		if (OHBNHBNACFK == OLBKPKFKEDE.Idle)
		{
			AEMDBAEHJHI?.HPGJKFLMCEB();
			LNHEDIJDJIF = false;
			PAJNMOCLNBK = false;
			PLMPONJOMIF = false;
		}
	}
}
