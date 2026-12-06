public class SkillStatus402 : BaseSkillStatus
{
	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		foreach (StatusData item in _statusInfo.AppendStatus)
		{
			RawAddBuffCommand.CreateAndExcute(performData, Target, Target, item);
		}
	}
}
