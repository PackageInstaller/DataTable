using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterStockingAnimancerMixer : PlayableBehaviour, IDormProcessFragmentLifeCycle
{
	[NonSerialized]
	public DormProcessCharacterStockingAnimancerControl control;

	[NonSerialized]
	private PlayableDirector m_RuntimeDirector;

	private HashSet<ScriptPlayable<DormProcessCharacterStockingAnimancerAsset>> m_PlayingClips = new HashSet<ScriptPlayable<DormProcessCharacterStockingAnimancerAsset>>();

	public override void OnGraphStart(Playable playable)
	{
		CacheRuntimeDirector(playable);
		AzurWorld.DormProcessMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		m_PlayingClips.Clear();
		m_RuntimeDirector = null;
		control.OnStop();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		control.StockingsController.AllowInteract = false;
	}

	private void CacheRuntimeDirector(Playable playable)
	{
		if ((object)m_RuntimeDirector == null)
		{
			m_RuntimeDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		}
	}

	void IDormProcessFragmentLifeCycle.OnSetSpeed(float speed)
	{
		if (!(control == null))
		{
			control.SetSpeed(speed);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying)
		{
			OnRuntimeProcessFrame(playable, info, playerData);
		}
	}

	private void OnRuntimeProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (control == null || control.PlayableAnimancer == null)
		{
			return;
		}
		double time = playable.GetTime();
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				continue;
			}
			ScriptPlayable<DormProcessCharacterStockingAnimancerAsset> item = (ScriptPlayable<DormProcessCharacterStockingAnimancerAsset>)playable.GetInput(i);
			DormProcessCharacterStockingAnimancerAsset behaviour = item.GetBehaviour();
			if (behaviour == null || behaviour.CurrentClip == null)
			{
				continue;
			}
			if (time >= behaviour.timelineClip.end)
			{
				if (!(m_RuntimeDirector != null) || !behaviour.IsLooping)
				{
					continue;
				}
				m_RuntimeDirector.time = behaviour.timelineClip.start;
				playable.SetTime(behaviour.timelineClip.start);
			}
			if (!m_PlayingClips.Contains(item))
			{
				control.Play(behaviour, info);
				m_PlayingClips.Add(item);
			}
			else
			{
				control.OnRuntimeProcessFrame(behaviour, info);
			}
		}
	}
}
