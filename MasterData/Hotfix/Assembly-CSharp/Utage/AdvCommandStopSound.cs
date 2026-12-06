namespace Utage;

internal class AdvCommandStopSound : AdvCommand
{
	private string[] groups;

	private float fadeTime = 0.15f;

	private float delay;

	public AdvCommandStopSound(StringGridRow row)
		: base(row)
	{
		groups = ParseCellOptionalArray(AdvColumnName.Arg1, new string[2] { "Bgm", "Ambience" });
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, fadeTime);
		delay = ParseCellOptional(AdvColumnName.Arg7, delay);
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (groups.Length == 1 && groups[0] == "All")
		{
			engine.SoundManager.StopAll(fadeTime, delay);
		}
		else
		{
			engine.SoundManager.StopGroups(groups, fadeTime, delay);
		}
	}
}
