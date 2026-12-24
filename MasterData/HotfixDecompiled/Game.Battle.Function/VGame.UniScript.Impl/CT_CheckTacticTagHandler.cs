namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(PassiveSkillInstance))]
	public class CT_CheckTacticTagHandler : AConditionTaskHandler<CT_CheckTacticTag>
	{
		protected override bool OnCheck(CT_CheckTacticTag task)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
