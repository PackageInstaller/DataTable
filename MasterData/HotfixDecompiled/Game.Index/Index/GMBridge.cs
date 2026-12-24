namespace Index
{
	public static class GMBridge
	{
		private static Action _gmInit;

		private static Func<UIBindVo[]> _getGmUiBindings;

		private static bool _initialized;

		public static void Register(Action gmInit, Func<UIBindVo[]> getGmUiBindings)
		{
			if (WrappersManagerImpl.IsPatched(85))
			{
				WrappersManagerImpl.GetPatch(85).__Gen_Wrap_18(gmInit, getGmUiBindings);
				return;
			}
			_gmInit = gmInit ?? throw new System.ArgumentNullException("gmInit");
			_getGmUiBindings = getGmUiBindings ?? throw new System.ArgumentNullException("getGmUiBindings");
			_initialized = false;
		}

		public static bool TryInitialize()
		{
			if (WrappersManagerImpl.IsPatched(86))
			{
				return WrappersManagerImpl.GetPatch(86).__Gen_Wrap_3();
			}
			if (_initialized)
			{
				return true;
			}
			if (_gmInit == null)
			{
				return false;
			}
			_initialized = true;
			_gmInit();
			return true;
		}

		public static UIBindVo[] GetGMUIBindings()
		{
			if (WrappersManagerImpl.IsPatched(87))
			{
				return WrappersManagerImpl.GetPatch(87).__Gen_Wrap_26();
			}
			return _getGmUiBindings?.Invoke();
		}
	}
}
