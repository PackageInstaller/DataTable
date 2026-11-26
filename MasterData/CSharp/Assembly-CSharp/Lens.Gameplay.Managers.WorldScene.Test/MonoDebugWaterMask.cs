using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur._2D.Utilities;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Test;

public class MonoDebugWaterMask : MonoBehaviour
{
	public string AssetPath = "Scene/Prefab/WaterMarkCam.prefab";

	public bool KeepCapture = true;

	public bool IsValid;

	private AssetHandle _handle;

	public GameObject LoadedAsset;

	public Camera TargetCamera;

	public RenderTexture CmrRt;

	[Header("Triggers")]
	public bool TrigStart;

	public bool TrigEnd;

	public static MonoDebugWaterMask s_debugMono;

	private bool LoadAsset()
	{
		AssetHandle assetHandle = AzurAssets.LoadAssetSync<GameObject>(AssetPath);
		if (assetHandle == null)
		{
			return false;
		}
		_handle = assetHandle;
		GameObject assetObject = assetHandle.GetAssetObject<GameObject>();
		if (null == assetObject)
		{
			return false;
		}
		LoadedAsset = Object.Instantiate(assetObject);
		TargetCamera = LoadedAsset.GetComponentInChildren<Camera>(includeInactive: true);
		if (null == TargetCamera)
		{
			return false;
		}
		CmrRt = new RenderTexture(316, 400, 0, RenderTextureFormat.ARGB32);
		TargetCamera.targetTexture = CmrRt;
		TargetCamera.enabled = true;
		TargetCamera.gameObject.SetActive(value: true);
		return true;
	}

	public void StartCapture()
	{
		if (null == LoadedAsset)
		{
			IsValid = LoadAsset();
		}
		if (IsValid)
		{
			ScreenCaptureHelper.RegistCaptureCamera(TargetCamera);
		}
	}

	public void EndCapture()
	{
		if (IsValid)
		{
			IsValid = false;
			if (null != LoadedAsset)
			{
				Object.DestroyImmediate(LoadedAsset, allowDestroyingAssets: false);
				LoadedAsset = null;
			}
			ScreenCaptureHelper.UnregistCaptureCamera(TargetCamera);
			if (null != CmrRt)
			{
				Object.DestroyImmediate(CmrRt);
				CmrRt = null;
			}
			_handle?.Release();
			_handle = null;
		}
	}

	private void Update()
	{
		if (TrigStart)
		{
			TrigStart = false;
			StartCapture();
		}
		if (TrigEnd)
		{
			TrigEnd = false;
			EndCapture();
		}
		if (IsValid && KeepCapture)
		{
			UniversalRenderPipeline.CaptureFrame(TargetCamera, CmrRt, _capture3D: true, _linear: false, null);
		}
	}

	public static bool IsDebug()
	{
		if (null != s_debugMono && s_debugMono.IsValid)
		{
			return s_debugMono.KeepCapture;
		}
		return false;
	}

	public static void Open()
	{
		if (null == s_debugMono)
		{
			s_debugMono = new GameObject("DebugWaterMask").AddComponent<MonoDebugWaterMask>();
		}
		if (null != s_debugMono)
		{
			s_debugMono.StartCapture();
			s_debugMono.KeepCapture = true;
		}
	}

	public static void Close()
	{
		if (null != s_debugMono)
		{
			s_debugMono.EndCapture();
		}
	}
}
