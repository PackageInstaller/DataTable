using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

namespace Lobby.MiniGame.Fitness;

public class TreadmillCharacter : MonoBehaviour
{
	public enum NBFMCJDHCJN
	{
		Idle,
		Start,
		Slow,
		Fast,
		Fail,
		End
	}

	public DEKMCBGGKNC ActiveLocation;

	public bool IsCommander;

	public bool IsPlaying;

	public uint NpcId;

	public uint NpcSkinId;

	public uint NpcConfigId;

	public IKHFMEHPHBD ConfigData;

	public float Energy;

	public float Speed;

	public float Distance;

	private const string ALOAAKMFOFH = "Fail";

	private const string FAFLFLLGGEC = "Start";

	private const string JOAHJMEHODG = "End";

	private const string LKONPFAPLCH = "Fast";

	private readonly Queue<float> CKBNONKLHGH = new Queue<float>();

	private readonly Queue<char> LJCKKHKBAMI = new Queue<char>();

	private const int PKGBBJKOGFA = 20;

	private int MNCOIDGOGDB;

	private int IPPNFOGGMDM;

	private float DCIFNCPJHBJ;

	private int JOKGFDENNMH;

	private float JFLBAHOHHNE;

	private float FKDCEIHHEBB;

	private float KDDPKDGJMIO;

	private Animator JODIKCJCEIP;

	private bool DOOKNGFHFIE;

	private NBFMCJDHCJN MBAJPDLHGFJ;

	private bool MDLNOGBFLEM;

	private bool HJPGNIADCFH;

	public const float PressCd = 0.05f;

	public const float EndAnimDuration = 3f;

	public const float NpcStumbleJudgeInterval = 1f;

	public const float BeltSpeedSlow = 0.5f;

	public const float StumbleAnimTimeout = 3f;

	private const string FPNEEJKOJGP = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/Lobby_Treadmill_Disturb_Fitnessgame.prefab";

	private const string NDFCDOAECDD = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/Lobby_Fitnessgame_Prop_Save.prefab";

	private const string CJIDCOPLJCC = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/Lobby_Treadmill_Fast_Fitnessgame.prefab";

	private GameObject EFIKEODLFAN;

	private GameObject CLDPOPHLOJF;

	private GameObject LFCPPGPOHIM;

	public bool NBHMJGIOODF => MBAJPDLHGFJ == NBFMCJDHCJN.Fail;

