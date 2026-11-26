using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public static class GamepadBindingHostPageLifecycle
{
	public static void ApplyPageGamepadBindings(Page page)
	{
		if (page != null)
		{
			ApplyInputBinding(page.inputActionBinding, page.name);
			ApplyNavigationBinding(page.navigationBinding, page.name);
		}
	}

	public static void ApplyModuleGamepadBindings(UIModule module, string ownerPageName)
	{
		if (module != null)
		{
			ApplyInputBinding(module.inputActionBinding, ownerPageName);
			ApplyNavigationBinding(module.navigationBinding, ownerPageName);
		}
	}

	private static void ApplyInputBinding(UIInputActionBinding binding, string ownerPageName)
	{
		if (!(binding == null))
		{
			binding.ApplyPageBinding(ownerPageName);
			if (!binding.m_IsPage)
			{
				binding.OnModuleCreated();
			}
		}
	}

	private static void ApplyNavigationBinding(UINavigationBinding binding, string ownerPageName)
	{
		if (!(binding == null))
		{
			binding.ApplyPageBinding(ownerPageName);
			if (!binding.m_IsPage)
			{
				binding.OnModuleCreated();
			}
		}
	}
}
