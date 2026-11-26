using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableCommonSettleComponent : PlayableUnitUIComponent
{
	private bool m_isSuccess;

	private float m_completeUICloseDelay;

	private int m_removeTimerId;

	protected override EPlayableUIModule UIModule => EPlayableUIModule.CommonSettle;

	public override bool removeWhenPlayableNodeDispose => true;

	public override bool removeWhenPlayableStopped => false;

	public void ShowCommonSettle(PlayableCommonSettleUIOptions options)
	{
		CancelRemoveTimer();
		m_isSuccess = options.IsSuccess;
		m_completeUICloseDelay = Mathf.Clamp(options.CompleteUICloseDelay, 0f, 5f);
		UpdateModuleData(options);
	}

	public override void OnPlayableStopped()
	{
		CancelRemoveTimer();
		if (m_isSuccess && m_completeUICloseDelay > 0f)
		{
			m_removeTimerId = TimerMgr.instance.Once(OnRemoveTimerElapsed, m_completeUICloseDelay);
		}
		else
		{
			playableUnit.RemoveComponent(this);
		}
	}

	public override void OnPlayableStart()
	{
		if (m_removeTimerId != 0)
		{
			playableUnit.RemoveComponent(this);
		}
	}

	protected override void OnDispose()
	{
		CancelRemoveTimer();
		base.OnDispose();
	}

	private void OnRemoveTimerElapsed(float deltaTime)
	{
		m_removeTimerId = 0;
		playableUnit.RemoveComponent(this);
	}

	private void CancelRemoveTimer()
	{
		if (m_removeTimerId != 0)
		{
			TimerMgr.instance.Stop(m_removeTimerId);
			m_removeTimerId = 0;
		}
	}
}
