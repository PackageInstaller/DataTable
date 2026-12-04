using System;

namespace CSnap.Client;

public readonly struct VoiceEventDescriptor(int eventId, int priority, int groupId, int sharedGroupId, int eventCooldownMs, int groupCooldownMs, int sharedGroupCooldownMs)
{
	public readonly int EventId = eventId;

	public readonly int Priority = priority;

	public readonly int GroupId = groupId;

	public readonly int SharedGroupId = sharedGroupId;

	public readonly int EventCooldownMs = System.Math.Max(eventCooldownMs, 0);

	public readonly int GroupCooldownMs = System.Math.Max(groupCooldownMs, 0);

	public readonly int SharedGroupCooldownMs = System.Math.Max(sharedGroupCooldownMs, 0);
}
