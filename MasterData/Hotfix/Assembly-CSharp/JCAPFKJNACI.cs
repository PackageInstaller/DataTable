using Cinemachine;
using CommonFrameWork;
using Framework.Model;
using GF2.Message;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;

public class JCAPFKJNACI : JENFJHDLHHO
{
	private GHGIAPGPBJC IMFGEJFMEDB;

	private bool LGBFONBAFJA;

	private Camera.GateFitMode ONFOENHPHAL;

	private Vector3 GKNFCFLDIGK;

	private Vector3 FCIGMJKGOIF;

	private DOIAAKIFOEE.JEIFNAKHAIM JDOKHGDMPGH;

	private void CBECJCMFHIB(DPKOBKNGIFK DGHDEHALJAN, double MKLGCENPBKL)
	{
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (2 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0013: Stack underflow*/ > 7)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0014: Stack underflow*/% /*Error near IL_0014: Stack underflow*/;
		/*Error near IL_0014: Unknown opcode: 0xFE6F*/;
	}

	private void NOGPPEHMHBH()
	{
		if (EFNDAKEGJKM != null && HPAFCLOADNP?.JEMOHMDKCNI != null)
		{
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			camera.usePhysicalProperties = LGBFONBAFJA;
			camera.gateFit = ONFOENHPHAL;
			HPAFCLOADNP.JCOCEOGGAHN();
			Singleton<MessageSystemEx>.Instance.SendMessage(646u, HPAFCLOADNP.GPNEDNDNELJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(221052u, true);
			HPAFCLOADNP.JEMOHMDKCNI.KEDKDBNFCJF = FCIGMJKGOIF;
			HPAFCLOADNP.JEMOHMDKCNI.BMPKMJAHGJB = GKNFCFLDIGK;
			HPAFCLOADNP.JEMOHMDKCNI.FOILKELLMPC(0);
			HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.DOPNDNCHIAB = true;
			HPAFCLOADNP.JEMOHMDKCNI.PPLFOJFOEFD.OFELFAJCNEG = false;
			HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.OFEOOINBPKE();
			Singleton<KOOODOBOGBA>.Instance.EAIOFCOIOHC(FMDHHEJLPML: true);
			RandomEmotionCtrl randomEmotionCtrl = HPAFCLOADNP.JEMOHMDKCNI.EDKDAPFBELC<RandomEmotionCtrl>();
			if (randomEmotionCtrl != null)
			{
				randomEmotionCtrl.EKELMLFAEFL();
			}
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(HPAFCLOADNP.GPNEDNDNELJ, KGLHBNLBMMA: true, JNLEFNOFKED.UltraSkill);
			Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.BGDKKBNMCFD(HPAFCLOADNP.GPNEDNDNELJ, KGLHBNLBMMA: true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.MIHFGJCBMIJ.BNJHKPKFJIG(KGLHBNLBMMA: true, JNLEFNOFKED.UltraSkill);
			HPAFCLOADNP.KJJPACNHDDO(NDFEHLFMKEE.All, JMIBAFKJDJF: true);
			HABDAAKCCAH();
			PKBFCMHNHAO();
			EFNDAKEGJKM.stopped -= LEHAHMOJJLM;
			JFBLHAEAFBO.SetActive(value: false);
			Singleton<BPKKMBMFOFD>.Instance.NPLJHENCKBG(JFBLHAEAFBO);
			EFNDAKEGJKM = null;
			Singleton<BPKKMBMFOFD>.Instance.BFMJLHNJBFD.FPNPPHIPMGF(NMBFAHLNFFF: false);
			if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal && DOIAAKIFOEE.MLFKOCCGEKG)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, JDOKHGDMPGH);
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		NOGPPEHMHBH();
	}

	private void HABDAAKCCAH()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP)
		{
			oFFJEHPJNCP?.HPADCELJDOF(NMBFAHLNFFF: false, 0L);
		}
		else if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH iIOGOAAHIJH)
		{
			iIOGOAAHIJH?.HPADCELJDOF(NMBFAHLNFFF: false, 0L);
		}
	}

	public JCAPFKJNACI(INNEPKDCCGK LBAGFFMFJLC, NKHLABCOKNA DOHNFJGIJDP)
		: base(LBAGFFMFJLC, DOHNFJGIJDP)
	{
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = HPAFCLOADNP.FHLLOFEAJDN,
			MGOJBDPJPNK = HPAFCLOADNP.JGBICJPANIC,
			KNIHJDIOJLA = HPAFCLOADNP.HJAMBANEMFE
		};
		JFBLHAEAFBO = Singleton<BPKKMBMFOFD>.Instance.FMIIAEFOBBB(fJOHFBDLKDH, FFCKJDNJJJE: false, 0L);
		JFBLHAEAFBO.SetActive(value: false);
		EFNDAKEGJKM = JFBLHAEAFBO.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		GameObject iOJPEFJHEJM = HPAFCLOADNP.JEMOHMDKCNI.JLJJLHALGAD as GameObject;
		SkillTimelineBehaviour.DPBACHHFKKE(EFNDAKEGJKM.gameObject, iOJPEFJHEJM);
		IMFGEJFMEDB = LBAGFFMFJLC.NKGFNBPBCGI<GHGIAPGPBJC>();
	}

	private void LEHAHMOJJLM(PlayableDirector BPNAMLNEDMJ)
	{
		NOGPPEHMHBH();
		MCHDLFOLIFB();
	}

	protected override void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}

	public override void DGFCIHCNDKP()
	{
		HPAFCLOADNP.GGLFDPAAILK();
		Singleton<MessageSystemEx>.Instance.SendMessage(645u, HPAFCLOADNP.GPNEDNDNELJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(221052u, false);
		if (IMFGEJFMEDB.OOMBBOOCGKH != BBBBFBEABIE.God)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221032u, HPAFCLOADNP.AMPNKEIAONA, 0f);
		}
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		LGBFONBAFJA = camera.usePhysicalProperties;
		ONFOENHPHAL = camera.gateFit;
		camera.usePhysicalProperties = true;
		camera.gateFit = Camera.GateFitMode.Horizontal;
		GOLDAMPDHDL();
		Animator animator = HPAFCLOADNP.JEMOHMDKCNI.HFDJAMHIMAA<Animator>();
		if (animator != null && !FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, animator, "Character_Unique"))
		{
			Debug.LogError("演出Timeline" + EFNDAKEGJKM.gameObject.name + "里没有找到名为Character_Unique的轨道！", EFNDAKEGJKM);
		}
		CinemachineBrain component = NKKIJGDCLGA.NKAPEHMHMDB.GetComponent<CinemachineBrain>();
		if (component != null)
		{
			FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, component);
		}
		ModelLgpBehaviour modelLgpBehaviour = HPAFCLOADNP.JEMOHMDKCNI.EDKDAPFBELC<ModelLgpBehaviour>(DEGIKJNDPNE: true);
		if (modelLgpBehaviour != null)
		{
			FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, modelLgpBehaviour);
		}
		FEBFGMODJPK.MBAGHKDEMIK(EFNDAKEGJKM, animator.gameObject);
		GKNFCFLDIGK = HPAFCLOADNP.JEMOHMDKCNI.BMPKMJAHGJB;
		FCIGMJKGOIF = HPAFCLOADNP.JEMOHMDKCNI.KEDKDBNFCJF;
		HPAFCLOADNP.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
		HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.DOPNDNCHIAB = false;
		HPAFCLOADNP.JEMOHMDKCNI.PPLFOJFOEFD.OFELFAJCNEG = true;
		Singleton<KOOODOBOGBA>.Instance.EAIOFCOIOHC(FMDHHEJLPML: false);
		RandomEmotionCtrl randomEmotionCtrl = HPAFCLOADNP.JEMOHMDKCNI.EDKDAPFBELC<RandomEmotionCtrl>();
		if (randomEmotionCtrl != null)
		{
			randomEmotionCtrl.FANBMNGPLKC();
		}
		Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(HPAFCLOADNP.GPNEDNDNELJ, KGLHBNLBMMA: false, JNLEFNOFKED.UltraSkill);
		Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.BGDKKBNMCFD(HPAFCLOADNP.GPNEDNDNELJ, KGLHBNLBMMA: false);
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.MIHFGJCBMIJ.BNJHKPKFJIG(KGLHBNLBMMA: false, JNLEFNOFKED.UltraSkill);
		HPAFCLOADNP.KJJPACNHDDO(NDFEHLFMKEE.All, JMIBAFKJDJF: false);
		JFBLHAEAFBO.SetActive(value: true);
		EFNDAKEGJKM.Play();
		EFNDAKEGJKM.stopped += LEHAHMOJJLM;
		DPKOBKNGIFK dPKOBKNGIFK = Singleton<BPKKMBMFOFD>.Instance.BFMJLHNJBFD;
		CBECJCMFHIB(dPKOBKNGIFK, EFNDAKEGJKM.duration);
		dPKOBKNGIFK.FPNPPHIPMGF(NMBFAHLNFFF: true);
		dPKOBKNGIFK.PADJHECFOCO();
		dPKOBKNGIFK.NNANHFAGKBI(0.0001f);
		LCBNCENBMPG = new Vector3(0f, (float)LKPKEOCIFAI.CAHFMCNKGKL.NBONCABLKHG, 0f);
		AGEMJKIIPJH = Vector3.forward;
		HPAFCLOADNP.JEMOHMDKCNI.BMPKMJAHGJB = LCBNCENBMPG;
		HPAFCLOADNP.JEMOHMDKCNI.KEDKDBNFCJF = AGEMJKIIPJH;
		Transform transform = EFNDAKEGJKM.transform;
		transform.position = LCBNCENBMPG;
		transform.forward = Vector3.forward;
		AOPGEAKBLNI();
		JDOKHGDMPGH = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
		if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal && DOIAAKIFOEE.MLFKOCCGEKG)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
		}
	}

	private void GOLDAMPDHDL()
	{
		long num = 0L;
		if (HPAFCLOADNP.JEMOHMDKCNI.CIENNEBFEHB is HBNAENDIDKG hBNAENDIDKG)
		{
			num = hBNAENDIDKG.BJHIGAPDGBP;
		}
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP)
		{
			oFFJEHPJNCP?.HPADCELJDOF(NMBFAHLNFFF: true, num);
		}
		else if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH iIOGOAAHIJH)
		{
			iIOGOAAHIJH?.HPADCELJDOF(NMBFAHLNFFF: true, num);
		}
	}
}
