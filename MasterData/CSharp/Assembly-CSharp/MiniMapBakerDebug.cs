using System.Collections.Generic;
using Render.RenderSupport.MiniMapBaker;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

[ExecuteAlways]
public class MiniMapBakerDebug : MonoBehaviour
{
	public class RenderDelegateHelper
	{
		private ScriptableRenderPass pass;

		private void Delegate(ScriptableRenderContext context, Camera camera)
		{
			camera.GetUniversalAdditionalCameraData();
		}

		public void AddDelegate(ScriptableRenderPass pass)
		{
			this.pass = pass;
			RenderPipelineManager.beginCameraRendering += Delegate;
		}

		public void RemoveDelegate()
		{
			RenderPipelineManager.beginCameraRendering -= Delegate;
		}
	}

	public class SDFEffectRenderPass : ScriptableRenderPass
	{
		private Material material;

		private RenderTargetIdentifier target;

		private Texture sourceTexture;

		private readonly ProfilingSampler sampler;

		public SDFEffectRenderPass()
		{
			sampler = new ProfilingSampler("SDFEffectRender");
			renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
		}

		public void Setup(Material material, RenderTargetIdentifier target, Texture sourceTexture = null)
		{
			this.material = material;
			this.target = target;
			this.sourceTexture = sourceTexture;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (!(material == null))
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get();
				using (new ProfilingScope(commandBuffer, sampler))
				{
					commandBuffer.SetRenderTarget(target);
					commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
					commandBuffer.Blit(sourceTexture, target, material);
				}
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}
	}

	public bool previewToggle;

	public AzurRendererData rendererData;

	[Header("AOV Outputs")]
	public RenderTexture finalRt;

	public RenderTexture prePostProcessRt;

	public RenderTexture albedoRt;

	public RenderTexture shadowRt;

	public RenderTexture aoRt;

	public RenderTexture contoursRt;

	[Header("Required Components")]
	public Camera cam;

	public MiniMapBakerCamera baker;

	public GameObject airwallPrefab;

	public Material effectMaterial;

	private RenderTexture tempRt;

	private SDFEffectRenderPass sdfEffectRenderPass;

	public Texture2D sdfTexture;

	private static RenderDelegateHelper renderDelegateHelper = new RenderDelegateHelper();

	private void OnEnable()
	{
		tempRt = new RenderTexture(1024, 1024, 0, RenderTextureFormat.ARGB32);
		tempRt.Create();
		sdfEffectRenderPass = new SDFEffectRenderPass();
	}

	private void OnDisable()
	{
		if (tempRt != null)
		{
			tempRt.Release();
			tempRt = null;
		}
	}

	private void Awake()
	{
		cam = (TryGetComponent<Camera>(out var component) ? component : gameObject.AddComponent<Camera>());
		baker = (TryGetComponent<MiniMapBakerCamera>(out var component2) ? component2 : gameObject.AddComponent<MiniMapBakerCamera>());
		cam.enabled = false;
	}

	private void Update()
	{
		if (previewToggle)
		{
			Render();
		}
	}

	private void Render()
	{
		baker.bakeCam = cam;
		baker.rendererData = rendererData;
		Dictionary<AovOutputType, RenderTexture> aovDestinations = new Dictionary<AovOutputType, RenderTexture>
		{
			[AovOutputType.Albedo] = albedoRt,
			[AovOutputType.Shadow] = shadowRt,
			[AovOutputType.AO] = aoRt,
			[AovOutputType.PrePostProcess] = prePostProcessRt,
			[AovOutputType.Final] = finalRt,
			[AovOutputType.Contours] = contoursRt
		};
		sdfEffectRenderPass.Setup(effectMaterial, new RenderTargetIdentifier(tempRt), sdfTexture);
		renderDelegateHelper.AddDelegate(sdfEffectRenderPass);
		baker.Capture(aovDestinations);
		renderDelegateHelper.RemoveDelegate();
	}
}
