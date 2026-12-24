namespace UnityEngine.Rendering.Universal
{
	internal sealed class MotionVectorsPersistentData
	{
		private const int k_EyeCount = 2;

		private readonly Matrix4x4[] m_ViewProjection = new Matrix4x4[2];

		private readonly Matrix4x4[] m_PreviousViewProjection = new Matrix4x4[2];

		private readonly int[] m_LastFrameIndex = new int[2];

		private readonly float[] m_PrevAspectRatio = new float[2];

		internal int lastFrameIndex
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1830))
				{
					return WrappersManagerImpl.GetPatch(1830).__Gen_Wrap_12(this);
				}
				return m_LastFrameIndex[0];
			}
		}

		internal Matrix4x4 viewProjection
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1831))
				{
					return WrappersManagerImpl.GetPatch(1831).__Gen_Wrap_590(this);
				}
				return m_ViewProjection[0];
			}
		}

		internal Matrix4x4 previousViewProjection
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1832))
				{
					return WrappersManagerImpl.GetPatch(1832).__Gen_Wrap_590(this);
				}
				return m_PreviousViewProjection[0];
			}
		}

		internal Matrix4x4[] viewProjectionStereo
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1833))
				{
					return WrappersManagerImpl.GetPatch(1833).__Gen_Wrap_564(this);
				}
				return m_ViewProjection;
			}
		}

		internal Matrix4x4[] previousViewProjectionStereo
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1834))
				{
					return WrappersManagerImpl.GetPatch(1834).__Gen_Wrap_564(this);
				}
				return m_PreviousViewProjection;
			}
		}

		internal MotionVectorsPersistentData()
		{
			Reset();
		}

		public void Reset()
		{
			if (WrappersManagerImpl.IsPatched(1835))
			{
				WrappersManagerImpl.GetPatch(1835).__Gen_Wrap_1(this);
				return;
			}
			for (int i = 0; i < m_ViewProjection.Length; i++)
			{
				m_ViewProjection[i] = Matrix4x4.identity;
				m_PreviousViewProjection[i] = Matrix4x4.identity;
				m_LastFrameIndex[i] = -1;
				m_PrevAspectRatio[i] = -1f;
			}
		}

		internal int GetXRMultiPassId(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1836))
			{
				return WrappersManagerImpl.GetPatch(1836).__Gen_Wrap_591(this, ref cameraData);
			}
			return 0;
		}

		public void Update(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1837))
			{
				WrappersManagerImpl.GetPatch(1837).__Gen_Wrap_592(this, ref cameraData);
				return;
			}
			int xRMultiPassId = GetXRMultiPassId(ref cameraData);
			bool flag = m_PrevAspectRatio[xRMultiPassId] != cameraData.aspectRatio;
			if ((m_LastFrameIndex[xRMultiPassId] != Time.frameCount) | flag)
			{
				Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(cameraData.GetProjectionMatrixNoJitter(), renderIntoTexture: true) * cameraData.GetViewMatrix();
				m_PreviousViewProjection[xRMultiPassId] = (flag ? matrix4x : m_ViewProjection[xRMultiPassId]);
				m_ViewProjection[xRMultiPassId] = matrix4x;
				m_LastFrameIndex[xRMultiPassId] = Time.frameCount;
				m_PrevAspectRatio[xRMultiPassId] = cameraData.aspectRatio;
			}
		}
	}
}
