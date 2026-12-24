namespace URPGrabPass.Runtime
{
	public class UseColorTexturePass : ScriptableRenderPass
	{
		private readonly ProfilingSampler _profilingSampler;

		private readonly List<ShaderTagId> _shaderTagIds;

		private readonly SortingCriteria _sortingCriteria;

		private FilteringSettings _filteringSettings;

		public UseColorTexturePass(GrabTiming timing, IEnumerable<string> shaderLightModes, SortingCriteria sortingCriteria)
		{
			switch (0)
			{
			}
			_profilingSampler = new ProfilingSampler("UseColorTexturePass");
			base..ctor();
			_filteringSettings = new FilteringSettings(RenderQueueRange.all, -1, (uint)-1, 0);
			((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)(((GrabTiming)((int)timing)).ToRenderPassEvent() + (1)));
			_shaderTagIds = new List<ShaderTagId>();
			using (IEnumerator<string> enumerator = shaderLightModes.GetEnumerator())
			{
				while (true)
				{
					IL_00d9:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_009b;
							}
							num = 0;
							continue;
						}
						string current = enumerator.Current;
						_shaderTagIds.Add(new ShaderTagId(current));
						goto IL_00d9;
						continue;
						end_IL_009b:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			_sortingCriteria = sortingCriteria;
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(_shaderTagIds), ref renderingData, (SortingCriteria)((int)_sortingCriteria));
			((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref _filteringSettings);
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			((CommandBuffer)(commandBuffer)).Clear();
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}
	}
}
