using System;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayAnimationWrap : DramaBase
{
	private DramaSequenceAnimationWrap mWrap;

	private Action mOnStart;

	private Action mOnEnd;

	private DramaTimeline m_dramaTimeline;

	public void SetAniamtionWrap(DramaSequenceAnimationWrap _1, Action _1 = null, Action _1 = null)
	{
		mWrap = _1;
		mOnStart = _1;
		mOnEnd = _1;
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

	protected override void OnTick(float _1)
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
