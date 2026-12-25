using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IGameEventPipeListener
{
	EventCategory GetCategoryMask();

	void OnEvent(GameEvent p1);

	List<GameEventIdDefine> GetSupportEventIds();
}
