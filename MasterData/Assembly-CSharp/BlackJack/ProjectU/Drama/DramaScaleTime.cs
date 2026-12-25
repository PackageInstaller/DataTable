using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Drama;

public class DramaScaleTime : DramaBase
{
	private float mfDuration = 1f;

	private float mfScale = 0.5f;

	private float mfTick;

	private int m_timeScaleId;

	public override bool TryGet(string p1, ref float p2)
	{
		switch (p1)
		{
		case "duration":
			p2 = mfDuration;
			return true;
		case "scale":
			p2 = mfScale;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, float p2)
	{
		switch (p1)
		{
		case "duration":
			mfDuration = p2;
			break;
		case "scale":
			mfScale = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		m_timeScaleId = Singleton<TimeScaleManager>.Instance.SetDynamicTimeScale(mfScale);
		base.OnStart();
	}

	protected override void OnEnd()
	{
		Singleton<TimeScaleManager>.Instance.ResetDynamicTimeScaleRef(ref m_timeScaleId);
		base.OnEnd();
	}

	protected override void OnTick(float p1)
	{
		mfTick += p1 / mfScale;
		if (mfTick > mfDuration)
		{
			mbCheckEnd = true;
		}
	}
}
