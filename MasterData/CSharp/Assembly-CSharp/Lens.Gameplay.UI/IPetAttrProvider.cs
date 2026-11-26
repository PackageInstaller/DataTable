using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public interface IPetAttrProvider
{
	PetAttrProviderType Type { get; }

	void Calculate(PetAttrCalcContext ctx, Dictionary<int, AttrInfo> currentAttrs, PetAttrContributions contributions);
}
