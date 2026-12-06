using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Model;
using UnityEngine;

public class BGOHOLAGDDL
{
	private LobbyCharacterController LBMHMAJPAPD;

	private CharacterController MNPPDNIIBBI;

	private HMDOAMNDHGI PECAGEJJDGC;

	private NBCIJIHBGPC FCAPDBEJEPO;

	public bool PHMPAFCIINF;

	private bool KMGEACCBKMJ;

	private bool JANGAGOJJLN;

	private float KENDNHGEGKI;

	private float PGFDCHLDEOH;

	private float KBNACPLGDFN;

	private float AELNFPKJPCK;

	private bool HBMBFOMINBG = true;

	private float CJCBMAAEABN = 0.5f;

	private bool IFHLGFMLBCC;

	private Vector3 APMDNCKBKCC = Vector3.zero;

	private float LDBGEADFBPB;

	private bool OHGHFBAHOOF;

	private bool OIIDDNCOAHC;

	private bool DLLDABDAKJB;

	private bool HDICIOFDEJA;

	private bool BPPEJHHOPKI;

	private bool GANOCMNJDJB;

	private float NLNNGIGOCBN;

	private float FHNIKIHADAJ;

	private const int BBJMNEPOKEF = 16;

	private const float DMLDMJGOLKO = 0.05f;

	private const float ACCFFHEIJPA = 0.15f;

	private readonly RaycastHit[] EIMAOIMBCKO = new RaycastHit[16];

	private readonly Collider[] MIDODNLHECB = new Collider[16];

	private float ELJMDHFODFJ;

	[CompilerGenerated]
	private float LBLCAPIEKOG__BackingField;

	[CompilerGenerated]
	private float KDNGHPGHICG__BackingField;

	[CompilerGenerated]
	private bool DAGOGLGBFLN__BackingField;

	[CompilerGenerated]
	private bool DHACJGJBIDP__BackingField;

	public float MCJPDMHCFAH
	{
		[CompilerGenerated]
		get
		{
			return LBLCAPIEKOG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBLCAPIEKOG__BackingField = value;
		}
	}

	public float HPHHJIDFECI
	{
		[CompilerGenerated]
		get
		{
			return KDNGHPGHICG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDNGHPGHICG__BackingField = value;
		}
	}

	public bool JDFHBKJLFAC => OHGHFBAHOOF;

	public bool EIMGLKGHKFH => KMGEACCBKMJ;

	public bool FOMCHNDGCDG => OIIDDNCOAHC;

	public bool ELOIOOHKJGL
	{
		[CompilerGenerated]
		get
		{
			return DAGOGLGBFLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DAGOGLGBFLN__BackingField = value;
		}
	}

	public bool JLKMFHFLNCK
	{
		[CompilerGenerated]
		get
		{
			return DHACJGJBIDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHACJGJBIDP__BackingField = value;
		}
	}

	public void NGGFJOAIIHF(bool LCJJAGPMMKE, bool OMMJDEGPAPE)
	{
		if (DLLDABDAKJB != LCJJAGPMMKE || HDICIOFDEJA != OMMJDEGPAPE)
		{
			DLLDABDAKJB = LCJJAGPMMKE;
			HDICIOFDEJA = OMMJDEGPAPE;
			BPPEJHHOPKI = false;
			GANOCMNJDJB = false;
			NLNNGIGOCBN = 0f;
			FHNIKIHADAJ = 0f;
		}
	}

	private bool LCJEOAENPFD(Collider KILFPECINGN)
	{
		if (KILFPECINGN == null)
		{
			return false;
		}
		Transform transform = MNPPDNIIBBI.transform;
		Transform transform2 = KILFPECINGN.transform;
		if (KILFPECINGN == MNPPDNIIBBI || transform2 == transform || transform2.IsChildOf(transform))
		{
			return false;
		}
		Transform transform3 = transform2;
		while (transform3 != null)
		{
			if (transform3 == transform)
			{
				return false;
			}
			if (transform3.CompareTag("Player"))
			{
				return true;
			}
			transform3 = transform3.parent;
		}
		return false;
	}

	private bool EPEHEALCNIC()
	{
		float num = KBNACPLGDFN * MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABAPLKEDCGI();
		if (MNPPDNIIBBI.radius != num)
		{
			if (Mathf.Abs(num - MNPPDNIIBBI.radius) < 0.001f)
			{
				MNPPDNIIBBI.radius = num;
				return false;
			}
			MNPPDNIIBBI.radius = Mathf.Lerp(MNPPDNIIBBI.radius, num, Time.deltaTime * 10f);
			return true;
		}
		return false;
	}

