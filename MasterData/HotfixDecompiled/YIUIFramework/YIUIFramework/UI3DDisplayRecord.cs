namespace YIUIFramework
{
	public sealed class UI3DDisplayRecord : MonoBehaviour
	{
		private int m_Layer;

		private bool m_Visible;

		private Renderer m_AttachRenderer;

		private UI3DDisplayCamera m_ShowCamera;

		internal void Initialize(Renderer renderer, UI3DDisplayCamera camera)
		{
			if (WrappersManagerImpl.IsPatched(2336))
			{
				WrappersManagerImpl.GetPatch(2336).__Gen_Wrap_0(this, renderer, camera);
				return;
			}
			m_AttachRenderer = renderer;
			m_ShowCamera = camera;
			m_Layer = renderer.gameObject.layer;
			m_Visible = renderer.enabled;
		}

		private static bool IsParentOf(Transform obj, Transform parent)
		{
			if (WrappersManagerImpl.IsPatched(2337))
			{
				return WrappersManagerImpl.GetPatch(2337).__Gen_Wrap_226(obj, parent);
			}
			if (obj == parent)
			{
				return true;
			}
			if (obj.parent == null)
			{
				return false;
			}
			return IsParentOf(obj.parent, parent);
		}

		private void OnTransformParentChanged()
		{
			if (WrappersManagerImpl.IsPatched(2338))
			{
				WrappersManagerImpl.GetPatch(2338).__Gen_Wrap_11(this);
			}
			else if (m_ShowCamera == null || !IsParentOf(transform, m_ShowCamera.transform))
			{
				this.SafeDestroySelf();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2339))
			{
				WrappersManagerImpl.GetPatch(2339).__Gen_Wrap_11(this);
				return;
			}
			if (m_AttachRenderer != null)
			{
				m_AttachRenderer.enabled = m_Visible;
			}
			gameObject.layer = m_Layer;
		}
	}
}
