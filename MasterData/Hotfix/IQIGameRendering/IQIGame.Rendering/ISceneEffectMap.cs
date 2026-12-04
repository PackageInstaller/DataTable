using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Rendering;

public interface ISceneEffectMap
{
	int Priority { get; }

	Object Target { get; }

	void CollectRequestedFeatures(HashSet<int> features);

	bool ManagedEffectsMatch(HashSet<int> features);

	void ManagedRestoreEffects();

	void ManagedApplyEffects(HashSet<int> features);
}