	private void LEBCEGLAMHC(bool MELCGNMJOMM)
	{
		float num = (MELCGNMJOMM ? 0f : PGFDCHLDEOH);
		if (!Mathf.Approximately(MNPPDNIIBBI.stepOffset, num))
		{
			MNPPDNIIBBI.stepOffset = num;
		}
	}

	public void GGMBBFPLMHH()
	{
		PHMPAFCIINF = false;
		KMGEACCBKMJ = false;
		JANGAGOJJLN = false;
		KENDNHGEGKI = 0f;
		MCJPDMHCFAH = 0f;
		HPHHJIDFECI = 0f;
		OHGHFBAHOOF = false;
		OIIDDNCOAHC = false;
		BPPEJHHOPKI = false;
		GANOCMNJDJB = false;
		NLNNGIGOCBN = 0f;
		FHNIKIHADAJ = 0f;
		ELOIOOHKJGL = false;
		JLKMFHFLNCK = false;
		LDBGEADFBPB = 0f;
		APMDNCKBKCC = Vector3.zero;
		ELJMDHFODFJ = 0f;
		if (MNPPDNIIBBI != null)
		{
			MNPPDNIIBBI.stepOffset = PGFDCHLDEOH;
		}
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		if (HBMBFOMINBG && transform != null)
		{
			AELNFPKJPCK = MNPPDNIIBBI.transform.eulerAngles.y;
		}
		else
		{
			HBMBFOMINBG = true;
		}
	}

	public void HPGJKFLMCEB()
	{
		JLKMFHFLNCK = false;
	}

	public void APILFGLMLBN(float DHGMFPJDFNG, bool JJCDNPHLBPL)
	{
		AELNFPKJPCK = DHGMFPJDFNG;
		if (JJCDNPHLBPL)
		{
			MNPPDNIIBBI.transform.eulerAngles = new Vector3(0f, DHGMFPJDFNG, 0f);
		}
	}

	private Vector3 CCIHJFGIDAF(Vector2 APOFOJPBCFG)
	{
		float y = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.eulerAngles.y;
		Vector3 normalized = new Vector3(APOFOJPBCFG.x, 0f, APOFOJPBCFG.y).normalized;
		return Quaternion.Euler(0f, y, 0f) * normalized;
	}

	private float KLEIFIEPMMN(bool DPDOBDFHAAO, bool CDGAGNJDBIM, bool AMODDMPBGFL)
	{
		if (DPDOBDFHAAO)
		{
			return Mathf.Max(0f, CDGAGNJDBIM ? LBMHMAJPAPD.SprintAcceleration : LBMHMAJPAPD.MoveAcceleration);
		}
		return Mathf.Max(0f, AMODDMPBGFL ? LBMHMAJPAPD.SprintDeceleration : LBMHMAJPAPD.MoveDeceleration);
	}

