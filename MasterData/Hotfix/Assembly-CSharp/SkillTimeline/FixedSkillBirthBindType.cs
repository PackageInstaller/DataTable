using System;

namespace SkillTimeline;

[Serializable]
public enum FixedSkillBirthBindType
{
	BindPosition,
	BindTransform,
	BindPositionWithScale,
	BindTransformWithScale,
	BindTransformToChildObject,
	BindTransformPosition
}
