using UnityEngine.UI;

namespace Lens.Framework.UI;

public interface ILNavigation
{
	void SetNavigation(bool enabled);

	void SetNavigation(Navigation navigation);

	bool IsNavigationEnabled();

	void SetShouldBeManaged(bool shouldBeNavigated);

	bool ShouldBeManaged();

	void SetAutoSubmitAfterNavigate(bool isEnabled);
}
