using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SkillEarlyWaringBehaviorData : SkillBehaviorData
{
	public enum EarlyWaringType
	{
		CommonCircle,
		CommonRectange,
		Line,
		Custom
	}

	public enum CircleScaleType
	{
		Radius,
		Angle
	}

	public enum RectangeScaleType
	{
		Whole,
		OneWay
	}

	public enum TargetType
	{
		[Description("自身")]
		Self,
		[Description("技能目标原点")]
		Target,
		[Description("技能目标缓存点")]
		TargetPoint
	}

	public EarlyWaringBehaviorData earlyWaringBehaviorData = new EarlyWaringBehaviorData();

	public override Type runtimeType => typeof(SkillEarlyWaringBehavior);

	public override bool runOnRemote => true;

	public override void ConvertSimplePath()
	{
		base.ConvertSimplePath();
		if (!string.IsNullOrEmpty(earlyWaringBehaviorData._effectPath))
		{
			if (!earlyWaringBehaviorData._effectPath.StartsWith("Assets/ResourcesAssets/"))
			{
				earlyWaringBehaviorData._effectPath = "Assets/ResourcesAssets/" + earlyWaringBehaviorData._effectPath;
			}
			earlyWaringBehaviorData._effectPath = PathSwtichUtility.PathT2S(earlyWaringBehaviorData._effectPath);
		}
	}

	public override void ComparePath(ref string oldPath, ref string newPath)
	{
		base.ComparePath(ref oldPath, ref newPath);
		if (!string.IsNullOrEmpty(earlyWaringBehaviorData._effectPath))
		{
			string text = earlyWaringBehaviorData._effectPath;
			oldPath = oldPath + text + "\n";
			if (!text.StartsWith("Assets/ResourcesAssets/"))
			{
				text = "Assets/ResourcesAssets/" + text;
			}
			newPath = newPath + PathSwtichUtility.PathT2S(text) + "\n";
		}
	}
}
