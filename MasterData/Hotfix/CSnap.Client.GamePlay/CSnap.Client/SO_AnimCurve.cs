using System.Collections.Generic;
using UnityEngine;
using cfg;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AnimationScriptObject/SO_AnimCurve")]
public class SO_AnimCurve : ScriptableObject
{
	public SerializableDictionary<EAnimCurveType, AnimationCurve> AnimationCurveMap = new SerializableDictionary<EAnimCurveType, AnimationCurve>();

	public void FillAllAnimCurve(Dictionary<EAnimCurveType, AnimationCurve> animationCurves)
	{
		if (animationCurves == null)
		{
			return;
		}
		foreach (KeyValuePair<EAnimCurveType, AnimationCurve> item in AnimationCurveMap)
		{
			animationCurves.Add(item.Key, item.Value);
		}
	}

	public bool TryGetAnimCurve(EAnimCurveType animCurveType, out AnimationCurve targetAnimCurve)
	{
		return AnimationCurveMap.TryGetValue(animCurveType, out targetAnimCurve);
	}
}
