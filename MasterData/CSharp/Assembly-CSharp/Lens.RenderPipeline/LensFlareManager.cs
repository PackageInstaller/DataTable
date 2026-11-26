using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class LensFlareManager : MonoBehaviour
{
	private Light mainLight;

	public bool useMainLightPos = true;

	public Vector3 lightPosRotation = new Vector3(0f, 0f, 0f);

	public float radius = 1f;

	[Range(0f, 12f)]
	public int lensFlareCount = 1;

	public float lensFlareInterval = 1f;

	[Range(0f, 1f)]
	public float minSize = 0.5f;

	[HideInInspector]
	public bool coveredByTransparent;

	[SerializeField]
	public List<LensFlareSetting> lensFlares;

	private Camera cam;

	private string featureName = "AlphaOnlyRenderFeature";

	private ScriptableRendererFeature feature;

	private Vector3 lightPos = Vector3.zero;

	private Vector3 lightScreenPos = Vector3.zero;

	private Vector3 lightWorldPos = Vector3.zero;

	private Mesh mesh;

	private bool updateLightPos = true;

	private bool lastUseLightPos = true;

	private Vector3 lastLightPosRot = new Vector3(0f, 0f, 0f);

	private Light lastMainLight;

	private Vector3 lastMainLightDir = new Vector3(0f, 0f, 0f);

	private void GetMainDirectionalLight()
	{
		mainLight = RenderSettings.sun;
	}

	private bool UpdateLightPos()
	{
		if (useMainLightPos != lastUseLightPos)
		{
			lastUseLightPos = useMainLightPos;
			return true;
		}
		if (mainLight != lastMainLight)
		{
			lastMainLight = mainLight;
			return true;
		}
		if (mainLight.transform.forward != lastMainLightDir)
		{
			lastMainLightDir = mainLight.transform.forward;
			return true;
		}
		if (!useMainLightPos && lightPosRotation != lastLightPosRot)
		{
			lastLightPosRot = lightPosRotation;
			return true;
		}
		return false;
	}

	private void OnEnable()
	{
		if (mainLight == null)
		{
			GetMainDirectionalLight();
		}
		if (lensFlares == null)
		{
			lensFlares = new List<LensFlareSetting>();
			InitLensFlare(lensFlareCount);
		}
		cam = Camera.main;
		if (!(cam == null))
		{
			mesh = AssetManager.Instance.NewMesh("LensFlartManager");
		}
	}

	private void SetCoverState()
	{
		foreach (LensFlareSetting lensFlare in lensFlares)
		{
			if (useMainLightPos)
			{
				lensFlare.mat.EnableKeyword("_CLOUD_COVER");
			}
			else
			{
				lensFlare.mat.DisableKeyword("_CLOUD_COVER");
			}
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		if (lensFlares != null)
		{
			lensFlares.Clear();
		}
	}

	private void InitLensFlare(int c)
	{
		if (lensFlares.Count < c)
		{
			for (int i = lensFlares.Count; i < c; i++)
			{
				lensFlares.Add(new LensFlareSetting());
			}
			return;
		}
		for (int num = lensFlares.Count; num > c; num--)
		{
			lensFlares.Remove(lensFlares.get_Item(num - 1));
		}
	}

	private List<Vector4> GetScreenPosAndRadius()
	{
		List<Vector4> list = new List<Vector4>();
		Vector4 item = new Vector4(lightScreenPos.x / (float)cam.pixelWidth, lightScreenPos.y / (float)cam.pixelHeight, lightPos.y, radius);
		foreach (LensFlareSetting lensFlare in lensFlares)
		{
			_ = lensFlare;
			list.Add(item);
			list.Add(item);
			list.Add(item);
			list.Add(item);
		}
		return list;
	}

	private void CreateMesh()
	{
		Vector3 position = new Vector3((int)((float)cam.pixelWidth * 0.5f), (int)((float)cam.pixelHeight * 0.5f), 1f);
		position = cam.ScreenToWorldPoint(position);
		Vector3 up = cam.transform.up;
		Vector3 right = cam.transform.right;
		Vector3 vector = lightWorldPos - position;
		mesh.subMeshCount = lensFlares.Count;
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Color> list3 = new List<Color>();
		List<Vector4> list4 = new List<Vector4>();
		list.Clear();
		list2.Clear();
		list3.Clear();
		list4.Clear();
		for (int i = 0; i < lensFlares.Count; i++)
		{
			Vector3 vector2 = lightWorldPos - lensFlares.get_Item(i).positionOffset * lensFlareInterval * vector;
			Vector4 item = new Vector4(vector2.x, vector2.y, vector2.z, minSize);
			list4.Add(item);
			list4.Add(item);
			list4.Add(item);
			list4.Add(item);
			Vector3 vector3 = up * lensFlares.get_Item(i).size.x;
			Vector3 vector4 = right * lensFlares.get_Item(i).size.y;
			list.Add(-vector3 - vector4 + vector2);
			list.Add(-vector3 + vector4 + vector2);
			list.Add(vector3 - vector4 + vector2);
			list.Add(vector3 + vector4 + vector2);
			list2.Add(new Vector2(0f, 0f));
			list2.Add(new Vector2(1f, 0f));
			list2.Add(new Vector2(0f, 1f));
			list2.Add(new Vector2(1f, 1f));
			Color item2 = (lensFlares.get_Item(i).colorInfluenceByLight ? (lensFlares.get_Item(i).color * mainLight.color * mainLight.intensity) : lensFlares.get_Item(i).color);
			list3.Add(item2);
			list3.Add(item2);
			list3.Add(item2);
			list3.Add(item2);
		}
		mesh.SetVertices(list);
		mesh.SetUVs(0, list2);
		mesh.SetColors(list3);
		mesh.SetUVs(1, GetScreenPosAndRadius());
		mesh.SetUVs(2, list4);
		for (int j = 0; j < lensFlares.Count; j++)
		{
			int[] triangles = new int[6]
			{
				j * 4 + 2,
				j * 4 + 1,
				j * 4,
				j * 4 + 2,
				j * 4 + 3,
				j * 4 + 1
			};
			mesh.SetTriangles(triangles, j);
		}
		mesh.bounds = new Bounds(position, new Vector3(cam.pixelWidth / 2, cam.pixelHeight / 2, 100f));
		for (int k = 0; k < lensFlares.Count; k++)
		{
			if (lensFlares.get_Item(k).mat != null)
			{
				Graphics.DrawMesh(mesh, Matrix4x4.identity, lensFlares.get_Item(k).mat, 0, null, k);
			}
		}
	}

	private void GetPositionsOfDirectionalLight(Light light)
	{
		if (useMainLightPos)
		{
			lightPos = Shader.GetGlobalVector("_G_SunDir") * 100000f;
			lightPos += cam.transform.position;
		}
		else
		{
			Quaternion quaternion = Quaternion.Euler(0f, 0f, lightPosRotation.z) * Quaternion.Euler(lightPosRotation.x, 0f, 0f) * Quaternion.Euler(0f, lightPosRotation.y, 0f);
			lightPos = -(quaternion * light.transform.forward) * 100000f + cam.transform.position;
		}
		lightScreenPos = cam.WorldToScreenPoint(lightPos);
		lightScreenPos = new Vector3(lightScreenPos.x, lightScreenPos.y, 1f);
		lightWorldPos = cam.ScreenToWorldPoint(lightScreenPos);
	}

	private bool CheckIn()
	{
		Vector3 position = cam.transform.position;
		if (lightScreenPos.x < cam.pixelRect.xMin - radius * 0.141f * (float)cam.pixelWidth || lightScreenPos.x > cam.pixelRect.xMax + radius * 0.141f * (float)cam.pixelWidth || lightScreenPos.y < cam.pixelRect.yMin - radius * 0.141f * (float)cam.pixelHeight || lightScreenPos.y > cam.pixelRect.yMax + radius * 0.141f * (float)cam.pixelHeight || Vector3.Dot(lightPos - position, cam.transform.forward) < 0.15f)
		{
			return false;
		}
		return true;
	}

	private void LateUpdate()
	{
		if (lensFlares.Count != lensFlareCount)
		{
			InitLensFlare(lensFlareCount);
		}
		if (mainLight != lastMainLight)
		{
			GetMainDirectionalLight();
		}
		if (mainLight == null)
		{
			return;
		}
		cam = Camera.main;
		if (!(cam == null))
		{
			GetPositionsOfDirectionalLight(mainLight);
			if (CheckIn())
			{
				CreateMesh();
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
		Gizmos.DrawSphere(lightPos, 100f);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(lightPos, 100f);
	}
}
