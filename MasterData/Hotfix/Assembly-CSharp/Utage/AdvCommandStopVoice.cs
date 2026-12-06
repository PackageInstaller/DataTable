namespace Utage;

internal class AdvCommandStopVoice : AdvCommand
{
	private float fadeTime;

	private float delay;

	public AdvCommandStopVoice(StringGridRow row)
		: base(row)
	{
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	public override void DoCommand(AdvEngine engine)
	{
		engine.SoundManager.StopVoice(fadeTime, delay);
	}
}
