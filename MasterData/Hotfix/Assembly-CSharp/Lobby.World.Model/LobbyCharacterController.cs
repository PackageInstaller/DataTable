using CommonFrameWork;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lobby.World.Model;

[RequireComponent(typeof(CharacterController))]
public class LobbyCharacterController : MonoBehaviour
{
	[Header("Movement Settings")]
	[Tooltip("走路的最大水平速度（米/秒）")]
	public float MoveSpeed = 2f;

	[Tooltip("跑步的最大水平速度（米/秒）")]
	public float SprintSpeed = 4f;

	[Tooltip("转向目标方向的平滑时间（秒）")]
	public float RotationSmoothTime = 0.15f;

	[Tooltip("最大转向角速度（度/秒）")]
	public float RotationMaxSpeed = 1080f;

	[Range(0f, 1f)]
	[Tooltip("锐角或180度反向时保留的水平速度比例。1：完全保速；0：速度完全损失")]
	public float SharpTurnSpeedRetention = 0.85f;

	[Tooltip("走路加速度")]
	public float MoveAcceleration = 18f;

	[Tooltip("跑步加速度")]
	public float SprintAcceleration = 24f;

	[Tooltip("走路减速度")]
	public float MoveDeceleration = 24f;

	[Tooltip("跑步减速度")]
	public float SprintDeceleration = 24f;

	[Tooltip("松开跑步输入后，为等待最近左右脚匹配相位所使用的减速度。越大续移越短，越小滑行越明显")]
	public float RunStopAlignmentDeceleration = 6f;

	[Range(0f, 0.95f)]
	[Tooltip("移动输入死区,针对摇杆")]
	public float MoveInputThreshold = 0.15f;

	[Tooltip("死区之后的输入响应指数")]
	public float InputResponseExponent = 1.5f;

	[Tooltip("楼梯上的速度倍率")]
	public float SpeedMultiplierOnStairs = 0.8f;

	[Header("Animation Settings")]
	[Tooltip("MoveSpeed动画参数追随目标值的速度")]
	public float AnimationBlendChangeRate = 10f;

	[Tooltip("走路写入BlendTree的比例缩放")]
	public float WalkAnimationSpeedScale = 1f;

	[Tooltip("跑步写入BlendTree的比例缩放")]
	public float SprintAnimationSpeedScale = 1f;

	[Tooltip("处于跑步加速阶段时，动画混合值允许的最低值")]
	[Range(0f, 1f)]
	public float SprintStartAnimationMinBlend = 0.65f;

	[Range(0f, 1f)]
	[Tooltip("起步加速阶段从“最低跑姿”向“完整跑姿”推进的强度")]
	public float SprintStartAnimationBoost = 1f;

	[Tooltip("起步加速阶段的动画混合响应速度")]
	public float SprintStartAnimationBlendChangeRate = 20f;

	[Tooltip("一次有效方向输入至少保留的移动动画表现时间")]
	public float MinimumLocomotionVisualDuration = 0.12f;

	[Tooltip("其他回退路径进入Idle时的融合时间")]
	public float LocomotionReturnFadeDuration = 0.18f;

	[Tooltip("进入RunStart或直接进入Free Movement时的固定融合时间")]
	public float StartReleaseFadeDuration = 0.1f;

	[Tooltip("从当前融合进入左右脚跑停的固定时间")]
	public float RunStopEnterFadeDuration = 0.2f;

	[Tooltip("左右脚前后距离接近时的判定死区")]
	public float RunStopFootPhaseDeadZone = 0.025f;

	[Range(0f, 0.2f)]
	[Tooltip("RunLoop进入左右脚跑停匹配相位的容差。越小姿势匹配越精确，但等待时间更长")]
	public float RunStopPhaseMatchTolerance = 0.1f;

	[Tooltip("松开输入后最多等待RunLoop脚步匹配的时间，防止异常动画一直无法进入跑停")]
	public float RunStopPhaseAlignmentMaxDuration = 0.3f;

