namespace UnityEngine
{
	[NativeHeader("Modules/IMGUI/GUIState.h")]
	internal class ObjectGUIState : IDisposable
	{
		internal IntPtr m_Ptr;

		public ObjectGUIState()
		{
			m_Ptr = Internal_Create();
		}

		public void Dispose()
		{
			Destroy();
			GC.SuppressFinalize(this);
		}

		~ObjectGUIState()
		{
			Destroy();
		}

		private void Destroy()
		{
			if (m_Ptr != IntPtr.Zero)
			{
				Internal_Destroy(m_Ptr);
				m_Ptr = IntPtr.Zero;
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern IntPtr Internal_Create();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(IsThreadSafe = true)]
		private static extern void Internal_Destroy(IntPtr ptr);
	}
}
