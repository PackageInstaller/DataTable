using System;
using System.Collections.Generic;
using UPRProfiler.Common;
using UnityEngine;

namespace UPRProfiler.OverdrawMonitor;

public class UPROverdrawMonitor : MonoBehaviour
{
	private static UPROverdrawMonitor instance;

	public static bool Enabled = false;

	public static bool Cleaned = true;

	public static bool NotSupportedPlatform = false;

	public static string NotSupportedMessageGroupName;

	public static bool NotSupportedFlagSent = false;

	private static bool IsURP = false;

	private static string notSupportedGroupName = "overdrawNotSupported";

	private GameObject _monitorsGo;

	public static UPROverdrawMonitor Instance
	{
		get
		{
			if (instance == null)
			{
				instance = UnityEngine.Object.FindObjectOfType<UPROverdrawMonitor>();
				if (instance == null)
				{
					if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat))
					{
						Debug.Log("Current platform dose not support render texture format ARGBFloat");
						NotSupportedMessageGroupName = "ARGBFloatNotSupported";
						NotSupportedPlatform = true;
					}
					else if (!SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat))
					{
						Debug.Log("Current platform dose not support Texture format RGBAFloat");
						NotSupportedMessageGroupName = "RGBFloatNotSupported";
						NotSupportedPlatform = true;
					}
					else if (!SystemInfo.supportsComputeShaders)
					{
						Debug.Log("Current platform dose not support compute shaders");
						NotSupportedMessageGroupName = "computeShadersNotSupported";
						NotSupportedPlatform = true;
					}
					GameObject gameObject = new GameObject("UPROverdrawMonitor");
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					gameObject.hideFlags = HideFlags.HideAndDontSave;
					instance = gameObject.AddComponent<UPROverdrawMonitor>();
					instance._monitorsGo = gameObject;
				}
			}
			return instance;
		}
	}

	private void Update()
	{
		if (!Enabled)
		{
			if (!Cleaned)
			{
				Clean();
				Cleaned = true;
			}
		}
		else
		{
			if (NotSupportedFlagSent)
			{
				return;
			}
			if (NotSupportedPlatform)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.set_Item("supported", "-1");
				if (UPROpen.SendCustomizedData(UPRCameraOverdrawMonitor.customDataSubjectName, NotSupportedMessageGroupName, "line", dictionary))
				{
					NotSupportedFlagSent = true;
				}
				Clean();
				return;
			}
			Camera[] allCameras = Camera.allCameras;
			IOverCamera[] allMonitors = GetAllMonitors();
			IOverCamera[] array = allMonitors;
			foreach (IOverCamera monitor in array)
			{
				if (!Array.Exists(allCameras, (Camera c) => monitor.targetCamera == c))
				{
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)monitor);
				}
			}
			allMonitors = GetAllMonitors();
			Camera[] array2 = allCameras;
			foreach (Camera activeCamera in array2)
			{
				if (!Array.Exists(allMonitors, (IOverCamera m) => m.targetCamera == activeCamera))
				{
					_monitorsGo.AddComponent<UPRCameraOverdrawMonitor>().SetTargetCamera(activeCamera);
				}
			}
		}
	}

	private IOverCamera[] GetAllMonitors()
	{
		return _monitorsGo.GetComponentsInChildren<UPRCameraOverdrawMonitor>(includeInactive: true);
	}

	private void Clean()
	{
		IOverCamera[] allMonitors = GetAllMonitors();
		for (int i = 0; i < allMonitors.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)allMonitors[i]);
		}
	}
}
