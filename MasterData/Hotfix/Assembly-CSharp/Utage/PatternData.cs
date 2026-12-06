namespace Utage;

internal class PatternData
{
	public string Pattern { get; private set; }

	public float Time { get; private set; }

	public PatternData(string pattern, float time)
	{
		Pattern = pattern;
		Time = time;
	}
}
