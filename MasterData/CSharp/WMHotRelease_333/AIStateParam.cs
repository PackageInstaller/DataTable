public class AIStateParam : AIEventParam
{
	public AIState TargetState;

	public AIState ReturnState = AIState.None;

	public object TargetStateParam;

	public bool isGridVector;

	public bool needFindTargetWhenMoveEnd = true;

	public int intParam;

	public GridVector clickPos;

	public AIStateParam FollowingState;
}
