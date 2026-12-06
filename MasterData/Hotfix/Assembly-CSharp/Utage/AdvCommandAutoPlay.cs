namespace Utage;

internal class AdvCommandAutoPlay : AdvCommand
{
	public bool IsAutoPlay { get; private set; }

	public AdvCommandAutoPlay(StringGridRow row)
		: base(row)
	{
		IsAutoPlay = ParseCellOptional(AdvColumnName.Arg1, defaultVal: false);
	}

	public override void DoCommand(AdvEngine engine)
	{
		engine.Config.ForceAutoBrPage = IsAutoPlay;
		engine.MessageWindowManager.OnForceAutoPlay(IsAutoPlay);
	}
}
