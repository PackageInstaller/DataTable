using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

internal readonly struct AnimatorTimelineSharedAudioGroupKey(AnimatorTimelineAudioGroupScope scope, int configId, string groupId) : IEquatable<AnimatorTimelineSharedAudioGroupKey>
{
	public readonly AnimatorTimelineAudioGroupScope scope = scope;

	public readonly int configId = ((scope == AnimatorTimelineAudioGroupScope.Config) ? configId : 0);

	public readonly string groupId = groupId ?? "";

	public bool Equals(AnimatorTimelineSharedAudioGroupKey other)
	{
		if (scope == other.scope && configId == other.configId)
		{
			return string.Equals(groupId, other.groupId, StringComparison.Ordinal);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is AnimatorTimelineSharedAudioGroupKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((((int)scope * 397) ^ configId) * 397) ^ ((groupId != null) ? groupId.GetHashCode() : 0);
	}
}
