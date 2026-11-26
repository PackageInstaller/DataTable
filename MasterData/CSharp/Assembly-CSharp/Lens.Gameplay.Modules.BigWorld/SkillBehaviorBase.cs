using System.Threading;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class SkillBehaviorBase : ISkillBehavior, IClass
{
	protected CancellationTokenSource m_cancellationTokenSource;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual string behaviorName { get; set; } = "SkillBehaviorBase";

	public int skillId { get; set; }

	public int skillTrackId { get; set; }

	public int skillIndex { get; set; }

	public int behaviorIndex { get; set; }

	public int timelineGroupIndex { get; set; }

	public bool isMainControlBehavior { get; set; }

	public TrackTargetExecutionEnvironment targetExecutionEnvironment { get; set; }

	public virtual BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.NoUpdate;

	public virtual int startFrame { get; set; }

	public int tempIndex { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public int activeListIndex { get; set; } = -1;

	public float startDeltaTime { get; set; }

	public float updateTime { get; set; }

	public ISubSkillPlayer subSkillPlayer { get; set; }

	public virtual void OnReset()
	{
		subSkillPlayer = null;
		activeListIndex = -1;
	}

	public virtual void Start()
	{
		updateTime = 0f;
	}

	public virtual void Update(int frame)
	{
		if (behaviorUpdateMode == BehaviorUpdateMode.PreFrameUpdate || behaviorUpdateMode == BehaviorUpdateMode.PostFrameUpdate)
		{
			updateTime = (float)(frame - startFrame) * (1f / 60f);
		}
	}

	public virtual void UpdateTime(float deltaTime, int frame)
	{
		if (behaviorUpdateMode == BehaviorUpdateMode.TimeUpdate)
		{
			updateTime += deltaTime;
		}
	}

	public virtual void LateUpdate(int frame)
	{
	}

	public virtual void End()
	{
	}

	public virtual void Initialize(EntityHandle entity, ConfigObject data)
	{
	}

	protected CustomBattleVerifyInfo CreateRelatedVerifyInfo(bool refreshBattleIndex = true)
	{
		return new CustomBattleVerifyInfo
		{
			battleIndex = (refreshBattleIndex ? BattleVerifyService.GetBattleIndex() : 0),
			relatedIndex = subSkillPlayer.skillVerifyInfo.battleIndex,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSkill,
			source_id = behaviorIndex,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
	}

	protected void TryClearTokenSource(ITimeline playableDirector)
	{
		if (m_cancellationTokenSource != null)
		{
			if (playableDirector == null)
			{
				m_cancellationTokenSource.Cancel();
			}
			m_cancellationTokenSource.Dispose();
			m_cancellationTokenSource = null;
		}
	}
}
