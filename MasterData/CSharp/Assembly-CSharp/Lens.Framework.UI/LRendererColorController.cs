using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace Lens.Framework.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class LRendererColorController : UIBehaviour
{
	private sealed class SharedMeshVertexState
	{
		public Color32[] OriginalColors;

		public Color32[] WorkingColors;

		public List<Vector4> OriginalCustom1;

		public List<Vector4> OriginalCustom2;

		public List<Vector4> OriginalCustom3;

		public List<Vector4> WorkingCustom1;

		public List<Vector4> WorkingCustom2;

		public List<Vector4> WorkingCustom3;

		public Color32 LastColor;

		public Vector4 LastCustom1;

		public Vector4 LastCustom2;

		public float LastCustom3W;

		public bool ColorInitialized;

		public bool Custom1Initialized;

		public bool Custom2Initialized;

		public bool Custom3Initialized;

		public bool MarkedDynamic;

		public int ActiveUsers;

		public readonly List<LRendererColorController> Users = new List<LRendererColorController>();
	}

	private static readonly int s_MainColor = Shader.PropertyToID("_MainColor");

	private static MaterialPropertyBlock s_PropertyBlock;

	private static readonly Dictionary<Mesh, SharedMeshVertexState> s_SharedMeshStates = new Dictionary<Mesh, SharedMeshVertexState>();

	[SerializeField]
	private Color m_Color = Color.white;

	private Color m_GroupColor = Color.white;

	[SerializeField]
	private bool m_UseCustom1;

	[SerializeField]
	private Vector4 m_Custom1;

	[SerializeField]
	private bool m_UseCustom2;

	[SerializeField]
	private Vector4 m_Custom2;

	[SerializeField]
	[Tooltip("UI_Effect ParticleMode=1 + UseUV1 mode reads Custom2.w from TEXCOORD3.w. Enable to mirror the value into UV3.")]
	private bool m_WriteCustom2ToUV3W;

	private Renderer m_Renderer;

	private MeshFilter m_MeshFilter;

	private SkinnedMeshRenderer m_SkinnedMeshRenderer;

	private LRendererSlicedMesh m_SlicedMeshSource;

	private Mesh m_RegisteredMesh;

	private bool m_RuntimeRegistered;

	private Mesh m_InstanceMesh;

	private Mesh m_SourceSharedMesh;

	private bool m_OwnsInstanceMesh;

	private Color m_LastPreviewColor = new Color(float.NaN, float.NaN, float.NaN, float.NaN);

	private static MaterialPropertyBlock PropertyBlock => s_PropertyBlock ?? (s_PropertyBlock = new MaterialPropertyBlock());

	public Color color
	{
		get
		{
			return m_Color;
		}
		set
		{
			if (!(m_Color == value))
			{
				m_Color = value;
				ApplyVertexData(force: false);
			}
		}
	}

	public Color groupColor
	{
		get
		{
			return m_GroupColor;
		}
		set
		{
			if (!(m_GroupColor == value))
			{
				m_GroupColor = value;
				if (isActiveAndEnabled)
				{
					ApplyVertexData(force: false);
				}
			}
		}
	}

	public bool useCustom1
	{
		get
		{
			return m_UseCustom1;
		}
		set
		{
			if (m_UseCustom1 != value)
			{
				m_UseCustom1 = value;
				ApplyVertexData(force: false);
			}
		}
	}

	public Vector4 custom1
	{
		get
		{
			return m_Custom1;
		}
		set
		{
			if (!(m_Custom1 == value))
			{
				m_Custom1 = value;
				ApplyVertexData(force: false);
			}
		}
	}

	public bool useCustom2
	{
		get
		{
			return m_UseCustom2;
		}
		set
		{
			if (m_UseCustom2 != value)
			{
				m_UseCustom2 = value;
				ApplyVertexData(force: false);
			}
		}
	}

	public Vector4 custom2
	{
		get
		{
			return m_Custom2;
		}
		set
		{
			if (!(m_Custom2 == value))
			{
				m_Custom2 = value;
				ApplyVertexData(force: false);
			}
		}
	}

	public bool writeCustom2ToUV3W
	{
		get
		{
			return m_WriteCustom2ToUV3W;
		}
		set
		{
			if (m_WriteCustom2ToUV3W != value)
			{
				m_WriteCustom2ToUV3W = value;
				ApplyVertexData(force: false);
			}
		}
	}

	internal Mesh InstanceSourceMesh
	{
		get
		{
			if (!m_OwnsInstanceMesh)
			{
				return null;
			}
			return m_SourceSharedMesh;
		}
	}

	public void SetCustomData(Vector4 custom1Value, Vector4 custom2Value, bool enableCustom1Channel = true, bool enableCustom2Channel = true)
	{
		m_Custom1 = custom1Value;
		m_Custom2 = custom2Value;
		m_UseCustom1 = enableCustom1Channel;
		m_UseCustom2 = enableCustom2Channel;
		ApplyVertexData(force: false);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStaticCache()
	{
		foreach (KeyValuePair<Mesh, SharedMeshVertexState> s_SharedMeshState in s_SharedMeshStates)
		{
			RestoreOriginalVertexData(s_SharedMeshState.Key, s_SharedMeshState.Value);
		}
		s_SharedMeshStates.Clear();
	}

	protected override void Awake()
	{
		base.Awake();
		ResolveTargets();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ResolveTargets();
		SubscribeToSlicedMesh();
		RegisterRuntimeMesh();
		ApplyVertexData(force: true);
	}

	protected override void OnDisable()
	{
		UnsubscribeFromSlicedMesh();
		UnregisterRuntimeMesh();
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		UnsubscribeFromSlicedMesh();
		UnregisterRuntimeMesh();
		base.OnDestroy();
	}

	protected override void OnTransformParentChanged()
	{
		base.OnTransformParentChanged();
		ResolveTargets();
		if (isActiveAndEnabled)
		{
			SubscribeToSlicedMesh();
			RegisterRuntimeMesh();
			ApplyVertexData(force: true);
		}
	}

	protected override void OnDidApplyAnimationProperties()
	{
		base.OnDidApplyAnimationProperties();
		ApplyVertexData(force: false);
	}

	public void Refresh()
	{
		if (isActiveAndEnabled)
		{
			ResolveTargets();
			SubscribeToSlicedMesh();
			RegisterRuntimeMesh();
			ApplyVertexData(force: true);
		}
	}

	public void ReapplyPropertyBlockValues()
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		ResolveTargets();
		if (m_Renderer == null)
		{
			return;
		}
		if (!Application.isPlaying)
		{
			ApplyEditorPreviewColor(force: true);
			return;
		}
		Mesh mesh = m_RegisteredMesh ?? GetSharedMesh();
		if (mesh == null || !mesh.isReadable)
		{
			ApplyEditorPreviewColor(force: true);
		}
	}

	private void ResolveTargets()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<Renderer>();
		}
		if (m_MeshFilter == null)
		{
			m_MeshFilter = GetComponent<MeshFilter>();
		}
		if (m_SkinnedMeshRenderer == null)
		{
			m_SkinnedMeshRenderer = m_Renderer as SkinnedMeshRenderer;
		}
	}

	private Mesh GetSharedMesh()
	{
		if (m_MeshFilter != null)
		{
			return m_MeshFilter.sharedMesh;
		}
		if (!(m_SkinnedMeshRenderer != null))
		{
			return null;
		}
		return m_SkinnedMeshRenderer.sharedMesh;
	}

	private void SubscribeToSlicedMesh()
	{
		LRendererSlicedMesh lRendererSlicedMesh = FindSlicedMeshSource();
		if (!(m_SlicedMeshSource == lRendererSlicedMesh))
		{
			UnsubscribeFromSlicedMesh();
			m_SlicedMeshSource = lRendererSlicedMesh;
			if (m_SlicedMeshSource != null)
			{
				m_SlicedMeshSource.MeshChanged += OnSlicedMeshChanged;
			}
		}
	}

	private LRendererSlicedMesh FindSlicedMeshSource()
	{
		Transform parent = transform;
		while (parent != null)
		{
			LRendererSlicedMesh component = parent.GetComponent<LRendererSlicedMesh>();
			if (component != null && component.TargetMeshFilter == m_MeshFilter)
			{
				return component;
			}
			parent = parent.parent;
		}
		return null;
	}

	private void UnsubscribeFromSlicedMesh()
	{
		if (!(m_SlicedMeshSource == null))
		{
			m_SlicedMeshSource.MeshChanged -= OnSlicedMeshChanged;
			m_SlicedMeshSource = null;
		}
	}

	private void OnSlicedMeshChanged(Mesh mesh)
	{
		if (Application.isPlaying && isActiveAndEnabled)
		{
			RegisterRuntimeMesh();
			ApplyVertexData(force: true);
		}
	}

	private void RegisterRuntimeMesh()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Mesh sharedMesh = GetSharedMesh();
		if (m_RuntimeRegistered)
		{
			if (m_RegisteredMesh == sharedMesh)
			{
				return;
			}
			UnregisterRuntimeMesh(restoreSourceMesh: false);
		}
		if (!(sharedMesh == null) && sharedMesh.isReadable)
		{
			SharedMeshVertexState orCreateState = GetOrCreateState(sharedMesh);
			if (!orCreateState.Users.Contains(this))
			{
				orCreateState.Users.Add(this);
			}
			orCreateState.ActiveUsers = orCreateState.Users.Count;
			m_RegisteredMesh = sharedMesh;
			m_RuntimeRegistered = true;
		}
	}

	public void ReclaimInstanceMesh()
	{
		if (m_OwnsInstanceMesh)
		{
			UnregisterRuntimeMesh();
			if (isActiveAndEnabled)
			{
				RegisterRuntimeMesh();
				ApplyVertexData(force: true);
			}
		}
	}

	private void UnregisterRuntimeMesh(bool restoreSourceMesh = true)
	{
		if (!m_RuntimeRegistered)
		{
			return;
		}
		if (m_OwnsInstanceMesh)
		{
			Mesh instanceMesh = m_InstanceMesh;
			if (restoreSourceMesh)
			{
				if (m_MeshFilter != null)
				{
					m_MeshFilter.sharedMesh = m_SourceSharedMesh;
				}
				else if (m_SkinnedMeshRenderer != null)
				{
					m_SkinnedMeshRenderer.sharedMesh = m_SourceSharedMesh;
				}
			}
			if (instanceMesh != null)
			{
				if (s_SharedMeshStates.TryGetValue(instanceMesh, out var value))
				{
					value.Users.Remove(this);
					value.ActiveUsers = value.Users.Count;
					s_SharedMeshStates.Remove(instanceMesh);
				}
				if (Application.isPlaying)
				{
					Object.Destroy(instanceMesh);
				}
				else
				{
					Object.DestroyImmediate(instanceMesh);
				}
			}
			m_InstanceMesh = null;
			m_SourceSharedMesh = null;
			m_OwnsInstanceMesh = false;
			m_RegisteredMesh = null;
			m_RuntimeRegistered = false;
			return;
		}
		if (m_RegisteredMesh != null && s_SharedMeshStates.TryGetValue(m_RegisteredMesh, out var value2))
		{
			value2.Users.Remove(this);
			value2.ActiveUsers = value2.Users.Count;
			if (value2.ActiveUsers <= 0)
			{
				RestoreOriginalVertexData(m_RegisteredMesh, value2);
				s_SharedMeshStates.Remove(m_RegisteredMesh);
			}
		}
		m_RegisteredMesh = null;
		m_RuntimeRegistered = false;
	}

	private bool HasDifferentExpectedGroupColor(SharedMeshVertexState state, Color expectedColor)
	{
		for (int i = 0; i < state.Users.Count; i++)
		{
			LRendererColorController lRendererColorController = state.Users.get_Item(i);
			if (!(lRendererColorController == null) && !(lRendererColorController == this) && lRendererColorController.isActiveAndEnabled && !ApproximatelyColor(lRendererColorController.GetExpectedGroupColor(), expectedColor))
			{
				return true;
			}
		}
		return false;
	}

	private Color GetExpectedGroupColor()
	{
		LRendererGroup componentInParent = GetComponentInParent<LRendererGroup>();
		if (componentInParent == null || componentInParent.Controller == null || !componentInParent.isActiveAndEnabled)
		{
			return Color.white;
		}
		float alphaValue = componentInParent.Controller.alphaValue;
		return new Color(1f, 1f, 1f, alphaValue);
	}

	private static bool ApproximatelyColor(Color left, Color right)
	{
		if (Mathf.Abs(left.r - right.r) <= 0.001f && Mathf.Abs(left.g - right.g) <= 0.001f && Mathf.Abs(left.b - right.b) <= 0.001f)
		{
			return Mathf.Abs(left.a - right.a) <= 0.001f;
		}
		return false;
	}

	public static Mesh CreateRuntimeMeshCopy(Mesh source)
	{
		if (source == null || !source.isReadable)
		{
			return null;
		}
		Mesh mesh = Object.Instantiate(source);
		mesh.name = source.name + "_inst";
		mesh.hideFlags = HideFlags.HideAndDontSave;
		return mesh;
	}

	public static Mesh CreateRuntimeMeshCopyFromBaseline(Mesh source)
	{
		Mesh mesh = CreateRuntimeMeshCopy(source);
		if (mesh == null)
		{
			return null;
		}
		if (s_SharedMeshStates.TryGetValue(source, out var value))
		{
			if (value.OriginalColors != null && value.OriginalColors.Length == mesh.vertexCount)
			{
				mesh.colors32 = value.OriginalColors;
			}
			if (value.OriginalCustom1 != null && value.OriginalCustom1.Count == mesh.vertexCount)
			{
				mesh.SetUVs(1, value.OriginalCustom1);
			}
			if (value.OriginalCustom2 != null && value.OriginalCustom2.Count == mesh.vertexCount)
			{
				mesh.SetUVs(2, value.OriginalCustom2);
			}
			if (value.OriginalCustom3 != null && value.OriginalCustom3.Count == mesh.vertexCount)
			{
				mesh.SetUVs(3, value.OriginalCustom3);
			}
		}
		return mesh;
	}

	private bool TrySplitInstanceMesh(Mesh sharedMesh, SharedMeshVertexState sharedState)
	{
		if (m_MeshFilter == null && m_SkinnedMeshRenderer == null)
		{
			return false;
		}
		Mesh mesh = CreateRuntimeMeshCopy(sharedMesh);
		if (mesh == null)
		{
			return false;
		}
		if (sharedState.OriginalColors != null)
		{
			mesh.colors32 = sharedState.OriginalColors;
		}
		if (sharedState.OriginalCustom1 != null)
		{
			mesh.SetUVs(1, sharedState.OriginalCustom1);
		}
		if (sharedState.OriginalCustom2 != null)
		{
			mesh.SetUVs(2, sharedState.OriginalCustom2);
		}
		if (sharedState.OriginalCustom3 != null)
		{
			mesh.SetUVs(3, sharedState.OriginalCustom3);
		}
		sharedState.Users.Remove(this);
		sharedState.ActiveUsers = sharedState.Users.Count;
		RestoreOriginalVertexData(sharedMesh, sharedState);
		if (m_MeshFilter != null)
		{
			m_MeshFilter.sharedMesh = mesh;
		}
		else
		{
			m_SkinnedMeshRenderer.sharedMesh = mesh;
		}
		m_SourceSharedMesh = sharedMesh;
		m_InstanceMesh = mesh;
		m_OwnsInstanceMesh = true;
		m_RegisteredMesh = mesh;
		SharedMeshVertexState orCreateState = GetOrCreateState(mesh);
		if (!orCreateState.Users.Contains(this))
		{
			orCreateState.Users.Add(this);
		}
		orCreateState.ActiveUsers = orCreateState.Users.Count;
		foreach (LRendererColorController item in new List<LRendererColorController>(sharedState.Users))
		{
			if (item != null && item.isActiveAndEnabled)
			{
				item.ApplyVertexData(force: true);
			}
		}
		return true;
	}

	private void ApplyVertexData(bool force)
	{
		ResolveTargets();
		if (m_Renderer == null)
		{
			return;
		}
		if (!Application.isPlaying)
		{
			ApplyEditorPreviewColor(force);
			return;
		}
		RegisterRuntimeMesh();
		Mesh mesh = m_RegisteredMesh ?? GetSharedMesh();
		if (mesh == null || !mesh.isReadable)
		{
			ApplyEditorPreviewColor(force);
			return;
		}
		SharedMeshVertexState orCreateState = GetOrCreateState(mesh);
		Color32 color = m_Color * m_GroupColor;
		bool flag = force || !orCreateState.ColorInitialized || !orCreateState.LastColor.Equals(color);
		bool flag2 = orCreateState.OriginalCustom1 != null;
		bool flag3 = orCreateState.OriginalCustom2 != null;
		bool flag4 = (m_UseCustom1 & flag2) && (force || !orCreateState.Custom1Initialized || orCreateState.LastCustom1 != m_Custom1);
		bool flag5 = (m_UseCustom2 & flag3) && (force || !orCreateState.Custom2Initialized || orCreateState.LastCustom2 != m_Custom2);
		bool flag6 = orCreateState.OriginalCustom3 != null;
		bool flag7 = (m_WriteCustom2ToUV3W & flag6) && (force || !orCreateState.Custom3Initialized || orCreateState.LastCustom3W != m_Custom2.w);
		if (!force && !flag && !flag4 && !flag5 && !flag7)
		{
			return;
		}
		bool flag8 = m_GroupColor.r < 0.999f || m_GroupColor.g < 0.999f || m_GroupColor.b < 0.999f || m_GroupColor.a < 0.999f;
		if ((!m_OwnsInstanceMesh & flag8) && orCreateState.ActiveUsers > 1 && HasDifferentExpectedGroupColor(orCreateState, m_GroupColor) && TrySplitInstanceMesh(mesh, orCreateState))
		{
			mesh = m_RegisteredMesh;
			orCreateState = GetOrCreateState(mesh);
			flag = true;
			flag4 = m_UseCustom1 && orCreateState.OriginalCustom1 != null;
			flag5 = m_UseCustom2 && orCreateState.OriginalCustom2 != null;
			flag7 = m_WriteCustom2ToUV3W && orCreateState.OriginalCustom3 != null;
		}
		if (!orCreateState.MarkedDynamic)
		{
			mesh.MarkDynamic();
			orCreateState.MarkedDynamic = true;
		}
		if (flag)
		{
			for (int i = 0; i < orCreateState.WorkingColors.Length; i++)
			{
				orCreateState.WorkingColors[i] = Multiply(orCreateState.OriginalColors[i], color);
			}
			mesh.colors32 = orCreateState.WorkingColors;
			orCreateState.LastColor = color;
			orCreateState.ColorInitialized = true;
		}
		if (flag4)
		{
			for (int j = 0; j < orCreateState.WorkingCustom1.Count; j++)
			{
				orCreateState.WorkingCustom1.set_Item(j, m_Custom1);
			}
			mesh.SetUVs(1, orCreateState.WorkingCustom1);
			orCreateState.LastCustom1 = m_Custom1;
			orCreateState.Custom1Initialized = true;
		}
		if (flag5)
		{
			for (int k = 0; k < orCreateState.WorkingCustom2.Count; k++)
			{
				orCreateState.WorkingCustom2.set_Item(k, m_Custom2);
			}
			mesh.SetUVs(2, orCreateState.WorkingCustom2);
			orCreateState.LastCustom2 = m_Custom2;
			orCreateState.Custom2Initialized = true;
		}
		if (flag7)
		{
			for (int l = 0; l < orCreateState.WorkingCustom3.Count; l++)
			{
				Vector4 value = orCreateState.WorkingCustom3.get_Item(l);
				value.w = m_Custom2.w;
				orCreateState.WorkingCustom3.set_Item(l, value);
			}
			mesh.SetUVs(3, orCreateState.WorkingCustom3);
			orCreateState.LastCustom3W = m_Custom2.w;
			orCreateState.Custom3Initialized = true;
		}
	}

	private void ApplyEditorPreviewColor(bool force)
	{
		Color color = m_Color * m_GroupColor;
		if (force || !(m_LastPreviewColor == color))
		{
			m_Renderer.AZGetPropertyBlock("LRendererColorController", PropertyBlock);
			PropertyBlock.SetColor(s_MainColor, color);
			m_Renderer.AZSetPropertyBlock("LRendererColorController", PropertyBlock);
			m_LastPreviewColor = color;
		}
	}

	private static SharedMeshVertexState GetOrCreateState(Mesh mesh)
	{
		if (s_SharedMeshStates.TryGetValue(mesh, out var value))
		{
			return value;
		}
		Color32[] array = mesh.colors32;
		if (array == null || array.Length != mesh.vertexCount)
		{
			array = new Color32[mesh.vertexCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}
		List<Vector4> list = ReadUVChannel(mesh, 1);
		List<Vector4> list2 = ReadUVChannel(mesh, 2);
		List<Vector4> list3 = ReadUVChannel(mesh, 3);
		List<Vector4> originalCustom = ((list != null) ? new List<Vector4>(list) : null);
		List<Vector4> originalCustom2 = ((list2 != null) ? new List<Vector4>(list2) : null);
		List<Vector4> originalCustom3 = ((list3 != null) ? new List<Vector4>(list3) : null);
		if (list == null)
		{
			list = NewZeroUVList(mesh.vertexCount);
		}
		if (list2 == null)
		{
			list2 = NewZeroUVList(mesh.vertexCount);
		}
		if (list3 == null)
		{
			list3 = NewZeroUVList(mesh.vertexCount);
		}
		value = new SharedMeshVertexState
		{
			OriginalColors = (Color32[])array.Clone(),
			WorkingColors = new Color32[mesh.vertexCount],
			OriginalCustom1 = originalCustom,
			OriginalCustom2 = originalCustom2,
			OriginalCustom3 = originalCustom3,
			WorkingCustom1 = new List<Vector4>(list),
			WorkingCustom2 = new List<Vector4>(list2),
			WorkingCustom3 = new List<Vector4>(list3)
		};
		s_SharedMeshStates.Add(mesh, value);
		return value;
	}

	private static List<Vector4> ReadUVChannel(Mesh mesh, int channel)
	{
		VertexAttribute attr = (VertexAttribute)(4 + channel);
		if (!mesh.HasVertexAttribute(attr))
		{
			return null;
		}
		List<Vector4> list = new List<Vector4>(mesh.vertexCount);
		mesh.GetUVs(channel, list);
		while (list.Count < mesh.vertexCount)
		{
			list.Add(Vector4.zero);
		}
		if (list.Count > mesh.vertexCount)
		{
			list.RemoveRange(mesh.vertexCount, list.Count - mesh.vertexCount);
		}
		return list;
	}

	private static List<Vector4> NewZeroUVList(int count)
	{
		List<Vector4> list = new List<Vector4>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(Vector4.zero);
		}
		return list;
	}

	private static void RestoreOriginalVertexData(Mesh mesh, SharedMeshVertexState state)
	{
		if (!(mesh == null) && state != null && mesh.isReadable)
		{
			if (state.OriginalColors != null && state.OriginalColors.Length == mesh.vertexCount)
			{
				mesh.colors32 = state.OriginalColors;
			}
			if (state.OriginalCustom1 != null && state.OriginalCustom1.Count == mesh.vertexCount)
			{
				mesh.SetUVs(1, state.OriginalCustom1);
			}
			if (state.OriginalCustom2 != null && state.OriginalCustom2.Count == mesh.vertexCount)
			{
				mesh.SetUVs(2, state.OriginalCustom2);
			}
			if (state.OriginalCustom3 != null && state.OriginalCustom3.Count == mesh.vertexCount)
			{
				mesh.SetUVs(3, state.OriginalCustom3);
			}
			state.ColorInitialized = false;
			state.Custom1Initialized = false;
			state.Custom2Initialized = false;
			state.Custom3Initialized = false;
		}
	}

	private static Color32 Multiply(Color32 left, Color32 right)
	{
		return new Color32((byte)((left.r * right.r + 127) / 255), (byte)((left.g * right.g + 127) / 255), (byte)((left.b * right.b + 127) / 255), (byte)((left.a * right.a + 127) / 255));
	}
}
