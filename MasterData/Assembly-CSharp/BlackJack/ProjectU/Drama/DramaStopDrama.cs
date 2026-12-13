namespace BlackJack.ProjectU.Drama;

public class DramaStopDrama : DramaBase
{
	private string msStopTag;

	public override bool ParseData()
	{
		TryGet("stopTag", ref msStopTag);
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		ulong timelineId = Seq.TimelineId;
		MonoSingleton<DramaManager>.Instance.FindDramaBase(timelineId, msStopTag)?.Stop();
		mbCheckEnd = true;
		base.OnStart();
	}
}
