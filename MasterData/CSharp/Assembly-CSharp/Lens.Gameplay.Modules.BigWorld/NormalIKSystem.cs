using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NormalIKSystem : BaseManualUpdateSystem, ITransmit
{
	private class BlinkShapeBind
	{
		public SkinnedMeshRenderer renderer;

		public int index;

		public AnimationCurve delta;

		public float origin;
	}

	private class BlinkBoneBind
	{
		public Transform bone;

		public BlinkEyeBoneProperty property;

		public AnimationCurve deltaX;

		public AnimationCurve deltaY;

		public AnimationCurve deltaZ;

		public AnimationCurve deltaW;

		public Vector3 originPos;

		public Vector3 originScale;

		public Quaternion originRot;
	}

	private class BlinkPupilBind
	{
		public Material material;

		public float origin1;

		public float origin2;
	}

	public enum ShootHandType
	{
		None,
		LeftHandShooting,
		RightHandShooting
	}

	public enum ShootStatus
	{
		NoShooting,
		Shooting
	}

	private List<SkinnedMeshRenderer> m_skinMeshRenderers = new List<SkinnedMeshRenderer>();

	private SkinnedMeshRenderer eyeRenderer;

	private bool enableEyeBlink;

	private bool eyeBlinking;

	private float blinkTime;

	private float blinkTimer;

	private float blinkPlayTime;

	private static readonly float closeEyeWeight = 100f;

	private static readonly float openEyeWeight = 0f;

	private static readonly float blinkDuration = 0.12f;

	private static readonly float minBlink = 3f;

	private static readonly float maxBlink = 6f;

	private bool eyeBlinkInited;

	private bool lockEye;

	private BlinkEyeClipData m_blinkClip;

	private bool m_blinkClipBound;

	private bool m_blinkOriginCaptured;

	private readonly List<BlinkShapeBind> m_blinkShapes = new List<BlinkShapeBind>();

	private readonly List<BlinkBoneBind> m_blinkBones = new List<BlinkBoneBind>();

	private readonly List<BlinkPupilBind> m_pupilMaterials = new List<BlinkPupilBind>();

	private static readonly int m_blinkRotateAngle1 = Shader.PropertyToID("_RotateAngle1");

	private static readonly int m_blinkRotateAngle2 = Shader.PropertyToID("_RotateAngle2");

	private static readonly Vector3 DefaultAimIKAxis = new Vector3(0f, -1f, 0f);

	private EntityHandle m_EntityHandle;

	private GrounderIK m_grounderIK;

	private List<LegIK> m_legIKs = new List<LegIK>();

	private GrounderQuadruped m_grounderQuadruped;

	private List<LimbIK> m_limbIk = new List<LimbIK>();

	private float m_ikWeight;

	private float m_maxStep;

	private float m_footSpeed;

	private float m_pelvisWeight;

	private float m_pelvisSpeed;

	private bool isFourLeg;

	private Transform leftFootBone;

	private Transform rightFootBone;

	private BakeAnimCurve leftBakeConfig;

	private BakeAnimCurve rightBakeConfig;

	private static readonly RaycastHit[] m_colliderBuffer = new RaycastHit[8];

	private static readonly LayerMask m_colliderLayerMask = LayerMask.GetMask("Default") | LayerMask.GetMask("Terrain");

	private bool leftUp = true;

	private bool rightUp = true;

	private BiologyAvatar m_biologyData;

	private bool isAiming;

	private bool leftArmAiming;

	private bool rightArmAiming;

	private bool systemUpdateAimPosition;

	private AimIK m_aimIk;

	private ArmIK m_armIK_L;

	private ArmIK m_armIK_R;

	private RootMotion.FinalIK.LookAtIK m_lookAtIK;

	private float m_shootTime;

	private ShootHandType m_shootHandType;

	private ShootStatus m_shootStatus;

	public override bool staticLateUpdateCondition { get; } = true;

	private AliveEntity m_entity => m_EntityHandle?.GetEntity<AliveEntity>();

	public override string className { get; set; } = "HeroIKSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	private void UpdateLodAction(PartAsset.PartType partType, PartAsset.LodLv lodLv)
	{
		InitEyeBlink();
	}

	private void InitEyeBlink()
	{
		m_skinMeshRenderers.Clear();
		m_biologyData.GetRenderers(m_skinMeshRenderers);
		string value = (((m_entity.data as HeroData).avatarData != null) ? "mesh_eyelash" : "mesh_head");
		SkinnedMeshRenderer skinnedMeshRenderer = null;
		for (int i = 0; i < m_skinMeshRenderers.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer2 = m_skinMeshRenderers.get_Item(i);
			if (!(skinnedMeshRenderer2 == null) && !(skinnedMeshRenderer2.sharedMesh == null) && skinnedMeshRenderer2.name.Contains(value))
			{
				skinnedMeshRenderer = skinnedMeshRenderer2;
				break;
			}
		}
		if (skinnedMeshRenderer == null || skinnedMeshRenderer.sharedMesh.blendShapeCount == 0)
		{
			return;
		}
		eyeRenderer = skinnedMeshRenderer;
		eyeBlinkInited = true;
		m_blinkClip = m_entity?.data.characterControlProperty?.bakeAnimationConfig?.blinkEyeClip;
		m_blinkShapes.Clear();
		m_blinkBones.Clear();
		m_pupilMaterials.Clear();
		m_blinkClipBound = false;
		m_blinkOriginCaptured = false;
		if (m_blinkClip == null || m_blinkClip.blendShapes == null || m_blinkClip.bones == null || m_blinkClip.pupil == null)
		{
			return;
		}
		for (int j = 0; j < m_blinkClip.blendShapes.Count; j++)
		{
			BlinkEyeBlendShapeChannel blinkEyeBlendShapeChannel = m_blinkClip.blendShapes.get_Item(j);
			string text = blinkEyeBlendShapeChannel.rendererName;
			if (text == "mesh_head" && (m_entity.data as HeroData).avatarData != null)
			{
				text = "mesh_eyelash";
			}
			SkinnedMeshRenderer skinnedMeshRenderer3 = null;
			for (int k = 0; k < m_skinMeshRenderers.Count; k++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer4 = m_skinMeshRenderers.get_Item(k);
				if (!(skinnedMeshRenderer4 == null) && !(skinnedMeshRenderer4.sharedMesh == null) && skinnedMeshRenderer4.name.Contains(text))
				{
					skinnedMeshRenderer3 = skinnedMeshRenderer4;
					break;
				}
			}
			int num = ((skinnedMeshRenderer3 != null) ? skinnedMeshRenderer3.sharedMesh.GetBlendShapeIndex(blinkEyeBlendShapeChannel.shapeName) : (-1));
			if (skinnedMeshRenderer3 == null || num < 0)
			{
				m_blinkShapes.Clear();
				return;
			}
			m_blinkShapes.Add(new BlinkShapeBind
			{
				renderer = skinnedMeshRenderer3,
				index = num,
				delta = blinkEyeBlendShapeChannel.delta
			});
		}
		for (int l = 0; l < m_blinkClip.bones.Count; l++)
		{
			BlinkEyeBoneChannel blinkEyeBoneChannel = m_blinkClip.bones.get_Item(l);
			Transform transform = m_entity.model?.GetTransform(blinkEyeBoneChannel.boneName);
			if (!(transform == null))
			{
				m_blinkBones.Add(new BlinkBoneBind
				{
					bone = transform,
					property = blinkEyeBoneChannel.property,
					deltaX = blinkEyeBoneChannel.deltaX,
					deltaY = blinkEyeBoneChannel.deltaY,
					deltaZ = blinkEyeBoneChannel.deltaZ,
					deltaW = blinkEyeBoneChannel.deltaW
				});
			}
		}
		for (int m = 0; m < m_skinMeshRenderers.Count; m++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer5 = m_skinMeshRenderers.get_Item(m);
			if (skinnedMeshRenderer5 == null || skinnedMeshRenderer5.sharedMaterial == null || (skinnedMeshRenderer5.name != "mesh_eye" && skinnedMeshRenderer5.name != "mesh_eyel" && skinnedMeshRenderer5.name != "mesh_eyer"))
			{
				continue;
			}
			bool flag = false;
			for (int n = 0; n < m_pupilMaterials.Count; n++)
			{
				if (m_pupilMaterials.get_Item(n).material == skinnedMeshRenderer5.sharedMaterial)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				m_pupilMaterials.Add(new BlinkPupilBind
				{
					material = skinnedMeshRenderer5.sharedMaterial
				});
			}
		}
		m_blinkClipBound = true;
	}

	private void BlinkEye()
	{
		if (m_biologyData == null || m_biologyData.lod.theoryLodLv > PartAsset.LodLv.lod0)
		{
			return;
		}
		if (m_EntityHandle != EntityManager.ControllingHeroEntity || !enableEyeBlink)
		{
			if (eyeBlinking)
			{
				ResetEyeBink();
			}
			return;
		}
		if (!m_entity.data.animator.GetCurrentStateName(0).Contains("Idle"))
		{
			if (eyeBlinking)
			{
				ResetEyeBink();
			}
			return;
		}
		if (!eyeBlinkInited || eyeRenderer == null)
		{
			InitEyeBlink();
		}
		if (eyeRenderer == null)
		{
			return;
		}
		float deltaTime = m_entity.data.deltaTime;
		if (eyeBlinking)
		{
			blinkPlayTime += deltaTime;
			float num = (m_blinkClipBound ? m_blinkClip.length : blinkDuration);
			if (num <= 0f || blinkPlayTime >= num)
			{
				ResetEyeBink();
			}
			else
			{
				SampleBlink(blinkPlayTime);
			}
			return;
		}
		if (blinkTime <= 0f)
		{
			blinkTime = Random.Range(minBlink, maxBlink);
		}
		if (blinkTimer > blinkTime)
		{
			if (m_blinkClipBound)
			{
				for (int i = 0; i < m_blinkShapes.Count; i++)
				{
					if (!(m_blinkShapes.get_Item(i).renderer == null))
					{
						m_blinkShapes.get_Item(i).origin = m_blinkShapes.get_Item(i).renderer.GetBlendShapeWeight(m_blinkShapes.get_Item(i).index);
					}
				}
				for (int j = 0; j < m_blinkBones.Count; j++)
				{
					if (!(m_blinkBones.get_Item(j).bone == null))
					{
						m_blinkBones.get_Item(j).originPos = m_blinkBones.get_Item(j).bone.localPosition;
						m_blinkBones.get_Item(j).originScale = m_blinkBones.get_Item(j).bone.localScale;
						m_blinkBones.get_Item(j).originRot = m_blinkBones.get_Item(j).bone.localRotation;
					}
				}
				for (int k = 0; k < m_pupilMaterials.Count; k++)
				{
					m_pupilMaterials.get_Item(k).origin1 = m_pupilMaterials.get_Item(k).material.GetFloat(m_blinkRotateAngle1);
					m_pupilMaterials.get_Item(k).origin2 = m_pupilMaterials.get_Item(k).material.GetFloat(m_blinkRotateAngle2);
				}
				m_blinkOriginCaptured = true;
			}
			eyeBlinking = true;
			blinkPlayTime = 0f;
			SampleBlink(0f);
		}
		else
		{
			blinkTimer += deltaTime;
		}
	}

	private void SampleBlink(float time)
	{
		if (m_blinkClipBound)
		{
			for (int i = 0; i < m_blinkShapes.Count; i++)
			{
				BlinkShapeBind blinkShapeBind = m_blinkShapes.get_Item(i);
				if (!(blinkShapeBind.renderer == null))
				{
					float num = ((blinkShapeBind.delta != null) ? blinkShapeBind.delta.Evaluate(time) : 0f);
					blinkShapeBind.renderer.SetBlendShapeWeight(blinkShapeBind.index, blinkShapeBind.origin + num);
				}
			}
			for (int j = 0; j < m_blinkBones.Count; j++)
			{
				BlinkBoneBind blinkBoneBind = m_blinkBones.get_Item(j);
				if (!(blinkBoneBind.bone == null) && blinkBoneBind.property != BlinkEyeBoneProperty.LocalRotation)
				{
					Vector3 vector = new Vector3((blinkBoneBind.deltaX != null) ? blinkBoneBind.deltaX.Evaluate(time) : 0f, (blinkBoneBind.deltaY != null) ? blinkBoneBind.deltaY.Evaluate(time) : 0f, (blinkBoneBind.deltaZ != null) ? blinkBoneBind.deltaZ.Evaluate(time) : 0f);
					if (blinkBoneBind.property == BlinkEyeBoneProperty.LocalPosition)
					{
						blinkBoneBind.bone.localPosition = blinkBoneBind.originPos + vector;
					}
					else
					{
						blinkBoneBind.bone.localScale = blinkBoneBind.originScale + vector;
					}
				}
			}
			CharacterControlProperty characterControlProperty = m_entity.data.characterControlProperty;
			Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone[] array = ((characterControlProperty != null && characterControlProperty.lookAtIK != null && characterControlProperty.lookAtIK.solver != null) ? characterControlProperty.lookAtIK.solver.eyes : null);
			Transform transform = ((array != null && array.Length != 0) ? array[0].transform : null);
			Transform transform2 = ((array != null && array.Length > 1) ? array[1].transform : null);
			bool flag = false;
			bool flag2 = false;
			Quaternion quaternion = Quaternion.identity;
			Quaternion quaternion2 = Quaternion.identity;
			Quaternion blinkLeftEyeDelta = Quaternion.identity;
			Quaternion blinkRightEyeDelta = Quaternion.identity;
			for (int k = 0; k < m_blinkBones.Count; k++)
			{
				BlinkBoneBind blinkBoneBind2 = m_blinkBones.get_Item(k);
				if (blinkBoneBind2.bone == null || blinkBoneBind2.property != BlinkEyeBoneProperty.LocalRotation)
				{
					continue;
				}
				Quaternion quaternion3 = Quaternion.identity;
				if (blinkBoneBind2.deltaX != null && blinkBoneBind2.deltaX.length != 0)
				{
					float num2 = blinkBoneBind2.deltaX.Evaluate(time);
					float num3 = blinkBoneBind2.deltaY.Evaluate(time);
					float num4 = blinkBoneBind2.deltaZ.Evaluate(time);
					float num5 = blinkBoneBind2.deltaW.Evaluate(time);
					if (num2 * num2 + num3 * num3 + num4 * num4 + num5 * num5 >= 1E-08f)
					{
						quaternion3 = new Quaternion(num2, num3, num4, num5).normalized;
					}
				}
				if (transform != null && blinkBoneBind2.bone == transform)
				{
					quaternion = blinkBoneBind2.originRot;
					blinkLeftEyeDelta = quaternion3;
					flag = true;
				}
				else if (transform2 != null && blinkBoneBind2.bone == transform2)
				{
					quaternion2 = blinkBoneBind2.originRot;
					blinkRightEyeDelta = quaternion3;
					flag2 = true;
				}
				else
				{
					blinkBoneBind2.bone.localRotation = blinkBoneBind2.originRot * quaternion3;
				}
			}
			if (characterControlProperty != null)
			{
				characterControlProperty.blinkEyePlaying = true;
				ref Quaternion blinkLeftEyeOrigin = ref characterControlProperty.blinkLeftEyeOrigin;
				Quaternion quaternion4;
				if (flag)
				{
					quaternion4 = quaternion;
				}
				else
				{
					quaternion4 = ((transform != null) ? transform.localRotation : Quaternion.identity);
				}
				blinkLeftEyeOrigin = quaternion4;
				ref Quaternion blinkRightEyeOrigin = ref characterControlProperty.blinkRightEyeOrigin;
				Quaternion quaternion5;
				if (flag2)
				{
					quaternion5 = quaternion2;
				}
				else
				{
					quaternion5 = ((transform2 != null) ? transform2.localRotation : Quaternion.identity);
				}
				blinkRightEyeOrigin = quaternion5;
				characterControlProperty.blinkLeftEyeDelta = blinkLeftEyeDelta;
				characterControlProperty.blinkRightEyeDelta = blinkRightEyeDelta;
			}
			float num6 = ((m_blinkClip.pupil.rotateAngle1 != null) ? m_blinkClip.pupil.rotateAngle1.Evaluate(time) : 0f);
			float num7 = ((m_blinkClip.pupil.rotateAngle2 != null) ? m_blinkClip.pupil.rotateAngle2.Evaluate(time) : 0f);
			for (int l = 0; l < m_pupilMaterials.Count; l++)
			{
				BlinkPupilBind blinkPupilBind = m_pupilMaterials.get_Item(l);
				float value = blinkPupilBind.origin1 - num6;
				blinkPupilBind.material.SetFloat(m_blinkRotateAngle1, value);
				blinkPupilBind.material.SetFloat(m_blinkRotateAngle2, blinkPupilBind.origin2 - num7);
			}
		}
		else if ((bool)eyeRenderer.sharedMesh && eyeRenderer.sharedMesh.blendShapeCount > 1)
		{
			float num8 = blinkDuration * 0.5f;
			float value2 = ((time <= num8) ? (closeEyeWeight * (time / num8)) : (closeEyeWeight * ((blinkDuration - time) / num8)));
			eyeRenderer.SetBlendShapeWeight(0, value2);
			eyeRenderer.SetBlendShapeWeight(1, value2);
		}
	}

	private void ResetEyeBink()
	{
		if (m_blinkClipBound)
		{
			for (int i = 0; i < m_blinkShapes.Count; i++)
			{
				if (!(m_blinkShapes.get_Item(i).renderer == null))
				{
					m_blinkShapes.get_Item(i).renderer.SetBlendShapeWeight(m_blinkShapes.get_Item(i).index, m_blinkShapes.get_Item(i).origin);
				}
			}
			for (int j = 0; j < m_blinkBones.Count; j++)
			{
				BlinkBoneBind blinkBoneBind = m_blinkBones.get_Item(j);
				if (!(blinkBoneBind.bone == null))
				{
					if (blinkBoneBind.property == BlinkEyeBoneProperty.LocalPosition)
					{
						blinkBoneBind.bone.localPosition = blinkBoneBind.originPos;
					}
					else if (blinkBoneBind.property == BlinkEyeBoneProperty.LocalScale)
					{
						blinkBoneBind.bone.localScale = blinkBoneBind.originScale;
					}
					else
					{
						blinkBoneBind.bone.localRotation = blinkBoneBind.originRot;
					}
				}
			}
			for (int k = 0; k < m_pupilMaterials.Count; k++)
			{
				if (!(m_pupilMaterials.get_Item(k).material == null) && m_blinkOriginCaptured)
				{
					m_pupilMaterials.get_Item(k).material.SetFloat(m_blinkRotateAngle1, m_pupilMaterials.get_Item(k).origin1);
					m_pupilMaterials.get_Item(k).material.SetFloat(m_blinkRotateAngle2, m_pupilMaterials.get_Item(k).origin2);
				}
			}
		}
		else if (eyeRenderer != null && (bool)eyeRenderer.sharedMesh && eyeRenderer.sharedMesh.blendShapeCount > 1)
		{
			eyeRenderer.SetBlendShapeWeight(0, openEyeWeight);
			eyeRenderer.SetBlendShapeWeight(1, openEyeWeight);
		}
		m_entity?.data.characterControlProperty?.ClearBlinkEyePose();
		eyeBlinking = false;
		blinkPlayTime = 0f;
		blinkTimer = 0f;
		blinkTime = Random.Range(minBlink, maxBlink);
	}

	private void ResetBlinkState()
	{
		if (eyeBlinking)
		{
			ResetEyeBink();
		}
		eyeBlinkInited = false;
		eyeRenderer = null;
		m_biologyData = null;
		lockEye = false;
		m_entity?.data.characterControlProperty?.ClearBlinkEyePose();
		m_blinkClip = null;
		m_blinkClipBound = false;
		blinkPlayTime = 0f;
		m_blinkShapes.Clear();
		m_blinkBones.Clear();
		m_pupilMaterials.Clear();
		m_blinkOriginCaptured = false;
	}

	private void SetEyeBlink(ITransmitArgs args)
	{
		HeroSetEyeBlinkTransmitArgs heroSetEyeBlinkTransmitArgs = args as HeroSetEyeBlinkTransmitArgs;
		if (!(m_biologyData == null) && m_biologyData.lod.theoryLodLv <= PartAsset.LodLv.lod0)
		{
			if (!heroSetEyeBlinkTransmitArgs.enable && eyeBlinking)
			{
				ResetEyeBink();
			}
			if (heroSetEyeBlinkTransmitArgs.clearLock)
			{
				lockEye = false;
			}
			else if (lockEye && !heroSetEyeBlinkTransmitArgs.forceLock)
			{
				return;
			}
			lockEye = heroSetEyeBlinkTransmitArgs.forceLock;
			enableEyeBlink = heroSetEyeBlinkTransmitArgs.enable;
		}
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_biologyData = m_entity.model?.Get<BiologyAvatar>();
		m_lookAtIK = m_entity.model?.Get<RootMotion.FinalIK.LookAtIK>();
		m_grounderIK = m_entity.data.characterControlProperty.groundIk;
		if (m_grounderIK != null)
		{
			m_maxStep = m_grounderIK.solver.maxStep;
			m_footSpeed = m_grounderIK.solver.footSpeed;
			m_pelvisWeight = m_grounderIK.solver.lowerPelvisWeight;
			m_pelvisSpeed = m_grounderIK.solver.pelvisSpeed;
			m_entity.model?.Gets(ref m_legIKs);
			leftBakeConfig = m_entity.data.characterControlProperty.bakeAnimationConfig?.GetBakeAnimCurve(EAnimState.Walk, EBoneName.LeftFoot);
			rightBakeConfig = m_entity.data.characterControlProperty.bakeAnimationConfig?.GetBakeAnimCurve(EAnimState.Walk, EBoneName.RightFoot);
			if (leftBakeConfig != null && rightBakeConfig != null)
			{
				leftFootBone = m_legIKs.get_Item(0).solver.toe.transform;
				rightFootBone = m_legIKs.get_Item(1).solver.toe.transform;
			}
		}
		else
		{
			m_grounderQuadruped = m_entity.data.characterControlProperty.groundQuadrupedIk;
			if (m_grounderQuadruped != null)
			{
				m_entity.model?.Gets(ref m_limbIk);
				isFourLeg = true;
			}
		}
		if (m_biologyData != null && m_entity.data is HeroData)
		{
			m_biologyData.AddPartUpdateListener(UpdateLodAction);
		}
		m_aimIk = m_entity.model.transform.gameObject.GetComponentInChildren<AimIK>();
		if ((bool)m_aimIk)
		{
			m_aimIk.solver.axis = DefaultAimIKAxis;
		}
		ArmIK[] componentsInChildren = m_entity.model.transform.gameObject.GetComponentsInChildren<ArmIK>();
		if (componentsInChildren != null && componentsInChildren.Length == 2)
		{
			m_armIK_L = componentsInChildren[0];
			m_armIK_R = componentsInChildren[1];
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity.data.controlProperty.background)
		{
			return;
		}
		using (new ProfilerScopeName("HeroIKSystem::OnUpdate"))
		{
			if (!m_entity.IsValid() || m_entity.transform == null || m_entity.data.characterControlProperty == null)
			{
				return;
			}
			if (m_shootStatus == ShootStatus.Shooting)
			{
				UpdateShootIK(deltaTime);
			}
			SetAimIKPosition();
			if (m_entity.data.characterControlProperty.IsGrounded() && m_EntityHandle == EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data.controllingEntity)
			{
				if (!isFourLeg)
				{
					PredictFootIK();
					SetTwoLegIKValue();
				}
				else
				{
					SetFourLegIKValue();
				}
			}
		}
	}

	private void SetAimIKPosition()
	{
		if (isAiming && !(m_aimIk == null) && !(m_armIK_L == null) && !(m_armIK_R == null) && systemUpdateAimPosition)
		{
			m_aimIk.solver.target.position = m_entity.data.aimPosition;
			if (leftArmAiming)
			{
				m_armIK_L.solver.arm.target.position = m_entity.data.aimPosition;
			}
			if (rightArmAiming)
			{
				m_armIK_R.solver.arm.target.position = m_entity.data.aimPosition;
			}
		}
	}

	private void PredictFootIK()
	{
		if (leftBakeConfig == null || rightBakeConfig == null || m_grounderIK == null || m_grounderIK.weight == 0f || m_entity.characterMovement.velocity == Vector3.zero)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_entity.data.animator.GetCurrentAnimatorStateInfo(0);
		if (!(currentAnimatorStateInfo.name != "Walk"))
		{
			int num = Mathf.FloorToInt((float)(currentAnimatorStateInfo.normalizedTime * (double)currentAnimatorStateInfo.length * 60.0));
			if (leftUp && leftBakeConfig.animCurveY.Evaluate(num) <= 0.05f)
			{
				StepPredict(leftFootBone, leftBakeConfig.stepLength, leftBakeConfig.stepHeight, leftBakeConfig.highestStepLength);
				leftUp = false;
			}
			if (rightUp && rightBakeConfig.animCurveY.Evaluate(num) <= 0.05f)
			{
				StepPredict(rightFootBone, rightBakeConfig.stepLength, rightBakeConfig.stepHeight, rightBakeConfig.highestStepLength);
				rightUp = false;
			}
			if (leftBakeConfig.animCurveY.Evaluate(num) >= 0.95f)
			{
				leftUp = true;
			}
			if (leftBakeConfig.animCurveY.Evaluate(num) >= 0.95f)
			{
				rightUp = true;
			}
		}
	}

	public override void OnLateUpdate()
	{
		if (m_entity != null && m_entity.IsValid() && !m_entity.data.controlProperty.background)
		{
			BlinkEye();
		}
	}

	private void SetIkWeight(float value)
	{
		if ((!(value > 0f) || !CameraUtility.GetIsInFace()) && (!(value > 0f) || m_entity.state.IsAllowIK()))
		{
			m_ikWeight = value;
			UpdateWeight(m_ikWeight);
		}
	}

	private void UpdateWeight(float weight)
	{
		if (!isFourLeg)
		{
			if (m_grounderIK != null)
			{
				m_grounderIK.totalWeight = weight;
			}
			for (int i = 0; i < m_legIKs.Count; i++)
			{
				if (!m_legIKs.get_Item(i).enabled && weight > 0f)
				{
					m_legIKs.get_Item(i).enabled = true;
				}
			}
			return;
		}
		if (m_grounderQuadruped != null)
		{
			m_grounderQuadruped.weight = weight;
		}
		for (int j = 0; j < m_limbIk.Count; j++)
		{
			if (!m_limbIk.get_Item(j).enabled && weight > 0f)
			{
				m_limbIk.get_Item(j).enabled = true;
			}
		}
	}

	private Vector3 StepPredict(Transform foot, float stepLength, float stepHeight, float highestStepLength)
	{
		return Vector3.zero;
	}

	private void SetClothConstraint(bool value, bool forceSet)
	{
		if ((bool)m_grounderIK && !isFourLeg)
		{
			if (forceSet)
			{
				m_grounderIK.activeClothConstraint = value;
			}
			else if (m_entity.state.GetCurrentStateType() != EFsmStateType.Idle)
			{
				m_grounderIK.activeClothConstraint = value;
			}
		}
	}

	private void SetArmIKLockClothWeight(float leftWeight, float rightWeight)
	{
		if (m_armIK_L != null)
		{
			m_armIK_L.lockClothWeight = Mathf.Clamp01(leftWeight);
		}
		if (m_armIK_R != null)
		{
			m_armIK_R.lockClothWeight = Mathf.Clamp01(rightWeight);
		}
	}

	private void SetTwoLegIKValue()
	{
		if (m_grounderIK == null || m_grounderIK.manualControl || !WorldSceneManager.HaveHeightInfoFile() || m_entity.data.characterControlProperty.maxStepCurve.length == 0)
		{
			return;
		}
		if (m_grounderIK.weight <= 0f || m_entity.characterMovement.velocity.magnitude <= 0.2f)
		{
			ResetTwoLegConfig();
			return;
		}
		float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(m_entity.data.transform.position);
		float positionHeightIgnoreWaterDepth2 = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(m_entity.data.transform.position + m_entity.data.transform.forward * 0.3f);
		float num = positionHeightIgnoreWaterDepth - positionHeightIgnoreWaterDepth2;
		if (num != 0f)
		{
			if (Mathf.Abs(num) > m_entity.characterMovement.stepOffset * 1.5f)
			{
				ResetTwoLegConfig();
				return;
			}
			CharacterControlProperty characterControlProperty = m_entity.data.characterControlProperty;
			m_grounderIK.solver.quality = ((!(num < 0f)) ? Grounding.Quality.Simple : Grounding.Quality.Best);
			m_grounderIK.solver.footSpeed = characterControlProperty.footSpeedCurve.Evaluate(num);
			m_grounderIK.solver.lowerPelvisWeight = characterControlProperty.pelvisWeightCurve.Evaluate(num);
			m_grounderIK.solver.pelvisSpeed = characterControlProperty.pelvisSpeedCureve.Evaluate(num);
			bool flag = 1f - m_grounderIK.weight <= Time.deltaTime * 5f;
			m_grounderIK.solver.maxStep = (flag ? characterControlProperty.maxStepCurve.Evaluate(num) : m_maxStep);
		}
	}

	private void SetFourLegIKValue()
	{
		if (m_grounderQuadruped.manualControl || !WorldSceneManager.HaveHeightInfoFile())
		{
			return;
		}
		float num = m_entity.characterMovement.radius * 0.5f;
		float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(m_entity.data.transform.position - m_entity.data.transform.forward * num);
		float positionHeightIgnoreWaterDepth2 = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(m_entity.data.transform.position + m_entity.data.transform.forward * num);
		float num2 = positionHeightIgnoreWaterDepth - positionHeightIgnoreWaterDepth2;
		if (num2 <= 0.1f)
		{
			if (!(num2 <= -1f))
			{
				if (!(num2 >= -0.1f))
				{
					goto IL_00d3;
				}
				if (num2 == 0f)
				{
				}
			}
		}
		else if (!(num2 >= 1f))
		{
			goto IL_00d3;
		}
		bool flag = true;
		goto IL_00d5;
		IL_00d5:
		if (flag)
		{
			ResetFourLegConfig();
		}
		else if (num2 < 0f)
		{
			Grounding solver = m_grounderQuadruped.solver;
			CharacterControlProperty characterControlProperty = m_entity.data.characterControlProperty;
			solver.lowerPelvisWeight = ((characterControlProperty != null) ? characterControlProperty.uphillPelvisWeight[1] : 0.8f);
			Grounding forelegSolver = m_grounderQuadruped.forelegSolver;
			CharacterControlProperty characterControlProperty2 = m_entity.data.characterControlProperty;
			forelegSolver.lowerPelvisWeight = ((characterControlProperty2 != null) ? characterControlProperty2.uphillPelvisWeight[0] : 0.8f);
			Grounding solver2 = m_grounderQuadruped.solver;
			CharacterControlProperty characterControlProperty3 = m_entity.data.characterControlProperty;
			solver2.maxStep = ((characterControlProperty3 != null) ? characterControlProperty3.uphillMaxStep[1] : 1f);
			Grounding forelegSolver2 = m_grounderQuadruped.forelegSolver;
			CharacterControlProperty characterControlProperty4 = m_entity.data.characterControlProperty;
			forelegSolver2.maxStep = ((characterControlProperty4 != null) ? characterControlProperty4.uphillMaxStep[0] : 0.5f);
		}
		else if (num2 > 0f)
		{
			Grounding solver3 = m_grounderQuadruped.solver;
			CharacterControlProperty characterControlProperty5 = m_entity.data.characterControlProperty;
			solver3.lowerPelvisWeight = ((characterControlProperty5 != null) ? characterControlProperty5.downhillPelvisWeight[1] : 1f);
			Grounding forelegSolver3 = m_grounderQuadruped.forelegSolver;
			CharacterControlProperty characterControlProperty6 = m_entity.data.characterControlProperty;
			forelegSolver3.lowerPelvisWeight = ((characterControlProperty6 != null) ? characterControlProperty6.downhillPelvisWeight[0] : 0.5f);
			Grounding solver4 = m_grounderQuadruped.solver;
			CharacterControlProperty characterControlProperty7 = m_entity.data.characterControlProperty;
			solver4.maxStep = ((characterControlProperty7 != null) ? characterControlProperty7.downhillMaxStep[1] : 0.5f);
			Grounding forelegSolver4 = m_grounderQuadruped.forelegSolver;
			CharacterControlProperty characterControlProperty8 = m_entity.data.characterControlProperty;
			forelegSolver4.maxStep = ((characterControlProperty8 != null) ? characterControlProperty8.downhillMaxStep[0] : 1f);
		}
		return;
		IL_00d3:
		flag = false;
		goto IL_00d5;
	}

	public override void OnReset()
	{
		m_legIKs.Clear();
		if (m_biologyData != null && m_entity.data is HeroData)
		{
			m_biologyData.RemovePartUpdateListener(UpdateLodAction);
		}
		m_EntityHandle = null;
		m_grounderIK = null;
		m_ikWeight = 1f;
		m_maxStep = 0f;
		m_footSpeed = 0f;
		isFourLeg = false;
		m_limbIk.Clear();
		m_grounderQuadruped = null;
		leftBakeConfig = null;
		rightBakeConfig = null;
		leftUp = true;
		rightUp = true;
		ResetBlinkState();
		m_aimIk = null;
		SetArmIKLockClothWeight(0f, 0f);
		m_armIK_L = null;
		m_armIK_R = null;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		return m_EntityHandle != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SetIKWeight:
		{
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = args as HeroSetIKWeightTransmitArgs;
			SetIkWeight(heroSetIKWeightTransmitArgs.weight);
			break;
		}
		case ETransmitType.SetArmIKLockClothWeight:
		{
			ArmIKLockClothWeightTransmitArgs armIKLockClothWeightTransmitArgs = args as ArmIKLockClothWeightTransmitArgs;
			SetArmIKLockClothWeight(armIKLockClothWeightTransmitArgs.leftWeight, armIKLockClothWeightTransmitArgs.rightWeight);
			break;
		}
		case ETransmitType.GroundIKClothConstraint:
		{
			GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = args as GroundIKClothConstraintTransmitArgs;
			SetClothConstraint(groundIKClothConstraintTransmitArgs.active, groundIKClothConstraintTransmitArgs.forceSet);
			break;
		}
		case ETransmitType.SetEyeBlink:
			SetEyeBlink(args);
			break;
		case ETransmitType.EnableAimIK:
		{
			EnableAimIKTransmitArgs enableAimIKTransmitArgs = args as EnableAimIKTransmitArgs;
			isAiming = enableAimIKTransmitArgs.enable;
			if (m_aimIk == null || m_armIK_L == null || m_armIK_R == null)
			{
				break;
			}
			if (isAiming)
			{
				m_aimIk.solver.axis = DefaultAimIKAxis;
				m_aimIk.solver.transform = m_entity.model.GetTransform(enableAimIKTransmitArgs.aimTransform);
				m_aimIk.solver.IKPositionWeight = 1f;
				leftArmAiming = enableAimIKTransmitArgs.leftHandAim;
				rightArmAiming = enableAimIKTransmitArgs.rightHandAim;
				systemUpdateAimPosition = enableAimIKTransmitArgs.systemUpdateAimPosition;
				if (leftArmAiming)
				{
					m_armIK_L.solver.IKPositionWeight = 1f;
				}
				if (rightArmAiming)
				{
					m_armIK_R.solver.IKPositionWeight = 1f;
				}
			}
			else
			{
				m_aimIk.solver.IKPositionWeight = 0f;
				m_armIK_L.solver.IKPositionWeight = 0f;
				m_armIK_R.solver.IKPositionWeight = 0f;
				leftArmAiming = false;
				rightArmAiming = false;
				systemUpdateAimPosition = false;
				m_aimIk.solver.transform = null;
			}
			break;
		}
		case ETransmitType.KiboCatchShootIKStart:
			ShootIKStart();
			break;
		case ETransmitType.KiboCatchShootIKOver:
			ShootIKOver();
			break;
		case ETransmitType.KiboCatchAimIKStart:
			AimIKStart(args as KiboCatchAimIKTransmitArgs);
			break;
		case ETransmitType.KiboCatchAimIKOver:
			AimIKOver();
			break;
		}
	}

	private void AimIKStart(KiboCatchAimIKTransmitArgs args)
	{
		m_shootHandType = args.shootHandType;
		if (CameraManager.GetTactics(ECameraType.KiboCatch) is KiboCatchCameraTacticsManager kiboCatchCameraTacticsManager)
		{
			if (m_aimIk != null)
			{
				m_aimIk.solver.axis = new Vector3(0f, 1f, 0f);
			}
			if (m_shootHandType == ShootHandType.LeftHandShooting && m_armIK_L != null)
			{
				kiboCatchCameraTacticsManager.SetHandTarget(m_armIK_L.solver.arm.target, args.handTargetOffset);
			}
			if (m_shootHandType == ShootHandType.RightHandShooting && m_armIK_R != null)
			{
				kiboCatchCameraTacticsManager.SetHandTarget(m_armIK_R.solver.arm.target, args.handTargetOffset);
			}
		}
	}

	private void AimIKOver()
	{
		ShootIKOver();
		m_shootHandType = ShootHandType.None;
		if (CameraManager.GetTactics(ECameraType.KiboCatch) is KiboCatchCameraTacticsManager kiboCatchCameraTacticsManager)
		{
			kiboCatchCameraTacticsManager.SetHandTarget(null, Vector3.zero);
		}
	}

	private void ShootIKStart()
	{
		m_shootTime = 0f;
		m_shootStatus = ShootStatus.Shooting;
		m_armIK_R.solver.IKPositionWeight = 0f;
		if (m_aimIk != null)
		{
			m_aimIk.solver.transform = m_entity.model.GetTransform("Head");
			m_aimIk.solver.axis = new Vector3(0f, 1f, 0f);
			m_aimIk.solver.IKPositionWeight = 0f;
			m_aimIk.solver.target.localPosition = m_entity.data.characterControlProperty.kiboCatchAimTargetOffset;
		}
		if (m_shootHandType == ShootHandType.LeftHandShooting && m_armIK_L != null)
		{
			m_armIK_L.solver.IKPositionWeight = 0f;
		}
		if (m_shootHandType == ShootHandType.RightHandShooting && m_armIK_R != null)
		{
			m_armIK_R.solver.IKPositionWeight = 0f;
		}
	}

	private void ShootIKOver()
	{
		m_shootTime = 0f;
		m_shootStatus = ShootStatus.NoShooting;
		if (m_shootHandType == ShootHandType.LeftHandShooting && m_armIK_L != null)
		{
			m_armIK_L.solver.IKPositionWeight = 0f;
		}
		if (m_shootHandType == ShootHandType.RightHandShooting && m_armIK_R != null)
		{
			m_armIK_R.solver.IKPositionWeight = 0f;
		}
	}

	private void UpdateShootIK(float deltaTime)
	{
		m_shootTime += deltaTime;
		CharacterControlProperty characterControlProperty = m_entity.data.characterControlProperty;
		if (m_shootHandType == ShootHandType.LeftHandShooting && m_armIK_L != null)
		{
			m_armIK_L.solver.IKPositionWeight = characterControlProperty.EvaluateHandIkWeight(m_shootTime);
		}
		if (m_shootHandType == ShootHandType.RightHandShooting && m_armIK_R != null)
		{
			m_armIK_R.solver.IKPositionWeight = characterControlProperty.EvaluateHandIkWeight(m_shootTime);
		}
		if (m_aimIk != null)
		{
			m_aimIk.solver.IKPositionWeight = characterControlProperty.EvaluateAimIkWeight(m_shootTime);
		}
	}

	private void ResetTwoLegConfig()
	{
		m_grounderIK.solver.maxStep = m_maxStep;
		m_grounderIK.solver.footSpeed = m_footSpeed;
		m_grounderIK.solver.lowerPelvisWeight = m_pelvisWeight;
		m_grounderIK.solver.pelvisSpeed = m_pelvisSpeed;
		m_grounderIK.solver.quality = Grounding.Quality.Simple;
	}

	private void ResetFourLegConfig()
	{
		m_grounderQuadruped.solver.lowerPelvisWeight = 0f;
		m_grounderQuadruped.forelegSolver.lowerPelvisWeight = 0f;
		m_grounderQuadruped.forelegSolver.maxStep = 0.5f;
		m_grounderQuadruped.forelegSolver.maxStep = 0.5f;
	}
}
