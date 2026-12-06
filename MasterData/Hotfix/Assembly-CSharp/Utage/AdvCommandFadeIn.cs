namespace Utage;

internal class AdvCommandFadeIn : AdvCommandFadeBase
{
	public AdvCommandFadeIn(StringGridRow row)
		: base(row, inverse: true)
	{
	}
}
