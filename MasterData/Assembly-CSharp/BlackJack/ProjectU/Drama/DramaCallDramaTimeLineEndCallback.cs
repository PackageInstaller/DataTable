namespace BlackJack.ProjectU.Drama;

public class DramaCallDramaTimeLineEndCallback : DramaBase
{
	protected override void OnStart()
	{
		Seq.Timeline.CallActionOnTimeLineEnd();
		mbCheckEnd = true;
		base.OnStart();
	}
}
