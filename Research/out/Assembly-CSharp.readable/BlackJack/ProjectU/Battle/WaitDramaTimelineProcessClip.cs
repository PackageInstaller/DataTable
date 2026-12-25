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

	public static WaitDramaTimelineProcessClip Create(DramaTimeline p1, bool p2 = true, Action p3 = null)
	{
		WaitDramaTimelineProcessClip waitDramaTimelineProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<WaitDramaTimelineProcessClip>();
		waitDramaTimelineProcessClip.dramaTimeline = p1;
		waitDramaTimelineProcessClip.needWaitEnd = p2;
		waitDramaTimelineProcessClip.actionOnDramaEnd = p3;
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
		dramaTimeline.Through((DramaBase p1) =>
		{
			if (p1 is DramaOnHit dramaOnHit)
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
