using System.Threading;
using Azur.Core.MMap;
using Cinemachine;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class RemoteCommTimelineBehavior : SkillBehaviorBase, ISkillTimeBehavior
{
	private ConfigCommTimelineBehaviorData m_data;

	private EntityHandle m_unit;

	private ITimeline m_playableDirector;

	private ISkillBehavior _skillBehaviorImplementation;

	private float m_duration;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "RemoteCommTimelineBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigCommTimelineBehaviorData>();
		m_unit = unit;
	}

	public override void Start()
	{
		base.Start();
		m_cancellationTokenSource = new CancellationTokenSource();
		UniTask.Void(async () =>
		{
			m_playableDirector = await TimelineManager.StoreNGet(m_data.timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token);
			m_playableDirector.Validate();
			m_playableDirector.Bind(m_unit.entity.data.transform.GetRawTransform(), ETimelineBindType.Local, Vector3.zero, Vector3.zero, canBreak: false, null, null);
			m_playableDirector.Stop();
			m_playableDirector.autoFree = false;
		});
		m_duration = 0f;
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		m_duration += deltaTime;
		if (m_playableDirector != null)
		{
			m_playableDirector.SetTime(m_duration);
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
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
	}
}