	public void Update()
	{
		bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.FBPLIFJOFOG();
		Vector2 aPOFOJPBCFG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP();
		if (AEHEKFDGHAJ.MELPHINOKPP)
		{
			aPOFOJPBCFG = Vector2.zero;
		}
		float pABLAGLHHJK = (HPHHJIDFECI = Mathf.Clamp01(aPOFOJPBCFG.magnitude));
		float num2 = BMNNDGAIDHC(pABLAGLHHJK);
		KMGEACCBKMJ = num2 > 0f;
		PHMPAFCIINF = KMGEACCBKMJ;
		OIIDDNCOAHC = KMGEACCBKMJ & flag;
		if (KMGEACCBKMJ)
		{
			HPGJKFLMCEB();
		}
		OMFNLNENKCI();
		if (KMGEACCBKMJ)
		{
			ELOIOOHKJGL = OIIDDNCOAHC;
		}
		bool flag2 = false;
		if (PHMPAFCIINF)
		{
			Vector3 vector = CCIHJFGIDAF(aPOFOJPBCFG);
			if (JANGAGOJJLN && APMDNCKBKCC.sqrMagnitude > 0f)
			{
				float num3 = Vector3.Dot(APMDNCKBKCC, vector);
				if (num3 < 0f)
				{
					float num4 = Mathf.Lerp(1f, Mathf.Clamp01(LBMHMAJPAPD.SharpTurnSpeedRetention), 0f - num3);
					LDBGEADFBPB *= num4;
				}
			}
			APMDNCKBKCC = vector;
			flag2 = EPEHEALCNIC();
		}
		MCEKAMGGOMD();
		float num5 = (OIIDDNCOAHC ? LBMHMAJPAPD.SprintSpeed : LBMHMAJPAPD.MoveSpeed);
		num5 = (PECAGEJJDGC.NDKJDMOAPOD ? (num5 * LBMHMAJPAPD.SpeedMultiplierOnStairs) : num5);
		num5 = (PHMPAFCIINF ? (num5 * num2) : 0f);
		if (DLMKKKIELBB())
		{
			float num6 = (PECAGEJJDGC.NDKJDMOAPOD ? LBMHMAJPAPD.SpeedMultiplierOnStairs : 1f);
			float b = Mathf.Max(0f, LBMHMAJPAPD.SprintSpeed) * num6 * Mathf.Clamp01(LBMHMAJPAPD.NoRunStartQuickTapMaxSpeedRatio) * num2;
			num5 = Mathf.Min(num5, b);
		}
		else if (AEACEIKOBFH())
		{
			float num7 = (PECAGEJJDGC.NDKJDMOAPOD ? LBMHMAJPAPD.SpeedMultiplierOnStairs : 1f);
			float b2 = Mathf.Max(0f, LBMHMAJPAPD.MoveSpeed) * num7 * Mathf.Clamp01(LBMHMAJPAPD.WalkQuickTapMaxSpeedRatio) * num2;
			num5 = Mathf.Min(num5, b2);
		}
		MCJPDMHCFAH = LDBGEADFBPB;
		float num8 = (JLKMFHFLNCK ? Mathf.Max(0f, LBMHMAJPAPD.RunStopAlignmentDeceleration) : KLEIFIEPMMN(PHMPAFCIINF, OIIDDNCOAHC, ELOIOOHKJGL));
		LDBGEADFBPB = Mathf.MoveTowards(LDBGEADFBPB, num5, num8 * Time.deltaTime);
		OHGHFBAHOOF = PHMPAFCIINF && LDBGEADFBPB < num5 - 0.01f;
		MCJPDMHCFAH = LDBGEADFBPB;
		Vector3 vector2 = ((APMDNCKBKCC.sqrMagnitude > 0f) ? APMDNCKBKCC : MNPPDNIIBBI.transform.forward) * LDBGEADFBPB;
		bool flag3 = IDDNLINGLBF(vector2);
		LEBCEGLAMHC(flag3 | flag2);
		if (MNPPDNIIBBI.enabled)
		{
			MNPPDNIIBBI.Move(vector2 * Time.deltaTime + new Vector3(0f, FCAPDBEJEPO.AKAPPCONNKL, 0f) * Time.deltaTime);
		}
		JANGAGOJJLN = PHMPAFCIINF;
	}

	public void LPGHBBNLIFA(LobbyCharacterController OINGEAGOEFI, CharacterController KFHGEEPMDJF, HMDOAMNDHGI IPBENELHGHG, NBCIJIHBGPC GKLIAEHJENM)
	{
		LBMHMAJPAPD = OINGEAGOEFI;
		MNPPDNIIBBI = KFHGEEPMDJF;
		PECAGEJJDGC = IPBENELHGHG;
		FCAPDBEJEPO = GKLIAEHJENM;
		PGFDCHLDEOH = MNPPDNIIBBI.stepOffset;
		KBNACPLGDFN = MNPPDNIIBBI.radius;
	}

	public void NOCBOCIHFLD(float DHGMFPJDFNG)
	{
		HBMBFOMINBG = false;
		IFHLGFMLBCC = true;
		AELNFPKJPCK = DHGMFPJDFNG + MNPPDNIIBBI.transform.eulerAngles.y;
		AELNFPKJPCK = BNBIEELLEML.GBAEPEIHKLE(AELNFPKJPCK);
	}

	private float BMNNDGAIDHC(float PABLAGLHHJK)
	{
		if (PABLAGLHHJK <= LBMHMAJPAPD.MoveInputThreshold)
		{
			return 0f;
		}
		return Mathf.Pow(Mathf.InverseLerp(LBMHMAJPAPD.MoveInputThreshold, 1f, PABLAGLHHJK), LBMHMAJPAPD.InputResponseExponent);
	}

