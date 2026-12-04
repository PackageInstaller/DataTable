namespace IQIGame.Onigao.GamePlay;

public static class APIUIHeroSkin
{
	private static string[] _localizedAccessoriesTypeNames;

	private static string[] _localizedSkinPanelToggle;

	public static string[] AccessoriesTypeNames
	{
		get
		{
			string[] array = _localizedAccessoriesTypeNames;
			if (array == null)
			{
				array = new string[3]
				{
					UIAPI.GetText(1000126),
					UIAPI.GetText(1000127),
					UIAPI.GetText(1000128)
				};
				_localizedAccessoriesTypeNames = array;
			}
			return array;
		}
		set
		{
			_localizedAccessoriesTypeNames = value;
		}
	}

	public static string[] SkinPanelToggle
	{
		get
		{
			string[] array = _localizedSkinPanelToggle;
			if (array == null)
			{
				array = new string[2]
				{
					UIAPI.GetText(1000017),
					UIAPI.GetText(1000129)
				};
				_localizedSkinPanelToggle = array;
			}
			return array;
		}
		set
		{
			_localizedSkinPanelToggle = value;
		}
	}
}
