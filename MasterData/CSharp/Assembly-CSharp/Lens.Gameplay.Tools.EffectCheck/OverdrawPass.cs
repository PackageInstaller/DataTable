using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools.EffectCheck;

public class OverdrawPass : AzurRenderPass
{
	public struct OverdrawData
	{
		public int PixelDraw;

		public int PixelActualDraw;

		public int TotalPixels;

		public int MaxOverdraw;
	}

	private readonly ProfilingSampler _sampler;

	private FilteringSettings _filteringSettings;

	private readonly Material _overdrawPassMaterial;

	public float BaseOverdraw = 0.05f;

	public bool EnableCompute;

	public bool PreviewOverdraw;

	public bool VerboseLog;

	private int _kernelPass0;

	private static readonly int OverdrawTEX = Shader.PropertyToID("overdraw_tex");

	private static readonly int AccNumbers = Shader.PropertyToID("_OverdrawIntensity");

	private static readonly int SumR = Shader.PropertyToID("sum_r");

	private static readonly int CountR = Shader.PropertyToID("count_r");

	private static readonly int MaxR = Shader.PropertyToID("max_r");

	private static readonly int InvAccNumbers = Shader.PropertyToID("inv_acc_numbers");

	private ComputeShader _overdrawComputeShader2;

	private ComputeBuffer _sumBuffer;

	private ComputeBuffer _countBuffer;

	private ComputeBuffer _maxBuffer;

	private readonly uint[] _sumOut = new uint[1];

	private readonly uint[] _countOut = new uint[1];

	private readonly uint[] _maxOut = new uint[1];

	private RenderTexture _renderTexture;

	private bool _dispatched;

	public OverdrawData CurrentOverdrawData;

	private List<ShaderTagId> _shaderTagIdList;

	public void ResetData()
	{
		CurrentOverdrawData.PixelDraw = 0;
		CurrentOverdrawData.PixelActualDraw = 0;
		CurrentOverdrawData.TotalPixels = 0;
		CurrentOverdrawData.MaxOverdraw = 0;
	}

	public OverdrawPass(string profilerTag, List<ShaderTagId> shaderTagIdList)
	{
		_sampler = new ProfilingSampler(profilerTag);
		_shaderTagIdList = shaderTagIdList;
		_filteringSettings = new FilteringSettings(RenderQueueRange.all);
		_overdrawPassMaterial = AssetManager.Instance.NewMaterial("OverdrawPass", Shader.Find("Hidden/Overdraw-Transparent"));
		InitCS2();
		CurrentOverdrawData = new OverdrawData
		{
			PixelDraw = 0,
			PixelActualDraw = 0,
			TotalPixels = 0,
			MaxOverdraw = 0
		};
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		using (new ProfilingScope(commandBuffer, _sampler))
		{
			if (_renderTexture == null)
			{
				Camera camera = renderingData.cameraData.camera;
				_renderTexture = AssetManager.Instance.NewRenderTexture("OverdrawPass", camera.scaledPixelWidth, camera.scaledPixelHeight, 0, RenderTextureFormat.ARGBFloat);
				_renderTexture.enableRandomWrite = true;
				_renderTexture.useMipMap = false;
				_renderTexture.autoGenerateMips = false;
			}
			commandBuffer.SetRenderTarget(_renderTexture);
			commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, Color.black);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			_overdrawPassMaterial.SetFloat(AccNumbers, BaseOverdraw);
			DrawingSettings drawingSettings = CreateDrawingSettings(_shaderTagIdList, ref renderingData, SortingCriteria.CommonTransparent);
			drawingSettings.overrideMaterial = _overdrawPassMaterial;
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref _filteringSettings);
			if (EnableCompute)
			{
				Dispatch2(commandBuffer, ref renderingData);
			}
			if (PreviewOverdraw)
			{
				commandBuffer.Blit(_renderTexture, PipelinePropertyIDs._MainColorTexture);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	private void InitCS2()
	{
		_kernelPass0 = _overdrawComputeShader2.FindKernel("cs_main");
		_sumBuffer = new ComputeBuffer(1, 4);
		_countBuffer = new ComputeBuffer(1, 4);
		_maxBuffer = new ComputeBuffer(1, 4);
	}

	private void Dispatch2(CommandBuffer cmd, ref RenderingData renderingData)
	{
		int scaledPixelWidth = renderingData.cameraData.camera.scaledPixelWidth;
		int scaledPixelHeight = renderingData.cameraData.camera.scaledPixelHeight;
		int num = scaledPixelWidth * scaledPixelHeight;
		if (_dispatched)
		{
			_sumBuffer.GetData(_sumOut);
			_countBuffer.GetData(_countOut);
			_maxBuffer.GetData(_maxOut);
			if (VerboseLog)
			{
				Debug.Log($"SumR: {_sumOut[0]}, " + $"CountR: {_countOut[0]}, " + $"MaxR: {_maxOut[0]}, " + $"Screen Ratio: {(float)_countOut[0] / (float)num:P2}, " + $"Overdraw: {(float)_sumOut[0] / (float)num:P2}");
			}
			int num2 = (int)_countOut[0];
			int pixelActualDraw = (int)_sumOut[0];
			int maxOverdraw = (int)_maxOut[0];
			CurrentOverdrawData.PixelDraw = ((num2 <= num) ? num2 : num);
			CurrentOverdrawData.PixelActualDraw = pixelActualDraw;
			CurrentOverdrawData.MaxOverdraw = maxOverdraw;
			CurrentOverdrawData.TotalPixels = num;
		}
		_sumBuffer.SetData(new uint[1]);
		_countBuffer.SetData(new uint[1]);
		_maxBuffer.SetData(new uint[1]);
		_overdrawComputeShader2.SetFloat(InvAccNumbers, 1f / BaseOverdraw);
		cmd.SetComputeTextureParam(_overdrawComputeShader2, _kernelPass0, OverdrawTEX, _renderTexture);
		cmd.SetComputeBufferParam(_overdrawComputeShader2, _kernelPass0, SumR, _sumBuffer);
		cmd.SetComputeBufferParam(_overdrawComputeShader2, _kernelPass0, CountR, _countBuffer);
		cmd.SetComputeBufferParam(_overdrawComputeShader2, _kernelPass0, MaxR, _maxBuffer);
		cmd.DispatchCompute(_overdrawComputeShader2, _kernelPass0, Mathf.CeilToInt((float)scaledPixelWidth / 8f), Mathf.CeilToInt((float)scaledPixelHeight / 8f), 1);
		_dispatched = true;
	}

	public void Dispose()
	{
		AssetManager.Instance.DestroyNewAsset(_renderTexture);
		AssetManager.Instance.DestroyNewAsset(_overdrawPassMaterial);
	}
}
