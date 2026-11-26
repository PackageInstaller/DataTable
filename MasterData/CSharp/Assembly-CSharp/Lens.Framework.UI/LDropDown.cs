using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LDropDown", 33)]
public class LDropDown : Dropdown, ILNavigation
{
	[SerializeField]
	private bool m_ShouldBeManaged = true;

	protected override void Awake()
	{
		base.Awake();
		Navigation navigation = base.navigation;
		navigation.mode = Navigation.Mode.None;
		base.navigation = navigation;
	}

	public void SetNavigation(bool enabled)
	{
		Navigation navigation = base.navigation;
		navigation.mode = (enabled ? Navigation.Mode.Automatic : Navigation.Mode.None);
		base.navigation = navigation;
	}

	public void SetNavigation(Navigation nav)
	{
		navigation = nav;
	}

	public bool IsNavigationEnabled()
	{
		return navigation.mode != Navigation.Mode.None;
	}

	public void SetShouldBeManaged(bool shouldBeNavigated)
	{
		m_ShouldBeManaged = shouldBeNavigated;
	}

	public bool ShouldBeManaged()
	{
		return m_ShouldBeManaged;
	}

	public void SetAutoSubmitAfterNavigate(bool isEnabled)
	{
	}
}
