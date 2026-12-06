using System;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UnityEngine;

namespace Lobby.MiniGame.Fitness;

public class PunchCharacter : MonoBehaviour
{
	public DEKMCBGGKNC ActiveLocation;

	public bool IsCommander;

	public bool IsPlaying;

	public int BuildUpScore1;

	public int QteScore1;

	public int BuildUpScore2;

	public int QteScore2;

	public int BuildUpScore3;

	public int QteScore3;

	public bool IsMiss;

	public bool IsPerfect;

	private Animator JODIKCJCEIP;

	private float BOPMCNODIME = 1f;

	public uint NpcId;

	public uint NpcSkinId;

	public uint NpcConfigId;

	public GameObject HighEffect;

	public GameObject LowEffect;

	public GameObject PunchPoint;

	public static float RivalHightTime = 5.2f;

	public static float RivalMissTime = 5.8f;

	public static float BuildUpTime = 2f;

	public static float HitSuccessTime = 5.9f;

	public static float HitMissTime = 6.76f;

	public MMFEAGHOKEB ConfigData;

	public int CMJGPFOLJMO => BuildUpScore1 + BuildUpScore2 + BuildUpScore3;

	public int JCKKPBJEJBF => QteScore1 + QteScore2 + QteScore3;

	public void FitnessPunchHit()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager.BPABDDMAJJH(this);
	}

	public void HMDIADKHCPA(int EPOBLLBABFC, int CFPDINLKEEA)
	{
		int num = BuildUpScore1;
		switch (EPOBLLBABFC)
		{
		case 1:
			QteScore1 = CFPDINLKEEA;
			num = BuildUpScore1;
			break;
		case 2:
			QteScore2 = CFPDINLKEEA;
			num = BuildUpScore2;
			break;
		case 3:
			QteScore3 = CFPDINLKEEA;
			num = BuildUpScore3;
			break;
		}
		if (num <= 250 && CFPDINLKEEA <= 0)
		{
			uint num2 = NBNIDKMHOMD.JHJBAOOLLJJ.BLCCOLFKPNM;
			IsMiss = UnityEngine.Random.value < (float)num2 / 1000f;
		}
		if (num + CFPDINLKEEA >= 800 && CFPDINLKEEA > 0)
		{
			IsPerfect = true;
		}
	}

	public void FGNKFNPEHPL()
	{
		ActiveLocation = DEKMCBGGKNC.P1;
		IsCommander = true;
		NpcId = NBNIDKMHOMD.JADONKPCMIH;
	}

	public void DJADAFMAGOJ()
	{
		if (!(JODIKCJCEIP == null))
		{
			JODIKCJCEIP.speed = BOPMCNODIME;
			JODIKCJCEIP.ResetTrigger("BuildUp");
			JODIKCJCEIP.ResetTrigger("HitSuccess");
			JODIKCJCEIP.ResetTrigger("HitMiss");
			JODIKCJCEIP.ResetTrigger("RivalHight");
			JODIKCJCEIP.ResetTrigger("RivalMiss");
			JODIKCJCEIP.Rebind();
			DFLIFNGMPOB(IsPlaying);
			JODIKCJCEIP.Update(0f);
		}
	}

	public void MKOJLJMCPPG(DEKMCBGGKNC ACIHOBDBCPO, uint CLJKOPMDEHI, uint HLPMAFDALCN, uint OMCILECADGD)
	{
		ActiveLocation = ACIHOBDBCPO;
		IsCommander = false;
		NpcId = CLJKOPMDEHI;
		NpcSkinId = HLPMAFDALCN;
		NpcConfigId = OMCILECADGD;
		ConfigData = LKPKEOCIFAI.PFPHOMHFABP.GetDataById(OMCILECADGD);
	}

	public void HBGHGKJEBNF()
	{
		BuildUpScore1 = 0;
		QteScore1 = 0;
		BuildUpScore2 = 0;
		QteScore2 = 0;
		BuildUpScore3 = 0;
		QteScore3 = 0;
		IsMiss = false;
		IsPerfect = false;
		DJADAFMAGOJ();
	}

	public void HKAMKHAMFFP()
	{
		HighEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		HighEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!PunchPoint.EJPJFEAICKE())
		{
			HighEffect.transform.position = PunchPoint.transform.position;
			HighEffect.transform.rotation = PunchPoint.transform.rotation;
		}
	}

	public void COOGGBIKINM()
	{
		JODIKCJCEIP.SetTrigger("RivalHight");
	}

	public void CDDGBELOGMB()
	{
		JODIKCJCEIP.SetTrigger("RivalMiss");
	}

	public void FitnessPunchEffectStart()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager.KEBGKAJEMGP(JMIBAFKJDJF: true);
	}

	public int DCHOPHFEAOM(int BCNGBPLOFGP, int MAKFOOFAIOK)
	{
		int num = Math.Min(BCNGBPLOFGP, MAKFOOFAIOK);
		int num2 = Math.Max(BCNGBPLOFGP, MAKFOOFAIOK);
		if (num == num2)
		{
			return num;
		}
		float num3 = ((float)num + (float)num2) * 0.5f;
		float num4 = ((float)num2 - (float)num) / 6f;
		float num5;
		do
		{
			num5 = OABCJJCMJGL();
		}
		while (Mathf.Abs(num5) > 3f);
		return Mathf.RoundToInt(Mathf.Clamp(num3 + num5 * num4, num, num2));
	}

	public void KMPKHHMHCHF(int EPOBLLBABFC, int CFPDINLKEEA)
	{
		IsMiss = false;
		IsPerfect = false;
		switch (EPOBLLBABFC)
		{
		case 1:
			BuildUpScore1 = CFPDINLKEEA;
			break;
		case 2:
			BuildUpScore2 = CFPDINLKEEA;
			break;
		case 3:
			BuildUpScore3 = CFPDINLKEEA;
			break;
		}
	}

	public void JJAOIBHCNFJ()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HighEffect);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LowEffect);
	}

	public void KGBCPENHEFJ()
	{
		HighEffect = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Hit_High_Fitnessgame");
		HighEffect.transform.SetParent(JODIKCJCEIP.transform);
		HighEffect.transform.localPosition = Vector3.zero;
		HighEffect.transform.localEulerAngles = Vector3.zero;
		LowEffect = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Hit_Low_Fitnessgame");
		LowEffect.transform.SetParent(JODIKCJCEIP.transform);
		LowEffect.transform.localPosition = Vector3.zero;
		LowEffect.transform.localEulerAngles = Vector3.zero;
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == "Wrist_R")
			{
				PunchPoint = transform.gameObject;
				break;
			}
		}
	}

	public int CPEOOPCBJJJ(int EPOBLLBABFC)
	{
		if (ConfigData == null)
		{
			LoggerHelper.Error("Punch character score config is missing.");
			return 0;
		}
		RepeatedField<uint> repeatedField;
		uint val;
		switch (EPOBLLBABFC)
		{
		case 1:
			repeatedField = ConfigData.OKDFABJOKJA;
			val = ConfigData.GKMDOGINBFH;
			break;
		case 2:
			repeatedField = ConfigData.NAPDHLLNHOF;
			val = ConfigData.FDJEHIFMHEF;
			break;
		case 3:
			repeatedField = ConfigData.ILJMIOFLALJ;
			val = ConfigData.IFHKDEAMDLB;
			break;
		default:
			LoggerHelper.Error($"Invalid punch round: {EPOBLLBABFC}.");
			return 0;
		}
		val = Math.Min(1000u, val);
		if (val >= 1000 || (val != 0 && UnityEngine.Random.value < (float)val / 1000f))
		{
			return 0;
		}
		float num = Mathf.Min(repeatedField[0], repeatedField[1]);
		float num2 = Mathf.Max(repeatedField[0], repeatedField[1]);
		if (num == num2)
		{
			return Mathf.RoundToInt(num);
		}
		float num3 = (num + num2) * 0.5f;
		float num4 = (num2 - num) / 6f;
		float num5;
		do
		{
			num5 = OABCJJCMJGL();
		}
		while (Mathf.Abs(num5) > 3f);
		return Mathf.RoundToInt(Mathf.Clamp(num3 + num5 * num4, num, num2));
	}

	public void JGHPLIKNGOD()
	{
		LowEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		LowEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!PunchPoint.EJPJFEAICKE())
		{
			LowEffect.transform.position = PunchPoint.transform.position;
			LowEffect.transform.rotation = PunchPoint.transform.rotation;
		}
	}

	public void LCFDDEKBCID(int EPOBLLBABFC)
	{
		IsMiss = false;
		IsPerfect = false;
		int num = CPEOOPCBJJJ(EPOBLLBABFC);
		switch (EPOBLLBABFC)
		{
		case 1:
			QteScore1 = num;
			break;
		case 2:
			QteScore2 = num;
			break;
		case 3:
			QteScore3 = num;
			break;
		}
		if (num <= 0)
		{
			IsMiss = true;
		}
		else if (num >= 800)
		{
			IsPerfect = true;
		}
	}

	public void CIAGPJHLFNP()
	{
		JODIKCJCEIP.SetTrigger("HitSuccess");
	}

	public int FMMLFNHBKOF(int HOLGLJJKALN)
	{
		return HOLGLJJKALN switch
		{
			1 => BuildUpScore1 + QteScore1, 
			2 => BuildUpScore2 + QteScore2, 
			3 => BuildUpScore3 + QteScore3, 
			_ => 0, 
		};
	}

	public void OGNAPABJGKA(int EPOBLLBABFC, int BCNGBPLOFGP, int MAKFOOFAIOK)
	{
		int num = DCHOPHFEAOM(BCNGBPLOFGP, MAKFOOFAIOK);
		int num2 = 0;
		switch (EPOBLLBABFC)
		{
		case 1:
			BuildUpScore1 = num;
			num2 = BuildUpScore1 + QteScore1;
			break;
		case 2:
			BuildUpScore2 = num;
			num2 = BuildUpScore2 + QteScore2;
			break;
		case 3:
			BuildUpScore3 = num;
			num2 = BuildUpScore3 + QteScore3;
			break;
		}
		if (num2 < 0)
		{
			switch (EPOBLLBABFC)
			{
			case 1:
				BuildUpScore1 -= num2;
				break;
			case 2:
				BuildUpScore2 -= num2;
				break;
			case 3:
				BuildUpScore3 -= num2;
				break;
			}
			num2 = 0;
		}
		if (num2 <= 0)
		{
			IsMiss = true;
		}
		else if (num2 >= 800)
		{
			IsPerfect = true;
		}
	}

	protected virtual void Awake()
	{
		JODIKCJCEIP = GetComponent<Animator>();
		if (JODIKCJCEIP != null)
		{
			BOPMCNODIME = JODIKCJCEIP.speed;
		}
	}

	public void HGBJKAOAJAA()
	{
		JODIKCJCEIP.SetTrigger("BuildUp");
	}

	private static float OABCJJCMJGL()
	{
		float f = Mathf.Max(UnityEngine.Random.value, 1E-07f);
		float value = UnityEngine.Random.value;
		return Mathf.Sqrt(-2f * Mathf.Log(f)) * Mathf.Cos((float)Math.PI * 2f * value);
	}

	public void DFLIFNGMPOB(bool AJFOPBEKJPA)
	{
		JODIKCJCEIP.SetBool("IdleRest", !AJFOPBEKJPA);
	}

	public void CHMMIADNOPA()
	{
		JODIKCJCEIP.SetTrigger("HitMiss");
	}
}
