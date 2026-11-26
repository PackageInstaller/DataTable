using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene.Runtime;
using UnityEngine;
using UnityEngine.Rendering.Azur;

public class SimpleOutline : MonoBehaviour
{
	private static class ShaderConstants
	{
		public static readonly int _Width = Shader.PropertyToID("_Width");

		public static readonly int _Color = Shader.PropertyToID("_Color");

		public static readonly int _ZPush = Shader.PropertyToID("_ZPush");

		public static readonly int _HANG_VERTEX_ANIMATION = Shader.PropertyToID("_HANG_VERTEX_ANIMATION");

		public static readonly int _AnimationRoot = Shader.PropertyToID("_AnimationRoot");

		public static readonly int _HangLocalWindDir = Shader.PropertyToID("_HangLocalWindDir");

		public static readonly int _HangLocalStrength = Shader.PropertyToID("_HangLocalStrength");

		public static readonly int _HangLocalFrequency = Shader.PropertyToID("_HangLocalFrequency");
	}

	[SerializeField]
	private bool isInitialized;

	private bool? last_Enable;

	public bool Enable = true;

	public bool InnerOutline;

	[SerializeField]
	[ColorUsage(true, true)]
	private Color color = Color.red;

	[SerializeField]
	[Range(0f, 1f)]
	private float width = 0.1f;

	private Material _outlineMaterial;

	private List<Material> extraMaterials = new List<Material>();

	[SerializeField]
	private List<GameObject> copiedMeshList = new List<GameObject>();

	public bool IsInitialized => isInitialized;

