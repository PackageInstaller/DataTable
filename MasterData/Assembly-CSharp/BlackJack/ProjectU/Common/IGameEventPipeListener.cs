using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IGameEventPipeListener
{
	EventCategory GetCategoryMask();

	void OnEvent(GameEvent _1);

	List<GameEventIdDefine> GetSupportEventIds();
}
