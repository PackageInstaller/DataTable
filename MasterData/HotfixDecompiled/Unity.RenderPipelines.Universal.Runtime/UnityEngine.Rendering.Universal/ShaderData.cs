namespace UnityEngine.Rendering.Universal
{
	internal class ShaderData : IDisposable
	{
		private static ShaderData m_Instance;

		private ComputeBuffer m_LightDataBuffer;

		private ComputeBuffer m_LightIndicesBuffer;

		private ComputeBuffer m_AdditionalLightShadowParamsStructuredBuffer;

		private ComputeBuffer m_AdditionalLightShadowSliceMatricesStructuredBuffer;

		internal static ShaderData instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2241))
				{
					return WrappersManagerImpl.GetPatch(2241).__Gen_Wrap_724();
				}
				if (m_Instance == null)
				{
					m_Instance = new ShaderData();
				}
				return m_Instance;
			}
		}

		private ShaderData()
		{
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2242))
			{
				WrappersManagerImpl.GetPatch(2242).__Gen_Wrap_1(this);
				return;
			}
			DisposeBuffer(ref m_LightDataBuffer);
			DisposeBuffer(ref m_LightIndicesBuffer);
			DisposeBuffer(ref m_AdditionalLightShadowParamsStructuredBuffer);
			DisposeBuffer(ref m_AdditionalLightShadowSliceMatricesStructuredBuffer);
		}

		internal ComputeBuffer GetLightDataBuffer(int size)
		{
			if (WrappersManagerImpl.IsPatched(2244))
			{
				return WrappersManagerImpl.GetPatch(2244).__Gen_Wrap_726(this, size);
			}
			return GetOrUpdateBuffer<ShaderInput.LightData>(ref m_LightDataBuffer, size);
		}

		internal ComputeBuffer GetLightIndicesBuffer(int size)
		{
			if (WrappersManagerImpl.IsPatched(2245))
			{
				return WrappersManagerImpl.GetPatch(2245).__Gen_Wrap_726(this, size);
			}
			return GetOrUpdateBuffer<int>(ref m_LightIndicesBuffer, size);
		}

		internal ComputeBuffer GetAdditionalLightShadowParamsStructuredBuffer(int size)
		{
			if (WrappersManagerImpl.IsPatched(2246))
			{
				return WrappersManagerImpl.GetPatch(2246).__Gen_Wrap_726(this, size);
			}
			return GetOrUpdateBuffer<Vector4>(ref m_AdditionalLightShadowParamsStructuredBuffer, size);
		}

		internal ComputeBuffer GetAdditionalLightShadowSliceMatricesStructuredBuffer(int size)
		{
			if (WrappersManagerImpl.IsPatched(2247))
			{
				return WrappersManagerImpl.GetPatch(2247).__Gen_Wrap_726(this, size);
			}
			return GetOrUpdateBuffer<Matrix4x4>(ref m_AdditionalLightShadowSliceMatricesStructuredBuffer, size);
		}

		private ComputeBuffer GetOrUpdateBuffer<T>(ref ComputeBuffer buffer, int size) where T : struct
		{
			if (buffer == null)
			{
				buffer = new ComputeBuffer(size, Marshal.SizeOf<T>());
			}
			else if (size > buffer.count)
			{
				buffer.Dispose();
				buffer = new ComputeBuffer(size, Marshal.SizeOf<T>());
			}
			return buffer;
		}

		private void DisposeBuffer(ref ComputeBuffer buffer)
		{
			if (WrappersManagerImpl.IsPatched(2243))
			{
				WrappersManagerImpl.GetPatch(2243).__Gen_Wrap_725(this, ref buffer);
			}
			else if (buffer != null)
			{
				buffer.Dispose();
				buffer = null;
			}
		}
	}
}
