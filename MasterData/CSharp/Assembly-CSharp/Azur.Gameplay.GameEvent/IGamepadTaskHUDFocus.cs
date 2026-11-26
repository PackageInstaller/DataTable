using System.Collections.Generic;
using Lens.Framework.UI;

namespace Azur.Gameplay.GameEvent;

public interface IGamepadTaskHUDFocus
{
	void GetNavigationSelectable(out List<LSelectable> selectables);

	bool CanGamepadFocus();
}
