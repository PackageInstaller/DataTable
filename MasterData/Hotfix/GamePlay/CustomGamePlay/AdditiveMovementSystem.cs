using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AdditiveMovementSystem : ExecuteSystemBase<Game>
{
	public AdditiveMovementSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, AdditiveMovementComponent>.value);
	}

	public override void Execute()
	{
		GetWorld();
		_ = DeltaTime;
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			entities[i].GetComponent<AdditiveMovementComponent, Game>();
		}
	}

	private float3 GetCarrierVelocity(Entity carrierEntity)
	{
		return float3.zero;
	}
}
