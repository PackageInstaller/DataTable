using System.Collections.Generic;

namespace IQIGame.Rendering;

public sealed class SceneEffectMapManager
{
	private sealed class Registration
	{
		public ISceneEffectMap map;

		public int priority;

		public long sequence;

		public readonly HashSet<int> requestedFeatures = new HashSet<int>();
	}

	private static SceneEffectMapManager instance;

	private readonly List<Registration> registrations = new List<Registration>();

	private readonly Dictionary<int, Registration> winners = new Dictionary<int, Registration>();

	private readonly Dictionary<ISceneEffectMap, HashSet<int>> desiredFeatures = new Dictionary<ISceneEffectMap, HashSet<int>>();

	private readonly List<ISceneEffectMap> changedMaps = new List<ISceneEffectMap>();

	private long nextSequence;

	public static SceneEffectMapManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new SceneEffectMapManager();
			}
			return instance;
		}
	}

	public int ActiveMapCount => registrations.Count;

	private SceneEffectMapManager()
	{
	}

	public void Register(ISceneEffectMap map)
	{
		if (IsAlive(map) && FindRegistration(map) == null)
		{
			Registration registration = new Registration
			{
				map = map,
				priority = map.Priority,
				sequence = ++nextSequence
			};
			map.CollectRequestedFeatures(registration.requestedFeatures);
			registrations.Add(registration);
			Reevaluate();
		}
	}

	public void Unregister(ISceneEffectMap map)
	{
		if (map != null)
		{
			Registration registration = FindRegistration(map);
			if (IsAlive(map))
			{
				map.ManagedRestoreEffects();
			}
			if (registration != null)
			{
				registrations.Remove(registration);
				Reevaluate();
			}
		}
	}

	public ISceneEffectMap GetOwner(int feature)
	{
		if (!winners.TryGetValue(feature, out var value))
		{
			return null;
		}
		return value.map;
	}

	private Registration FindRegistration(ISceneEffectMap map)
	{
		for (int i = 0; i < registrations.Count; i++)
		{
			if (registrations.get_Item(i).map == map)
			{
				return registrations.get_Item(i);
			}
		}
		return null;
	}

	private void Reevaluate()
	{
		RemoveDestroyedRegistrations();
		winners.Clear();
		desiredFeatures.Clear();
		changedMaps.Clear();
		for (int i = 0; i < registrations.Count; i++)
		{
			Registration registration = registrations.get_Item(i);
			desiredFeatures.Add(registration.map, new HashSet<int>());
			foreach (int requestedFeature in registration.requestedFeatures)
			{
				if (!winners.TryGetValue(requestedFeature, out var value) || HasHigherWeight(registration, value))
				{
					winners.set_Item(requestedFeature, registration);
				}
			}
		}
		foreach (KeyValuePair<int, Registration> winner in winners)
		{
			desiredFeatures.get_Item(winner.Value.map).Add(winner.Key);
		}
		foreach (KeyValuePair<ISceneEffectMap, HashSet<int>> desiredFeature in desiredFeatures)
		{
			if (!desiredFeature.Key.ManagedEffectsMatch(desiredFeature.Value))
			{
				changedMaps.Add(desiredFeature.Key);
			}
		}
		for (int j = 0; j < changedMaps.Count; j++)
		{
			changedMaps.get_Item(j).ManagedRestoreEffects();
		}
		for (int k = 0; k < changedMaps.Count; k++)
		{
			ISceneEffectMap sceneEffectMap = changedMaps.get_Item(k);
			sceneEffectMap.ManagedApplyEffects(desiredFeatures.get_Item(sceneEffectMap));
		}
	}

	private void RemoveDestroyedRegistrations()
	{
		for (int num = registrations.Count - 1; num >= 0; num--)
		{
			if (!IsAlive(registrations.get_Item(num).map))
			{
				registrations.RemoveAt(num);
			}
		}
	}

	private static bool IsAlive(ISceneEffectMap map)
	{
		if (map != null)
		{
			return map.Target != null;
		}
		return false;
	}

	private static bool HasHigherWeight(Registration candidate, Registration current)
	{
		if (candidate.priority != current.priority)
		{
			return candidate.priority > current.priority;
		}
		return candidate.sequence > current.sequence;
	}
}