	public Color Color
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
		}
	}

	public float Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	private Material outlineMaterial
	{
		get
		{
			if (!_outlineMaterial)
			{
				AzurRendererData azurRendererData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
				Shader shader = ((!(azurRendererData != null) || !(azurRendererData.shaders.effectoutline != null)) ? Shader.Find("Lens Render Pipeline/Effect/Outline") : azurRendererData.shaders.effectoutline);
				if (shader != null)
				{
					_outlineMaterial = new Material(shader);
					_outlineMaterial.hideFlags = HideFlags.HideAndDontSave;
				}
			}
			return _outlineMaterial;
		}
	}

	public List<GameObject> CopiedMeshList => copiedMeshList;

	public void Initialize()
	{
		Release();
		outlineMaterial.GetColor(ShaderConstants._Color);
		LODGroup[] componentsInChildren = GetComponentsInChildren<LODGroup>(includeInactive: true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			InitializeLodGroupOutline(componentsInChildren);
		}
		else
		{
			InitializeBrgOutline();
		}
		UpdateMaterialProp();
		Enable = true;
		isInitialized = true;
	}

	private void InitializeLodGroupOutline(LODGroup[] lodGroups)
	{
		foreach (LODGroup lODGroup in lodGroups)
		{
			if (lODGroup.lodCount <= 0)
			{
				continue;
			}
			LOD lOD = lODGroup.GetLODs()[0];
			if (lOD.renderers == null)
			{
				continue;
			}
			Renderer[] renderers = lOD.renderers;
			foreach (Renderer renderer in renderers)
			{
				if ((object)renderer == null)
				{
					continue;
				}
				GameObject gameObject = Object.Instantiate(renderer.gameObject, renderer.transform, worldPositionStays: true);
				copiedMeshList.Add(gameObject);
				gameObject.name = gameObject.name.Replace("(Clone)", "(Outline)");
				Transform transform = gameObject.transform;
				Vector3 localPosition = (gameObject.transform.localEulerAngles = Vector3.zero);
				transform.localPosition = localPosition;
				gameObject.transform.localScale = Vector3.one;
				Renderer component = gameObject.GetComponent<Renderer>();
				component.enabled = true;
				Material[] array = new Material[component.sharedMaterials.Length];
				for (int k = 0; k < array.Length; k++)
				{
					if (!(component.sharedMaterials[k] == null) && !component.sharedMaterials[k].name.Contains("_fx") && !component.sharedMaterials[k].shader.name.Contains("Plant") && component.sharedMaterials[k].renderQueue < 2950)
					{
						array[k] = outlineMaterial;
					}
				}
				component.sharedMaterials = array;
				HangVertexAnimationTag componentInParent = gameObject.GetComponentInParent<HangVertexAnimationTag>();
				if ((bool)componentInParent)
				{
					outlineMaterial.EnableKeyword("_HANG_VERTEX_ANIMATION");
					componentInParent.renderers.Add(component);
					componentInParent.Init();
				}
			}
		}
	}

	private void InitializeBrgOutline()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if ((object)renderer == null)
			{
				continue;
			}
			GameObject gameObject = Object.Instantiate(renderer.gameObject, renderer.transform.parent, worldPositionStays: true);
			copiedMeshList.Add(gameObject);
			gameObject.name = gameObject.name.Replace("(Clone)", "(Outline)");
			Transform transform = gameObject.transform;
			Vector3 localPosition = (gameObject.transform.localEulerAngles = Vector3.zero);
			transform.localPosition = localPosition;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(value: true);
			Renderer component = gameObject.GetComponent<Renderer>();
			component.enabled = true;
			Material[] array = new Material[component.sharedMaterials.Length];
			for (int j = 0; j < array.Length; j++)
			{
				if (!(component.sharedMaterials[j] == null) && !component.sharedMaterials[j].name.Contains("_fx") && !component.sharedMaterials[j].shader.name.Contains("Plant") && component.sharedMaterials[j].renderQueue < 2950)
				{
					array[j] = outlineMaterial;
				}
			}
			component.sharedMaterials = array;
			HangVertexAnimationTag componentInParent = gameObject.GetComponentInParent<HangVertexAnimationTag>();
			if ((bool)componentInParent)
			{
				outlineMaterial.EnableKeyword("_HANG_VERTEX_ANIMATION");
				componentInParent.renderers.Add(component);
				componentInParent.Init();
			}
		}
	}

	public void Release()
	{
		HangVertexAnimationTag[] componentsInChildren = GetComponentsInChildren<HangVertexAnimationTag>();
		foreach (HangVertexAnimationTag hangVertexAnimationTag in componentsInChildren)
		{
			foreach (GameObject copiedMesh in copiedMeshList)
			{
				Renderer component = copiedMesh.GetComponent<Renderer>();
				if (hangVertexAnimationTag.renderers.Contains(component))
				{
					hangVertexAnimationTag.RemoveRenderer(component);
					hangVertexAnimationTag.renderers.Remove(component);
				}
			}
		}
		foreach (GameObject copiedMesh2 in copiedMeshList)
		{
			if ((bool)copiedMesh2)
			{
				Object.DestroyImmediate(copiedMesh2);
			}
		}
		copiedMeshList.Clear();
		if ((bool)_outlineMaterial)
		{
			Object.DestroyImmediate(_outlineMaterial);
		}
		foreach (Material extraMaterial in extraMaterials)
		{
			if ((bool)extraMaterial)
			{
				Object.DestroyImmediate(extraMaterial);
			}
		}
		extraMaterials.Clear();
		isInitialized = false;
	}

	private void UpdateMaterialProp()
	{
		outlineMaterial.SetColor(ShaderConstants._Color, color);
		outlineMaterial.SetFloat(ShaderConstants._Width, width);
		outlineMaterial.SetFloat(ShaderConstants._ZPush, InnerOutline ? 0f : 1f);
	}

	private void Update()
	{
		if (!isInitialized)
		{
			return;
		}
		if (last_Enable != Enable)
		{
			copiedMeshList.ForEach((GameObject go) =>
			{
				go.SetActive(Enable);
			});
			last_Enable = Enable;
		}
		if (Enable)
		{
			UpdateMaterialProp();
		}
	}

	private void OnDestroy()
	{
		Release();
	}

	private void OnValidate()
	{
		Update();
	}
}
