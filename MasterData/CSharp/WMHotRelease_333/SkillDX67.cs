public class SkillDX67 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		string[] array = _effectParam.Split(';');
		int num = int.Parse(array[0]);
		if (num != 0)
		{
			int duration = int.Parse(array[1]);
			int num2 = ((array.Length <= 2) ? 1 : int.Parse(array[2]));
			StatusData statusData = new StatusData();
			statusData.Id = num;
			statusData.Duration = duration;
			statusData.TargetIsSelf = true;
			RawAddBuffCommand.CreateAndExcute(performData, null, _gridCtrl, statusData);
			BaseSkillStatus status = _gridCtrl.BuffContainer.GetStatus(num);
			if (status is ICounter)
			{
				(status as ICounter).ChangeCount(num2);
			}
		}
	}
}
