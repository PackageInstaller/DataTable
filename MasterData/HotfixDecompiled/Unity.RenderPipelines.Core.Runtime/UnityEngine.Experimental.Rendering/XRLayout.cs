namespace UnityEngine.Experimental.Rendering
{
	public class XRLayout
	{
		private readonly List<(Camera, XRPass)> m_ActivePasses = new List<(Camera, XRPass)>();

		public void AddCamera(Camera camera, bool enableXR)
		{
			if (WrappersManagerImpl.IsPatched(25))
			{
				WrappersManagerImpl.GetPatch(25).__Gen_Wrap_14(this, camera, enableXR);
			}
			else if (!(camera == null))
			{
				bool flag = ((camera.cameraType == CameraType.Game || camera.cameraType == CameraType.VR) && camera.targetTexture == null) & enableXR;
				if (XRSystem.displayActive & flag)
				{
					XRSystem.SetDisplayZRange(camera.nearClipPlane, camera.farClipPlane);
					XRSystem.CreateDefaultLayout(camera);
				}
				else
				{
					AddPass(camera, XRSystem.emptyPass);
				}
			}
		}

		public void ReconfigurePass(XRPass xrPass, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(40))
			{
				WrappersManagerImpl.GetPatch(40).__Gen_Wrap_21(this, xrPass, camera);
			}
			else if (xrPass.enabled)
			{
				XRSystem.ReconfigurePass(xrPass, camera);
				xrPass.UpdateCombinedOcclusionMesh();
			}
		}

		public List<(Camera, XRPass)> GetActivePasses()
		{
			if (WrappersManagerImpl.IsPatched(42))
			{
				return WrappersManagerImpl.GetPatch(42).__Gen_Wrap_22(this);
			}
			return m_ActivePasses;
		}

		internal void AddPass(Camera camera, XRPass xrPass)
		{
			if (WrappersManagerImpl.IsPatched(29))
			{
				WrappersManagerImpl.GetPatch(29).__Gen_Wrap_21(this, camera, xrPass);
				return;
			}
			xrPass.UpdateCombinedOcclusionMesh();
			m_ActivePasses.Add((camera, xrPass));
		}

		internal void Clear()
		{
			if (WrappersManagerImpl.IsPatched(43))
			{
				WrappersManagerImpl.GetPatch(43).__Gen_Wrap_12(this);
				return;
			}
			for (int i = 0; i < m_ActivePasses.Count; i++)
			{
				XRPass item = m_ActivePasses[m_ActivePasses.Count - i - 1].Item2;
				if (item != XRSystem.emptyPass)
				{
					item.Release();
				}
			}
			m_ActivePasses.Clear();
		}

		internal void LogDebugInfo()
		{
			if (WrappersManagerImpl.IsPatched(45))
			{
				WrappersManagerImpl.GetPatch(45).__Gen_Wrap_12(this);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("XRSystem setup for frame {0}, active: {1}", Time.frameCount, XRSystem.displayActive);
			stringBuilder.AppendLine();
			for (int i = 0; i < m_ActivePasses.Count; i++)
			{
				XRPass item = m_ActivePasses[i].Item2;
				for (int j = 0; j < item.viewCount; j++)
				{
					Rect viewport = item.GetViewport(j);
					stringBuilder.AppendFormat("XR Pass {0} Cull {1} View {2} Slice {3} : {4} x {5}", item.multipassId, item.cullingPassId, j, item.GetTextureArraySlice(j), viewport.width, viewport.height);
					stringBuilder.AppendLine();
				}
			}
			Debug.Log(stringBuilder);
		}
	}
}
