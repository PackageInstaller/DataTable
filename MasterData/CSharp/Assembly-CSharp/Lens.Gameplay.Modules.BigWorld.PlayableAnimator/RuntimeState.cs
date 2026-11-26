using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public abstract class RuntimeState : IClass
{
	internal List<RuntimeTransition> m_transitions = new List<RuntimeTransition>(5);

	protected int m_transitionsCount;

	internal RuntimeAnimatorControllerLayer m_controllerLayer;

	protected bool m_hasSoloTransition;

	public abstract string stateName { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	internal List<RuntimeTransition> transitions => m_transitions;

	internal int transitionsCount => m_transitionsCount;

	internal bool hasSoloTransition => m_hasSoloTransition;

	public void Initialize(List<Transition> transitions, PlayableDataCenter blackBoard, RuntimeAnimatorControllerLayer layer)
	{
		if (transitions != null)
		{
			m_transitionsCount = transitions.Count;
			m_hasSoloTransition = false;
			for (int i = 0; i < m_transitionsCount; i++)
			{
				m_hasSoloTransition |= transitions.get_Item(i).solo;
				RuntimeTransition item = RuntimeTransition.New(transitions.get_Item(i), blackBoard, layer);
				m_transitions.Add(item);
			}
		}
	}

	public bool HasFadeTransition(string destStateName, out float fadeTime, out TransitionInterruptionSource interruptionSource)
	{
		for (int num = transitionsCount - 1; num >= 0; num--)
		{
			if (m_transitions.get_Item(num).IsForDestinationStateFade(destStateName, out fadeTime, out interruptionSource))
			{
				return true;
			}
		}
		interruptionSource = TransitionInterruptionSource.None;
		fadeTime = 0f;
		return false;
	}

	public virtual void StartReady()
	{
	}

	public virtual void StopReady()
	{
	}

	public virtual void OnReset()
	{
		for (int i = 0; i < m_transitionsCount; i++)
		{
			ClassManager.Free(m_transitions.get_Item(i));
		}
		m_transitionsCount = 0;
		m_transitions.Clear();
	}
}
