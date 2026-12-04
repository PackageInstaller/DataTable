using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Onigao.Game;

public static class RenderBlurUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetBlurTexAsyncReadBack_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RenderTexture> _003C_003Et__builder;

		public string name;

		public bool includeUI;

		public int downSampling;

		private RenderTexture _003Crt_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RenderTexture result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00de;
					}
					_003Crt_003E5__2 = GetBlurTexAsyncReadBackNoWait(name, includeUI, downSampling);
					awaiter = UniTask.Yield().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				awaiter = UniTask.Yield().GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00de;
				IL_00de:
				awaiter.GetResult();
				result = _003Crt_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crt_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crt_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static Dictionary<string, RenderTexture> tempBlurRTMap = new Dictionary<string, RenderTexture>();

	private static RenderTexture GetTemplateBlurRT(string name, int downSampling = 1)
	{
		downSampling = Mathf.Max(1, downSampling);
		int num = Mathf.Max(1, Screen.width / downSampling);
		int num2 = Mathf.Max(1, Screen.height / downSampling);
		if (tempBlurRTMap.TryGetValue(name, out var value))
		{
			if (value != null && value.width == num && value.height == num2)
			{
				return value;
			}
			ReleaseBlurRT(name);
		}
		value = GameRender.Instance.GetTemporaryRT(num, num2, name);
		tempBlurRTMap.set_Item(name, value);
		return value;
	}

	[AsyncStateMachine(typeof(_003CGetBlurTexAsyncReadBack_003Ed__2))]
	public static UniTask<RenderTexture> GetBlurTexAsyncReadBack(string name, bool includeUI, int downSampling = 2)
	{
		_003CGetBlurTexAsyncReadBack_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<RenderTexture>.Create();
		stateMachine.name = name;
		stateMachine.includeUI = includeUI;
		stateMachine.downSampling = downSampling;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static RenderTexture GetBlurTexAsyncReadBackNoWait(string name, bool includeUI, int downSampling = 2)
	{
		GameRenderPostProcess.VolumeCameraType volumeCameraType = (includeUI ? GameRenderPostProcess.VolumeCameraType.UICamera : GameRenderPostProcess.VolumeCameraType.MainCamera);
		BlurVolume blurVolume = GameRenderPostProcess.Instance.GetVolume(typeof(BlurVolume), volumeCameraType) as BlurVolume;
		if ((UnityEngine.Object)(object)blurVolume == null)
		{
			LogGame.LogWarning("Cant't find Blur Component");
			return null;
		}
		Camera camera = GetCamera(volumeCameraType);
		if (camera == null)
		{
			LogGame.LogWarning($"Can't find {volumeCameraType}");
			return null;
		}
		RenderTexture templateBlurRT = GetTemplateBlurRT(name, downSampling);
		blurVolume.RequestCapture(camera, templateBlurRT);
		return templateBlurRT;
	}

	public static RenderTexture GetBlurTexSync(string name, bool includeUI, int downSampling = 2)
	{
		GameRenderPostProcess.VolumeCameraType cameraType = (includeUI ? GameRenderPostProcess.VolumeCameraType.UICamera : GameRenderPostProcess.VolumeCameraType.MainCamera);
		return GetBlurTexSync(name, cameraType, downSampling);
	}

	public static RenderTexture GetBlurTexSync(string name, GameRenderPostProcess.VolumeCameraType cameraType, int downSampling = 2)
	{
		if (cameraType == GameRenderPostProcess.VolumeCameraType.All)
		{
			LogGame.LogWarning("GetBlurTexSync doesn't support VolumeCameraType.All");
			return null;
		}
		BlurVolume blurVolume = GameRenderPostProcess.Instance.GetVolume(typeof(BlurVolume), cameraType) as BlurVolume;
		if ((UnityEngine.Object)(object)blurVolume == null)
		{
			LogGame.LogWarning("Cant't find Blur Component");
			return null;
		}
		Camera camera = GetCamera(cameraType);
		if (camera == null)
		{
			LogGame.LogWarning($"Cant't find {cameraType}");
			return null;
		}
		RenderTexture templateBlurRT = GetTemplateBlurRT(name, downSampling);
		blurVolume.RequestCapture(camera, templateBlurRT);
		Camera renderCamera = GetRenderCamera(camera, cameraType, out var standaloneOverlayData);
		try
		{
			renderCamera.Render();
			return templateBlurRT;
		}
		finally
		{
			if (standaloneOverlayData != null)
			{
				standaloneOverlayData.renderType = CameraRenderType.Overlay;
			}
		}
	}

	private static Camera GetCamera(GameRenderPostProcess.VolumeCameraType cameraType)
	{
		if (cameraType != GameRenderPostProcess.VolumeCameraType.UICamera)
		{
			return ManagerCenter.UI.MainCamera;
		}
		return ManagerCenter.UI.UICamera;
	}

	private static Camera GetRenderCamera(Camera captureCamera, GameRenderPostProcess.VolumeCameraType cameraType, out UniversalAdditionalCameraData standaloneOverlayData)
	{
		standaloneOverlayData = null;
		if (cameraType != GameRenderPostProcess.VolumeCameraType.UICamera || !captureCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component) || component.renderType != CameraRenderType.Overlay)
		{
			return captureCamera;
		}
		Camera mainCamera = ManagerCenter.UI.MainCamera;
		if (mainCamera != null && mainCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component2) && component2.cameraStack != null && component2.cameraStack.Contains(captureCamera))
		{
			return mainCamera;
		}
		component.renderType = CameraRenderType.Base;
		standaloneOverlayData = component;
		return captureCamera;
	}

	public static void ReleaseBlurRT(string name)
	{
		if (tempBlurRTMap.TryGetValue(name, out var value))
		{
			tempBlurRTMap.Remove(name);
			ReturnBlurRT(value);
		}
	}

	private static void ReturnBlurRT(RenderTexture rt)
	{
		BlurVolume.CancelCapture(rt);
		BaseVolume.CancelPaintsTo(rt);
		GameRender.Instance.ReleaseTemporaryRT(rt);
	}

	public static void ReleaseAllBlurRT()
	{
		foreach (KeyValuePair<string, RenderTexture> item in tempBlurRTMap)
		{
			ReturnBlurRT(item.Value);
		}
		tempBlurRTMap.Clear();
	}
}
