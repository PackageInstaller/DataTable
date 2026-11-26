using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LRendererGroup : MonoBehaviour, ILRendererGroup
{
	private readonly struct ShaderPropertyAccessor(int nameID, ShaderPropertyType type)
	{
		public readonly int NameID = nameID;

		public readonly ShaderPropertyType Type = type;
	}

	public static int ShaderPropertyID_Alpha = Shader.PropertyToID("_ALPHA");

	private const float kIdentityAlpha = 0.999f;

	private bool m_RenderersDirty = true;

	private List<Renderer> m_Renderers = new List<Renderer>();

	private HashSet<Renderer> m_AppliedRenderers;

	private HashSet<LRendererColorController> m_AppliedColorControllers;

	private Dictionary<Renderer, Mesh> m_CellOriginalMeshes;

	private Dictionary<Mesh, Mesh> m_CellMeshCopies;

	private static List<Renderer> s_TempList_Rdr = new List<Renderer>();

	private static readonly Dictionary<Mesh, Mesh> s_cellCopySources = new Dictionary<Mesh, Mesh>(10);

	private static readonly HashSet<Mesh> s_cellCopySourceResolveVisited = new HashSet<Mesh>(10);

	private static MaterialPropertyBlock s_PropertyBlock;

	private static readonly Dictionary<Shader, ShaderPropertyAccessor[]> s_ShaderPropertyAccessors = new Dictionary<Shader, ShaderPropertyAccessor[]>();

	private static readonly int[] s_ExtraVectorPropertyIDs = new int[2]
	{
		Shader.PropertyToID("_MainTex_ST"),
		Shader.PropertyToID("_MaskTex_ST")
	};

	private static readonly int[] s_ExtraFloatPropertyIDs = new int[2]
	{
		Shader.PropertyToID("_MainRotation"),
		Shader.PropertyToID("_MaskRotation")
	};

	public LRendererGroupController Controller { get; private set; }

	public List<Renderer> Renderers
	{
		get
		{
			if (m_RenderersDirty)
			{
				CollectRenderersInChildren();
				m_RenderersDirty = false;
			}
			return m_Renderers;
		}
	}

	private void Awake()
	{
		CollectRenderersInChildren();
	}

	private void OnEnable()
	{
		BindController();
	}

	private void OnDisable()
	{
		ResetValues();
		UnregisterController();
	}

	private void OnDestroy()
	{
		ExitCellMeshCopies();
	}

	private void OnTransformParentChanged()
	{
		BindController();
	}

	private void OnTransformChildrenChanged()
	{
		if (m_CellOriginalMeshes != null)
		{
			ExitCellMeshCopies();
		}
		SetRenderersDirty();
		if ((bool)Controller && Controller.isActiveAndEnabled)
		{
			Controller.ApplyValues();
		}
	}

	public void RebindController()
	{
		BindController();
	}

	private void BindController()
	{
		if (!isActiveAndEnabled)
		{
			UnregisterController();
			return;
		}
		LRendererGroupController componentInParent = GetComponentInParent<LRendererGroupController>();
		if (!(Controller == componentInParent))
		{
			UnregisterController();
			Controller = componentInParent;
			if ((bool)Controller)
			{
				Controller.AddRendererGroup(this);
			}
		}
	}

	private void UnregisterController()
	{
		if ((bool)Controller)
		{
			Controller.RemoveRendererGroup(this);
			Controller = null;
		}
	}

	public void SetRenderersDirty()
	{
		m_RenderersDirty = true;
	}

	private void CollectRenderersInChildren()
	{
		m_Renderers.Clear();
		GetComponentsInChildren(includeInactive: true, s_TempList_Rdr);
		foreach (Renderer item in s_TempList_Rdr)
		{
			if (item.GetComponentInParent<LRendererGroup>() == this)
			{
				m_Renderers.Add(item);
			}
		}
		s_TempList_Rdr.Clear();
	}

	public void ApplyValues()
	{
		if (Controller == null)
		{
			return;
		}
		float alphaValue = Controller.alphaValue;
		if (alphaValue >= 0.999f)
		{
			ClearValues();
			return;
		}
		EnsureCellMeshCopies();
		if (s_PropertyBlock == null)
		{
			s_PropertyBlock = new MaterialPropertyBlock();
		}
		Color groupColor = new Color(1f, 1f, 1f, alphaValue);
		foreach (Renderer renderer in Renderers)
		{
			if (renderer == null)
			{
				continue;
			}
			if (renderer.TryGetComponent<LRendererColorController>(out var component) && component.enabled)
			{
				component.groupColor = groupColor;
				if (m_AppliedColorControllers == null)
				{
					m_AppliedColorControllers = new HashSet<LRendererColorController>();
				}
				m_AppliedColorControllers.Add(component);
				if (m_AppliedRenderers != null && m_AppliedRenderers.Contains(renderer))
				{
					ClearAlphaPropertyBlock(renderer);
					m_AppliedRenderers.Remove(renderer);
					LRendererMaskBridge lRendererMaskBridge = FindMaskBridgeInParent(renderer.transform);
					if (lRendererMaskBridge != null && lRendererMaskBridge.isActiveAndEnabled)
					{
						lRendererMaskBridge.ReapplyPropertyBlockValues();
					}
				}
			}
			else
			{
				renderer.AZGetPropertyBlock("LRendererGroup", s_PropertyBlock);
				s_PropertyBlock.SetFloat(ShaderPropertyID_Alpha, alphaValue);
				renderer.AZSetPropertyBlock("LRendererGroup", s_PropertyBlock);
				if (m_AppliedRenderers == null)
				{
					m_AppliedRenderers = new HashSet<Renderer>();
				}
				m_AppliedRenderers.Add(renderer);
			}
		}
	}

	public void ResetValues()
	{
		ClearValues();
	}

	private void ClearValues()
	{
		ExitCellMeshCopies();
		if (m_AppliedColorControllers != null)
		{
			foreach (LRendererColorController appliedColorController in m_AppliedColorControllers)
			{
				if (appliedColorController != null)
				{
					appliedColorController.groupColor = Color.white;
					appliedColorController.ReclaimInstanceMesh();
				}
			}
			m_AppliedColorControllers.Clear();
		}
		if (m_AppliedRenderers == null || m_AppliedRenderers.Count == 0)
		{
			return;
		}
		HashSet<LRendererMaskBridge> hashSet = null;
		HashSet<EffectRendererMask> hashSet2 = null;
		HashSet<LRendererGroupSoftMask> hashSet3 = null;
		foreach (Renderer appliedRenderer in m_AppliedRenderers)
		{
			if (appliedRenderer == null)
			{
				continue;
			}
			ClearAlphaPropertyBlock(appliedRenderer);
			if (appliedRenderer.TryGetComponent<LRendererColorController>(out var component) && component.enabled)
			{
				component.ReapplyPropertyBlockValues();
			}
			LRendererMaskBridge lRendererMaskBridge = FindMaskBridgeInParent(appliedRenderer.transform);
			if (lRendererMaskBridge != null && lRendererMaskBridge.isActiveAndEnabled)
			{
				if (hashSet == null)
				{
					hashSet = new HashSet<LRendererMaskBridge>();
				}
				hashSet.Add(lRendererMaskBridge);
			}
			EffectRendererMask effectRendererMask = FindComponentInParent<EffectRendererMask>(appliedRenderer.transform);
			if (effectRendererMask != null && effectRendererMask.isActiveAndEnabled)
			{
				if (hashSet2 == null)
				{
					hashSet2 = new HashSet<EffectRendererMask>();
				}
				hashSet2.Add(effectRendererMask);
			}
			LRendererGroupSoftMask lRendererGroupSoftMask = FindComponentInParent<LRendererGroupSoftMask>(appliedRenderer.transform);
			if (lRendererGroupSoftMask != null && lRendererGroupSoftMask.isMaskingEnabled)
			{
				if (hashSet3 == null)
				{
					hashSet3 = new HashSet<LRendererGroupSoftMask>();
				}
				hashSet3.Add(lRendererGroupSoftMask);
			}
		}
		m_AppliedRenderers.Clear();
		if (hashSet != null)
		{
			foreach (LRendererMaskBridge item in hashSet)
			{
				item.ReapplyPropertyBlockValues();
			}
		}
		if (hashSet2 != null)
		{
			foreach (EffectRendererMask item2 in hashSet2)
			{
				item2.ReapplyPropertyBlockValues();
			}
		}
		if (hashSet3 == null)
		{
			return;
		}
		foreach (LRendererGroupSoftMask item3 in hashSet3)
		{
			item3.ApplyValues();
		}
	}

	private static void ClearAlphaPropertyBlock(Renderer rdr)
	{
		if (s_PropertyBlock == null)
		{
			s_PropertyBlock = new MaterialPropertyBlock();
		}
		s_PropertyBlock.Clear();
		rdr.AZGetPropertyBlock("LRendererGroup", s_PropertyBlock);
		if (s_PropertyBlock.isEmpty || !HasOtherPropertyBlockValues(rdr))
		{
			rdr.AZSetPropertyBlock("LRendererGroup", null);
			return;
		}
		s_PropertyBlock.SetFloat(ShaderPropertyID_Alpha, 1f);
		rdr.AZSetPropertyBlock("LRendererGroup", s_PropertyBlock);
	}

	private static bool HasOtherPropertyBlockValues(Renderer rdr)
	{
		Shader shader = ((rdr.sharedMaterial != null) ? rdr.sharedMaterial.shader : null);
		if (shader != null)
		{
			ShaderPropertyAccessor[] shaderPropertyAccessors = GetShaderPropertyAccessors(shader);
			for (int i = 0; i < shaderPropertyAccessors.Length; i++)
			{
				ShaderPropertyAccessor shaderPropertyAccessor = shaderPropertyAccessors[i];
				if (shaderPropertyAccessor.NameID != ShaderPropertyID_Alpha)
				{
					bool flag;
					switch (shaderPropertyAccessor.Type)
					{
					case ShaderPropertyType.Float:
					case ShaderPropertyType.Range:
						flag = s_PropertyBlock.HasFloat(shaderPropertyAccessor.NameID);
						break;
					case ShaderPropertyType.Color:
						flag = s_PropertyBlock.HasColor(shaderPropertyAccessor.NameID);
						break;
					case ShaderPropertyType.Vector:
						flag = s_PropertyBlock.HasVector(shaderPropertyAccessor.NameID);
						break;
					case ShaderPropertyType.Texture:
						flag = s_PropertyBlock.HasTexture(shaderPropertyAccessor.NameID);
						break;
					default:
						flag = false;
						break;
					}
					if (flag)
					{
						return true;
					}
				}
			}
		}
		for (int j = 0; j < s_ExtraVectorPropertyIDs.Length; j++)
		{
			if (s_PropertyBlock.HasVector(s_ExtraVectorPropertyIDs[j]))
			{
				return true;
			}
		}
		for (int k = 0; k < s_ExtraFloatPropertyIDs.Length; k++)
		{
			if (s_PropertyBlock.HasFloat(s_ExtraFloatPropertyIDs[k]))
			{
				return true;
			}
		}
		return false;
	}

	private static ShaderPropertyAccessor[] GetShaderPropertyAccessors(Shader shader)
	{
		if (s_ShaderPropertyAccessors.TryGetValue(shader, out var value))
		{
			return value;
		}
		int propertyCount = shader.GetPropertyCount();
		value = new ShaderPropertyAccessor[propertyCount];
		for (int i = 0; i < propertyCount; i++)
		{
			value[i] = new ShaderPropertyAccessor(Shader.PropertyToID(shader.GetPropertyName(i)), shader.GetPropertyType(i));
		}
		s_ShaderPropertyAccessors.Add(shader, value);
		return value;
	}

	private bool EnsureCellMeshCopies()
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		if (m_CellOriginalMeshes != null)
		{
			return true;
		}
		List<Renderer> renderers = Renderers;
		if (renderers.Count == 0)
		{
			return false;
		}
		m_CellOriginalMeshes = new Dictionary<Renderer, Mesh>();
		m_CellMeshCopies = new Dictionary<Mesh, Mesh>();
		for (int i = 0; i < renderers.Count; i++)
		{
			Renderer renderer = renderers.get_Item(i);
			if (!(renderer == null))
			{
				LRendererColorController component = renderer.GetComponent<LRendererColorController>();
				if (component != null && component.enabled)
				{
					component.groupColor = Color.white;
					component.ReclaimInstanceMesh();
				}
			}
		}
		for (int j = 0; j < renderers.Count; j++)
		{
			Renderer renderer2 = renderers.get_Item(j);
			if (renderer2 == null)
			{
				continue;
			}
			MeshFilter component2 = renderer2.GetComponent<MeshFilter>();
			LRendererColorController component3 = renderer2.GetComponent<LRendererColorController>();
			string text = null;
			if (component2 == null || component2.sharedMesh == null)
			{
				text = "no MeshFilter/mesh";
			}
			else if (!component2.sharedMesh.isReadable)
			{
				text = "mesh not readable";
			}
			else if (component3 == null || !component3.enabled)
			{
				text = "missing/disabled LRendererColorController";
			}
			if (text != null)
			{
				continue;
			}
			Mesh mesh = ResolveCellCopySource(component2.sharedMesh);
			Mesh mesh2 = component3.InstanceSourceMesh ?? mesh;
			if (!m_CellMeshCopies.TryGetValue(mesh2, out var value))
			{
				value = LRendererColorController.CreateRuntimeMeshCopyFromBaseline(mesh);
				if (value == null)
				{
					continue;
				}
				m_CellMeshCopies.Add(mesh2, value);
				s_cellCopySources.set_Item(value, mesh2);
			}
			m_CellOriginalMeshes.set_Item(renderer2, mesh2);
			component2.sharedMesh = value;
			component3.Refresh();
		}
		return m_CellOriginalMeshes.Count > 0;
	}

	private void ExitCellMeshCopies()
	{
		if (m_CellOriginalMeshes == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, Mesh> cellOriginalMesh in m_CellOriginalMeshes)
		{
			Renderer key = cellOriginalMesh.Key;
			if (!(key == null))
			{
				MeshFilter component = key.GetComponent<MeshFilter>();
				if (component != null)
				{
					component.sharedMesh = cellOriginalMesh.Value;
				}
				LRendererColorController component2 = key.GetComponent<LRendererColorController>();
				if (component2 != null && component2.enabled)
				{
					component2.groupColor = Color.white;
					component2.Refresh();
				}
			}
		}
		if (m_CellMeshCopies != null)
		{
			foreach (Mesh value in m_CellMeshCopies.Values)
			{
				if ((object)value == null)
				{
					continue;
				}
				s_cellCopySources.Remove(value);
				if (!(value == null))
				{
					if (Application.isPlaying)
					{
						Object.Destroy(value);
					}
					else
					{
						Object.DestroyImmediate(value);
					}
				}
			}
		}
		m_CellOriginalMeshes.Clear();
		m_CellMeshCopies.Clear();
		m_CellOriginalMeshes = null;
		m_CellMeshCopies = null;
	}

	private static Mesh ResolveCellCopySource(Mesh mesh)
	{
		Mesh mesh2 = mesh;
		s_cellCopySourceResolveVisited.Clear();
		try
		{
			Mesh value;
			while (mesh2 != null && s_cellCopySources.TryGetValue(mesh2, out value))
			{
				if (!s_cellCopySourceResolveVisited.Add(mesh2) || value == null || value == mesh2)
				{
					return mesh;
				}
				mesh2 = value;
			}
			return mesh2;
		}
		finally
		{
			s_cellCopySourceResolveVisited.Clear();
		}
	}

	private static LRendererMaskBridge FindMaskBridgeInParent(Transform current)
	{
		while (current != null)
		{
			if (current.TryGetComponent<LRendererMaskBridge>(out var component))
			{
				return component;
			}
			current = current.parent;
		}
		return null;
	}

	private static T FindComponentInParent<T>(Transform current) where T : Component
	{
		while (current != null)
		{
			if (current.TryGetComponent<T>(out var component))
			{
				return component;
			}
			current = current.parent;
		}
		return null;
	}
}
