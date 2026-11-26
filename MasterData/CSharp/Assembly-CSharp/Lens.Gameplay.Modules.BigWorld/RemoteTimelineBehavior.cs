using System.Threading;
using Azur.Core.MMap;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class RemoteTimelineBehavior : SkillBehaviorBase
{
	private ConfigTimelineBehaviorData m_data;

	private EntityHandle m_unit;

	private bool m_resetWhenEnd;

	private ITimeline m_playableDirector;

	private bool m_followParent = true;

	private ISkillBehavior _skillBehaviorImplementation;

	private float m_duration;

	private TmpPauseInputArgs m_PauseArgs;

	private int m_cullingMask;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "RemoteTimelineBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigTimelineBehaviorData>();
		m_unit = unit;
		m_resetWhenEnd = m_data.resetWhenEnd;
		m_followParent = m_data.followParent;
		m_duration = 0f;
	}

	public override void Start()
	{
		base.Start();
		m_duration = 0f;
		EntityHandle unit = m_unit;
		if (unit != null)
		{
			unit.GetEntity<AliveEntity>().data.moveProperty.SetCantBePushed(_cantBePushed: true);
			unit.GetEntity<AliveEntity>().data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		m_cancellationTokenSource = new CancellationTokenSource();
		UniTask.Void(async () =>
		{
			m_playableDirector = await TimelineManager.StoreNGet(m_data.timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token);
			if (m_playableDirector != null)
			{
				foreach (PlayableBinding output in (m_playableDirector as TimelineControl).playableDirector.playableAsset.outputs)
				{
					if (output.sourceObject is CinemachineTrack cinemachineTrack)
					{
						cinemachineTrack.muted = true;
					}
				}
			}
			m_playableDirector.Validate();
			m_playableDirector.Bind(m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform(), ETimelineBindType.Local, Vector3.zero, Vector3.zero, canBreak: false, null, null);
			if (m_playableDirector.gameObject != null && !m_followParent)
			{
				m_playableDirector.gameObject.transform.SetParent(null);
			}
			m_playableDirector.Play();
		});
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

	public override void End()
	{
		base.End();
		m_unit?.GetEntity<AliveEntity>().data.moveProperty.SetCantBePushed(_cantBePushed: false);
		TryClearTokenSource(m_playableDirector);
		if (m_playableDirector != null)
		{
			m_playableDirector.SetTime(m_playableDirector.duration * 0.99f);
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
			m_playableDirector.gameObject.transform.localScale = Vector3.one;
			TimelineManager.Free(m_playableDirector);
		}
		m_playableDirector = null;
	}
}
