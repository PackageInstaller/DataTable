namespace BlackJack.ProjectU.Drama;

public class DramaDelayTime : DramaBase
{
	private float mfDuration = 1f;

	private float mfTick;

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = mfDuration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			mfDuration = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		mfTick += _1;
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
