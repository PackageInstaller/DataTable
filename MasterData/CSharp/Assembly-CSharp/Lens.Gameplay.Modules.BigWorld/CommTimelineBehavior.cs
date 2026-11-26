using System.Threading;
using Azur.Core.MMap;
using Cinemachine;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class CommTimelineBehavior : SkillBehaviorBase, ISkillTimeBehavior
{
	private ConfigCommTimelineBehaviorData m_data;

	private EntityHandle m_unit;

	private ITimeline m_playableDirector;

	private ISkillBehavior _skillBehaviorImplementation;

	private float m_duration;

	private bool m_hideBreakEffect;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "CommTimelineBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigCommTimelineBehaviorData>();
		m_unit = unit;
	}

	public override void Start()
	{
		base.Start();
		m_hideBreakEffect = false;
		m_cancellationTokenSource = new CancellationTokenSource();
		CancellationToken token = m_cancellationTokenSource.Token;
		UniTask.Void(async () =>
		{
			ITimeline timeline = await TimelineManager.StoreNGet(m_data.timelinePath, m_unit.entity.data.entityId, token);
			timeline.autoFree = false;
			if (m_hideBreakEffect || token.IsCancellationRequested)
			{
				timeline.Stop();
				TimelineManager.Free(timeline);
			}
			else
			{
				m_playableDirector = timeline;
				m_playableDirector.Validate();
				m_playableDirector.Bind(m_unit.entity.data.transform.GetRawTransform(), ETimelineBindType.Local, Vector3.zero, Vector3.zero, canBreak: false, null, null);
				m_playableDirector.Stop();
			}
		});
		m_duration = 0f;
		DriveManager.AddDrive(EExternalDrive.HideBreakEffect, OnHideBreakEffect);
	}

	private void OnHideBreakEffect(BaseDriveArgs obj)
	{
		if (!(obj is HideBreakEffectArgs { hideBerak: not false }))
		{
			return;
		}
		m_hideBreakEffect = true;
		if (m_playableDirector != null)
		{
			if (m_playableDirector is TimelineControl)
			{
				CinemachineBrain.SoloCamera = null;
			}
			m_playableDirector.Stop();
			TimelineManager.Free(m_playableDirector);
			m_playableDirector = null;
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		m_duration += deltaTime;
		if (!m_hideBreakEffect && m_playableDirector != null)
		{
			m_playableDirector.SetTime(m_duration);
		}
	}

	public override void End()
	{
		base.End();
		TryClearTokenSource(m_playableDirector);
		if (m_playableDirector is TimelineControl)
		{
			CinemachineBrain.SoloCamera = null;
		}
		if (m_playableDirector != null)
		{
			m_playableDirector.SetTime(m_playableDirector.duration);
			m_playableDirector.Stop();
			TimelineManager.Free(m_playableDirector);
			m_playableDirector = null;
		}
		DriveManager.RemoveDrive(EExternalDrive.HideBreakEffect, OnHideBreakEffect);
	}

	public override void OnReset()
	{
		base.OnReset();
		TryClearTokenSource(m_playableDirector);
		((ISkillBehavior)this).isStart = false;
		if (m_playableDirector != null)
		{
			m_playableDirector.Stop();
			m_playableDirector.SetTime(0f);
			TimelineManager.Free(m_playableDirector);
			m_playableDirector = null;
		}
		DriveManager.RemoveDrive(EExternalDrive.HideBreakEffect, OnHideBreakEffect);
	}
}
