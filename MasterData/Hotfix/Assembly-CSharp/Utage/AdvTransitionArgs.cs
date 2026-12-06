namespace Utage;

public class AdvTransitionArgs
{
	internal string TextureName { get; private set; }

	internal float Vague { get; private set; }

	internal string TargetVar { get; private set; }

	private float Time { get; set; }

	public float Delay { get; set; }

	public bool Clear { get; set; }

	public float Multi { get; set; }

	internal AdvTransitionArgs(string textureName, float vague, bool clear, float time, float delay, float multi, string targetVar = "")
	{
		TextureName = textureName;
		Vague = vague;
		Clear = clear;
		Time = time;
		Delay = delay;
		TargetVar = targetVar;
		Multi = multi;
	}

	internal float GetSkippedTime(AdvEngine engine)
	{
		return engine.Page.ToSkippedTime(Time);
	}
}
