using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using Framework.Model;
using GF2.Message;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class OIKEMJOCGKB : JENFJHDLHHO
{
	private bool LGBFONBAFJA;

	private Camera.GateFitMode ONFOENHPHAL;

	private DOIAAKIFOEE.JEIFNAKHAIM JDOKHGDMPGH;

	private GHGIAPGPBJC IMFGEJFMEDB;

	private bool BFBLGHOFLOB;

	private GameObject DLMBFMJNKMF;

	private GameObject JIAMLENANLC;

	public void DODMDJHCCPB()
	{
		if (EFNDAKEGJKM != null)
		{
			Singleton<BPKKMBMFOFD>.Instance.NPLJHENCKBG(JFBLHAEAFBO);
			EFNDAKEGJKM = null;
		}
	}

	private void FAGMPNLAOCJ()
	{
		DLMBFMJNKMF = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab", MOAEJIFDJCF: false);
		JIAMLENANLC = Object.Instantiate(DLMBFMJNKMF);
		SkipShowCtrl component = JIAMLENANLC.GetComponent<SkipShowCtrl>();
		Text component2 = component.mTips.GetComponent<Text>();
		component.UseSkip = true;
		if (component2 != null)
		{
			component2.text = "";
		}
		component.NDKJFDMGKFD(CCABIPJANKP);
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		NOGPPEHMHBH();
		DODMDJHCCPB();
	}

	private void NOGPPEHMHBH()
	{
		if (!BFBLGHOFLOB)
		{
			BFBLGHOFLOB = true;
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			camera.usePhysicalProperties = LGBFONBAFJA;
			camera.gateFit = ONFOENHPHAL;
			HPAFCLOADNP.JCOCEOGGAHN();
			Singleton<MessageSystemEx>.Instance.SendMessage(646u, HPAFCLOADNP.GPNEDNDNELJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(221052u, true);
			HPAFCLOADNP.JEMOHMDKCNI.FOILKELLMPC(0);
			HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.DOPNDNCHIAB = true;
			HPAFCLOADNP.JEMOHMDKCNI.PPLFOJFOEFD.OFELFAJCNEG = false;
			HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.OFEOOINBPKE();
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<MessageSystemEx>.Instance.SendMessage(221065u, false);
			RandomEmotionCtrl randomEmotionCtrl = HPAFCLOADNP.JEMOHMDKCNI.EDKDAPFBELC<RandomEmotionCtrl>();
			if (randomEmotionCtrl != null)
			{
				randomEmotionCtrl.EKELMLFAEFL();
			}
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(HPAFCLOADNP.GPNEDNDNELJ, KGLHBNLBMMA: true, JNLEFNOFKED.UltraSkill);
			Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.BGDKKBNMCFD(HPAFCLOADNP.GPNEDNDNELJ, KGLHBNLBMMA: true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.MIHFGJCBMIJ.BNJHKPKFJIG(KGLHBNLBMMA: true, JNLEFNOFKED.UltraSkill);
			HPAFCLOADNP.KJJPACNHDDO(NDFEHLFMKEE.All, JMIBAFKJDJF: true);
			PKBFCMHNHAO();
			EFNDAKEGJKM.stopped -= LEHAHMOJJLM;
			if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal && DOIAAKIFOEE.MLFKOCCGEKG)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, JDOKHGDMPGH);
			}
			JFEEFFMJLKK();
			CBNFALOGDDD(ECACABAAFDJ: true);
		}
	}

	private void CBNFALOGDDD(bool ECACABAAFDJ)
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(list, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			HCMEGELGGDA hCMEGELGGDA = list.get_Item(num);
			if (hCMEGELGGDA != HPAFCLOADNP && hCMEGELGGDA.JEMOHMDKCNI != null)
			{
				if (!hCMEGELGGDA.LADOMFNPHAO)
				{
					hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = !ECACABAAFDJ;
					Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, ECACABAAFDJ);
				}
			}
			else
			{
				list.RemoveAt(num);
			}
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
	}

	public override void DGFCIHCNDKP()
	{
		FAGMPNLAOCJ();
		HPAFCLOADNP.GGLFDPAAILK();
		Singleton<MessageSystemEx>.Instance.SendMessage(658u, HPAFCLOADNP.GPNEDNDNELJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(645u, HPAFCLOADNP.GPNEDNDNELJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(221052u, false);
		if (IMFGEJFMEDB.OOMBBOOCGKH != BBBBFBEABIE.God)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221032u, HPAFCLOADNP.AMPNKEIAONA, 0f);
		}
		Animator animator = HPAFCLOADNP.JEMOHMDKCNI.HFDJAMHIMAA<Animator>();
		if (animator != null && !FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, animator, "Character_Special"))
		{
			Debug.LogError("演出Timeline" + EFNDAKEGJKM.gameObject.name + "里没有找到名为Character_Special的轨道！", EFNDAKEGJKM);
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
		HPAFCLOADNP.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
		HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.DOPNDNCHIAB = false;
		HPAFCLOADNP.JEMOHMDKCNI.PPLFOJFOEFD.OFELFAJCNEG = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
		Singleton<MessageSystemEx>.Instance.SendMessage(221065u, true);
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
		BFBLGHOFLOB = false;
		Transform transform = EFNDAKEGJKM.transform;
		transform.position = HPAFCLOADNP.JEMOHMDKCNI.BMPKMJAHGJB;
		transform.forward = HPAFCLOADNP.JEMOHMDKCNI.KEDKDBNFCJF;
		AOPGEAKBLNI();
		JDOKHGDMPGH = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
		if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal && DOIAAKIFOEE.MLFKOCCGEKG)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
		}
		CBNFALOGDDD(ECACABAAFDJ: false);
	}

	protected override void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}

	private void JFEEFFMJLKK()
	{
		if (JIAMLENANLC != null)
		{
			Object.Destroy(JIAMLENANLC);
			JIAMLENANLC = null;
		}
		if (DLMBFMJNKMF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DLMBFMJNKMF);
			DLMBFMJNKMF = null;
		}
	}

	public OIKEMJOCGKB(INNEPKDCCGK LBAGFFMFJLC, NKHLABCOKNA DOHNFJGIJDP)
		: base(LBAGFFMFJLC, DOHNFJGIJDP)
	{
		uint nLCJHAFHLMG = HPAFCLOADNP.FHLLOFEAJDN;
		string jBDJOANEGBO = DOHNFJGIJDP.HNOBDDMAMNP.GEGFPOOFMCO.BNBFJHFOLPG;
		JFBLHAEAFBO = Singleton<BPKKMBMFOFD>.Instance.KGLEPKDHEJE(nLCJHAFHLMG, jBDJOANEGBO);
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

	private void CCABIPJANKP()
	{
		JFEEFFMJLKK();
		EFNDAKEGJKM?.Stop();
	}
}
