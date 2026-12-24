namespace UnityEngine.Rendering.Universal
{
	internal struct LayerBatch
	{
		public int startLayerID;

		public int endLayerValue;

		public SortingLayerRange layerRange;

		public LightStats lightStats;

		private unsafe fixed int renderTargetIds[4];

		private unsafe fixed bool renderTargetUsed[4];

		public unsafe void InitRTIds(int index)
		{
			if (WrappersManagerImpl.IsPatched(723))
			{
				WrappersManagerImpl.GetPatch(723).__Gen_Wrap_293(ref this, index);
				return;
			}
			for (int i = 0; i < 4; i++)
			{
				renderTargetUsed[i] = false;
				renderTargetIds[i] = Shader.PropertyToID($"_LightTexture_{index}_{i}");
			}
		}

		public unsafe RenderTargetIdentifier GetRTId(CommandBuffer cmd, RenderTextureDescriptor desc, int index)
		{
			if (WrappersManagerImpl.IsPatched(647))
			{
				return WrappersManagerImpl.GetPatch(647).__Gen_Wrap_264(ref this, cmd, desc, index);
			}
			if (!renderTargetUsed[index])
			{
				cmd.GetTemporaryRT(renderTargetIds[index], desc, FilterMode.Bilinear);
				renderTargetUsed[index] = true;
			}
			return new RenderTargetIdentifier(renderTargetIds[index]);
		}

		public unsafe void ReleaseRT(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(707))
			{
				WrappersManagerImpl.GetPatch(707).__Gen_Wrap_287(ref this, cmd);
				return;
			}
			for (int i = 0; i < 4; i++)
			{
				if (renderTargetUsed[i])
				{
					cmd.ReleaseTemporaryRT(renderTargetIds[i]);
					renderTargetUsed[i] = false;
				}
			}
		}
	}
}
