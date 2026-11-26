using Azur.Core.MMap;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class SpecialCameraBehavior : SkillBehaviorBase
{
	private EntityHandle m_playerEntity;

	private EntityHandle m_petEntity;

	private ConfigSpecialCameraBehaviorData m_data;

	private new bool isStart;

	private float m_lastCameraPOVHorizontal;

	private GameObject m_followObj;

	private bool m_isLootAt;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "SpecialCameraBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_petEntity = unit;
		m_data = data.ReadAs<ConfigSpecialCameraBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		isStart = false;
		if (CameraManager.petTogetherSkillFinalIgnore)
		{
			return;
		}
		if (m_followObj == null)
		{
			m_followObj = new GameObject("FollowObj");
		}
		m_playerEntity = EntityManager.ControllingEntity;
		if (!string.IsNullOrEmpty(m_data.camera))
		{
			PetBreakSkillCameraTacticsManager petBreakSkillCameraTacticsManager = CameraManager.CreatePetBreakTactics();
			if (petBreakSkillCameraTacticsManager != null)
			{
				isStart = true;
				m_isLootAt = false;
				m_followObj.transform.position = Vector3.Lerp(m_petEntity.entity.transform.worldPosition, m_playerEntity.entity.data.transform.worldPosition, m_data.offsetRatio);
				CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.PetBreak, onlyPov: true);
				petBreakSkillCameraTacticsManager.SetFollowObj(m_followObj);
				petBreakSkillCameraTacticsManager.SetLookAtObj(m_followObj);
				petBreakSkillCameraTacticsManager.SetCameraFov(m_data.cameraFOV);
				petBreakSkillCameraTacticsManager.SetCameraDis(m_data.cameraDistance);
				Vector3 to = m_playerEntity.entity.data.jointStrikeSkillLockPosition + UniversalRenderPipeline.rootNode.position - m_followObj.transform.position;
				float num = Vector3.SignedAngle(Vector3.forward, to, Vector3.up);
				petBreakSkillCameraTacticsManager.SetVerticalAxisMinValue(m_data.cameraVerticalValue);
				petBreakSkillCameraTacticsManager.SetVerticalAxisMaxValue(m_data.cameraVerticalValue);
				petBreakSkillCameraTacticsManager.SetHorizontalAxisMinValue(num);
				petBreakSkillCameraTacticsManager.SetHorizontalAxisMaxValue(num);
				petBreakSkillCameraTacticsManager.SetEnabled(isEnable: true);
				petBreakSkillCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = (float)m_data.blendTime / 1000f,
					m_CustomCurve = m_data.blendCurve.ChangeToAnimationCurve(),
					IsValid = true
				};
			}
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (!isStart || m_playerEntity == null || m_petEntity == null || !m_petEntity.IsValid() || m_followObj.IsNull() || m_followObj.IsNull())
		{
			return;
		}
		if (m_isLootAt)
		{
			int num = ((ISkillBehavior)this).startFrame;
			int num2 = ((ISkillBehavior)this).endFrame;
			if (frame <= num + m_data.lookAtBlendFrameCount)
			{
				m_followObj.transform.position = Vector3.Lerp(m_petEntity.entity.transform.worldPosition, m_playerEntity.entity.data.transform.worldPosition, m_data.lookAtBlendCurve.Evaluate((float)(frame - num) * 1f / (float)m_data.lookAtBlendFrameCount));
			}
			else if (frame >= num2 - m_data.lookAtBlendFrameCount)
			{
				m_followObj.transform.position = Vector3.Lerp(m_petEntity.entity.transform.worldPosition, m_playerEntity.entity.data.transform.worldPosition, m_data.lookAtBlendCurve.Evaluate((float)(num2 - frame) * 1f / (float)m_data.lookAtBlendFrameCount));
			}
			else
			{
				m_followObj.transform.position = Vector3.Lerp(m_petEntity.entity.transform.worldPosition, m_playerEntity.entity.data.transform.worldPosition, m_data.lookAtBlendCurve.Evaluate(1));
			}
		}
		else
		{
			m_followObj.transform.position = Vector3.Lerp(m_petEntity.entity.transform.worldPosition, m_playerEntity.entity.data.transform.worldPosition, m_data.offsetRatio);
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		EndSpecialCamera();
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_followObj != null)
		{
			ExternalManager.Destroy(m_followObj);
			m_followObj = null;
		}
	}

	private void EndSpecialCamera()
	{
		if (isStart && !CameraManager.petTogetherSkillFinalIgnore)
		{
			m_playerEntity = EntityManager.ControllingEntity;
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			NewCameraTacticsBase tactics2 = CameraManager.GetTactics(ECameraType.PetBreak);
			if (tactics2 != null)
			{
				tactics.SetCameraPOVHorizontal(tactics2.GetCameraPovH());
				tactics.SetCameraPOVVertical(tactics2.GetCameraPovV());
				tactics2.SetEnabled(isEnable: false);
			}
		}
	}
}
