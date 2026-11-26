using System;
using System.Collections;
using System.Collections.Generic;
using UPRProfiler.Common;
using Unity.Collections;
using UnityEngine;

namespace UPRProfiler.OverdrawMonitor;

public class UPRCameraOverdrawMonitor : MonoBehaviour, IOverCamera
{
	public static bool EnableOverdrawScreenshot = true;

	private Camera _targetCamera;

	private string _cameraName;

	private Shader _replacementShader;

	private RenderTexture _overdrawTexture;

	private Texture2D _readingTexture;

	private Rect _readingRect;

	private Dictionary<string, string> _toSendData = new Dictionary<string, string>(1);

	public static int MonitorFrequency = 30;

	private int _index;

	private int _calBreakSize;

	private bool _allBlack;

	private int _allBlackFrameCount;

	private static float oneDrawTimeG = 0.04f;

	public static string customDataSubjectName = "UPROverdraw";

	public static string customDataGroupName = "OverdrawRate";

	public Camera targetCamera
	{
		get
		{
			return _targetCamera;
		}
		set
		{
			_targetCamera = value;
		}
	}

	public void SetTargetCamera(Camera targetCamera)
	{
		_targetCamera = targetCamera;
		_cameraName = targetCamera.name;
	}

	private void Awake()
	{
		_replacementShader = Shader.Find("Debug/OverdrawColor");
		_index = MonitorFrequency - 1;
	}

	private void OnDestroy()
	{
		_toSendData.set_Item(_cameraName, "0");
		UPROpen.SendCustomizedData(customDataSubjectName, customDataGroupName, "line", _toSendData);
		ReleaseTexture();
	}

	private void InitTexture()
	{
		int num;
		int num2;
		if (_targetCamera.pixelHeight > 480)
		{
			num = Mathf.FloorToInt(480f * (float)_targetCamera.pixelWidth / (float)_targetCamera.pixelHeight);
			num2 = 480;
		}
		else
		{
			num = _targetCamera.pixelWidth;
			num2 = _targetCamera.pixelHeight;
		}
		_overdrawTexture = new RenderTexture(num, num2, 0, RenderTextureFormat.ARGBFloat);
		_readingTexture = new Texture2D(num, num2, TextureFormat.RGBAFloat, mipChain: false);
		_readingRect = new Rect(0f, 0f, _overdrawTexture.width, _overdrawTexture.height);
		_calBreakSize = num * num2 / (MonitorFrequency - 2);
		_toSendData.set_Item(_cameraName, "0");
		UPROpen.SendCustomizedData(customDataSubjectName, customDataGroupName, "line", _toSendData);
	}

	private void ReleaseTexture()
	{
		if (_overdrawTexture != null)
		{
			_overdrawTexture.Release();
			_overdrawTexture = null;
			UnityEngine.Object.Destroy(_readingTexture);
			_readingTexture = null;
			_readingRect = Rect.zero;
		}
	}

	private void LateUpdate()
	{
		_index++;
		if (_index != MonitorFrequency)
		{
			return;
		}
		_index = 0;
		if (!(_targetCamera == null))
		{
			CameraClearFlags clearFlags = _targetCamera.clearFlags;
			Color backgroundColor = _targetCamera.backgroundColor;
			RenderTexture targetTexture = _targetCamera.targetTexture;
			bool flag = _targetCamera.enabled;
			if (_overdrawTexture == null)
			{
				ReleaseTexture();
				InitTexture();
			}
			_targetCamera.clearFlags = CameraClearFlags.Color;
			_targetCamera.backgroundColor = Color.black;
			_targetCamera.targetTexture = _overdrawTexture;
			_targetCamera.enabled = false;
			_targetCamera.RenderWithShader(_replacementShader, null);
			RenderTexture.active = _overdrawTexture;
			_readingTexture.ReadPixels(_readingRect, 0, 0);
			_readingTexture.Apply();
			RenderTexture.active = null;
			StartCoroutine(CalculateOverdraw());
			_targetCamera.targetTexture = targetTexture;
			_targetCamera.clearFlags = clearFlags;
			_targetCamera.backgroundColor = backgroundColor;
			_targetCamera.enabled = flag;
		}
	}

	private IEnumerator CalculateOverdraw()
	{
		_allBlack = true;
		yield return null;
		NativeArray<Color> overdrawColors = _readingTexture.GetRawTextureData<Color>();
		int totalSize = overdrawColors.Length;
		int breakPoint = _calBreakSize;
		float drawTimesInG = 0f;
		for (int i = 0; i < totalSize; i++)
		{
			if (overdrawColors.get_Item(i).g <= oneDrawTimeG)
			{
				drawTimesInG += oneDrawTimeG;
			}
			else
			{
				if (_allBlack)
				{
					_allBlack = false;
				}
				drawTimesInG += overdrawColors.get_Item(i).g;
			}
			if (i == breakPoint)
			{
				breakPoint += _calBreakSize;
				yield return null;
			}
		}
		if (_allBlack)
		{
			_allBlackFrameCount++;
			yield break;
		}
		float num = (float)Convert.ToInt32(drawTimesInG / oneDrawTimeG) / (float)totalSize;
		_toSendData.set_Item(_cameraName, (num < 1f) ? "1" : num.ToString());
		UPROpen.SendCustomizedData(customDataSubjectName, customDataGroupName, "line", _toSendData);
		if (EnableOverdrawScreenshot)
		{
			NetworkServer.SendOverdrawScreenshot(_readingTexture.EncodeToJPG(), _cameraName);
		}
	}
}
