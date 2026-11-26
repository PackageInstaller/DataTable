using Azur.Core.MMap;
using Azur.Gameplay.WorldElapse;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(30)]
public class CullEntityTimeScaleBehavior : SkillBehaviorBase
{
	private EntityHandle m_unit;

	private ConfigCullEntityTimeScaleData m_data;

	private EEntityTypeFilter entityTypeFilter;

	private int m_globalTimeScaleCurveIndex;

	private int m_CurrentFrame;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "CullEntityTimeScaleBehavior";

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void Start()
	{
		base.Start();
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode || (m_data.runOnServer && (!BattleManager.IsInKiBoBattle() || KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_Simulator)))
		{
			return;
		}
		isStart = false;
		if (CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager)
		{
			_ = lookAtCameraTacticsManager.lookAtTarget;
			if (m_unit.entity.data.entityType == EEntityType.Pet && CameraManager.pettimelineFinalIgnore)
			{
				return;
			}
		}
		AzurWorld.WorldElapseMgr.SetControlsFlag(EElapseControlsFlag.PlayerUltraSkill);
		AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.UltimateCutin);
		isStart = true;
		if (m_data.ignoreCameraTimeScale)
		{
			AzurWorld.WorldElapseMgr.CommonCameraScale(cameraScale: true, ETimePauseTypeFlag.EE3CMode);
		}
		if (m_data.ignoreSelfTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, m_unit.entity.data.entityId);
		}
		MyFloat myFloat = m_data.animationCurve.Evaluate(0);
		m_globalTimeScaleCurveIndex = TimeScaleManager.SetGlobalTimeScaleForever(myFloat, m_data.timeScalePriority, m_data.campTypeFilter, entityTypeFilter);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		m_CurrentFrame = frame - startFrame;
		TimeScaleManager.UpdateGlobalTimeScaleForever(m_globalTimeScaleCurveIndex, m_data.animationCurve.Evaluate((float)m_CurrentFrame * 1f / (float)m_data.frameCount));
	}

	public override void End()
	{
		base.End();
		if (isStart && (!m_data.runOnServer || (BattleManager.IsInKiBoBattle() && KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_Simulator)))
		{
			TimeScaleManager.RemoveGlobalTimeScale(m_globalTimeScaleCurveIndex);
			if (m_CurrentFrame < m_data.frameCount)
			{
				TimeScaleManager.SetGlobalTimeScaleCurve(m_data.animationCurve.ToMyCurve(), (float)m_data.frameCount / 60f, m_data.timeScalePriority, m_data.campTypeFilter, entityTypeFilter, (float)m_CurrentFrame / 60f);
			}
			AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.UltimateCutin);
			AzurWorld.WorldElapseMgr.RemoveControlsFlag(EElapseControlsFlag.PlayerUltraSkill);
			TimeScaleManager.WorldTimeScaleUpdate();
			if (m_data.ignoreCameraTimeScale)
			{
				AzurWorld.WorldElapseMgr.CommonCameraScale(cameraScale: false, ETimePauseTypeFlag.EE3CMode);
			}
			if (m_data.ignoreSelfTimeScale)
			{
				TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, m_unit.entity.data.entityId);
			}
		}
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_unit = entity;
		m_data = data.ReadAs<ConfigCullEntityTimeScaleData>();
		entityTypeFilter = (EEntityTypeFilter)m_data.entityFilter;
	}
}
