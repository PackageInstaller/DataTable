namespace UnityEngine.Rendering
{
	public static class CameraCaptureBridge
	{
		private static Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>> actionDict = new Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>>();

		private static bool _enabled;

		public static bool enabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1547))
				{
					return WrappersManagerImpl.GetPatch(1547).__Gen_Wrap_15();
				}
				return _enabled;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1548))
				{
					WrappersManagerImpl.GetPatch(1548).__Gen_Wrap_104(value);
				}
				else
				{
					_enabled = value;
				}
			}
		}

		public static IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> GetCaptureActions(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1549))
			{
				return WrappersManagerImpl.GetPatch(1549).__Gen_Wrap_585(camera);
			}
			if (!actionDict.TryGetValue(camera, out var value) || value.Count == 0)
			{
				return null;
			}
			return value.GetEnumerator();
		}

		public static void AddCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action)
		{
			if (WrappersManagerImpl.IsPatched(1550))
			{
				WrappersManagerImpl.GetPatch(1550).__Gen_Wrap_7(camera, action);
				return;
			}
			actionDict.TryGetValue(camera, out var value);
			if (value == null)
			{
				value = new HashSet<Action<RenderTargetIdentifier, CommandBuffer>>();
				actionDict.Add(camera, value);
			}
			value.Add(action);
		}

		public static void RemoveCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action)
		{
			HashSet<Action<RenderTargetIdentifier, CommandBuffer>> value;
			if (WrappersManagerImpl.IsPatched(1551))
			{
				WrappersManagerImpl.GetPatch(1551).__Gen_Wrap_7(camera, action);
			}
			else if (!(camera == null) && actionDict.TryGetValue(camera, out value))
			{
				value.Remove(action);
			}
		}
	}
}
