using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace JL.Tools.Runtime;

[ExecuteInEditMode]
public class Proxy : MonoBehaviour
{
	public int m_ProxyKey = int.MinValue;

	public int m_BrPlanformKey = int.MinValue;

	public Material m_BrPlanformMaterial;

	public List<Proxy> children = new List<Proxy>();

	public Renderer[] proxyRenderer;

	private int m_BrPlanformStepIndex = -1;

	private int m_BrPlanformStepValue = -1;

	private int m_BrPlanformMatInstanceId = -1;

	public Bounds bounds;

	public float[] sqrVisibleDistance;

	private int m_lastproxyVisible;

	private bool m_Cliped;

	private void Awake()
	{
		ProxyManager.RegisterProxy(this);
		if (m_BrPlanformKey >= 0 && m_BrPlanformMaterial != null)
		{
			m_BrPlanformStepIndex = Mathf.FloorToInt(m_BrPlanformKey / 22);
			m_BrPlanformStepValue = 1 << Mathf.FloorToInt(m_BrPlanformKey % 22);
			m_BrPlanformMatInstanceId = m_BrPlanformMaterial.GetInstanceID();
			Debug.Log($"TryPares BrPlanformKey. key: {m_BrPlanformKey}, index: {m_BrPlanformStepIndex}, value: {m_BrPlanformStepValue}", this);
			ProxyManager.RegisterBrPlanform(m_BrPlanformMatInstanceId);
			SetInvisibleAreaInBrPlanform();
		}
		ResetProxyRenderer();
	}

	private void SetInvisibleAreaInBrPlanform()
	{
		if (IsValidBrPlanformKey() && ProxyManager.planformInvisibleAreas.TryGetValue(m_BrPlanformMatInstanceId, out var value))
		{
			Debug.Log(string.Format("SetInvisibleAreaInBrPlanform before. key: {0}, index: {1}, value: {2}, cutoffArea: {3}", m_BrPlanformKey, m_BrPlanformStepIndex, m_BrPlanformStepValue, string.Join(",", value)), this);
			int num = (int)value[m_BrPlanformStepIndex] | m_BrPlanformStepValue;
			value[m_BrPlanformStepIndex] = num;
			m_BrPlanformMaterial.SetFloatArray(BRPlanformUtils.m_BrPlanformPropertyID, value);
			Debug.Log(string.Format("SetInvisibleAreaInBrPlanform after. key: {0}, index: {1}, value: {2}, cutoffArea: {3}", m_BrPlanformKey, m_BrPlanformStepIndex, m_BrPlanformStepValue, string.Join(",", value)), this);
		}
	}

	private void SetVisibleAreaInBrPlanform()
	{
		if (IsValidBrPlanformKey() && ProxyManager.planformInvisibleAreas.TryGetValue(m_BrPlanformMatInstanceId, out var value))
		{
			Debug.Log(string.Format("SetVisibleAreaInBrPlanform before. key: {0}, index: {1}, value: {2}, cutoffArea: {3}", m_BrPlanformKey, m_BrPlanformStepIndex, m_BrPlanformStepValue, string.Join(",", value)), this);
			int num = (int)value[m_BrPlanformStepIndex] & ~m_BrPlanformStepValue;
			value[m_BrPlanformStepIndex] = num;
			m_BrPlanformMaterial.SetFloatArray(BRPlanformUtils.m_BrPlanformPropertyID, value);
			Debug.Log(string.Format("SetVisibleAreaInBrPlanform after. key: {0}, index: {1}, value: {2}, cutoffArea: {3}", m_BrPlanformKey, m_BrPlanformStepIndex, m_BrPlanformStepValue, string.Join(",", value)), this);
		}
	}

	private bool IsValidBrPlanformKey()
	{
		int num;
		if (m_BrPlanformStepIndex >= 0)
		{
			num = ((m_BrPlanformStepIndex < 8) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0049;
			}
		}
		else
		{
			num = 0;
		}
		Debug.LogError($"BrPlanformKey is invalid. key: {m_BrPlanformKey}, index: {m_BrPlanformStepIndex}, value: {m_BrPlanformStepValue}", this);
		goto IL_0049;
		IL_0049:
		return (byte)num != 0;
	}

	private void OnDestroy()
	{
		ProxyManager.UnregisterProxy(this);
		if (m_BrPlanformKey >= 0 && m_BrPlanformMaterial != null)
		{
			SetVisibleAreaInBrPlanform();
		}
		ManifestPool.DispatchRenderingVisible(m_ProxyKey, isVisible: true);
	}

	public void Init(int proxyKey, int brPlanformKey = int.MinValue, Material brPlanformMaterial = null)
	{
		m_lastproxyVisible = -1;
		m_ProxyKey = proxyKey;
		m_BrPlanformKey = brPlanformKey;
		m_BrPlanformMaterial = brPlanformMaterial;
	}

