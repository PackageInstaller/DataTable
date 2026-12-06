public class NPCAI_Escape : BaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(NPCEscapeSearchState));
	}
}
