namespace UnityEngine.Rendering
{
	public class MousePositionDebug
	{
		private static MousePositionDebug s_Instance;

		public static MousePositionDebug instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(850))
				{
					return WrappersManagerImpl.GetPatch(850).__Gen_Wrap_285();
				}
				if (s_Instance == null)
				{
					s_Instance = new MousePositionDebug();
				}
				return s_Instance;
			}
		}

		public void Build()
		{
			if (WrappersManagerImpl.IsPatched(851))
			{
				WrappersManagerImpl.GetPatch(851).__Gen_Wrap_12(this);
			}
		}

		public void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(852))
			{
				WrappersManagerImpl.GetPatch(852).__Gen_Wrap_12(this);
			}
		}

		public Vector2 GetMousePosition(float ScreenHeight, bool sceneView)
		{
			if (WrappersManagerImpl.IsPatched(853))
			{
				return WrappersManagerImpl.GetPatch(853).__Gen_Wrap_286(this, ScreenHeight, sceneView);
			}
			return GetInputMousePosition();
		}

		private Vector2 GetInputMousePosition()
		{
			if (WrappersManagerImpl.IsPatched(854))
			{
				return WrappersManagerImpl.GetPatch(854).__Gen_Wrap_210(this);
			}
			if (UnityEngine.InputSystem.Pointer.current == null)
			{
				return new Vector2(-1f, -1f);
			}
			return UnityEngine.InputSystem.Pointer.current.position.ReadValue();
		}

		public Vector2 GetMouseClickPosition(float ScreenHeight)
		{
			if (WrappersManagerImpl.IsPatched(855))
			{
				return WrappersManagerImpl.GetPatch(855).__Gen_Wrap_287(this, ScreenHeight);
			}
			return Vector2.zero;
		}
	}
}
