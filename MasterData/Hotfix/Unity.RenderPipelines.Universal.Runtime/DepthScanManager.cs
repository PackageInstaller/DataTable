using UnityEngine;

[ExecuteAlways]
public class DepthScanManager : MonoBehaviour
{
	public static DepthScanManager instance;

	public static readonly string configSavePath = "Assets/ArtsResource/Scene/Common/SceneSetting/DepthScan/DepthScanConfig.asset";

	public bool isEnabled;

	[Range(0f, 1f)]
	public float intensity = 1f;

	public bool scanFromCamera;

	public Vector3 scanStartPos = Vector3.zero;

	public bool autoScan;

	public int autoScanCount = 1;

	private int _autoScanNumber;

	[Range(0f, 300f)]
	public float distance;

	[Range(0f, 300f)]
	public float maxScanDistance = 100f;

	[Range(0.1f, 10f)]
	public float scanPeriod = 1f;

	public bool scanFalloff = true;

	public bool drawOutOfRange;

	[Header("Config Profile")]
	public DepthScanConfig config;

	public DepthScanConfigData data;

	private float autoScanTime;

	private bool shouldStop;

	private float lastRatio;

	private void OnEnable()
	{
		if (instance == null)
		{
			instance = this;
			return;
		}
		Debug.LogError("场景中存在多个DepthScanManager。");
		enabled = false;
	}

	public bool Active()
	{
		if (isEnabled && intensity > 0f)
		{
			return distance > 0f;
		}
		return false;
	}

	public void SetScanEnabled(bool isEnabled)
	{
		this.isEnabled = isEnabled;
	}

	public void SetScanIntensity(float intensity = 1f)
	{
		this.intensity = intensity;
	}

	public void SetScanDistance(float distance = 0f)
	{
		autoScan = false;
		this.distance = distance;
	}

	public void SetAutoScanParam(bool autoScan, float maxScanDistance = 100f, float scanPeriod = 2f)
	{
		isEnabled = true;
		this.autoScan = autoScan;
		this.maxScanDistance = maxScanDistance;
		this.scanPeriod = scanPeriod;
		autoScanTime = 0f;
	}

	public void StopAutoScanAfterNextScan()
	{
		_autoScanNumber = 1;
		shouldStop = true;
	}

	public void SetFalloffParam(bool scanFalloff)
	{
		this.scanFalloff = scanFalloff;
	}

	public void SetScanStartPosParam(bool scanFromCamera, Vector3 scanStartPos = default(Vector3))
	{
		this.scanFromCamera = scanFromCamera;
		this.scanStartPos = scanStartPos;
	}

	private void AutoScan()
	{
		float num = autoScanTime / scanPeriod;
		num -= Mathf.Floor(num);
		if (num < lastRatio && shouldStop)
		{
			if (_autoScanNumber >= autoScanCount)
			{
				autoScan = false;
				distance = 0f;
				autoScanTime = 0f;
				lastRatio = 0f;
				shouldStop = false;
				return;
			}
			_autoScanNumber++;
		}
		float a = maxScanDistance * num;
		distance = Mathf.Max(a, 0.001f);
		autoScanTime += Time.deltaTime;
		lastRatio = num;
	}

	private void Update()
	{
		if (autoScan)
		{
			AutoScan();
		}
	}

	private void OnDisable()
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xB2*/;
	}

	private void OnDestroy()
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xB2*/;
	}

	public void SyncConfigToManager()
	{
		if (!(config == null))
		{
			data = config.data;
		}
	}
}
