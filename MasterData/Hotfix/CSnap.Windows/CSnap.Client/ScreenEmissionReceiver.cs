using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace CSnap.Client;

public class ScreenEmissionReceiver : MonoBehaviour
{
	public MeshRenderer m_VideoMeshRender;

	[SerializeField]
	private RenderTexture m_RenderTexture;

	public MeshRenderer[] m_OtherRenderers;

	public float CylinderRadius;

	public Vector2 CylinderBottomCenter;

	public float CylinderHeightMin;

	public float CylinderHeightMax;

	public float RadiansStart;

	public float RadiansEnd;

	public List<Light> m_Lights;

	private AsyncGPUReadbackRequest[] m_Requests;

	private int m_BaseMapID = Shader.PropertyToID("_BaseMap");

	private int m_BakedEmissionMapID = Shader.PropertyToID("_BakedEmissionMap");

	private Texture2D m_CachedTexture;

	public Texture2D m_TimeOutFallBackTexture;

	public Material m_DisplayMaterial;

	public float m_TimeOutDuration = 3f;

	public double m_LatePlayingTime;

	[Range(0f, 1f)]
	public float m_MinLightColorLumin = 0.7f;

	[Range(0f, 1f)]
	public float m_MaxLightColorSaturate = 0.8f;

	private bool isActive;

	private bool m_ForceRefresh;

	private bool m_NeedCheckFallBack = true;

	private bool m_FallBackState;

	public Vector4 GetReceiverCenterPosition()
	{
		Vector3 position = transform.position;
		return new Vector4(position.x, position.y, position.z, 1f);
	}

	public Vector4 GetReceiverForward()
	{
		Vector3 forward = transform.forward;
		return new Vector4(forward.x, forward.y, forward.z, 1f);
	}

	public void SetRenderTexture(RenderTexture renderTexture)
	{
		m_RenderTexture = renderTexture;
	}

	public RenderTexture GetVideoTexture()
	{
		if (m_RenderTexture != null)
		{
			return m_RenderTexture;
		}
		return null;
	}

	private void Awake()
	{
		m_CachedTexture = new Texture2D(1, 1, GraphicsFormat.R8G8B8A8_SRGB, TextureCreationFlags.None);
		m_CachedTexture.name = "ScreenEmissionReceiver";
		m_LatePlayingTime = 0.0;
		m_Requests = new AsyncGPUReadbackRequest[m_Lights.Count];
	}

	private void OnEnable()
	{
		Signals.Get<SceneBackLightAutoChange>().AddListener(OnSwitchLightControl);
	}

	private void OnDisable()
	{
		Signals.Get<SceneBackLightAutoChange>().RemoveListener(OnSwitchLightControl);
		m_DisplayMaterial = null;
	}

	private void OnSwitchLightControl(bool isOn)
	{
		isActive = isOn;
	}

