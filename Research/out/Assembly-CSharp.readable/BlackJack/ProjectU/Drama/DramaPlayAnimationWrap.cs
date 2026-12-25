using System;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayAnimationWrap : DramaBase
{
	private DramaSequenceAnimationWrap mWrap;

	private Action mOnStart;

	private Action mOnEnd;

	private DramaTimeline m_dramaTimeline;

	public void SetAniamtionWrap(DramaSequenceAnimationWrap p1, Action p2 = null, Action p3 = null)
	{
		mWrap = p1;
		mOnStart = p2;
		mOnEnd = p3;
	}

	protected override void OnStart()
	{
		CreateTimeline();
		if (mOnStart != null)
		{
			mOnStart();
		}
		MonoSingleton<DramaManager>.Instance.PlayTimeline(m_dramaTimeline, mOnEnd);
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		mbCheckEnd = true;
	}

	private void CreateTimeline()
	{
		if (mWrap != null)
		{
			m_dramaTimeline = mWrap.Register();
		}
	}
}