	public void CalculateVisibleDistance(float[] screenPercent)
	{
		float num = 0f;
		num = Mathf.Abs(bounds.size.x);
		num = Mathf.Max(num, Mathf.Abs(bounds.size.y));
		num = Mathf.Max(num, Mathf.Abs(bounds.size.z));
		sqrVisibleDistance = new float[screenPercent.Length];
		float num2 = 1f;
		float num3 = num / screenPercent[0] * (num / screenPercent[0]);
		if (num3 < 500f)
		{
			num2 = 500f / num3;
		}
		for (int i = 0; i < screenPercent.Length; i++)
		{
			sqrVisibleDistance[i] = num2 * (num / screenPercent[i]) * (num / screenPercent[i]);
		}
	}

	public void SetVisibility(int visiableIndex)
	{
		bool isVisible = visiableIndex == -1;
		if (m_lastproxyVisible != visiableIndex)
		{
			if (visiableIndex == -1)
			{
				if (ProxyManager.UseShadowProxy)
				{
					proxyRenderer[m_lastproxyVisible].SetShadowCastingMode(ShadowCastingMode.ShadowsOnly);
				}
				else
				{
					proxyRenderer[m_lastproxyVisible].SetForceRenderingOff(value: true, ProxyManager.EnableBRSceneMode);
				}
			}
			else if (m_lastproxyVisible == -1)
			{
				if (ProxyManager.UseShadowProxy)
				{
					proxyRenderer[visiableIndex].SetShadowCastingMode(ShadowCastingMode.On);
				}
				else
				{
					proxyRenderer[visiableIndex].SetForceRenderingOff(value: false, ProxyManager.EnableBRSceneMode);
				}
			}
			else if (ProxyManager.UseShadowProxy)
			{
				proxyRenderer[m_lastproxyVisible].SetShadowCastingMode(ShadowCastingMode.ShadowsOnly);
				proxyRenderer[visiableIndex].SetShadowCastingMode(ShadowCastingMode.On);
			}
			else
			{
				proxyRenderer[m_lastproxyVisible].SetForceRenderingOff(value: true, ProxyManager.EnableBRSceneMode);
				proxyRenderer[visiableIndex].SetForceRenderingOff(value: false, ProxyManager.EnableBRSceneMode);
			}
			ManifestPool.DispatchRenderingVisible(m_ProxyKey, isVisible);
			m_lastproxyVisible = visiableIndex;
		}
		else if (m_Cliped && m_lastproxyVisible == -1)
		{
			m_Cliped = false;
			ManifestPool.DispatchRenderingVisible(m_ProxyKey, isVisible: true);
		}
	}

	public void ResetProxyRenderer()
	{
		if (proxyRenderer != null)
		{
			Renderer[] array = proxyRenderer;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetForceRenderingOff(value: true, ProxyManager.EnableBRSceneMode);
			}
			m_lastproxyVisible = -1;
			m_Cliped = true;
			ManifestPool.DispatchRenderingVisible(m_ProxyKey, isVisible: true);
		}
	}

	public void SetAllInVisibility()
	{
		if (m_lastproxyVisible != -1)
		{
			if (ProxyManager.UseShadowProxy)
			{
				proxyRenderer[m_lastproxyVisible].SetShadowCastingMode(ShadowCastingMode.ShadowsOnly);
			}
			else
			{
				proxyRenderer[m_lastproxyVisible].SetForceRenderingOff(value: true, ProxyManager.EnableBRSceneMode);
			}
			m_lastproxyVisible = -1;
		}
		m_Cliped = true;
		ManifestPool.DispatchRenderingVisible(m_ProxyKey, isVisible: false);
	}

	private static float CalculatePerspectiveDistance(Vector3 objectPos, Vector3 cameraPos, float screenRelativeMetric)
	{
		return (objectPos - cameraPos).sqrMagnitude * screenRelativeMetric * screenRelativeMetric;
	}

	public void UpdateVisibility(Vector3 cameraPos, float screenRelativeMetric, float quality)
	{
		float num = CalculatePerspectiveDistance(bounds.center, cameraPos, screenRelativeMetric);
		bool flag = true;
		float num2 = (1f - quality) * sqrVisibleDistance[0];
		float num3 = 0f;
		for (int i = 0; i < sqrVisibleDistance.Length; i++)
		{
			num3 = ((i >= sqrVisibleDistance.Length - 1) ? 0f : num2);
			if (num < sqrVisibleDistance[i] - num3)
			{
				SetVisibility(i - 1);
				flag = false;
				break;
			}
		}
		if (flag)
		{
			SetAllInVisibility();
		}
	}
}
