using System.Linq;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("LookAt")]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorLookAtTask : ActorTaskBase
{
	public int ActorId;

	public int GridId;

	public float Height;

	public LDLNHCAGBFF m_LookAtType;

	private Vector3 Target;

	[SerializeField]
	private Vector3 Dir;

	private Vector3 m_StartHeadDir;

	public Vector3 LookPos;

	public float Angle;

	public float DeltaTime;

	public int CameraId;

	public float MinRotateAngle = 50f;

	public int LookAtGoIndex;

	public bool KeepLastPosition;

	public bool m_BodyFollowRotation;

	public DLKCFCPAFPC EasingType;

	public AnimationCurve CustomCurve;

	private DCDGFNLILCJ m_command;

	private float curAngle;

	private float startTime;

	private Transform m_OriginalTarget;

	private void NMIHMOGCFGL(LIHKKCJNFNI HLENOEFFOKD)
	{
		if (EasingType == DLKCFCPAFPC.custom)
		{
			HLENOEFFOKD.LFDIJCJCPPN(Dir, DeltaTime, CustomCurve);
		}
		else
		{
			HLENOEFFOKD.LFDIJCJCPPN(Dir, DeltaTime, EasingType);
		}
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		LIHKKCJNFNI lIHKKCJNFNI = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
		lIHKKCJNFNI?.NNDLOCPDMLK();
		if (m_command != null)
		{
			m_command.CMDIPCEEPHO();
		}
		else
		{
			if (m_LookAtType != LDLNHCAGBFF.TargetGo)
			{
				return;
			}
			CutsceneInstance cutsceneInstance = BJNGHCLFJAL as CutsceneInstance;
			if (cutsceneInstance?.LookAtGoArray == null)
			{
				return;
			}
			int lookAtGoIndex = LookAtGoIndex;
			if (lookAtGoIndex < 0 || lookAtGoIndex >= cutsceneInstance.LookAtGoArray.Length)
			{
				return;
			}
			GameObject gameObject = cutsceneInstance.LookAtGoArray[lookAtGoIndex];
			if (!(gameObject == null))
			{
				if (lIHKKCJNFNI == null || !gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
				else
				{
					MLKIJIMAABB(lIHKKCJNFNI, gameObject);
				}
			}
		}
	}

	private Vector3 PPLLAFGEKBK(IPMMENMINMA BJNGHCLFJAL)
	{
		LIHKKCJNFNI lIHKKCJNFNI = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
		Vector3 vector = lIHKKCJNFNI.NKMOINJJAOP();
		Vector3 oIFOGJLEPCO = lIHKKCJNFNI.FALOGGGHMHL();
		float y = lIHKKCJNFNI.BFABAAKKIBG();
		return DCKLMGPOEDG.ADKDNDGBOHI(new Vector3(vector.x, y, vector.z), oIFOGJLEPCO, curAngle) - DCKLMGPOEDG.BBADOHEPMDO;
	}

	private void HKADNMNDJHL(LIHKKCJNFNI HLENOEFFOKD)
	{
		Transform[] array = AHINOLFENGN(HLENOEFFOKD);
		if (array != null)
		{
			HLENOEFFOKD.BGOOBHLIAAA(array);
		}
	}

	private void OFDCFENOKAE(LIHKKCJNFNI HLENOEFFOKD, Vector3 IEELGIJIDAL)
	{
		if (EasingType == DLKCFCPAFPC.custom)
		{
			HLENOEFFOKD.FPEKHBFGMLL(IEELGIJIDAL, DeltaTime, CustomCurve);
		}
		else
		{
			HLENOEFFOKD.FPEKHBFGMLL(IEELGIJIDAL, DeltaTime, EasingType);
		}
	}

	private void MLKIJIMAABB(LIHKKCJNFNI HLENOEFFOKD, GameObject FMPHJABEMIB)
	{
		if (KeepLastPosition)
		{
			Vector3 position = FMPHJABEMIB.transform.position;
			HLENOEFFOKD.FPEKHBFGMLL(position - DCKLMGPOEDG.BBADOHEPMDO, 0f);
			HLENOEFFOKD.Update();
		}
		else if (m_OriginalTarget != null)
		{
			HLENOEFFOKD.PGBNJNOPPMH(m_OriginalTarget);
		}
		else
		{
			HLENOEFFOKD.BOPGPNCEJHM(0f);
			HLENOEFFOKD.OFEOOINBPKE();
			HLENOEFFOKD.MJEMOCEPDKB();
		}
		FMPHJABEMIB.SetActive(value: false);
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (IsCompleted)
		{
			return;
		}
		IsCompleted = false;
		LIHKKCJNFNI lIHKKCJNFNI = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
		if (lIHKKCJNFNI == null)
		{
			IsCompleted = true;
			LoggerHelper.Error("【BattleCutscene】【策划bug】配置的ActorId在Timeline中未找到！");
			return;
		}
		switch (m_LookAtType)
		{
		case LDLNHCAGBFF.Grid:
		{
			Vector3 vector2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)GridId).DNDDFBCEICN;
			Target = new Vector3(vector2.x, Height, vector2.z);
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.AimIK);
			m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).JFDFDEMEHMD(Target, MinRotateAngle);
			break;
		}
		case LDLNHCAGBFF.Actor:
		{
			Vector3 vector = BJNGHCLFJAL.FHFEHEKBHML(ActorId).NKMOINJJAOP();
			Target = new Vector3(vector.x, Height, vector.z);
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.AimIK);
			m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).JFDFDEMEHMD(Target, MinRotateAngle);
			break;
		}
		case LDLNHCAGBFF.Pos:
			Target = LookPos;
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.AimIK);
			m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).JFDFDEMEHMD(Target, MinRotateAngle);
			break;
		case LDLNHCAGBFF.Angle:
			curAngle = lIHKKCJNFNI.NCLLHAKOHGJ();
			startTime = Time.time;
			Target = PPLLAFGEKBK(BJNGHCLFJAL);
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.LookAtIK);
			if (m_BodyFollowRotation)
			{
				HKADNMNDJHL(lIHKKCJNFNI);
			}
			OFDCFENOKAE(lIHKKCJNFNI, Target);
			lIHKKCJNFNI.Update();
			break;
		case LDLNHCAGBFF.Camera:
			Target = BJNGHCLFJAL.NMNEBPADMPP(CameraId).BJGMANCPMDE();
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.LookAtIK);
			if (m_BodyFollowRotation)
			{
				HKADNMNDJHL(lIHKKCJNFNI);
			}
			OFDCFENOKAE(lIHKKCJNFNI, Target);
			break;
		case LDLNHCAGBFF.Direction:
		{
			if (Dir.normalized == Vector3.forward)
			{
				lIHKKCJNFNI.BOPGPNCEJHM(DeltaTime);
				lIHKKCJNFNI.OFEOOINBPKE();
				lIHKKCJNFNI.MJEMOCEPDKB();
				lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.AimIK);
				IsCompleted = true;
				break;
			}
			startTime = Time.time;
			m_StartHeadDir = lIHKKCJNFNI.PIIGPKEOJNM().forward;
			if (lIHKKCJNFNI.INJINGJJNCD(out var KJHBGFCCFCE))
			{
				m_StartHeadDir = KJHBGFCCFCE;
			}
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.LookAtIK);
			if (m_BodyFollowRotation)
			{
				HKADNMNDJHL(lIHKKCJNFNI);
			}
			Vector3 iEELGIJIDAL = KEDIAJIGNIC(lIHKKCJNFNI.PIIGPKEOJNM().position, m_StartHeadDir.normalized, 1000f);
			OFDCFENOKAE(lIHKKCJNFNI, iEELGIJIDAL);
			lIHKKCJNFNI.Update();
			break;
		}
		case LDLNHCAGBFF.HeadRotation:
			NMIHMOGCFGL(lIHKKCJNFNI);
			IsCompleted = true;
			break;
		case LDLNHCAGBFF.TargetGo:
		{
			CutsceneInstance cutsceneInstance = BJNGHCLFJAL as CutsceneInstance;
			if (cutsceneInstance == null || cutsceneInstance.LookAtGoArray == null || LookAtGoIndex < 0 || LookAtGoIndex >= cutsceneInstance.LookAtGoArray.Length || cutsceneInstance.LookAtGoArray[LookAtGoIndex] == null)
			{
				IsCompleted = true;
				break;
			}
			m_OriginalTarget = lIHKKCJNFNI.JNABHBFKNJA();
			startTime = Time.time;
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.LookAtIK);
			if (m_BodyFollowRotation)
			{
				HKADNMNDJHL(lIHKKCJNFNI);
			}
			GameObject gameObject = cutsceneInstance.LookAtGoArray[LookAtGoIndex];
			lIHKKCJNFNI.PGBNJNOPPMH(gameObject.transform);
			gameObject.SetActive(value: true);
			break;
		}
		default:
			Target = Vector3.zero;
			lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.AimIK);
			break;
		}
	}

	private Transform[] AHINOLFENGN(LIHKKCJNFNI HLENOEFFOKD)
	{
		if (HLENOEFFOKD.PIIGPKEOJNM() == null)
		{
			return null;
		}
		Transform transform = HLENOEFFOKD.MIKAMJNNKOA();
		Transform transform2 = transform.GetComponentsInChildren<Transform>().FirstOrDefault((Transform t) => t.name == "Spine1_M");
		Transform transform3 = transform.GetComponentsInChildren<Transform>().FirstOrDefault((Transform t) => t.name == "Spine2_M");
		Transform transform4 = transform.GetComponentsInChildren<Transform>().FirstOrDefault((Transform t) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC4*/;
		});
		if (transform2 == null || transform3 == null || transform4 == null)
		{
			return null;
		}
		return new Transform[3] { transform4, transform3, transform2 };
	}

	private static Vector3 KEDIAJIGNIC(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, float MEEPBPJJGMN)
	{
		if (MAFGBGEHLBJ == Vector3.zero)
		{
			Debug.LogWarning("Direction vector is zero; returning origin.");
			return FPCBBCBABEO;
		}
		Vector3 normalized = MAFGBGEHLBJ.normalized;
		return FPCBBCBABEO + normalized * MEEPBPJJGMN;
	}

	private Vector3 AHIHKMIMBLO(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		if (DeltaTime == 0f)
		{
			return JCECOLIPJCB;
		}
		float gIANBBJADPH = (Time.time - startTime) / DeltaTime;
		if (EasingType == DLKCFCPAFPC.custom)
		{
			return CustomCurve.Evaluate(gIANBBJADPH) * JCECOLIPJCB;
		}
		float t = NMOGGJMEPDP.MDPAEEALCPA(EasingType, gIANBBJADPH);
		return Vector3.Lerp(CONEILLICCH, JCECOLIPJCB, t);
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_LookAtType == LDLNHCAGBFF.Angle)
		{
			LIHKKCJNFNI hLENOEFFOKD = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
			curAngle = Mathf.Lerp(curAngle, Angle, (Time.time - startTime) / DeltaTime);
			Target = PPLLAFGEKBK(BJNGHCLFJAL);
			OFDCFENOKAE(hLENOEFFOKD, Target);
			if (Angle - curAngle < float.Epsilon)
			{
				IsCompleted = true;
			}
		}
		else if (m_LookAtType == LDLNHCAGBFF.TargetGo)
		{
			if (Time.time - startTime > DeltaTime)
			{
				LIHKKCJNFNI hLENOEFFOKD2 = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
				GameObject fMPHJABEMIB = (BJNGHCLFJAL as CutsceneInstance).LookAtGoArray[LookAtGoIndex];
				MLKIJIMAABB(hLENOEFFOKD2, fMPHJABEMIB);
				IsCompleted = true;
			}
		}
		else if (m_LookAtType == LDLNHCAGBFF.Direction)
		{
			Vector3 normalized = Dir.normalized;
			Vector3 mAFGBGEHLBJ = AHIHKMIMBLO(m_StartHeadDir.normalized, normalized);
			LIHKKCJNFNI lIHKKCJNFNI = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
			Vector3 iEELGIJIDAL = KEDIAJIGNIC(lIHKKCJNFNI.PIIGPKEOJNM().position, mAFGBGEHLBJ, 1000f);
			OFDCFENOKAE(lIHKKCJNFNI, iEELGIJIDAL);
			if (Time.time - startTime > DeltaTime)
			{
				if (Dir.normalized == Vector3.forward)
				{
					lIHKKCJNFNI.BOPGPNCEJHM(0f);
					lIHKKCJNFNI.OFEOOINBPKE();
					lIHKKCJNFNI.MJEMOCEPDKB();
					lIHKKCJNFNI.APLFAFPLAED(MFDAADFJDGP.AimIK);
				}
				IsCompleted = true;
			}
		}
		else if (m_LookAtType == LDLNHCAGBFF.Camera)
		{
			BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
			IsCompleted = true;
		}
		else if (m_command.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}
}
