using Lens.Framework.Managers;
using UnityEngine;

[ExecuteInEditMode]
public class SunyaVolume : MonoBehaviour
{
	public float maxRange = 200f;

	[Range(0f, 1f)]
	public float range;

	public Renderer sunyalod0;

	public Renderer sunyalod1;

	public Renderer sunyalod2;

	public GameObject effectRoot;

	public Transform[] effects;

	private MaterialPropertyBlock props;

	[Header("Sunya Fog")]
	public bool UseSunyaFog;

	public Camera mainCamera;

	public Renderer objectRenderer;

	public float fogSize = 2.3f;

	public float minDistance;

	public float maxDistance = 100f;

	public float updateInterval = 0.1f;

	public Renderer mobileFogRenderer;

	public float mobileFogSize = 2.065f;

	public bool showDebugLines = true;

	public bool lastUpdate;

	private float lastUpdateTime;

	private MaterialPropertyBlock props_fog;

	private MaterialPropertyBlock props_fog_mobile;

	private Vector4 mobileFogMatColorRGB;

	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			if (!sunyalod0)
			{
				Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer in componentsInChildren)
				{
					if (renderer.sharedMaterial.shader.name.Contains("Sunya"))
					{
						sunyalod0 = renderer;
					}
				}
			}
			if (!sunyalod1)
			{
				Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer2 in componentsInChildren)
				{
					if (renderer2.sharedMaterial.shader.name.Contains("Sunya_lod1"))
					{
						sunyalod1 = renderer2;
					}
				}
			}
			if (!sunyalod2)
			{
				Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer3 in componentsInChildren)
				{
					if (renderer3.sharedMaterial.shader.name.Contains("Sunya_lod2"))
					{
						sunyalod2 = renderer3;
					}
				}
			}
			if (!effectRoot)
			{
				effectRoot = base.transform.Find("[Effects]")?.gameObject;
			}
			effects = effectRoot.transform.GetComponentsInChildren<Transform>();
		}
		if (UseSunyaFog)
		{
			if (objectRenderer == null)
			{
				Debug.LogError("Renderer component not found on this GameObject!");
				return;
			}
			if (mainCamera == null)
			{
				mainCamera = Camera.main;
			}
			lastUpdateTime = Time.time;
			props_fog = new MaterialPropertyBlock();
			if (mobileFogRenderer == null)
			{
				Transform transform = base.transform.Find("sunya_fog_Mobile");
				if ((bool)transform)
				{
					mobileFogRenderer = transform.GetComponent<Renderer>();
				}
				else
				{
					Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
					foreach (Renderer renderer4 in componentsInChildren)
					{
						if (!(renderer4 == null) && !(renderer4.sharedMaterial == null) && !(renderer4.sharedMaterial.shader == null) && renderer4.sharedMaterial.shader.name.Contains("SunyaSimpleFog"))
						{
							mobileFogRenderer = renderer4;
							break;
						}
					}
				}
			}
			props_fog_mobile = new MaterialPropertyBlock();
			if (mobileFogRenderer != null)
			{
				mobileFogMatColorRGB = mobileFogRenderer.sharedMaterial.color;
			}
		}
		props = new MaterialPropertyBlock();
		if (!Application.isPlaying)
		{
			return;
		}
		if (effects != null)
		{
			Transform[] array = effects;
			foreach (Transform transform2 in array)
			{
				if (transform2 != null)
				{
					SetLayer(transform2.gameObject, show: true);
				}
			}
		}
		if (AppConfigManager.IsMobilePlatform && mobileFogRenderer != null)
		{
			ForceSetLODLevel(2);
		}
		else
		{
			ForceSetLODLevel(0);
		}
	}

	private void OnDisable()
	{
		if ((bool)sunyalod0)
		{
			props.Clear();
			sunyalod0.AZSetPropertyBlock("SunyaVolume", props);
		}
		if ((bool)sunyalod1)
		{
			props.Clear();
			sunyalod1.AZSetPropertyBlock("SunyaVolume", props);
		}
		if ((bool)sunyalod2)
		{
			props.Clear();
			sunyalod2.AZSetPropertyBlock("SunyaVolume", props);
		}
		Transform[] array = effects;
		foreach (Transform transform in array)
		{
			SetLayer(transform.gameObject, show: false);
		}
	}

	private void SetLayer(GameObject go, bool show)
	{
		go.layer = (show ? LayerMask.NameToLayer("Fx") : LayerMask.NameToLayer("Hidden"));
	}

	private void Update()
	{
		if ((bool)sunyalod0)
		{
			sunyalod0.AZGetPropertyBlock("SunyaVolume", props);
			props.SetFloat("_MaxRange", maxRange);
			props.SetFloat("_Range", range);
			sunyalod0.AZSetPropertyBlock("SunyaVolume", props);
			sunyalod0.gameObject.transform.localScale = new Vector3(maxRange, maxRange, maxRange) * 2.5f;
		}
		if ((bool)sunyalod1)
		{
			props.SetFloat("_MaxRange", maxRange);
			props.SetFloat("_Range", range);
			sunyalod1.AZSetPropertyBlock("SunyaVolume", props);
			sunyalod1.gameObject.transform.localScale = new Vector3(maxRange, maxRange, maxRange) * 2.5f;
		}
		if ((bool)sunyalod2)
		{
			props.SetFloat("_MaxRange", maxRange);
			props.SetFloat("_Range", range);
			sunyalod2.AZSetPropertyBlock("SunyaVolume", props);
			sunyalod2.gameObject.transform.localScale = new Vector3(maxRange, maxRange, maxRange) * 2.5f;
		}
		if (!objectRenderer || !UseSunyaFog)
		{
			return;
		}
		if (lastUpdate)
		{
			if (Time.time - lastUpdateTime >= updateInterval)
			{
				UpdateMaterialParameters();
				lastUpdateTime = Time.time;
			}
		}
		else
		{
			UpdateMaterialParameters();
		}
		if (showDebugLines)
		{
			DrawDebugLines();
		}
	}

	private void UpdateMaterialParameters()
	{
		float value = CalculateDistanceToEdge();
		float num = Mathf.Clamp01(Mathf.InverseLerp(maxDistance, minDistance, value));
		objectRenderer.AZGetPropertyBlock("SunyaVolume", props_fog);
		props_fog.SetFloat("_FogSize", num * range);
		objectRenderer.AZSetPropertyBlock("SunyaVolume", props_fog);
		objectRenderer.gameObject.transform.localScale = new Vector3(maxRange * range, maxRange, maxRange * range) * fogSize;
		if (mobileFogRenderer != null)
		{
			mobileFogRenderer.AZGetPropertyBlock("SunyaVolume", props_fog_mobile);
			mobileFogMatColorRGB.w = range;
			props_fog_mobile.SetVector("_Color", mobileFogMatColorRGB);
			mobileFogRenderer.AZSetPropertyBlock("SunyaVolume", props_fog_mobile);
			mobileFogRenderer.gameObject.transform.localScale = new Vector3(maxRange * range, maxRange, maxRange * range) * mobileFogSize;
		}
	}

	private float CalculateDistanceToEdge()
	{
		Vector3 position = transform.position;
		float num = Vector3.Distance(mainCamera.transform.position, position);
		return Mathf.Max(0f, num - maxRange);
	}

	private void DrawDebugLines()
	{
		Vector3 position = transform.position;
		Vector3 position2 = mainCamera.transform.position;
		Vector3 end = position + (position2 - position).normalized * maxRange;
		Debug.DrawLine(position2, end, Color.green);
		Debug.DrawLine(position, end, Color.red);
	}

	public void ForceSetLODLevel(int level)
	{
		EnableRenderer(sunyalod0, level == 0);
		EnableRenderer(sunyalod1, level == 1);
		EnableRenderer(sunyalod2, level == 2);
		EnableRenderer(objectRenderer, level != 2);
		EnableRenderer(mobileFogRenderer, level == 2);
	}

	private void EnableRenderer(Renderer renderer, bool isOn)
	{
		if ((bool)renderer)
		{
			renderer.enabled = isOn;
			renderer.gameObject.SetActive(isOn);
		}
	}
}
