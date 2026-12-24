namespace UnityEngine
{
	[NativeHeader("Modules/IMGUI/GUIClip.h")]
	[NativeHeader("Modules/IMGUI/GUIState.h")]
	internal sealed class GUIClip
	{
		internal struct ParentClipScope : IDisposable
		{
			private bool m_Disposed = false;

			public ParentClipScope(Matrix4x4 objectTransform, Rect clipRect)
			{
				Internal_PushParentClip(objectTransform, clipRect);
			}

			public void Dispose()
			{
				if (!m_Disposed)
				{
					m_Disposed = true;
					Internal_PopParentClip();
				}
			}
		}

		internal static Rect visibleRect
		{
			[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetVisibleRect")]
			get
			{
				get_visibleRect_Injected(out var ret);
				return ret;
			}
		}

		internal static void Internal_Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
		{
			Internal_Push_Injected(ref screenRect, ref scrollOffset, ref renderOffset, resetOffset);
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern void Internal_Pop();

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetCount")]
		internal static extern int Internal_GetCount();

		[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.Unclip")]
		private static Vector2 Unclip_Vector2(Vector2 pos)
		{
			Unclip_Vector2_Injected(ref pos, out var ret);
			return ret;
		}

		[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.UnclipToWindow")]
		private static Vector2 UnclipToWindow_Vector2(Vector2 pos)
		{
			UnclipToWindow_Vector2_Injected(ref pos, out var ret);
			return ret;
		}

		[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.ClipToWindow")]
		private static Vector2 ClipToWindow_Vector2(Vector2 absolutePos)
		{
			ClipToWindow_Vector2_Injected(ref absolutePos, out var ret);
			return ret;
		}

		[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetUserMatrix")]
		internal static Matrix4x4 GetMatrix()
		{
			GetMatrix_Injected(out var ret);
			return ret;
		}

		internal static void SetMatrix(Matrix4x4 m)
		{
			SetMatrix_Injected(ref m);
		}

		internal static void Internal_PushParentClip(Matrix4x4 objectTransform, Rect clipRect)
		{
			Internal_PushParentClip(objectTransform, objectTransform, clipRect);
		}

		internal static void Internal_PushParentClip(Matrix4x4 renderTransform, Matrix4x4 inputTransform, Rect clipRect)
		{
			Internal_PushParentClip_Injected(ref renderTransform, ref inputTransform, ref clipRect);
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern void Internal_PopParentClip();

		internal static void Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
		{
			Internal_Push(screenRect, scrollOffset, renderOffset, resetOffset);
		}

		internal static void Pop()
		{
			Internal_Pop();
		}

		public static Vector2 Unclip(Vector2 pos)
		{
			return Unclip_Vector2(pos);
		}

		public static Vector2 UnclipToWindow(Vector2 pos)
		{
			return UnclipToWindow_Vector2(pos);
		}

		public static Vector2 ClipToWindow(Vector2 absolutePos)
		{
			return ClipToWindow_Vector2(absolutePos);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private static extern void get_visibleRect_Injected(out Rect ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Internal_Push_Injected(ref Rect screenRect, ref Vector2 scrollOffset, ref Vector2 renderOffset, bool resetOffset);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Unclip_Vector2_Injected(ref Vector2 pos, out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void UnclipToWindow_Vector2_Injected(ref Vector2 pos, out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void ClipToWindow_Vector2_Injected(ref Vector2 absolutePos, out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetMatrix_Injected(out Matrix4x4 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void SetMatrix_Injected(ref Matrix4x4 m);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Internal_PushParentClip_Injected(ref Matrix4x4 renderTransform, ref Matrix4x4 inputTransform, ref Rect clipRect);
	}
}