	[Range(0f, 1f)]
	[Tooltip("Walk短按时，左脚落地对应的WalkLoop归一化相位")]
	public float WalkQuickTapLeftLoopPhase = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("Walk短按时，右脚落地对应的WalkLoop归一化相位")]
	public float WalkQuickTapRightLoopPhase;

	[Tooltip("Walk短按期间允许达到的走路速度比例。越小，连续点按产生的位移越慢")]
	[Range(0f, 1f)]
	public float WalkQuickTapMaxSpeedRatio = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("左脚RunEnd第0帧在RunLoop中对应的归一化相位，同时用于短按起步和松手跑停匹配")]
	public float RunStopLeftLoopPhase = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("右脚RunEnd第0帧在RunLoop中对应的归一化相位，同时用于短按起步和松手跑停匹配")]
	public float RunStopRightLoopPhase;

	[Tooltip("缺少RunStart时，输入时长小于MinimumLocomotionVisualDuration期间允许达到的跑步速度比例。越小连续点按位移越慢")]
	[Range(0f, 1f)]
	public float NoRunStartQuickTapMaxSpeedRatio = 0.3f;

	[Range(0f, 1f)]
	[Tooltip("进入左脚跑停时从动画的哪个归一化位置开始")]
	public float RunStopLeftEntryNormalizedTime;

	[Range(0f, 1f)]
	[Tooltip("进入右脚跑停时从动画的哪个归一化位置开始")]
	public float RunStopRightEntryNormalizedTime;

	[Header("Gravity Settings")]
	[Tooltip("竖直重力加速度")]
	public float Gravity = -15f;

	[Tooltip("地面检测球中心的Y偏移参数")]
	public float GroundedOffset = -0.14f;

	[Tooltip("地面检测球半径")]
	public float GroundedRadius = 0.28f;

	[Tooltip("地面的物理层")]
	public LayerMask GroundLayers;

	[Tooltip("角色前方台阶/碰撞辅助检测使用的物理层")]
	public LayerMask CheckLayers;

	[Tooltip("最大下落速度")]
	public float TerminalVelocity = -53f;

	private BGOHOLAGDDL AEMDBAEHJHI;

	private NBCIJIHBGPC FCAPDBEJEPO;

	private HMDOAMNDHGI PECAGEJJDGC;

	private KDMLLGCJGDJ DCOAFBPONNO;

	private FILGEFGAMGE DDLGCIBHPKD;

	private CharacterController LBMHMAJPAPD;

	[HideInInspector]
	public ICFJNIIILKJ currentMoveState;

	private ICFJNIIILKJ HHEGGJDJJBG;

	private void Update()
	{
		PECAGEJJDGC.Update();
		FCAPDBEJEPO.Update();
		if (currentMoveState != HHEGGJDJJBG)
		{
			if (HHEGGJDJJBG == ICFJNIIILKJ.FreeMove)
			{
				AEMDBAEHJHI.GGMBBFPLMHH();
			}
			if (currentMoveState == ICFJNIIILKJ.DisableMove)
			{
				DCOAFBPONNO.GGMBBFPLMHH();
			}
			HHEGGJDJJBG = currentMoveState;
		}
		else if (currentMoveState == ICFJNIIILKJ.FreeMove)
		{
			AEMDBAEHJHI.Update();
		}
		else
		{
			AEMDBAEHJHI.MCEKAMGGOMD();
		}
		DCOAFBPONNO.Update();
		DDLGCIBHPKD.Update();
	}

	public void AEELGCAMBPL()
	{
		if (AEMDBAEHJHI != null)
		{
			AEMDBAEHJHI.GGMBBFPLMHH();
		}
		if (DCOAFBPONNO != null)
		{
			DCOAFBPONNO.GGMBBFPLMHH();
		}
	}

	public void AJPBMBDFCJP(float AIIIPMPLKAO)
	{
		LobbyCharacterParams component = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GetComponent<LobbyCharacterParams>();
		if (!(component == null))
		{
			MoveSpeed = component.MoveSpeed * AIIIPMPLKAO;
			SprintSpeed = component.SprintSpeed * AIIIPMPLKAO;
			RunStopLeftLoopPhase = Mathf.Repeat(component.RunStopLeftLoopPhase, 1f);
			RunStopRightLoopPhase = Mathf.Repeat(component.RunStopRightLoopPhase, 1f);
		}
	}

	public void NOCBOCIHFLD(float DHGMFPJDFNG)
	{
		AEMDBAEHJHI.NOCBOCIHFLD(DHGMFPJDFNG);
	}

	public void APILFGLMLBN(float DHGMFPJDFNG, bool JJCDNPHLBPL)
	{
		AEMDBAEHJHI.APILFGLMLBN(DHGMFPJDFNG, JJCDNPHLBPL);
	}

	private void LateUpdate()
	{
		DCOAFBPONNO.KBIEPEIGKDF();
	}

	private void Awake()
	{
		LBMHMAJPAPD = GetComponent<CharacterController>();
		PECAGEJJDGC = new HMDOAMNDHGI();
		FCAPDBEJEPO = new NBCIJIHBGPC();
		AEMDBAEHJHI = new BGOHOLAGDDL();
		DCOAFBPONNO = new KDMLLGCJGDJ();
		DDLGCIBHPKD = new FILGEFGAMGE();
		PECAGEJJDGC.LPGHBBNLIFA(this, LBMHMAJPAPD, FCAPDBEJEPO);
		FCAPDBEJEPO.LPGHBBNLIFA(this, LBMHMAJPAPD, PECAGEJJDGC);
		AEMDBAEHJHI.LPGHBBNLIFA(this, LBMHMAJPAPD, PECAGEJJDGC, FCAPDBEJEPO);
	}

	public bool MFDJADEIFIG()
	{
		if (DDLGCIBHPKD == null)
		{
			return false;
		}
		return DDLGCIBHPKD.MFDJADEIFIG;
	}

	public void EJFOLBHIILE(uint EFGNEKBGPIA)
	{
		DDLGCIBHPKD.BJDOOBMGAJD();
		Animator jODIKCJCEIP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GGIKAPJFCNL<Animator>();
		DCOAFBPONNO.ALODHPLDKMG(this, jODIKCJCEIP, EFGNEKBGPIA);
	}

	public void KMAIMGOLBDB()
	{
		LobbyCharacterParams component = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GetComponent<LobbyCharacterParams>();
		if (!(component == null))
		{
			MoveSpeed = component.MoveSpeed;
			SprintSpeed = component.SprintSpeed;
			RunStopLeftLoopPhase = Mathf.Repeat(component.RunStopLeftLoopPhase, 1f);
			RunStopRightLoopPhase = Mathf.Repeat(component.RunStopRightLoopPhase, 1f);
		}
	}

	public bool PPCOCNBAIKE()
	{
		if (currentMoveState == ICFJNIIILKJ.FreeMove && AEMDBAEHJHI.PHMPAFCIINF)
		{
			return true;
		}
		return false;
	}

	public void NGPKCDJFDFE(Transform IEELGIJIDAL)
	{
		Vector3 forward = transform.forward;
		Vector3 to = IEELGIJIDAL.position - transform.position;
		to.y = 0f;
		float num = Vector3.SignedAngle(forward, to, Vector3.up);
		AEMDBAEHJHI.NOCBOCIHFLD(num);
		if (Mathf.Abs(num) > 20f && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.GGBBBPHOCHO)
		{
			DCOAFBPONNO.BNNMKONDEOI(num);
		}
	}

	public void LLIMJAAFKFE(ICFJNIIILKJ DCNCKLOKFJM)
	{
		currentMoveState = DCNCKLOKFJM;
	}

	public bool IFAEGHIGJOI()
	{
		return AEMDBAEHJHI.PHMPAFCIINF;
	}

	public void NFGCDCPKKGJ()
	{
		Animator jODIKCJCEIP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GGIKAPJFCNL<Animator>();
		DCOAFBPONNO.LPGHBBNLIFA(this, jODIKCJCEIP, AEMDBAEHJHI, DDLGCIBHPKD);
	}

	public void EFCPNBONHIF(bool DOPNDNCHIAB)
	{
		FCAPDBEJEPO.EFCPNBONHIF(DOPNDNCHIAB);
	}

	public void GHCJNBAFOOM()
	{
		if (DCOAFBPONNO != null)
		{
			DCOAFBPONNO.GHCJNBAFOOM();
		}
	}

	public void ONJHNNHMFGA()
	{
		GrounderIK component = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GetComponent<GrounderIK>();
		LegIK[] components = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GetComponents<LegIK>();
		DDLGCIBHPKD.LPGHBBNLIFA(this, component, components, LBMHMAJPAPD, AEMDBAEHJHI);
	}
}
