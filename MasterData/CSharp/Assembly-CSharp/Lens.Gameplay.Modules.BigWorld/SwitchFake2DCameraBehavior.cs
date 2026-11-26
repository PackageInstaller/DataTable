using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchFake2DCameraBehavior : SkillBehaviorBase
{
	private ConfigSwitchFake2DCameraBehaviorData m_data;

	private bool m_removeCamera;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "SwitchFake2DCameraBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigSwitchFake2DCameraBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		Fake2DCameraTacticsManager fake2DCameraTacticsManager = CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager;
		m_removeCamera = fake2DCameraTacticsManager == null;
		if (!string.IsNullOrEmpty(m_data.camera))
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate(m_data.camera, EAssetOperationModule.Camera);
			if (fake2DCameraTacticsManager != null)
			{
				CinemachineVirtualCamera component = gameObject.GetComponent<CinemachineVirtualCamera>();
				if (component != null)
				{
					CinemachineFramingTransposer component2 = component.GetComponent<CinemachineFramingTransposer>();
					Fake2DCameraTacticsManager.ChangeFake2DParam(component.m_Lens.FieldOfView, component2?.m_CameraDistance ?? 0f, (float)m_data.blendTime / 1000f);
				}
			}
			else
			{
				fake2DCameraTacticsManager = CameraManager.CreateTactics<Fake2DCameraTacticsManager>(gameObject, ECameraType.Fake2D);
				fake2DCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = (float)m_data.blendTime / 1000f,
					m_CustomCurve = m_data.blendCurve.ToAnimationCurve(),
					IsValid = true
				};
				fake2DCameraTacticsManager.SetEnabled(isEnable: true);
			}
		}
		else if (fake2DCameraTacticsManager != null)
		{
			Fake2DCameraTacticsManager.ChangeFake2DParam(m_data.fov, m_data.distance, m_data.blendTime);
		}
		else
		{
			Fake2DCameraTacticsManager.EnterFake2DCamera(0f, m_data.distance, m_data.fov);
		}
	}

	public override void End()
	{
		base.End();
		EndSpecialCamera();
	}

	private void EndSpecialCamera()
	{
		if (isStart)
		{
			if (!m_removeCamera)
			{
				Fake2DCameraTacticsManager.ResetFake2DParam((float)m_data.blendTime / 1000f);
			}
			else
			{
				CameraManager.RemoveTactics(CameraManager.GetTactics(ECameraType.Fake2D));
			}
		}
	}
}
