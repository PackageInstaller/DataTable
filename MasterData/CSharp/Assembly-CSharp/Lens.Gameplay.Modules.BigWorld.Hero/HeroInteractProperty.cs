using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class HeroInteractProperty : IClass
{
	private Action m_TriggerAction;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string AnimName { get; private set; }

	public float LoopMaxTime { get; private set; }

	public void OnReset()
	{
		Clear();
	}

	public void SetInteractStateInfo(Action triggerAction, string animName = "", float maxTime = 0.8f)
	{
		m_TriggerAction = triggerAction;
		AnimName = animName;
		LoopMaxTime = maxTime;
	}

	public void TriggerActionCall()
	{
		m_TriggerAction?.Invoke();
	}

	public void Clear()
	{
		m_TriggerAction = null;
		AnimName = string.Empty;
		LoopMaxTime = 0f;
	}
}
