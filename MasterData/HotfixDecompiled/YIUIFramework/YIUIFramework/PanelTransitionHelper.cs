namespace YIUIFramework
{
	public static class PanelTransitionHelper
	{
		public static bool IsTransitionLayer(EPanelLayer layer)
		{
			if (WrappersManagerImpl.IsPatched(1870))
			{
				return WrappersManagerImpl.GetPatch(1870).__Gen_Wrap_343(layer);
			}
			return layer == EPanelLayer.Panel;
		}

		public static bool IsCoverTypeMatched(EPanelCoverType coverType, bool panelNotFull)
		{
			if (WrappersManagerImpl.IsPatched(2081))
			{
				return WrappersManagerImpl.GetPatch(2081).__Gen_Wrap_368(coverType, panelNotFull);
			}
			return panelNotFull == (coverType == EPanelCoverType.NotFull);
		}
	}
}
