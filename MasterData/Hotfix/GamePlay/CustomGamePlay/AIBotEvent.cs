using CSnap.Math;

namespace CustomGamePlay;

public struct AIBotEvent
{
	public AIBotEventType type;

	public uint sender;

	public float3 position;

	public uint commandFrame;
}
