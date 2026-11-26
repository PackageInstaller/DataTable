using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("局部卡帧")]
public class TLocalStaggerElementParams : TElementParams
{
	[Label("骨骼链类型")]
	public ELocalStaggerChainType chainType = ELocalStaggerChainType.BothHands;

	[Label("卡帧时间(秒)")]
	public float duration;

	[Label("使用自定义链权重曲线")]
	public bool useCustomChainWeightCurve;

	[Label("使用自定义时间权重曲线")]
	public bool useCustomWeightCurve;

	[Label("自定义链权重曲线")]
	public MyCurve customChainWeightCurve = new MyCurve();

	[Label("自定义时间权重曲线")]
	public MyCurve customWeightCurve = new MyCurve();

	public override EElementType EElementType => EElementType.LocalStaggerElement;

	public override Type RuntimeType => typeof(LocalStaggerElement);
}
