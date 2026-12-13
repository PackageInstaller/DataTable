using System;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class WaitDramaTimelineProcessClip : ProcessClip
{
	public DramaTimeline dramaTimeline;

	public bool needWaitEnd;

	public Action actionOnDramaEnd;

	public override void OnRelease()
	{
		base.OnRelease();
		dramaTimeline = null;
		actionOnDramaEnd = null;
	}

	public static WaitDramaTimelineProcessClip Create(DramaTimeline _1, bool _1 = true, Action _1 = null)
	{
		WaitDramaTimelineProcessClip waitDramaTimelineProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<WaitDramaTimelineProcessClip>();
		waitDramaTimelineProcessClip.dramaTimeline = _1;
		waitDramaTimelineProcessClip.needWaitEnd = _1;
		waitDramaTimelineProcessClip.actionOnDramaEnd = _1;
		return waitDramaTimelineProcessClip;
	}

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			OnDramaEnd();
			return;
		}
		if (needWaitEnd)
		{
			dramaTimeline.Start(OnDramaEnd);
			return;
		}
		dramaTimeline.Start(actionOnDramaEnd);
		End();
	}

	private void OnDramaEnd()
	{
		dramaTimeline.Through((DramaBase dramaBase) =>
		{
			if (dramaBase is DramaOnHit dramaOnHit)
			{
				dramaOnHit.InvokeStartEvent();
			}
		});
		if (actionOnDramaEnd != null)
		{
			Action action = actionOnDramaEnd;
			actionOnDramaEnd = null;
			action();
		}
		End();
	}
}
