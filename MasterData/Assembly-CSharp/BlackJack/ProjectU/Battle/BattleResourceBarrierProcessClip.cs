using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceBarrierProcessClip : ProcessClip
{
	private const float DefaultTimeoutSeconds = 10f;

	private BattleResourcePlan m_plan;

	private string m_phase;

	private float m_startTime;

	private int m_waitCount;

	private int m_waitToken;

	private bool m_active;

	public static BattleResourceBarrierProcessClip Create(BattleResourcePlan _1, string _1)
	{
		BattleResourceBarrierProcessClip battleResourceBarrierProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<BattleResourceBarrierProcessClip>();
		battleResourceBarrierProcessClip.m_plan = _1;
		battleResourceBarrierProcessClip.m_phase = _1;
		battleResourceBarrierProcessClip.m_waitToken++;
		return battleResourceBarrierProcessClip;
	}

	protected override void OnStartClip()
	{
		m_active = true;
		m_startTime = Time.realtimeSinceStartup;
		if (isInstant || BattleStaticVar.isSkippingBattlePerformance || BattleStaticVar.onlySendProcess)
		{
			End();
			return;
		}
		int waitToken = m_waitToken;
		bool registrationCompleted = false;
		bool completedSynchronously = false;
		bool synchronousSuccess = true;
		m_waitCount = Singleton<BattleResourceScheduler>.Instance.WaitForBlocking(m_plan, (bool flag) =>
		{
			if (!registrationCompleted)
			{
				completedSynchronously = true;
				synchronousSuccess = flag;
			}
			else
			{
				OnResourcesCompleted(waitToken, flag);
			}
		});
		registrationCompleted = true;
		if (completedSynchronously)
		{
			OnResourcesCompleted(waitToken, synchronousSuccess);
		}
	}

	protected override void OnUpdate(float _1)
	{
		if (m_active && isStart && !(Time.realtimeSinceStartup - m_startTime < 10f))
		{
			float num = (Time.realtimeSinceStartup - m_startTime) * 1000f;
			Debug.Log($"[BattleResourceBarrier] batch={((m_plan != null) ? m_plan.BatchId : 0)} phase={m_phase} waitCount={m_waitCount} loadingMs={num:F1} success=0 timeout=1");
			m_active = false;
			End();
		}
	}

	protected override void OnEndClip()
	{
		m_active = false;
	}

	protected override void OnSkipClip()
	{
		m_active = false;
		m_waitToken++;
	}

	protected override void OnUninit()
	{
		m_active = false;
		m_waitToken++;
	}

	public override void OnRelease()
	{
		m_plan = null;
		m_phase = null;
		m_startTime = 0f;
		m_waitCount = 0;
		m_active = false;
		m_waitToken++;
		base.OnRelease();
	}

	private void OnResourcesCompleted(int _1, bool _1)
	{
		if (m_active && isStart && _1 == m_waitToken)
		{
			float num = (Time.realtimeSinceStartup - m_startTime) * 1000f;
			if (m_waitCount > 0 || !_1)
			{
				Debug.Log($"[BattleResourceBarrier] batch={((m_plan != null) ? m_plan.BatchId : 0)} phase={m_phase} waitCount={m_waitCount} loadingMs={num:F1} success={(_1 ? 1 : 0)} timeout=0");
			}
			m_active = false;
			End();
		}
	}
}
