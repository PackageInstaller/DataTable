namespace BlackJack.ProjectU.Drama;

public class DramaDelayTime : DramaBase
{
	private float mfDuration = 1f;

	private float mfTick;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = mfDuration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			mfDuration = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		mfTick += p1;
		if (mfTick > mfDuration)
		{
			mbCheckEnd = true;
		}
	}

	public override void ReStart()
	{
		base.ReStart();
		mfTick = 0f;
	}
}
