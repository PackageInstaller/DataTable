using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class ClickLikeBubbleCommand : Command
{
	public int m_bubbleId;

	public override void _0024RoE(GameInstance p1)
	{
		if (p1._0024JXc(m_bubbleId) == null)
		{
			DebugUtility._0024WDb(" bubbleId:{0} 已经被点击过了", m_bubbleId);
			return;
		}
		LikeBubbleClickedEvent likeBubbleClickedEvent = p1._0024Vxc<LikeBubbleClickedEvent>();
		likeBubbleClickedEvent.m_bubbleInstanceId = m_bubbleId;
		p1._0024xxc(likeBubbleClickedEvent);
		p1._0024kXc(m_bubbleId);
	}
}
