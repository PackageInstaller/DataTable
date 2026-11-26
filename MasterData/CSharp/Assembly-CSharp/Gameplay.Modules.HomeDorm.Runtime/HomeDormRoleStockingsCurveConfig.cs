using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

[CreateAssetMenu(fileName = "HomeDormRoleStockingsCurveConfig", menuName = "家园/丝袜分段曲线映射", order = 1)]
public class HomeDormRoleStockingsCurveConfig : ScriptableObject
{
	[Serializable]
	public class CurveMapping
	{
		[Tooltip("将归一化进度映射到目标输出值。")]
		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public float Evaluate(float progress)
		{
			if (curve != null)
			{
				return curve.Evaluate(progress);
			}
			return progress;
		}
	}

	[SerializeField]
	public List<CurveMapping> segmentCurves;

	[NonSerialized]
	private List<AnimationCurve> _inverseSegmentCurves;

	public (int, float) GetSegmentIdxAndTimeFromProgress(float progress)
	{
		if (_inverseSegmentCurves == null)
		{
			_inverseSegmentCurves = new List<AnimationCurve>(segmentCurves.Count);
			for (int i = 0; i < segmentCurves.Count; i++)
			{
				_inverseSegmentCurves.Add(CreateInverseCurve(segmentCurves.get_Item(i).curve));
			}
		}
		for (int j = 0; j < _inverseSegmentCurves.Count; j++)
		{
			AnimationCurve animationCurve = _inverseSegmentCurves.get_Item(j);
			if (progress <= animationCurve.get_Item(animationCurve.length - 1).time && progress >= animationCurve.get_Item(0).time)
			{
				return (j, animationCurve.Evaluate(progress));
			}
		}
		return (-1, -1f);
	}

	private AnimationCurve CreateInverseCurve(AnimationCurve source)
	{
		if (source == null || source.length == 0)
		{
			return new AnimationCurve();
		}
		List<Keyframe> list = new List<Keyframe>(source.keys);
		RemoveFlatValueEndpoints(list);
		List<Keyframe> list2 = new List<Keyframe>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(new Keyframe(list.get_Item(i).value, list.get_Item(i).time));
		}
		list2.Sort((Keyframe a, Keyframe b) => a.time.CompareTo(b.time));
		return new AnimationCurve(list2.ToArray());
	}

	private static void RemoveFlatValueEndpoints(List<Keyframe> keys)
	{
		if (keys.Count <= 1)
		{
			return;
		}
		int i;
		for (i = 0; i < keys.Count - 1 && Mathf.Approximately(keys.get_Item(i).value, keys.get_Item(i + 1).value); i++)
		{
		}
		if (i > 0)
		{
			keys.RemoveRange(0, i);
		}
		if (keys.Count > 1)
		{
			int num = keys.Count - 1;
			while (num > 0 && Mathf.Approximately(keys.get_Item(num).value, keys.get_Item(num - 1).value))
			{
				num--;
			}
			if (num < keys.Count - 1)
			{
				keys.RemoveRange(num + 1, keys.Count - num - 1);
			}
		}
	}
}
