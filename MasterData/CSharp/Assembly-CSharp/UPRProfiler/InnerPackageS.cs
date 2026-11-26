using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using UPRProfiler.Common;
using Unity.Collections;
using UnityEngine;

namespace UPRProfiler;

public class InnerPackageS : MonoBehaviour
{
	private static object[] tempeartureModel = new object[2] { "temperature", 0 };

	private static int width;

	private static int height;

	private static byte[] rawBytes;

	public static WaitForSeconds waitOneSeconds = new WaitForSeconds(4f);

	public static int mainThreadId = 1;

	public static GUIStyle fontStyle;

	private static Dictionary<string, string> memoryDict;

	private static Dictionary<string, string> wwiseDict;

	private static NativeArray<byte> nativeRawBytes;

	private void Start()
	{
		mainThreadId = Thread.CurrentThread.ManagedThreadId;
		height = Screen.height;
		width = Screen.width;
		fontStyle = new GUIStyle();
		fontStyle.normal.background = null;
		fontStyle.normal.textColor = new Color(1f, 0f, 0f);
		fontStyle.fontSize = 20;
		StartCoroutine(GetScreenShot());
		Type type = Type.GetType("AkResourceMonitorDataSummary");
		object obj = ((type == null) ? null : Activator.CreateInstance(type));
		if (obj != null)
		{
			Type type2 = Type.GetType("AkSoundEngine");
			object obj2 = ((type2 == null) ? null : Activator.CreateInstance(type2));
			MethodInfo method = type2.GetMethod("StartResourceMonitoring");
			if (method != null)
			{
				method.Invoke(obj2, null);
				StartCoroutine(GetWWise(obj, type2, obj2));
			}
		}
	}

