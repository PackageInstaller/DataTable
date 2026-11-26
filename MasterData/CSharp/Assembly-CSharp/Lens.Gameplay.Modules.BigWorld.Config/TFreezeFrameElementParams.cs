using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("冻结帧")]
public class TFreezeFrameElementParams : TElementParams
{
	[Label("冻结时间曲线")]
	public MyCurve timeScaleCurve;

	[Label("冻结帧长")]
	public int freezeFrameCount;

	[Label("冻结来源")]
	public bool freezeSource;

	[Label("冻结来源时忽略全局时间缩放的影响")]
	public bool freezeSourceIgnoreGlobalScale = true;

	[Label("追帧帧长")]
	public int interpolateFrameCount;

	[Label("冻结目标时忽略全局时间缩放的影响")]
	public bool freezeTarget;

	[Label("冻结目标")]
	public bool freezeTargetIgnoreGlobalScale;

	[Label("冻结特效")]
	public bool freezeEffect;

	[Label("冻结子弹")]
	public bool freezeBullet;

	[Label("冻结目标受击特效")]
	public bool freezeHitEffect;

	[Label("结来源特\ufffd?")]
	public bool freezeSourceffect;

	[Label("冻结目标受击旋转朝向")]
	public bool freeHitRotateType;

	public override EElementType EElementType => EElementType.FreezeFrameElement;

	public override Type RuntimeType => typeof(FreezeFrameElement);
}
