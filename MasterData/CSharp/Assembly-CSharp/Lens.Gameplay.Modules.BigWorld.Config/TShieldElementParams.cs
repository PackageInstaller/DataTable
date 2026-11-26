using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("护盾")]
public class TShieldElementParams : TElementParams
{
	public enum EShieldCalculateType
	{
		Damage,
		HitCount
	}

	public EShieldCalculateType calculateType;

	public bool showShield;

	public List<int> shieldParams = new List<int>();

	public int interruptionLevel;

	public bool teamShield;

	public int combineMaxShieldFuncId;

	public override EElementType EElementType => EElementType.ShieldElement;

	public override Type RuntimeType => typeof(ShieldElement);
}
