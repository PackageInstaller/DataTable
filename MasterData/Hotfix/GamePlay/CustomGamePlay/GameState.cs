using System.Collections;

namespace CustomGamePlay;

public abstract class GameState
{
	public virtual bool SupportMultiTouch { get; }

	public abstract IEnumerator Start(GameState oldState, GameStateAdditional additional);

	public abstract void OnUpdate(float dt);

	public abstract IEnumerator End(GameState newState);
}
