using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CSnap.Client;

public class ScreenCaptureManager : MonoSingleton<ScreenCaptureManager>
{
	private class CaptureRequest
	{
		public string RequestId;

		public Action<Texture2D> Callback;

		public bool IsCancelled;

		public bool UseCustomRect;

		public Rect CustomRect;
	}

	private class ScreenCapturePass : ScriptableRenderPass
	{
		public bool Done;

		private string profilerTag = "ScreenCapturePass";

		private RenderTexture _rt;

		public ScreenCapturePass()
		{
			profilingSampler = new ProfilingSampler(profilerTag);
		}

		public void Setup(RenderTexture rt)
		{
			Done = false;
			_rt = rt;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				commandBuffer.Blit(_rt, RenderTargetHandle.CameraTarget.id);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			Done = true;
		}
	}

	private const string CleanMatPath = "Assets/GameRes/UI/Common/Materials/mat_clean_alpha.mat";

	private Queue<CaptureRequest> _captureQueue = new Queue<CaptureRequest>();

	private bool _isProcessing;

	private Coroutine _processCoroutine;

	private RenderTexture _tempRT;

	private ScreenCapturePass _grabPass;

	private Material _cleanAlphaMaterial;

	private CaptureRequest _currentRequest;

	protected override void Dispose()
	{
		CleanUp();
	}

	protected override void Init()
	{
		_grabPass = new ScreenCapturePass();
		_cleanAlphaMaterial = AssetFacadeAdapter.LoadAsset<Material>("Assets/GameRes/UI/Common/Materials/mat_clean_alpha.mat");
	}

	public string RequestScreenCapture(Action<Texture2D> callback, Rect? rect = null)
	{
		string text = Guid.NewGuid().ToString();
		CaptureRequest captureRequest = new CaptureRequest
		{
			RequestId = text,
			Callback = callback,
			IsCancelled = false,
			UseCustomRect = rect.HasValue,
			CustomRect = rect.GetValueOrDefault()
		};
		_captureQueue.Enqueue(captureRequest);
		if (!_isProcessing && _processCoroutine == null)
		{
			_processCoroutine = StartCoroutine(ProcessCaptureQueue());
		}
		return text;
	}

	public void CancelScreenCapture(string requestId)
	{
		if (string.IsNullOrEmpty(requestId))
		{
			return;
		}
		if (_isProcessing && _currentRequest != null && _currentRequest.RequestId == requestId)
		{
			_currentRequest.IsCancelled = true;
			return;
		}
		List<CaptureRequest> list = CollectionPool<List<CaptureRequest>, CaptureRequest>.Get();
		while (_captureQueue.Count > 0)
		{
			CaptureRequest captureRequest = _captureQueue.Dequeue();
			if (captureRequest.RequestId != requestId)
			{
				list.Add(captureRequest);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			_captureQueue.Enqueue(list.get_Item(i));
		}
		list.Clear();
		CollectionPool<List<CaptureRequest>, CaptureRequest>.Release(list);
	}

	private IEnumerator ProcessCaptureQueue()
	{
		_isProcessing = true;
		while (_captureQueue.Count > 0)
		{
			_currentRequest = _captureQueue.Dequeue();
			if (_currentRequest.IsCancelled)
			{
				_currentRequest = null;
				continue;
			}
			yield return ExecuteCapture(_currentRequest.Callback, _currentRequest);
			_currentRequest = null;
			yield return null;
		}
		_isProcessing = false;
		_processCoroutine = null;
	}

	private IEnumerator ExecuteCapture(Action<Texture2D> callback, CaptureRequest request)
	{
		if (request.IsCancelled)
		{
			yield break;
		}
		int width = Screen.width;
		int height = Screen.height;
		_tempRT = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
		RenderPipelineManager.beginCameraRendering += EnqueueUIEffectPass;
		RenderPipelineManager.endCameraRendering += Release;
		yield return new WaitForEndOfFrame();
		if (request.IsCancelled)
		{
			CleanUpTempResources();
			yield break;
		}
		if (!_grabPass.Done)
		{
			yield return new WaitForEndOfFrame();
		}
		if (request.IsCancelled)
		{
			CleanUpTempResources();
			yield break;
		}
		RenderPipelineManager.beginCameraRendering -= EnqueueUIEffectPass;
		RenderPipelineManager.endCameraRendering -= Release;
		Texture2D obj = ((!request.UseCustomRect) ? ProcessCapturedTexture(new Rect(0f, 0f, width, height)) : ProcessCapturedTexture(request.CustomRect));
		CleanUpTempResources();
		callback?.Invoke(obj);
	}

	private Texture2D ProcessCapturedTexture(Rect rect)
	{
		try
		{
			int num = (int)rect.width;
			int num2 = (int)rect.height;
			RenderTexture temporary = RenderTexture.GetTemporary(_tempRT.width, _tempRT.height, 0);
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			Blitter.BlitTexture(commandBuffer, _tempRT, temporary, _cleanAlphaMaterial, 0);
			Graphics.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
			Texture2D texture2D = new Texture2D(num, num2, TextureFormat.ARGB32, mipChain: false)
			{
				name = $"ScreenCaptureResult_[{num}]_[{num2}]"
			};
			RenderTexture.active = temporary;
			texture2D.ReadPixels(rect, 0, 0);
			texture2D.Apply(updateMipmaps: false);
			RenderTexture.ReleaseTemporary(temporary);
			return texture2D;
		}
		catch (Exception ex)
		{
			Debug.LogError("Process captured texture failed: " + ex.Message);
			return null;
		}
	}

	private void CleanUpTempResources()
	{
		if (_tempRT != null)
		{
			RenderTexture.ReleaseTemporary(_tempRT);
			_tempRT = null;
		}
		RenderPipelineManager.beginCameraRendering -= EnqueueUIEffectPass;
		RenderPipelineManager.endCameraRendering -= Release;
	}

	private void CleanUp()
	{
		_captureQueue.Clear();
		if (_processCoroutine != null)
		{
			StopCoroutine(_processCoroutine);
			_processCoroutine = null;
		}
		_isProcessing = false;
		CleanUpTempResources();
	}

	private void EnqueueUIEffectPass(ScriptableRenderContext context, Camera camera)
	{
		if (camera.cameraType != CameraType.Game)
		{
			return;
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		if (universalAdditionalCameraData.renderType == CameraRenderType.Base)
		{
			camera.targetTexture = _tempRT;
			if (universalAdditionalCameraData.ex_RenderType == EX_CameraRenderType.UI)
			{
				_grabPass.Setup(_tempRT);
				_grabPass.renderPassEvent = (RenderPassEvent)1100;
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(_grabPass);
			}
		}
	}

	private void Release(ScriptableRenderContext context, Camera camera)
	{
		if (camera.cameraType == CameraType.Game && camera.GetUniversalAdditionalCameraData().renderType == CameraRenderType.Base)
		{
			camera.targetTexture = null;
		}
	}
}
