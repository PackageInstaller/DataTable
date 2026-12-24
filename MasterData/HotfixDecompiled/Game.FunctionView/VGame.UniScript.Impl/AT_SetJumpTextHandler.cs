namespace VGame.UniScript.Impl
{
	public class AT_SetJumpTextHandler : ASimpleTaskHandler<AT_SetJumpText>
	{
		protected override void OnExecute(AT_SetJumpText task)
		{
			Log.Warning((string)("AT_SetJumpText 已废弃"));
		}
	}
}
