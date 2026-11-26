using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TranslateBehaviorData : SkillBehaviorData
{
	public enum TranslateType
	{
		Normal,
		Curve
	}

	public bool stopWhenHit;

	public bool ignoreBarrier;

	public bool canBeAnyCollideStop;

	public float moveDistance = 10f;

	public float speed;

	public float m_angleOffset;

	public int time;

	public float maxHeight;

	public MyCurve heightCurve;

	public MyCurve distanceCurve;

	public bool stopSkillWhenEnd;

	public bool useIndicator;

	public TranslateType type;

	public override Type runtimeType => typeof(EmptyBehavior);

	public override bool runOnRemote => false;
}
