using System;

namespace BlackJack.ProjectU.Drama;

public class DramaBreak : DramaBase
{
	private Action<DramaBreak> mBreakCB;

	private Action<DramaBreak> mContinueCB;

	private bool mbBreaking;

	private bool mbBreakTimeline;

	public void SetBreakCB(Action<DramaBreak> p1)
	{
		mBreakCB = p1;
	}

	public void SetContinueCB(Action<DramaBreak> p1)
	{
		mContinueCB = p1;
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

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "breakTimeline")
		{
			p2 = mbBreakTimeline;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "breakTimeline")
		{
			mbBreakTimeline = p2;
		}
		base.Set(p1, p2);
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
