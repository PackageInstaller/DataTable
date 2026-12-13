using System;

namespace BlackJack.ProjectU.Drama;

public class DramaBreak : DramaBase
{
	private Action<DramaBreak> mBreakCB;

	private Action<DramaBreak> mContinueCB;

	private bool mbBreaking;

	private bool mbBreakTimeline;

	public void SetBreakCB(Action<DramaBreak> _1)
	{
		mBreakCB = _1;
	}

	public void SetContinueCB(Action<DramaBreak> _1)
	{
		mContinueCB = _1;
	}

	public void Continue()
	{
		mbCheckEnd = true;
		if (mbBreakTimeline)
		{
			MonoSingleton<DramaManager>.Instance.FindTimeline(Seq.TimelineId)?.Resume();
		}
		mbBreaking = false;
		if (mContinueCB != null)
		{
			mContinueCB(this);
		}
	}

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "breakTimeline")
		{
			_1 = mbBreakTimeline;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "breakTimeline")
		{
			mbBreakTimeline = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		mbBreaking = true;
		if (mBreakCB != null)
		{
			mBreakCB(this);
		}
		if (mbBreakTimeline)
		{
			MonoSingleton<DramaManager>.Instance.FindTimeline(Seq.TimelineId)?.Pause();
		}
		base.OnStart();
		mbCheckEnd = true;
	}
}
