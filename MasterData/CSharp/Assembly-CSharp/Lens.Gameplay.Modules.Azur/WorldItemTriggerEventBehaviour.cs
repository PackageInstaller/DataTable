using System;
using Azur.Gameplay.Units.World;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemTriggerEventBehaviour : PlayableBehaviour
{
	private bool m_Triggered;

	public WorldItemTriggerEventClip clipAsset { get; set; }

	public GameObject owner { get; set; }

	public override void OnGraphStart(UnityEngine.Playables.Playable playable)
	{
		m_Triggered = false;
	}

	public override void OnBehaviourPlay(UnityEngine.Playables.Playable playable, FrameData info)
	{
		if (Application.isPlaying)
		{
			TriggerEventInternal(owner);
		}
	}

	public void TriggerIfSkipped(object playerData)
	{
		if (Application.isPlaying && !m_Triggered && !(clipAsset == null) && clipAsset.triggerOnSkip)
		{
			GameObject go = (ResolveBoundObject(playerData) as GameObject) ?? owner;
			TriggerEventInternal(go);
		}
	}

	private void TriggerEventInternal(GameObject go)
	{
		if (!m_Triggered && !(clipAsset == null))
		{
			ulong num = ResolveWorldUnitId(go);
			if (num != 0L)
			{
				AzurWorld.WorldUnitGroupManager.TriggerEvent(num, clipAsset.eventType, clipAsset.eventData);
				m_Triggered = true;
			}
		}
	}

	private static ulong ResolveWorldUnitId(GameObject go)
	{
		if (go == null)
		{
			return 0uL;
		}
		WorldItemDataAggregate component = go.GetComponent<WorldItemDataAggregate>();
		if (component != null && component.WorldUnitId != 0L)
		{
			return component.WorldUnitId;
		}
		component = go.GetComponentInParent<WorldItemDataAggregate>();
		if (component != null && component.WorldUnitId != 0L)
		{
			return component.WorldUnitId;
		}
		WorldInstance component2 = go.GetComponent<WorldInstance>();
		if (component2 != null)
		{
			return component2.worldUnitID;
		}
		component2 = go.GetComponentInParent<WorldInstance>();
		if (component2 != null)
		{
			return component2.worldUnitID;
		}
		return 0uL;
	}

	private static object ResolveBoundObject(object playerData)
	{
		if (playerData is GameObject result)
		{
			return result;
		}
		if (playerData is Component component)
		{
			return component.gameObject;
		}
		return null;
	}
}
