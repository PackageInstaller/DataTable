using System;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("效果")]
public class TEffectElementParams : TElementParams
{
	public enum EKnockDirOptions
	{
		[Description("与目标延长线")]
		ToTarget,
		[Description("释放者朝\ufffd?")]
		Self
	}

	[Label("效果")]
	public EEffectElementType effectElementType = EEffectElementType.KnockBack;

	[HideInInspector]
	public int outPut_1;

	[HideInInspector]
	public int outPut_2;

	[HideInInspector]
	public int outPut_3;

	[HideInInspector]
	public int outPut_4;

	[HideInInspector]
	public int outPut_5;

	[HideInInspector]
	public int outPut_6;

	[HideInInspector]
	public int outPut_7;

	public override EElementType EElementType => EElementType.EffectElement;

	public override Type RuntimeType => typeof(EffectElement);
}
