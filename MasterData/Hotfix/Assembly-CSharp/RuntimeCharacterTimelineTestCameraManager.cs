using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class RuntimeCharacterTimelineTestCameraManager : MonoBehaviour
{
	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestCameraManager DHBKPJJECND__BackingField;

	public const string CameraNodeName = "[TestSceneCamera]";

	private const string PJECHOLEINM = "[TestSceneCameraRig]";

	public const int TakeOverPriority = 35;

	public const int YieldPriority = 0;

	private Camera IGDNDKGPKKB;

	private Transform OBJHHPPPBFF;

	private CinemachineVirtualCamera HIMMNANLLNP;

	public const float MinMoveSpeed = 0f;

	public const float MaxMoveSpeed = 10f;

	private const float BMIIELOFDHL = 3f;

	private const float GNOLCDPPBLD = 30f;

	[CompilerGenerated]
	private bool EBGNEBNCHEI__BackingField = true;

	private float BBJNBBDJMGP = 3f;

	private float MNDHNLOJMPH = 4f;

	private Vector3 EBBDJAEHIFF;

	private Vector3 PCFBGOILGOM;

	public static readonly Vector3 DefaultPosePosition = new Vector3(3.607422f, 2.247742f, 1.736034f);

	public static readonly Vector3 DefaultPoseEuler = new Vector3(18.401f, -115.401f, 0f);

	public static RuntimeCharacterTimelineTestCameraManager IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public Camera HCLHKANHJGB => BarrackHelper.JPLAOKPLEJF.HCLHKANHJGB;

	public BarrackCharacterCameraCtrl OKCIGDAPKMO
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEB*/;
		}
	}

	public float IJNKMELAMPO
	{
		get
		{
			return BBJNBBDJMGP;
		}
		set
		{
			BBJNBBDJMGP = Mathf.Clamp(value, 0f, 10f);
		}
	}

	public bool DLKPIMNGCPO
	{
		[CompilerGenerated]
		get
		{
			return EBGNEBNCHEI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EBGNEBNCHEI__BackingField = value;
		}
	}

	public void HPDFOIGFEEO(bool NBAGLKOAJLE)
	{
		DLKPIMNGCPO = NBAGLKOAJLE;
		HFLLFKLFMJK();
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
	}

	private void JMLCIEAEPCB()
	{
		GameObject gameObject = new GameObject("[TestSceneCameraRig]");
		gameObject.transform.SetParent(null);
		HIMMNANLLNP = gameObject.AddComponent<CinemachineVirtualCamera>();
		HFLLFKLFMJK();
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = OKCIGDAPKMO.BDDFHKIHCLP(BBBNMHJHDJO.Base);
		Transform transform = ((cinemachineVirtualCameraBase != null) ? cinemachineVirtualCameraBase.transform : IGDNDKGPKKB.transform);
		HIMMNANLLNP.m_Lens.FieldOfView = IGDNDKGPKKB.fieldOfView;
		EBBDJAEHIFF = transform.position;
		PCFBGOILGOM = transform.eulerAngles;
		BLABHFLGDMK(EBBDJAEHIFF, PCFBGOILGOM);
	}

	private void HFLLFKLFMJK()
	{
		if (!(HIMMNANLLNP == null))
		{
			HIMMNANLLNP.Priority = (DLKPIMNGCPO ? 35 : 0);
			HIMMNANLLNP.PreviousStateIsValid = false;
		}
	}

	public void NKNEIOMHCII()
	{
		if (BarrackHelper.JPLAOKPLEJF == null || BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF == null)
		{
			LoggerHelper.Error("[TestSceneCamera] BarrackCharacterCanvas 没起来，相机不存在");
			return;
		}
		Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
		BarrackHelper.GMOEDEAPDJM?.FCHGPGONDMM(KGLHBNLBMMA: true);
		BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Base);
		OKCIGDAPKMO.JHPBCEBBOJJ();
		IGDNDKGPKKB = HCLHKANHJGB;
		OBJHHPPPBFF = IGDNDKGPKKB.transform.parent;
		IGDNDKGPKKB.gameObject.name = "[TestSceneCamera]";
		IGDNDKGPKKB.transform.SetParent(null);
		JMLCIEAEPCB();
		LoggerHelper.Info($"[TestSceneCamera] ready vcam={HIMMNANLLNP != null} " + $"render={Singleton<KOOODOBOGBA>.Instance.KMKDHDLJMKE()}");
	}

	private void Update()
	{
		if (HIMMNANLLNP == null)
		{
			return;
		}
		RuntimeCharacterTimelineTestInputManager runtimeCharacterTimelineTestInputManager = RuntimeCharacterTimelineTestInputManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestInputManager == null)
		{
			return;
		}
		Quaternion quaternion = HIMMNANLLNP.transform.rotation;
		Vector3 position = HIMMNANLLNP.transform.position;
		if (runtimeCharacterTimelineTestInputManager.OAAJJKFPAJA != Vector2.zero)
		{
			quaternion = Quaternion.Euler(Mathf.Clamp(((quaternion.eulerAngles.x > 180f) ? (quaternion.eulerAngles.x - 360f) : quaternion.eulerAngles.x) - runtimeCharacterTimelineTestInputManager.OAAJJKFPAJA.y * MNDHNLOJMPH, -89f, 89f), quaternion.eulerAngles.y + runtimeCharacterTimelineTestInputManager.OAAJJKFPAJA.x * MNDHNLOJMPH, 0f);
		}
		Vector2 vector = runtimeCharacterTimelineTestInputManager.FEEJPOONKEC;
		float num = runtimeCharacterTimelineTestInputManager.MKAOHNMNKNB;
		float num2 = Mathf.Clamp01(vector.magnitude + Mathf.Abs(num));
		if (num2 > 0f)
		{
			Vector3 vector2 = quaternion * new Vector3(vector.x, 0f, vector.y) + Vector3.up * num;
			if (vector2.sqrMagnitude > 0f)
			{
				float num3 = (runtimeCharacterTimelineTestInputManager.FGDIBKMDHNC ? 3f : 1f);
				position += vector2.normalized * IJNKMELAMPO * num2 * num3 * Time.unscaledDeltaTime;
			}
		}
		if (runtimeCharacterTimelineTestInputManager.ILPLGLMEJMK != 0f)
		{
			IJNKMELAMPO += runtimeCharacterTimelineTestInputManager.ILPLGLMEJMK;
		}
		if (runtimeCharacterTimelineTestInputManager.HFBCNNHMJPF != 0f)
		{
			HIMMNANLLNP.m_Lens.FieldOfView = Mathf.Clamp(HIMMNANLLNP.m_Lens.FieldOfView + runtimeCharacterTimelineTestInputManager.HFBCNNHMJPF * 30f * Time.unscaledDeltaTime, 10f, 120f);
		}
		BLABHFLGDMK(position, quaternion.eulerAngles);
	}

	public void BLABHFLGDMK(Vector3 OPADFCOKLIM, Vector3 NHOLIFGCJGI)
	{
		if (!(HIMMNANLLNP == null))
		{
			HIMMNANLLNP.transform.SetPositionAndRotation(OPADFCOKLIM, Quaternion.Euler(NHOLIFGCJGI));
			HIMMNANLLNP.PreviousStateIsValid = false;
		}
	}

	private void OnDestroy()
	{
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
		if (IGDNDKGPKKB != null && OBJHHPPPBFF != null)
		{
			IGDNDKGPKKB.transform.SetParent(OBJHHPPPBFF);
		}
	}

	public void OOBMAFNFHCM()
	{
		Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
		BarrackHelper.GMOEDEAPDJM?.FCHGPGONDMM(KGLHBNLBMMA: true);
	}

	public void NHFEPBMJPIF()
	{
		BLABHFLGDMK(DefaultPosePosition, DefaultPoseEuler);
	}
}
