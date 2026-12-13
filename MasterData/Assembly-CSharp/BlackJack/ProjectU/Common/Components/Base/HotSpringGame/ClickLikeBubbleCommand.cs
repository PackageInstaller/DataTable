using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class ClickLikeBubbleCommand : Command
{
	public int m_bubbleId;

	public override void _0024JFE(GameInstance _1)
	{
		if (_1._0024Ssc(m_bubbleId) == null)
		{
			DebugUtility._0024Pdb(" bubbleId:{0} 已经被点击过了", m_bubbleId);
			return;
		}
		LikeBubbleClickedEvent likeBubbleClickedEvent = _1._0024Esc<LikeBubbleClickedEvent>();
		likeBubbleClickedEvent.m_bubbleInstanceId = m_bubbleId;
		_1._0024gsc(likeBubbleClickedEvent);
		_1._0024tsc(m_bubbleId);
	}
}
