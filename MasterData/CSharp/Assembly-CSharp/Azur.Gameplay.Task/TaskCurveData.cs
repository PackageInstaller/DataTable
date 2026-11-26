using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using ProtoBuf;
using UnityEngine;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCurveData
{
	[ProtoMember(602301)]
	public List<TaskCurveKeyData> keys { get; set; }

	[ProtoMember(602302)]
	public int wrapMode { get; set; }

	public static TaskCurveData FromAnimationCurve(AnimationCurve curve)
	{
		if (curve == null)
		{
			return null;
		}
		TaskCurveData taskCurveData = new TaskCurveData
		{
			keys = new List<TaskCurveKeyData>(curve.keys.Length),
			wrapMode = (int)curve.postWrapMode
		};
		Keyframe[] array = curve.keys;
		for (int i = 0; i < array.Length; i++)
		{
			Keyframe keyframe = array[i];
			taskCurveData.keys.Add(new TaskCurveKeyData
			{
				time = keyframe.time,
				value = keyframe.value,
				inSlope = keyframe.inTangent,
				outSlope = keyframe.outTangent
			});
		}
		return taskCurveData;
	}

	public MyCurve ToMyCurve()
	{
		MyCurve myCurve = new MyCurve();
		if (keys != null)
		{
			foreach (TaskCurveKeyData key in keys)
			{
				myCurve.keys.Add(new MyCurveKeyframe(new MyFloat(key.time), new MyFloat(key.value), new MyFloat(key.inSlope), new MyFloat(key.outSlope)));
			}
		}
		switch ((WrapMode)wrapMode)
		{
		case WrapMode.Loop:
			myCurve.warpMode = MyCurve.WrapMode.Loop;
			break;
		case WrapMode.ClampForever:
			myCurve.warpMode = MyCurve.WrapMode.ClampForever;
			break;
		default:
			myCurve.warpMode = MyCurve.WrapMode.Once;
			break;
		}
		return myCurve;
	}
}
