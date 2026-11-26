using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("控制")]
public class TControlElementParams : TElementParams
{
	[Label("控制预设")]
	public EControlPreset eControlPreset;

	[Label("控制类型")]
	public EControlType eControlType = EControlType.CannotAttack;

	[Label("动作状\ufffd?")]
	public EControlAnimationType animationType;

	public int frequency;

	[Label("冰冻中受击表现")]
	public bool frozenHit;

	[Label("冰冻抖动配置")]
	public bool frozenShake;

	[Label("禁止冰冻shader表现")]
	public bool noFrozenShader;

	[Label("冰冻冷却时间（ms）")]
	public int frozenCd;

	[Label("启用冰冻渐变效果")]
	public bool frozenFadeEnable;

	[Label("冻结时间曲线")]
	public MyCurve frozenCurve;

	[Label("结束后注入元素")]
	public List<TElementParams> injectElementAfterFrozen = new List<TElementParams>();

	[Label("使用冰冻预设(弃用)")]
	public bool useDefaultFrozen;

	public override EElementType EElementType => EElementType.ControlElement;

	public override Type RuntimeType => typeof(ControlElement);
}
