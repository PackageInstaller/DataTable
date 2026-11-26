using System;
using UnityEngine;
using UnityEngine.Rendering;

public static class BakeSentinel
{
	public sealed class ScopeGuard : IDisposable
	{
		private readonly ILogHandler _prevHandler;

		public ScopeGuard(Func<Exception, bool> filter = null)
		{
			_prevHandler = Debug.unityLogger.logHandler;
			Debug.unityLogger.logHandler = new SentinelLogger(_prevHandler, filter);
			RenderPipelineManager.beginFrameRendering += OnBeginFrame;
			RenderPipelineManager.endFrameRendering += OnEndFrame;
			RenderPipelineManager.beginCameraRendering += OnBeginCamera;
			RenderPipelineManager.endCameraRendering += OnEndCamera;
			_firstException = null;
			_phase = Phase.None;
			_currentCamera = null;
			_failedCamera = null;
		}

		public void Dispose()
		{
			RenderPipelineManager.beginFrameRendering -= OnBeginFrame;
			RenderPipelineManager.endFrameRendering -= OnEndFrame;
			RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
			RenderPipelineManager.endCameraRendering -= OnEndCamera;
			Debug.unityLogger.logHandler = _prevHandler;
			if (_firstException != null)
			{
				string text = _failedCamera ?? "<none>";
				string text2 = _phaseAtFailure.ToString();
				throw new RenderBakeAbortedException("Bake aborted by render-pipeline exception (phase=" + text2 + ", cam=" + text + ")", _firstException);
			}
		}
	}

	private enum Phase
	{
		None,
		Frame,
		Camera
	}

	private static Exception _firstException;

	private static Camera _currentCamera;

	private static string _failedCamera;

	private static Phase _phase;

	private static Phase _phaseAtFailure;

	public static ScopeGuard Scope(Func<Exception, bool> filter = null)
	{
		return new ScopeGuard(filter);
	}

	internal static void Capture(Exception ex)
	{
		if (_firstException == null)
		{
			_firstException = ex;
			_failedCamera = (_currentCamera ? _currentCamera.name : null);
			_phaseAtFailure = ((_phase == Phase.None) ? Phase.Frame : _phase);
		}
	}

	private static void OnBeginFrame(ScriptableRenderContext ctx, Camera[] cams)
	{
		_phase = Phase.Frame;
	}

	private static void OnEndFrame(ScriptableRenderContext ctx, Camera[] cams)
	{
		if (_phase == Phase.Frame)
		{
			_phase = Phase.None;
		}
	}

	private static void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
	{
		_currentCamera = cam;
		_phase = Phase.Camera;
	}

	private static void OnEndCamera(ScriptableRenderContext ctx, Camera cam)
	{
		if (_currentCamera == cam)
		{
			_currentCamera = null;
		}
		_phase = Phase.Frame;
	}
}
