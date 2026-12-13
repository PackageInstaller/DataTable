using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class ClickLikeBubbleCommand : Command
{
	public int m_bubbleId;

	public override void _0024anE(GameInstance _1)
	{
		if (_1._0024OWc(m_bubbleId) == null)
		{
			DebugUtility._0024rdb(" bubbleId:{0} 已经被点击过了", m_bubbleId);
			return;
		}
		LikeBubbleClickedEvent likeBubbleClickedEvent = _1._0024AWc<LikeBubbleClickedEvent>();
		likeBubbleClickedEvent.m_bubbleInstanceId = m_bubbleId;
		_1._0024cWc(likeBubbleClickedEvent);
		_1._0024pWc(m_bubbleId);
	}
}
