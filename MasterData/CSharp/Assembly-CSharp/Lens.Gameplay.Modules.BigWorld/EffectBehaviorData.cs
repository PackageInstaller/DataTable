using System;
using System.ComponentModel;
using Azur.GlobalDefine;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class EffectBehaviorData : SkillBehaviorData
{
	public enum EPositionType
	{
		[Description("自身")]
		Self,
		[Description("技能目标原点")]
		SkillLockTarget,
		[Description("技能目标缓存点")]
		SkillTargetPosition,
		[Description("技能目标被击点")]
		SkillLockTargetBeHitPoint,
		[Description("坐标变量")]
		RecordPosition,
		[Description("连携技能目标点")]
		CombineBreakTarget
	}

	public bool exitEffect;

	public int effectStartFrame;

	public bool timelineEffect;

	public EffectType effectType;

	public ElementEffect effect = new ElementEffect();

	public EEffectBindTarget effectBindTarget;

	public MyVector3 effectScale = MyVector3.zero;

	public bool autoUpdate;

	public bool onGround;

	public int preloadCnt;

	public bool useBindBone;

	public EPositionType positionType;

	public string recordPositionIndex;

	public MyVector3 noTargetOffset;

	public float onGroundMaxHeight;

	public float onGroundMinHeight;

	public bool setTarget;

	public float playSpeedRatio;

	public bool ignoreEntityFade;

	public bool verticalFollowTarget;

	public float verticalAngleUpLimit;

	public float verticalAngleDownLimit;

	public bool useRaycast;

	public MyVector3 raycastLaunchOffset = MyVector3.zero;

	public MyVector3 raycastLaunchEuler = MyVector3.zero;

	public ELayerBit raycastLayerMask = ELayerBit.All;

	public float raycastMaxDistance;

	public float raycastMinDistance;

	public override Type runtimeType => typeof(EffectBehavior);

	public override bool runOnRemote => true;

	public override void ConvertSimplePath()
	{
		base.ConvertSimplePath();
		if (!string.IsNullOrEmpty(effect.path))
		{
			if (!effect.path.StartsWith("Assets/ResourcesAssets/"))
			{
				effect.path = "Assets/ResourcesAssets/" + effect.path;
			}
			effect.path = PathSwtichUtility.PathT2S(effect.path);
		}
	}

	public override void ComparePath(ref string oldPath, ref string newPath)
	{
		base.ComparePath(ref oldPath, ref newPath);
		if (!string.IsNullOrEmpty(effect.path))
		{
			string text = effect.path;
			oldPath = oldPath + text + "\n";
			if (!text.StartsWith("Assets/ResourcesAssets/"))
			{
				text = "Assets/ResourcesAssets/" + text;
			}
			newPath = newPath + PathSwtichUtility.PathT2S(text) + "\n";
		}
	}
}