	private IEnumerator GetScreenShot()
	{
		WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
		Texture2D shot = null;
		Rect area = Rect.zero;
		width = 0;
		while (true)
		{
			yield return waitForEndOfFrame;
			if (NetworkServer.isConnected && NetworkServer.enableScreenShot && !NetworkServer.screenFlag)
			{
				if (!shot)
				{
					shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false)
					{
						name = "upr_screenshot"
					};
				}
				if (width != Screen.width)
				{
					shot.Reinitialize(Screen.width, Screen.height);
					width = Screen.width;
					height = Screen.height;
					area = new Rect(0f, 0f, Screen.width, Screen.height);
					yield return waitForEndOfFrame;
				}
				try
				{
					shot.ReadPixels(area, 0, 0, recalculateMipMaps: false);
					shot.Apply();
					nativeRawBytes = shot.GetRawTextureData<byte>();
					NetworkServer.screenFlag = true;
					NetworkServer.SendMessage(nativeRawBytes, 0, width, height);
				}
				catch (Exception ex)
				{
					NetworkServer.screenFlag = false;
					Debug.LogError("[PACKAGE] Screenshot Error " + ex);
				}
			}
			if (NetworkServer.isConnected && !NetworkServer.sendDeviceInfo)
			{
				try
				{
					GetSystemDevice();
					NetworkServer.sendDeviceInfo = true;
				}
				catch (Exception ex2)
				{
					Debug.LogError("[PACKAGE] Send SystemDevice Error " + ex2);
				}
			}
			yield return waitOneSeconds;
		}
	}

	private IEnumerator GetSystemBatteryTemp()
	{
		WaitForSeconds waitOneSeconds = new WaitForSeconds(3f);
		memoryDict = new Dictionary<string, string>();
		while (true)
		{
			if (NetworkServer.isConnected && NetworkServer.enableScreenShot)
			{
				try
				{
					memoryDict.Clear();
					memoryDict.set_Item("battery", SystemInfo.batteryLevel.ToString());
					UPROpen.SendCustomizedData("batteryHome", "batteryChart", "line", memoryDict);
				}
				catch (Exception ex)
				{
					Debug.LogError("[PACKAGE] Send  Error " + ex);
				}
			}
			yield return waitOneSeconds;
		}
	}

	private IEnumerator GetWWise(object wWiseSummaryInstance, Type soundEngineClass, object soundEngineInstance)
	{
		MethodInfo getSummary = soundEngineClass.GetMethod("GetResourceMonitorDataSummary");
		WaitForSeconds waitOneSeconds = new WaitForSeconds(1f);
		wwiseDict = new Dictionary<string, string>();
		while (true)
		{
			if (NetworkServer.isConnected)
			{
				try
				{
					getSummary.Invoke(soundEngineInstance, new object[1] { wWiseSummaryInstance });
					wwiseDict.Clear();
					wwiseDict.set_Item("CPU", GetPropValue(wWiseSummaryInstance, "totalCPU").ToString());
					wwiseDict.set_Item("pluginCPU", GetPropValue(wWiseSummaryInstance, "pluginCPU").ToString());
					UPROpen.SendCustomizedData("wWise", "wWiseCPU", "line", wwiseDict);
					wwiseDict.Clear();
					wwiseDict.set_Item("voice", GetPropValue(wWiseSummaryInstance, "totalVoices").ToString());
					wwiseDict.set_Item("virtualVoice", GetPropValue(wWiseSummaryInstance, "virtualVoices").ToString());
					wwiseDict.set_Item("physicalVoice", GetPropValue(wWiseSummaryInstance, "physicalVoices").ToString());
					UPROpen.SendCustomizedData("wWise", "wWiseVoice", "line", wwiseDict);
					wwiseDict.Clear();
					wwiseDict.set_Item("events", GetPropValue(wWiseSummaryInstance, "nbActiveEvents").ToString());
					UPROpen.SendCustomizedData("wWise", "wWiseEvents", "line", wwiseDict);
				}
				catch (Exception ex)
				{
					Debug.LogError("[PACKAGE] Send WWise Error " + ex);
				}
			}
			yield return waitOneSeconds;
		}
	}

	public static object GetPropValue(object src, string propName)
	{
		return src.GetType().GetProperty(propName).GetValue(src, null);
	}

	public static void GetSystemDevice()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}:{1}", "systemBrand", SystemInfo.deviceModel);
		stringBuilder.AppendFormat("& {0}:{1}", "systemTotalRam", SystemInfo.systemMemorySize + "MB");
		stringBuilder.AppendFormat("& {0}:{1}", "systemMaxCpuFreq", SystemInfo.processorFrequency + "MHZ");
		stringBuilder.AppendFormat("& {0}:{1}", "packageVersion", Utils.PackageVersion);
		stringBuilder.AppendFormat("& {0}:{1}", "operatingSystem", SystemInfo.operatingSystem);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsDeviceID", SystemInfo.graphicsDeviceID);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsDeviceName", SystemInfo.graphicsDeviceName);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsDeviceType", SystemInfo.graphicsDeviceType);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsDeviceVendor", SystemInfo.graphicsDeviceVendor);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsDeviceVendorID", SystemInfo.graphicsDeviceVendorID);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsDeviceVersion", SystemInfo.graphicsDeviceVersion);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsMemorySize", SystemInfo.graphicsMemorySize);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsMultiThreaded", SystemInfo.graphicsMultiThreaded);
		stringBuilder.AppendFormat("& {0}:{1}", "graphicsShaderLevel", SystemInfo.graphicsShaderLevel);
		stringBuilder.AppendFormat("& {0}:{1}", "maxTextureSize", SystemInfo.maxTextureSize);
		stringBuilder.AppendFormat("& {0}:{1}", "npotSupport", SystemInfo.npotSupport);
		stringBuilder.AppendFormat("& {0}:{1}", "cpuCores", SystemInfo.processorCount);
		stringBuilder.AppendFormat("& {0}:{1}", "resolution", Screen.width + "*" + Screen.height);
		stringBuilder.AppendFormat("& {0}:{1}", "processorType", SystemInfo.processorType);
		NetworkServer.SendMessage(Encoding.ASCII.GetBytes(stringBuilder.ToString()), 2, width, height);
	}
}