	private bool AAIHPFFOMOI(Collider[] HCPEGCJLEOB, int CCFNJIAIHMB)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (LCJEOAENPFD(HCPEGCJLEOB[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool AEACEIKOBFH()
	{
		if (HDICIOFDEJA && KMGEACCBKMJ && !OIIDDNCOAHC)
		{
			return FHNIKIHADAJ < Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration);
		}
		return false;
	}

	public void OAHCMLEPDHH()
	{
		if (KMGEACCBKMJ || !ELOIOOHKJGL || LDBGEADFBPB <= 0.01f)
		{
			JLKMFHFLNCK = false;
		}
		else
		{
			JLKMFHFLNCK = true;
		}
	}

	private bool DLMKKKIELBB()
	{
		if (DLLDABDAKJB && OIIDDNCOAHC)
		{
			return NLNNGIGOCBN < Mathf.Max(0f, LBMHMAJPAPD.MinimumLocomotionVisualDuration);
		}
		return false;
	}

	private bool IDDNLINGLBF(Vector3 PNPEHOFJJKH)
	{
		Vector3 direction = Vector3.ProjectOnPlane(PNPEHOFJJKH, Vector3.up);
		float magnitude = direction.magnitude;
		if (magnitude <= 0.001f)
		{
			return Time.time < ELJMDHFODFJ;
		}
		direction /= magnitude;
		Transform transform = MNPPDNIIBBI.transform;
		Vector3 lossyScale = transform.lossyScale;
		float num = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z));
		float num2 = Mathf.Abs(lossyScale.y);
		float num3 = Mathf.Max(0.001f, MNPPDNIIBBI.radius * num);
		float num4 = Mathf.Max(num3 * 2f, MNPPDNIIBBI.height * num2);
		Vector3 vector = transform.TransformPoint(MNPPDNIIBBI.center) - transform.up * (num4 * 0.5f - num3);
		int cCFNJIAIHMB = Physics.OverlapSphereNonAlloc(vector, num3 + 0.05f, MIDODNLHECB, -5, QueryTriggerInteraction.Ignore);
		bool flag = AAIHPFFOMOI(MIDODNLHECB, cCFNJIAIHMB);
		if (!flag)
		{
			int cCFNJIAIHMB2 = Physics.SphereCastNonAlloc(vector, num3, direction, EIMAOIMBCKO, magnitude * Time.deltaTime + 0.05f, -5, QueryTriggerInteraction.Ignore);
			flag = AAIHPFFOMOI(EIMAOIMBCKO, cCFNJIAIHMB2);
		}
		if (flag)
		{
			ELJMDHFODFJ = Time.time + 0.15f;
		}
		if (!flag)
		{
			return Time.time < ELJMDHFODFJ;
		}
		return true;
	}

	private bool AAIHPFFOMOI(RaycastHit[] KDHMFJEPJAP, int CCFNJIAIHMB)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (LCJEOAENPFD(KDHMFJEPJAP[i].collider))
			{
				return true;
			}
		}
		return false;
	}

	private void OMFNLNENKCI()
	{
		if (DLLDABDAKJB && OIIDDNCOAHC)
		{
			NLNNGIGOCBN = (BPPEJHHOPKI ? (NLNNGIGOCBN + Time.deltaTime) : 0f);
			BPPEJHHOPKI = true;
		}
		else
		{
			NLNNGIGOCBN = 0f;
			BPPEJHHOPKI = false;
		}
		bool flag = KMGEACCBKMJ && !OIIDDNCOAHC;
		if (HDICIOFDEJA & flag)
		{
			FHNIKIHADAJ = (GANOCMNJDJB ? (FHNIKIHADAJ + Time.deltaTime) : 0f);
			GANOCMNJDJB = true;
		}
		else
		{
			FHNIKIHADAJ = 0f;
			GANOCMNJDJB = false;
		}
	}

	public void MCEKAMGGOMD()
	{
		if (PHMPAFCIINF)
		{
			IFHLGFMLBCC = false;
			AELNFPKJPCK = Mathf.Atan2(APMDNCKBKCC.x, APMDNCKBKCC.z) * 57.29578f;
		}
		float y = Mathf.SmoothDampAngle(MNPPDNIIBBI.transform.eulerAngles.y, AELNFPKJPCK, ref KENDNHGEGKI, IFHLGFMLBCC ? CJCBMAAEABN : LBMHMAJPAPD.RotationSmoothTime, LBMHMAJPAPD.RotationMaxSpeed);
		MNPPDNIIBBI.transform.rotation = Quaternion.Euler(0f, y, 0f);
	}
}
