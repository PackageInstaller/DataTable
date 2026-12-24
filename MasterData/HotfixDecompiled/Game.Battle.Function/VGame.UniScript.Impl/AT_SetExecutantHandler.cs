namespace VGame.UniScript.Impl
{
	public class AT_SetExecutantHandler : ASimpleTaskHandler<AT_SetExecutant>
	{
		protected override void OnExecute(AT_SetExecutant task)
		{
			Log.LogBattleInfo((BattleLogTag)(23), (string)("不要在时间轴中配置强制获得出手权！"));
		}
	}
}