	public bool DMJLLOKOFGK
	{
		get
		{
			if (JODIKCJCEIP == null || !DOOKNGFHFIE)
			{
				return false;
			}
			if (NBHMJGIOODF)
			{
				return false;
			}
			if (JODIKCJCEIP.IsInTransition(0))
			{
				return false;
			}
			return JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).IsName("Fast");
		}
	}

	public bool FBBLNJDOBHP => MDLNOGBFLEM;

	public string HLODGJIFLEL => new string(LJCKKHKBAMI.ToArray());

	public void DHIBHHJDLNL(float PHLIBECGKMO)
	{
		KLHFFNPJGNP();
		if (NBHMJGIOODF)
		{
			Distance += Speed * PHLIBECGKMO;
			return;
		}
		IKHFMEHPHBD configData = ConfigData;
		if (configData != null)
		{
			float num = (float)configData.BIFFBGBMLDE;
			if (Speed < num)
			{
				Speed = Mathf.Min(Speed + (float)configData.HDMEHBJOEJO * PHLIBECGKMO, num);
			}
			else
			{
				Speed = Mathf.Max(Speed - (float)configData.HDMEHBJOEJO * PHLIBECGKMO, num);
			}
			Energy = Mathf.Max(0f, Energy - (float)configData.JJHMINOOFHE * PHLIBECGKMO);
		}
		Distance += Speed * PHLIBECGKMO;
		AIPOOECFHGL(PHLIBECGKMO);
		JNHMAGOCPGJ();
	}

	public void AGCBGDFGDDB()
	{
		if (!IsCommander && !NBHMJGIOODF)
		{
			JOKGFDENNMH = 0;
			MIKMDJNPFNH();
		}
	}

	private void OHKAPINCBIF()
	{
		GameObject eFIKEODLFAN = EFIKEODLFAN;
		if ((object)eFIKEODLFAN != null)
		{
			eFIKEODLFAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject cLDPOPHLOJF = CLDPOPHLOJF;
		if ((object)cLDPOPHLOJF != null)
		{
			cLDPOPHLOJF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void FBPOPOPBODH()
	{
		IPPNFOGGMDM = 0;
		MNCOIDGOGDB = 0;
		CKBNONKLHGH.Clear();
		Speed = NBNIDKMHOMD.JHJBAOOLLJJ.IBGFMKCCKLF;
		GDIIGHADIMN();
	}

	private void Awake()
	{
		JODIKCJCEIP = GetComponent<Animator>();
		if (JODIKCJCEIP != null)
		{
			DOOKNGFHFIE = Array.Exists(JODIKCJCEIP.parameters, (AnimatorControllerParameter p) => p.name == "State");
		}
	}

	private void MIKMDJNPFNH()
	{
		Speed = 0f;
		if (ConfigData != null)
		{
			Energy = Mathf.Min(CKOEBAOALBD(), Energy + (float)ConfigData.DOCKIGPDLHA);
		}
		GDIIGHADIMN();
	}

	public float AKNDMJAHAPB()
	{
		switch (MBAJPDLHGFJ)
		{
		case NBFMCJDHCJN.Idle:
			return 0f;
		case NBFMCJDHCJN.End:
			if (JODIKCJCEIP != null && DOOKNGFHFIE)
			{
				AnimatorStateInfo currentAnimatorStateInfo2 = JODIKCJCEIP.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo2.IsName("End"))
				{
					return KDDPKDGJMIO * (1f - Mathf.Clamp01(currentAnimatorStateInfo2.normalizedTime));
				}
				return KDDPKDGJMIO;
			}
			return 0f;
		case NBFMCJDHCJN.Fast:
			return 1f;
		case NBFMCJDHCJN.Start:
			if (JODIKCJCEIP != null && DOOKNGFHFIE)
			{
				AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.IsName("Start"))
				{
					return 0.5f * Mathf.Clamp01(currentAnimatorStateInfo.normalizedTime);
				}
				if (JODIKCJCEIP.IsInTransition(0) && JODIKCJCEIP.GetNextAnimatorStateInfo(0).IsName("Start"))
				{
					return 0f;
				}
				return 0.5f;
			}
			return 0.5f;
		default:
			return 0.5f;
		}
	}

	private float NJOAPMFCCLO(int FFBGDDEKOBN)
	{
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		RepeatedField<double> repeatedField = dFEGBMGKMLP.OAJFIDEIJPE;
		if (repeatedField == null || repeatedField.Count == 0 || FFBGDDEKOBN <= 0)
		{
			return (float)dFEGBMGKMLP.IKDNLPPMKKA;
		}
		int index = Mathf.Min(FFBGDDEKOBN, repeatedField.Count) - 1;
		return Mathf.Max((float)repeatedField[index], (float)dFEGBMGKMLP.IKDNLPPMKKA);
	}

	private GameObject MAGALKNMLEJ(string LJOKKHADJFE)
	{
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE, transform);
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		return gameObject;
	}

	private void KLHFFNPJGNP()
	{
		if (MBAJPDLHGFJ == NBFMCJDHCJN.Fail)
		{
			if (Time.time - FKDCEIHHEBB > 3f)
			{
				HJPGNIADCFH = false;
				NDOKCLMGNMH(NBFMCJDHCJN.Slow, KOIOGLNOFPH: true);
			}
			else if (JODIKCJCEIP == null || !DOOKNGFHFIE)
			{
				NDOKCLMGNMH(NBFMCJDHCJN.Slow);
			}
			else if (JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).IsName("Fail") || (JODIKCJCEIP.IsInTransition(0) && JODIKCJCEIP.GetNextAnimatorStateInfo(0).IsName("Fail")))
			{
				HJPGNIADCFH = true;
			}
			else if (HJPGNIADCFH)
			{
				HJPGNIADCFH = false;
				NDOKCLMGNMH(NBFMCJDHCJN.Slow);
			}
		}
	}

	public void HBGHGKJEBNF()
	{
		Energy = CKOEBAOALBD();
		Speed = 0f;
		Distance = 0f;
		JOKGFDENNMH = 0;
		JFLBAHOHHNE = 0f;
		FKDCEIHHEBB = 0f;
		HJPGNIADCFH = false;
		CKBNONKLHGH.Clear();
		LJCKKHKBAMI.Clear();
		MNCOIDGOGDB = 0;
		IPPNFOGGMDM = 0;
		DCIFNCPJHBJ = 0f;
		ABJJEJGMBLB(EEJFFDOMPOD: false);
		OHKAPINCBIF();
		NDOKCLMGNMH(NBFMCJDHCJN.Idle);
	}

	private void JNHMAGOCPGJ()
	{
		if (NBHMJGIOODF)
		{
			return;
		}
		float num = NBNIDKMHOMD.JHJBAOOLLJJ.NAEAHPGBGIO;
		if (!MDLNOGBFLEM)
		{
			if (Speed >= num)
			{
				ABJJEJGMBLB(EEJFFDOMPOD: true);
				NDOKCLMGNMH(NBFMCJDHCJN.Fast, KOIOGLNOFPH: true);
			}
		}
		else if (Speed < num)
		{
			ABJJEJGMBLB(EEJFFDOMPOD: false);
			NDOKCLMGNMH(NBFMCJDHCJN.Slow, KOIOGLNOFPH: true);
		}
	}

	public void CAIFKEHNPMP()
	{
		ABJJEJGMBLB(EEJFFDOMPOD: false);
		NDOKCLMGNMH(NBFMCJDHCJN.Start, KOIOGLNOFPH: true);
	}

	public void MDFKDDEGJOA()
	{
		AAMFEGMMIHM(CLDPOPHLOJF);
	}

	private void EBGAGEJFICH(uint OMCILECADGD)
	{
		ConfigData = LKPKEOCIFAI.KFHMNMEKKIM.GetDataById(OMCILECADGD);
		if (ConfigData == null)
		{
			LoggerHelper.Error($"Treadmill npc config is missing. configId = {OMCILECADGD}");
		}
	}

	public void LBNOIMENCHA()
	{
		AAMFEGMMIHM(EFIKEODLFAN);
	}

	private void AIPOOECFHGL(float PHLIBECGKMO)
	{
		IKHFMEHPHBD configData = ConfigData;
		if (configData == null)
		{
			return;
		}
		if (Energy > (float)configData.BHFJGPDFBLG)
		{
			JOKGFDENNMH = 0;
			JFLBAHOHHNE = 0f;
			return;
		}
		JFLBAHOHHNE += PHLIBECGKMO;
		if (!(JFLBAHOHHNE < 1f))
		{
			JFLBAHOHHNE--;
			float num = Mathf.Clamp01(((float)configData.BHFJGPDFBLG - Energy) * (float)configData.KMDMKLHBOGB / 1000f * (float)(JOKGFDENNMH + 1));
			if (UnityEngine.Random.value < num)
			{
				JOKGFDENNMH = 0;
				MIKMDJNPFNH();
			}
			else
			{
				JOKGFDENNMH++;
			}
		}
	}

	private void JGPFGLLMFGM(bool OCIDBBHAIGP)
	{
		LJCKKHKBAMI.Enqueue(OCIDBBHAIGP ? 'A' : 'D');
		while (LJCKKHKBAMI.Count > 20)
		{
			LJCKKHKBAMI.Dequeue();
		}
	}

	public void KDHGKJHDPLI(float PHLIBECGKMO)
	{
		KLHFFNPJGNP();
		if (NBHMJGIOODF)
		{
			Distance += Speed * PHLIBECGKMO;
			return;
		}
		float time = Time.time;
		while (CKBNONKLHGH.Count > 0 && time - CKBNONKLHGH.Peek() > 1f)
		{
			CKBNONKLHGH.Dequeue();
		}
		float num = NJOAPMFCCLO(CKBNONKLHGH.Count);
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		if (Speed < num)
		{
			Speed = Mathf.Min(Speed + (float)dFEGBMGKMLP.MNGHBJLOFHK * PHLIBECGKMO, num);
		}
		else
		{
			Speed = Mathf.Max(Speed - (float)dFEGBMGKMLP.FNHDHHDOIAK * PHLIBECGKMO, num);
		}
		Distance += Speed * PHLIBECGKMO;
		JNHMAGOCPGJ();
	}

	public float CKOEBAOALBD()
	{
		if (ConfigData == null)
		{
			return 0f;
		}
		return ConfigData.ICLDELJCEGH;
	}

	public bool NCNFFCJMGCO()
	{
		if (JODIKCJCEIP == null || !DOOKNGFHFIE)
		{
			return false;
		}
		AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("End"))
		{
			return currentAnimatorStateInfo.normalizedTime >= 1f;
		}
		return false;
	}

	private static void AAMFEGMMIHM(GameObject FBBBJBJBELM)
	{
		if (!(FBBBJBJBELM == null))
		{
			FBBBJBJBELM.KJKHOEOBEPE(JLDANEKNAAH: false);
			FBBBJBJBELM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void ABJJEJGMBLB(bool EEJFFDOMPOD)
	{
		MDLNOGBFLEM = EEJFFDOMPOD;
		LFCPPGPOHIM?.KJKHOEOBEPE(EEJFFDOMPOD);
	}

	public void LJJDGMDIGFF()
	{
		CMABKJFFPNM(ref EFIKEODLFAN);
		CMABKJFFPNM(ref CLDPOPHLOJF);
		CMABKJFFPNM(ref LFCPPGPOHIM);
	}

	public void MLJHHIMNAME()
	{
		EFIKEODLFAN = MAGALKNMLEJ("Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/Lobby_Treadmill_Disturb_Fitnessgame.prefab");
		CLDPOPHLOJF = MAGALKNMLEJ("Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/Lobby_Fitnessgame_Prop_Save.prefab");
		LFCPPGPOHIM = MAGALKNMLEJ("Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/Lobby_Treadmill_Fast_Fitnessgame.prefab");
	}

	public void NPJHIOGNEFB()
	{
		KDDPKDGJMIO = AKNDMJAHAPB();
		ABJJEJGMBLB(EEJFFDOMPOD: false);
		NDOKCLMGNMH(NBFMCJDHCJN.End, KOIOGLNOFPH: true);
	}

	public void MKOJLJMCPPG(DEKMCBGGKNC ACIHOBDBCPO, uint CLJKOPMDEHI, uint HLPMAFDALCN, uint OMCILECADGD)
	{
		ActiveLocation = ACIHOBDBCPO;
		IsCommander = false;
		NpcId = CLJKOPMDEHI;
		NpcSkinId = HLPMAFDALCN;
		NpcConfigId = OMCILECADGD;
		EBGAGEJFICH(OMCILECADGD);
	}

	public void MFFJPCANFPO(float IMBDBDFDNLH)
	{
		if (!IsCommander)
		{
			Energy = Mathf.Min(CKOEBAOALBD(), Energy + IMBDBDFDNLH);
		}
	}

	public bool KBBOGLEOMNH(bool OCIDBBHAIGP)
	{
		JGPFGLLMFGM(OCIDBBHAIGP);
		if (NBHMJGIOODF)
		{
			return false;
		}
		if (Time.time - DCIFNCPJHBJ < 0.05f)
		{
			return false;
		}
		DCIFNCPJHBJ = Time.time;
		int num = (OCIDBBHAIGP ? 1 : 2);
		if (num == MNCOIDGOGDB)
		{
			if (Speed >= (float)NBNIDKMHOMD.JHJBAOOLLJJ.NAEAHPGBGIO)
			{
				IPPNFOGGMDM++;
				if (IPPNFOGGMDM > NBNIDKMHOMD.JHJBAOOLLJJ.FPAOAIDCBIK)
				{
					FBPOPOPBODH();
				}
			}
			return false;
		}
		MNCOIDGOGDB = num;
		IPPNFOGGMDM = 0;
		CKBNONKLHGH.Enqueue(Time.time);
		return true;
	}

	private void NDOKCLMGNMH(NBFMCJDHCJN DCNCKLOKFJM, bool KOIOGLNOFPH = false)
	{
		if (KOIOGLNOFPH || DCNCKLOKFJM != MBAJPDLHGFJ)
		{
			MBAJPDLHGFJ = DCNCKLOKFJM;
			if (JODIKCJCEIP != null && DOOKNGFHFIE)
			{
				JODIKCJCEIP.SetInteger("State", (int)DCNCKLOKFJM);
			}
		}
	}

	private void CMABKJFFPNM(ref GameObject FBBBJBJBELM)
	{
		if (!(FBBBJBJBELM == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FBBBJBJBELM);
			FBBBJBJBELM = null;
		}
	}

	private void GDIIGHADIMN()
	{
		if (MDLNOGBFLEM && DMJLLOKOFGK)
		{
			ABJJEJGMBLB(EEJFFDOMPOD: false);
			HJPGNIADCFH = false;
			FKDCEIHHEBB = Time.time;
			NDOKCLMGNMH(NBFMCJDHCJN.Fail, KOIOGLNOFPH: true);
		}
	}

	public void FGNKFNPEHPL()
	{
		ActiveLocation = DEKMCBGGKNC.P1;
		IsCommander = true;
	}
}
