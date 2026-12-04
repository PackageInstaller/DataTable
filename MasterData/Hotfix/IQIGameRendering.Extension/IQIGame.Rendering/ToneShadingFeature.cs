using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class ToneShadingFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public string camera;

		public LayerMask shapeMask;

		public bool forcelyEnable;

		public bool simpleMode;
	}

	private struct ToneShadingPasses
	{
		public ToneShadingCharacterPass characterPass;

		public ToneShadingDepthOnlyPass depthOnlyPass;

		public ToneShadingOutlinePass outlinePass;

		public ToneShadingShapePass shapePass;

		public ToneShadingEyebrowPass eyebrowPass;

		public CharacterPlanarShadowPass characterPlanarShadowPass;

		public NPCPlanarShadowPass npcPlanarShadowPass;

		public Setting setting;
	}

	private class ToneShadingCharacterPass : ToneShadingBasePass
	{
		protected override string mode => GameRender.ToneShadingCharacterMode;

		protected override string passTag => "ToneShading.Character";

		protected override bool ExecuteOperable => true;

		protected override RenderQueueType renderQueue => RenderQueueType.Opaque;

		protected override RenderPassEvent passEvent => RenderPassEvent.AfterRenderingOpaques;

		public ToneShadingCharacterPass()
		{
			Init();
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			base.Execute(context, ref renderingData);
		}
	}

	private class ToneShadingDepthOnlyPass : ToneShadingBasePass
	{
		private static readonly RenderTargetIdentifier CameraDepthTexture = new RenderTargetIdentifier(GameRender.GlobalCameraDepth);

		protected override string mode => GameRender.ToneShadingDepthOnlyMode;

		protected override string passTag => "ToneShading.DepthOnly";

		protected override bool ExecuteOperable => false;

		protected override RenderQueueType renderQueue => RenderQueueType.Opaque;

		protected override RenderPassEvent passEvent => (RenderPassEvent)301;

		public ToneShadingDepthOnlyPass()
		{
			Init();
			filter = new FilteringSettings(RenderQueueRange.transparent);
			ConfigureInput(ScriptableRenderPassInput.Depth);
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			ConfigureTarget(CameraDepthTexture);
			ConfigureClear(ClearFlag.None, Color.black);
		}
	}

	private class ToneShadingOutlinePass : ToneShadingBasePass
	{
		protected override string mode => GameRender.ToneShadingOutlineMode;

		protected override string passTag => "ToneShading.Outline";

		protected override bool ExecuteOperable => false;

		protected override RenderQueueType renderQueue => RenderQueueType.Opaque;

		protected override RenderPassEvent passEvent => RenderPassEvent.BeforeRenderingTransparents;

		public ToneShadingOutlinePass()
		{
			Init();
		}
	}

	private class ToneShadingShapePass : ToneShadingBasePass
	{
		protected override string mode => GameRender.ToneShadingShapeMode;

		protected override string passTag => "ToneShading.Shape";

		protected override bool ExecuteOperable => false;

		protected override RenderQueueType renderQueue => RenderQueueType.Transparent;

		protected override RenderPassEvent passEvent => RenderPassEvent.BeforeRenderingTransparents;

		public ToneShadingShapePass(LayerMask mask)
		{
			Init();
			filter = new FilteringSettings(RenderQueueRange.all, mask);
		}
	}

	private class ToneShadingEyebrowPass : ToneShadingBasePass
	{
		protected override string mode => GameRender.ToneShadingEyebrowMode;

		protected override string passTag => "ToneShading.Eyebrow";

		protected override bool ExecuteOperable => false;

		protected override RenderQueueType renderQueue => RenderQueueType.Transparent;

		protected override RenderPassEvent passEvent => RenderPassEvent.BeforeRenderingTransparents;

		public ToneShadingEyebrowPass()
		{
			Init();
		}
	}

	private class CharacterPlanarShadowPass : ToneShadingBasePass
	{
		protected override string mode => GameRender.CharacterPlanarShadowMode;

		protected override string passTag => "ToneShading.CharacterPlanarShadow";

		protected override bool ExecuteOperable => false;

		protected override RenderQueueType renderQueue => RenderQueueType.Transparent;

		protected override RenderPassEvent passEvent => RenderPassEvent.BeforeRenderingTransparents;

		public CharacterPlanarShadowPass()
		{
			Init();
		}
	}

	private class NPCPlanarShadowPass : ToneShadingBasePass
	{
		protected override string mode => GameRender.NPCPlanarShadowMode;

		protected override string passTag => "ToneShading.NPCPlanarShadow";

		protected override bool ExecuteOperable => false;

		protected override RenderQueueType renderQueue => RenderQueueType.Transparent;

		protected override RenderPassEvent passEvent => RenderPassEvent.BeforeRenderingTransparents;

		public NPCPlanarShadowPass()
		{
			Init();
		}
	}

	public List<Setting> setting = new List<Setting>();

	public ComputeShader colliderShadowCS;

	private List<ToneShadingPasses> shadingPasses = new List<ToneShadingPasses>();

	public override void Create()
	{
		shadingPasses.Clear();
		for (int i = 0; i < setting.Count; i++)
		{
			shadingPasses.Add(new ToneShadingPasses
			{
				characterPass = new ToneShadingCharacterPass(),
				depthOnlyPass = new ToneShadingDepthOnlyPass(),
				outlinePass = new ToneShadingOutlinePass(),
				shapePass = new ToneShadingShapePass(setting.get_Item(i).shapeMask),
				eyebrowPass = new ToneShadingEyebrowPass(),
				characterPlanarShadowPass = new CharacterPlanarShadowPass(),
				npcPlanarShadowPass = new NPCPlanarShadowPass(),
				setting = setting.get_Item(i)
			});
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		for (int i = 0; i < shadingPasses.Count; i++)
		{
			string camera = shadingPasses.get_Item(i).setting.camera;
			bool forcelyEnable = shadingPasses.get_Item(i).setting.forcelyEnable;
			bool simpleMode = shadingPasses.get_Item(i).setting.simpleMode;
			if (forcelyEnable || GameRender.CameraTagOrSceneCamera(camera, renderingData.cameraData))
			{
				renderer.EnqueuePass(shadingPasses.get_Item(i).depthOnlyPass);
				renderer.EnqueuePass(shadingPasses.get_Item(i).characterPass);
				renderer.EnqueuePass(shadingPasses.get_Item(i).outlinePass);
				renderer.EnqueuePass(shadingPasses.get_Item(i).npcPlanarShadowPass);
				if (!simpleMode && GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.ToneShape))
				{
					renderer.EnqueuePass(shadingPasses.get_Item(i).shapePass);
				}
				renderer.EnqueuePass(shadingPasses.get_Item(i).eyebrowPass);
				if (simpleMode)
				{
					break;
				}
				if (GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.PlanarShadow))
				{
					renderer.EnqueuePass(shadingPasses.get_Item(i).characterPlanarShadowPass);
				}
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			base.Dispose(disposing);
		}
	}
}
