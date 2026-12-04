using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class SortingByTagFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct TagSetting
	{
		public List<string> TagsName;

		public RenderPassEvent _event;

		public RenderQueueType queue;

		public LayerMask layerMask;
	}

	[Serializable]
	public struct Setting
	{
		public string cameraTag;

		public List<TagSetting> tags;
	}

	private class SortingByTagPass : ScriptableRenderPass
	{
		private string passTag;

		private ProfilingSampler sampler;

		private RenderQueueType renderQueue;

		private List<ShaderTagId> shaderTagList = new List<ShaderTagId>();

		private FilteringSettings filter;

		public SortingByTagPass(TagSetting setting)
		{
			passTag = GameRender.CustomSortingByTag;
			sampler = new ProfilingSampler(passTag);
			renderPassEvent = setting._event;
			renderQueue = setting.queue;
			filter = new FilteringSettings(RenderQueueRange.all, setting.layerMask);
			if (setting.TagsName != null)
			{
				shaderTagList = setting.TagsName.Select((string tag) => new ShaderTagId(tag)).ToList();
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			SortingCriteria sortingCriteria = ((renderQueue == RenderQueueType.Transparent) ? SortingCriteria.CommonTransparent : renderingData.cameraData.defaultOpaqueSortFlags);
			DrawingSettings drawingSettings = CreateDrawingSettings(shaderTagList, ref renderingData, sortingCriteria);
			drawingSettings.overrideMaterial = null;
			drawingSettings.overrideMaterialPassIndex = 0;
			CommandBuffer commandBuffer = CommandBufferPool.Get(GameRender.CustomSortingByTag);
			using (new ProfilingScope(null, sampler))
			{
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filter);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}

	private List<SortingByTagPass> sortingList;

	public Setting setting;

	public override void Create()
	{
		sortingList = new List<SortingByTagPass>();
		for (int i = 0; i < setting.tags.Count; i++)
		{
			sortingList.Add(new SortingByTagPass(setting.tags.get_Item(i)));
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.SortingPass) && GameRender.CameraTagOrSceneCamera(setting.cameraTag, renderingData.cameraData))
		{
			for (int i = 0; i < sortingList.Count; i++)
			{
				renderer.EnqueuePass(sortingList.get_Item(i));
			}
		}
	}
}
