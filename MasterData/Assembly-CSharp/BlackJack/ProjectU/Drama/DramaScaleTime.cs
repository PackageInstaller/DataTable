using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Drama;

public class DramaScaleTime : DramaBase
{
	private float mfDuration = 1f;

	private float mfScale = 0.5f;

	private float mfTick;

	private int m_timeScaleId;

	public override bool TryGet(string _1, ref float _1)
	{
		switch (_1)
		{
		case "duration":
			_1 = mfDuration;
			return true;
		case "scale":
			_1 = mfScale;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, float _1)
	{
		switch (_1)
		{
		case "duration":
			mfDuration = _1;
			break;
		case "scale":
			mfScale = _1;
			break;
		}
		base.Set(_1, _1);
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

	protected override void OnTick(float _1)
	{
		mfTick += _1 / mfScale;
		if (mfTick > mfDuration)
		{
			mbCheckEnd = true;
		}
	}
}