	private void Update()
	{
		if (!isActive)
		{
			return;
		}
		RenderTexture videoTexture = GetVideoTexture();
		if (videoTexture == null || m_Lights == null || m_Lights.Count == 0)
		{
			return;
		}
		float f = 0.5f * (RadiansStart + RadiansEnd);
		float num = 0.5f * (RadiansStart - RadiansEnd);
		float x = Mathf.Cos(f);
		float y = Mathf.Sin(f);
		Vector2 vector5 = default;
		for (int i = 0; i < m_Lights.Count; i++)
		{
			Light light = m_Lights.get_Item(i);
			if (light == null)
			{
				continue;
			}
			Vector3 position = light.transform.position;
			Vector2 vector = new Vector2(CylinderBottomCenter.x, CylinderBottomCenter.y);
			Vector2 rhs = new Vector2(x, y);
			float num2 = CylinderRadius * CylinderRadius;
			float cylinderHeightMin = CylinderHeightMin;
			float cylinderHeightMax = CylinderHeightMax;
			float num3 = num;
			float num4 = transform.position.x - vector.x;
			float num5 = transform.position.z - vector.y;
			Mathf.Cos(num3);
			Vector3 vector2 = ((light.type == LightType.Directional) ? (-light.transform.forward) : Vector3.Normalize(position - transform.position));
			if (light.type == LightType.Directional && i == 1)
			{
				vector2 = Quaternion.Euler(25.7f, 230.89996f, 0.040993743f) * Vector3.back;
			}
			Vector2 vector3 = new Vector2(vector2.x, vector2.z);
			float num6 = vector3.x * vector3.x + vector3.y * vector3.y;
			float num7 = 2f * (vector3.x * num4 + vector3.y * num5);
			float num8 = num4 * num4 + num5 * num5 - num2;
			float num9 = num7 * num7 - 4f * num6 * num8;
			if (!(num9 > 0f))
			{
				continue;
			}
			num9 = Mathf.Sqrt(num9);
			float num10 = (0f - num7 + num9) / num6 * 0.5f;
			float num11 = ((num10 > 0f) ? num10 : ((0f - num7 - num9) / num6 * 0.5f));
			if (!(num11 > 0f))
			{
				continue;
			}
			Vector2 vector4 = new Vector2(transform.position.x + num11 * vector2.x - vector.x, transform.position.z + num11 * vector2.z - vector.y);
			float num12 = ((light.type == LightType.Directional) ? (transform.position.y + num11 * vector2.y * 1.5f) : position.y);
			vector4 = vector4.normalized;
			float num13 = Vector2.Dot(vector4, rhs);
			if (!(num13 > 0f))
			{
				continue;
			}
			vector5.x = 0.5f + 0.5f * Mathf.Sign(vector4.y * rhs.x - vector4.x * rhs.y) * Mathf.Acos(num13) / num3;
			vector5.y = num12 / (cylinderHeightMax - cylinderHeightMin);
			vector5.x = ((vector5.x > 0.9f) ? 0.9f : vector5.x);
			vector5.x = ((vector5.x < 0.1f) ? 0.1f : vector5.x);
			vector5.y = ((vector5.y > 0.75f) ? 0.75f : vector5.y);
			vector5.y = ((vector5.y < 0.25f) ? 0.25f : vector5.y);
			Color color = light.color;
			if ((object)videoTexture == null)
			{
				color = Color.white;
			}
			else
			{
				if (m_ForceRefresh)
				{
					m_Requests[i] = AsyncGPUReadback.Request(videoTexture, 0, Mathf.FloorToInt(vector5.x * (float)videoTexture.width), 1, Mathf.FloorToInt(vector5.y * (float)videoTexture.height), 1, 0, 1, GraphicsFormat.R8G8B8A8_SRGB);
					m_ForceRefresh = false;
				}
				if (m_Requests[i].done)
				{
					if (!m_Requests[i].hasError)
					{
						color = m_Requests[i].GetData<Color32>().First();
						Color.RGBToHSV(color, out var H, out var S, out var V);
						if (V < m_MinLightColorLumin)
						{
							V = m_MinLightColorLumin;
						}
						if (S > m_MaxLightColorSaturate)
						{
							S = m_MaxLightColorSaturate;
						}
						color = Color.HSVToRGB(H, S, V, hdr: false);
					}
					if (videoTexture != null && videoTexture.width != 0 && videoTexture.height != 0)
					{
						m_Requests[i] = AsyncGPUReadback.Request(videoTexture, 0, Mathf.FloorToInt(vector5.x * (float)videoTexture.width), 1, Mathf.FloorToInt(vector5.y * (float)videoTexture.height), 1, 0, 1, GraphicsFormat.R8G8B8A8_SRGB);
					}
				}
			}
			if (IsValidColor(color))
			{
				light.color = color;
			}
			else
			{
				light.color = Color.black;
			}
		}
	}

	public void RefreshRequest()
	{
		m_ForceRefresh = true;
	}

	private bool IsValidColor(Color color)
	{
		if (float.IsNaN(color.r) || float.IsInfinity(color.r) || float.IsNaN(color.g) || float.IsInfinity(color.g) || float.IsNaN(color.b) || float.IsInfinity(color.b) || float.IsNaN(color.a) || float.IsInfinity(color.a))
		{
			return false;
		}
		if (color.r < 0f || color.g < 0f || color.b < 0f || color.a < 0f)
		{
			return false;
		}
		return true;
	}

	public Color GetColorAtUVOptimized(RenderTexture targetRenderTexture, Vector2 uv)
	{
		int num = Mathf.FloorToInt(uv.x * (float)(targetRenderTexture.width - 1));
		int num2 = Mathf.FloorToInt(uv.y * (float)(targetRenderTexture.height - 1));
		targetRenderTexture.GetNativeTexturePtr();
		RenderTexture.active = targetRenderTexture;
		m_CachedTexture.ReadPixels(new Rect(num, num2, 1f, 1f), 0, 0, recalculateMipMaps: false);
		m_CachedTexture.Apply();
		RenderTexture.active = null;
		return m_CachedTexture.GetPixel(0, 0);
	}

	public Color GetColorAtUVOptimized(Texture2D targetRenderTexture, Vector2 uv)
	{
		int x = Mathf.FloorToInt(uv.x * (float)targetRenderTexture.width);
		int y = Mathf.FloorToInt(uv.y * (float)targetRenderTexture.width);
		return targetRenderTexture.GetPixel(x, y);
	}

	private void OnDrawGizmosSelected()
	{
		Vector3 vector = new Vector3(CylinderBottomCenter.x, CylinderHeightMin, CylinderBottomCenter.y);
		float num = (RadiansEnd - RadiansStart) * 0.01f;
		int num2 = 0;
		while (num2 < 100)
		{
			Vector3 start = vector + CylinderRadius * new Vector3(Mathf.Cos(RadiansStart + (float)num2 * num), 0f, Mathf.Sin(RadiansStart + (float)num2++ * num));
			Vector3 end = vector + CylinderRadius * new Vector3(Mathf.Cos(RadiansStart + (float)num2 * num), 0f, Mathf.Sin(RadiansStart + (float)num2 * num));
			Debug.DrawLine(start, end, Color.yellow);
		}
	}
}
