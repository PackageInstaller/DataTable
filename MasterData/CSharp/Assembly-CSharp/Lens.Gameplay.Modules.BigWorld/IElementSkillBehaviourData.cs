using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IElementSkillBehaviourData
{
	List<TElementParams> GetDirectlyUsedElements();

	void CollectReferencedElements(HashSet<TElementParams> referencedElements);
}
