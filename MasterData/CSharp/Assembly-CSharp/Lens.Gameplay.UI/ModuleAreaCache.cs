namespace Lens.Gameplay.UI;

public class ModuleAreaCache
{
	public string pageName;

	public string moduleName;

	public string areaName;

	public UIInputActionBinding.BindAreaConfig inputActionArea;

	public UINavigationBinding.NavigationArea navigationArea;

	public bool TryBindToState(PageAreaState state, string runtimePageName)
	{
		bool flag = state.TryAddModuleInputActionArea(inputActionArea);
		bool flag2 = state.TryAddModuleNavigationArea(navigationArea);
		if (flag | flag2)
		{
			pageName = runtimePageName;
		}
		return flag | flag2;
	}
}
