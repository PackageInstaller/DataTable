using CSnap.Math;

namespace CustomGamePlay;

public struct BotSeneInfo(uint entityId, float hateScore, float3 position)
{
	public uint EntityId = entityId;

	public float HateScore = hateScore;

	public float3 Position = position;

	private float InitialWeight = 0f;

	private float AccumulatedDecay = 0f;

	public void UpdateHatred(float deltaTime, float decayRate)
	{
		float num = InitialWeight * decayRate * deltaTime;
		AccumulatedDecay += num;
		HateScore = math.max(0f, InitialWeight - AccumulatedDecay);
	}
}
