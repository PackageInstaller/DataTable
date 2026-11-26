using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ITargetResolver
{
	void Resolve(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int param1, int param2, bool onlyCheck, List<EntityHandle> resultList);
}
