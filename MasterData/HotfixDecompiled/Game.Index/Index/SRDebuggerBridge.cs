namespace Index
{
	public static class SRDebuggerBridge
	{
		private static ISRDebuggerAdapter _adapter;

		public static bool IsAvailable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(159))
				{
					return WrappersManagerImpl.GetPatch(159).__Gen_Wrap_3();
				}
				return _adapter != null;
			}
		}

		public static void Register(ISRDebuggerAdapter adapter)
		{
			if (WrappersManagerImpl.IsPatched(160))
			{
				WrappersManagerImpl.GetPatch(160).__Gen_Wrap_0(adapter);
			}
			else
			{
				_adapter = adapter ?? throw new System.ArgumentNullException("adapter");
			}
		}

		public static void Initialize(bool manualInitialization)
		{
			if (WrappersManagerImpl.IsPatched(50))
			{
				WrappersManagerImpl.GetPatch(50).__Gen_Wrap_15(manualInitialization);
				return;
			}
			try
			{
				_adapter?.Initialize(manualInitialization, GameOptions.EnableDebug);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[SRDebuggerBridge] 初始化失败：{arg}");
			}
		}

		public static bool TryCreateOptionContainer(out object container)
		{
			if (WrappersManagerImpl.IsPatched(161))
			{
				return WrappersManagerImpl.GetPatch(161).__Gen_Wrap_37(out container);
			}
			container = null;
			if (_adapter == null)
			{
				return false;
			}
			try
			{
				container = _adapter.CreateOptionContainer();
				return container != null;
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[SRDebuggerBridge] 创建选项容器失败：{arg}");
				return false;
			}
		}

		public static void TryAddOptionContainer(object container)
		{
			if (WrappersManagerImpl.IsPatched(162))
			{
				WrappersManagerImpl.GetPatch(162).__Gen_Wrap_0(container);
			}
			else if (_adapter != null && container != null)
			{
				try
				{
					_adapter.AddOptionContainer(container);
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogError($"[SRDebuggerBridge] 添加选项容器失败：{arg}");
				}
			}
		}

		public static bool TryCreateOptionDefinition(Type parameterType, string name, Func<object> getter, Action<object> setter, string category, int sortPriority, out object option)
		{
			if (WrappersManagerImpl.IsPatched(163))
			{
				return WrappersManagerImpl.GetPatch(163).__Gen_Wrap_38(parameterType, name, getter, setter, category, sortPriority, out option);
			}
			option = null;
			if (_adapter == null)
			{
				return false;
			}
			try
			{
				option = _adapter.CreateOptionDefinition(parameterType, name, getter, setter, category, sortPriority);
				return option != null;
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[SRDebuggerBridge] 创建属性选项失败：{arg}");
				return false;
			}
		}

		public static bool TryCreateMethodOption(string name, Action callback, string category, int sortPriority, out object option)
		{
			if (WrappersManagerImpl.IsPatched(164))
			{
				return WrappersManagerImpl.GetPatch(164).__Gen_Wrap_39(name, callback, category, sortPriority, out option);
			}
			option = null;
			if (_adapter == null)
			{
				return false;
			}
			try
			{
				option = _adapter.CreateMethodOption(name, callback, category, sortPriority);
				return option != null;
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[SRDebuggerBridge] 创建方法选项失败：{arg}");
				return false;
			}
		}

		public static void TryAddOption(object container, object option)
		{
			if (WrappersManagerImpl.IsPatched(165))
			{
				WrappersManagerImpl.GetPatch(165).__Gen_Wrap_18(container, option);
			}
			else if (_adapter != null && container != null && option != null)
			{
				try
				{
					_adapter.AddOption(container, option);
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogError($"[SRDebuggerBridge] 添加选项失败：{arg}");
				}
			}
		}
	}
}
