using System;
using System.Collections.Generic;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class StackLiteGraphic : MaskableGraphic
{
	private struct ModifierSnapshot
	{
		public bool Active;

		public int Mode;

		public bool CustomUV;

		public Vector2 CustomValue;

		public bool BattleText;

		public float TextIndex;
	}

	private sealed class SourceState
	{
		public LImage Image;

		public IMeshModifier[] Modifiers;

		public Behaviour[] Behaviours;

		public CanvasGroup[] CanvasGroups;

		public Matrix4x4 Matrix;

		public string Failure;

		public ModifierSnapshot[] ModifierScratch;

		public ModifierSnapshot[] SignatureModifiers;

		public bool HasRenderSignature;

		public bool SignatureActive;

		public Sprite SignatureSprite;

		public Color SignatureColor;

		public float SignatureAlpha;

		public float SignatureFillAmount;

		public int SignatureFillOrigin;

		public int SignatureFillMethod;

		public bool SignatureFillClockwise;

		public float SignatureRectWidth;

		public float SignatureRectHeight;

		public Matrix4x4 SignatureMatrix;

		public Material SignatureMaterial;

		public int SignatureType;

		public bool SignaturePreserveAspect;

		public bool SignatureFlipHorizontal;

		public bool SignatureFlipVertical;

		public bool SignatureCircleClip;

		public bool SignatureRectClip;

		public bool SignatureRoundedClip;

		public bool SignatureInverseSliced;

		public bool SignatureUseSpriteMesh;

		public bool SignatureCullNoneSprite;
	}

	private static readonly Action<LImage, VertexHelper> s_PopulateMesh = CreatePopulateMeshDelegate();

	private static readonly IMeshModifier[] s_NoModifiers = new IMeshModifier[0];

	private static readonly Behaviour[] s_NoBehaviours = new Behaviour[0];

	private static readonly CanvasGroup[] s_NoCanvasGroups = new CanvasGroup[0];

	private static readonly ModifierSnapshot[] s_NoModifierSnapshots = new ModifierSnapshot[0];

	[SerializeField]
	private LImage[] m_sources;

	[NonSerialized]
	private SourceState[] m_states;

	[NonSerialized]
	private string m_failure;

	[NonSerialized]
	private bool m_hasBuilt;

	[NonSerialized]
	private Texture m_mainTexture;

	[NonSerialized]
	private Texture m_alphaTexture;

	[NonSerialized]
	private Material m_sharedMaterial;

	[NonSerialized]
	private VertexHelper m_scratch;

	[NonSerialized]
	private List<UIVertex> m_vertexStream;

	[NonSerialized]
	private List<Component> m_componentBuffer;

	[NonSerialized]
	private List<CanvasGroup> m_canvasGroupBuffer;

	[NonSerialized]
	private bool m_hasDynamicSource;

	public override Texture mainTexture
	{
		get
		{
			if (!(m_mainTexture != null))
			{
				return base.mainTexture;
			}
			return m_mainTexture;
		}
	}

	public int SourceCount
	{
		get
		{
			if (m_sources != null)
			{
				return m_sources.Length;
			}
			return 0;
		}
	}

	public bool HasFailure
	{
		get
		{
			if (m_hasBuilt)
			{
				return m_failure != null;
			}
			return false;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		EnsureCaches();
		if (!m_hasBuilt)
		{
			RebuildRuntimeState(out var _);
		}
		SetVerticesDirty();
	}

	protected override void OnDestroy()
	{
		if (m_scratch != null)
		{
			m_scratch.Dispose();
			m_scratch = null;
		}
		m_vertexStream = null;
		m_componentBuffer = null;
		m_canvasGroupBuffer = null;
		m_states = null;
		base.OnDestroy();
	}

	protected override void UpdateMaterial()
	{
		base.UpdateMaterial();
		if (IsActive() && canvasRenderer != null)
		{
			canvasRenderer.SetAlphaTexture(m_alphaTexture);
		}
	}

	public bool ValidateBindings(out string failure)
	{
		failure = null;
		Transform parent = transform.parent;
		if (parent == null || m_sources == null || m_sources.Length == 0)
		{
			failure = "静态合并节点缺少父节点或源引用。";
			return false;
		}
		LImage[] sources = m_sources;
		foreach (LImage lImage in sources)
		{
			if (lImage == null || !lImage.transform.IsChildOf(parent))
			{
				failure = "源引用未映射到当前实例。";
				return false;
			}
		}
		return true;
	}

	public bool ValidateSources(out string failure)
	{
		if (!ValidateBindings(out failure))
		{
			return false;
		}
		EnsureRuntimeState();
		failure = m_failure;
		if (m_hasBuilt && m_failure == null && m_states != null)
		{
			return m_states.Length == SourceCount;
		}
		return false;
	}

	public bool RetrySources(out string failure)
	{
		m_hasBuilt = false;
		if (!RebuildRuntimeState(out failure))
		{
			return false;
		}
		SetVerticesDirty();
		return true;
	}

	public void RefreshForRender()
	{
		if (!m_hasBuilt || m_failure != null || m_states == null)
		{
			SetVerticesDirty();
			return;
		}
		if (m_hasDynamicSource)
		{
			SetVerticesDirty();
			return;
		}
		Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
		bool flag = false;
		for (int i = 0; i < m_states.Length; i++)
		{
			SourceState sourceState = m_states[i];
			if (sourceState == null)
			{
				flag = true;
				continue;
			}
			LImage image = sourceState.Image;
			if (image == null)
			{
				flag = true;
			}
			else if (image.gameObject.activeInHierarchy || !sourceState.HasRenderSignature || sourceState.SignatureActive)
			{
				Rect rect = image.rectTransform.rect;
				Sprite sprite = ((image.overrideSprite != null) ? image.overrideSprite : image.sprite);
				Material material = image.material;
				float alpha = EffectiveAlpha(sourceState);
				Matrix4x4 matrix = worldToLocalMatrix * image.transform.localToWorldMatrix;
				FillModifierSnapshot(sourceState, sourceState.ModifierScratch);
				if (!SignatureMatches(sourceState, image, sprite, material, alpha, matrix, rect))
				{
					UpdateSignature(sourceState, image, sprite, material, alpha, matrix, rect);
					flag = true;
				}
			}
		}
		if (flag)
		{
			SetVerticesDirty();
		}
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		toFill.Clear();
		if (!m_hasBuilt)
		{
			EnsureRuntimeState();
		}
		if (m_failure != null || m_states == null)
		{
			return;
		}
		Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
		for (int i = 0; i < m_states.Length; i++)
		{
			SourceState sourceState = m_states[i];
			if (sourceState == null)
			{
				continue;
			}
			LImage image = sourceState.Image;
			if (image == null)
			{
				Fail(sourceState, "源LImage已销毁。");
				toFill.Clear();
				break;
			}
			if (!image.gameObject.activeInHierarchy)
			{
				continue;
			}
			Sprite sprite = ((image.overrideSprite != null) ? image.overrideSprite : image.sprite);
			if (sprite == null)
			{
				continue;
			}
			if (ResolveSourceTexture(sprite, sourceState) != m_mainTexture || image.material != m_sharedMaterial)
			{
				Fail(sourceState, "运行时源纹理或材质变化，合并组失效：" + image.name);
				toFill.Clear();
				break;
			}
			Rect rect = image.rectTransform.rect;
			if (rect.width < 0f || rect.height < 0f)
			{
				continue;
			}
			m_scratch.Clear();
			try
			{
				s_PopulateMesh(image, m_scratch);
				ApplyModifiers(sourceState, m_scratch);
			}
			catch (Exception ex)
			{
				Fail(sourceState, "源网格生成失败：" + image.name + " " + ex.Message);
				toFill.Clear();
				break;
			}
			if (m_scratch.currentVertCount == 0)
			{
				continue;
			}
			m_vertexStream.Clear();
			m_scratch.GetUIVertexStream(m_vertexStream);
			int count = m_vertexStream.Count;
			if (count != 0)
			{
				sourceState.Matrix = worldToLocalMatrix * image.transform.localToWorldMatrix;
				float alpha = EffectiveAlpha(sourceState);
				for (int j = 0; j < count; j++)
				{
					UIVertex vertex = m_vertexStream.get_Item(j);
					vertex.position = sourceState.Matrix.MultiplyPoint3x4(vertex.position);
					ApplyVertexAlpha(ref vertex, alpha);
					m_vertexStream.set_Item(j, vertex);
				}
				int currentVertCount = toFill.currentVertCount;
				for (int k = 0; k < m_vertexStream.Count; k++)
				{
					toFill.AddVert(m_vertexStream.get_Item(k));
				}
				int currentVertCount2 = toFill.currentVertCount;
				if ((currentVertCount2 - currentVertCount) % 3 != 0)
				{
					Fail(sourceState, "源网格不是完整三角形：" + image.name);
					toFill.Clear();
					break;
				}
				for (int l = currentVertCount; l < currentVertCount2; l += 3)
				{
					toFill.AddTriangle(l, l + 1, l + 2);
				}
			}
		}
	}

	private static bool SignatureMatches(SourceState state, LImage image, Sprite sprite, Material material, float alpha, Matrix4x4 matrix, Rect rect)
	{
		if (!state.HasRenderSignature)
		{
			return false;
		}
		if (state.SignatureActive != image.gameObject.activeInHierarchy)
		{
			return false;
		}
		if ((object)state.SignatureSprite != sprite)
		{
			return false;
		}
		if (!state.SignatureColor.Equals(image.color))
		{
			return false;
		}
		if (state.SignatureAlpha != alpha)
		{
			return false;
		}
		if (state.SignatureFillAmount != image.fillAmount)
		{
			return false;
		}
		if (state.SignatureFillOrigin != image.fillOrigin)
		{
			return false;
		}
		if (state.SignatureFillMethod != (int)image.fillMethod)
		{
			return false;
		}
		if (state.SignatureFillClockwise != image.fillClockwise)
		{
			return false;
		}
		if (state.SignatureRectWidth != rect.width || state.SignatureRectHeight != rect.height)
		{
			return false;
		}
		if (!state.SignatureMatrix.Equals(matrix))
		{
			return false;
		}
		if ((object)state.SignatureMaterial != material)
		{
			return false;
		}
		if (state.SignatureType != (int)image.type)
		{
			return false;
		}
		if (state.SignaturePreserveAspect != image.preserveAspect)
		{
			return false;
		}
		if (state.SignatureFlipHorizontal != image.flipHorizontal)
		{
			return false;
		}
		if (state.SignatureFlipVertical != image.flipVertical)
		{
			return false;
		}
		if (state.SignatureCircleClip != image.circleClip)
		{
			return false;
		}
		if (state.SignatureRectClip != image.rectClip)
		{
			return false;
		}
		if (state.SignatureRoundedClip != image.roundedClip)
		{
			return false;
		}
		if (state.SignatureInverseSliced != image.inverseSliced)
		{
			return false;
		}
		if (state.SignatureUseSpriteMesh != image.useSpriteMesh)
		{
			return false;
		}
		if (state.SignatureCullNoneSprite != image.cullNoneSprite)
		{
			return false;
		}
		return ModifierSnapshotsEqual(state.SignatureModifiers, state.ModifierScratch);
	}

	private static void UpdateSignature(SourceState state, LImage image, Sprite sprite, Material material, float alpha, Matrix4x4 matrix, Rect rect)
	{
		state.HasRenderSignature = true;
		state.SignatureActive = image.gameObject.activeInHierarchy;
		state.SignatureSprite = sprite;
		state.SignatureColor = image.color;
		state.SignatureAlpha = alpha;
		state.SignatureFillAmount = image.fillAmount;
		state.SignatureFillOrigin = image.fillOrigin;
		state.SignatureFillMethod = (int)image.fillMethod;
		state.SignatureFillClockwise = image.fillClockwise;
		state.SignatureRectWidth = rect.width;
		state.SignatureRectHeight = rect.height;
		state.SignatureMatrix = matrix;
		state.SignatureMaterial = material;
		state.SignatureType = (int)image.type;
		state.SignaturePreserveAspect = image.preserveAspect;
		state.SignatureFlipHorizontal = image.flipHorizontal;
		state.SignatureFlipVertical = image.flipVertical;
		state.SignatureCircleClip = image.circleClip;
		state.SignatureRectClip = image.rectClip;
		state.SignatureRoundedClip = image.roundedClip;
		state.SignatureInverseSliced = image.inverseSliced;
		state.SignatureUseSpriteMesh = image.useSpriteMesh;
		state.SignatureCullNoneSprite = image.cullNoneSprite;
		CopyModifierSnapshot(state.ModifierScratch, state.SignatureModifiers);
	}

	private static Texture ResolveSourceTexture(Sprite sprite, SourceState state)
	{
		return sprite.texture;
	}

	private bool RebuildRuntimeState(out string failure)
	{
		EnsureCaches();
		m_hasBuilt = true;
		m_failure = null;
		m_states = null;
		m_mainTexture = null;
		m_alphaTexture = null;
		m_sharedMaterial = null;
		m_hasDynamicSource = false;
		failure = null;
		if (s_PopulateMesh == null)
		{
			failure = "无法绑定LImage.OnPopulateMesh。";
			m_failure = failure;
			return false;
		}
		if (m_sources == null || m_sources.Length == 0)
		{
			failure = "未配置LImage源。";
			m_failure = failure;
			return false;
		}
		Transform parent = base.transform.parent;
		if (parent == null)
		{
			failure = "StackLiteGraphic需要共同父节点。";
			m_failure = failure;
			return false;
		}
		bool flag = HasMaskingAncestor(base.transform);
		SourceState[] array = new SourceState[m_sources.Length];
		bool hasDynamicSource = false;
		Texture texture = null;
		Material material = null;
		Sprite sprite = null;
		for (int i = 0; i < m_sources.Length; i++)
		{
			LImage lImage = m_sources[i];
			if (lImage == null)
			{
				failure = "源LImage为空：" + i;
				break;
			}
			bool flag2 = false;
			for (int j = 0; j < i; j++)
			{
				if (m_sources[j] == lImage)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				failure = "源LImage重复：" + lImage.name;
				break;
			}
			Transform transform = lImage.transform;
			if (transform == null || !transform.IsChildOf(parent))
			{
				failure = "源不在共同父节点下：" + lImage.name;
				break;
			}
			Sprite sprite2 = ((lImage.overrideSprite != null) ? lImage.overrideSprite : lImage.sprite);
			if (sprite2 == null)
			{
				failure = "源sprite未就绪：" + lImage.name;
				break;
			}
			SourceState sourceState = new SourceState
			{
				Image = lImage
			};
			Texture texture2 = ResolveSourceTexture(sprite2, sourceState);
			if (texture2 == null)
			{
				failure = "源纹理未就绪：" + lImage.name;
				break;
			}
			if (i == 0)
			{
				texture = texture2;
				sprite = sprite2;
			}
			else if (texture != texture2)
			{
				failure = "源纹理不一致：" + lImage.name;
				break;
			}
			Material material2 = lImage.material;
			if (material2 == null)
			{
				failure = "源材质为空：" + lImage.name;
				break;
			}
			if (i == 0)
			{
				material = material2;
			}
			else if (material != material2)
			{
				failure = "源材质不一致：" + lImage.name;
				break;
			}
			if (lImage.flipHorizontal || lImage.flipVertical)
			{
				failure = "源带LImage翻转，当前合并不支持：" + lImage.name;
				break;
			}
			if (flag && !lImage.maskable)
			{
				failure = "源maskable=false与宿主裁剪不一致：" + lImage.name;
				break;
			}
			m_canvasGroupBuffer.Clear();
			bool flag3 = false;
			Transform transform2 = transform;
			while (transform2 != null)
			{
				if (transform2 == parent)
				{
					flag3 = true;
					break;
				}
				CanvasGroup component = transform2.GetComponent<CanvasGroup>();
				if (component != null)
				{
					m_canvasGroupBuffer.Add(component);
				}
				if (transform2.GetComponent<Mask>() != null || transform2.GetComponent<RectMask2D>() != null)
				{
					failure = "源位于独立Mask/RectMask2D裁剪下：" + lImage.name;
					break;
				}
				if (transform2.GetComponent<Canvas>() != null || transform2.GetComponent<SortingGroup>() != null)
				{
					failure = "源位于独立Canvas/SortingGroup：" + lImage.name;
					break;
				}
				transform2 = transform2.parent;
			}
			if (failure != null)
			{
				break;
			}
			if (!flag3)
			{
				failure = "源不在共同父节点下：" + lImage.name;
				break;
			}
			m_componentBuffer.Clear();
			lImage.GetComponents(typeof(IMeshModifier), m_componentBuffer);
			int count = m_componentBuffer.Count;
			sourceState.CanvasGroups = ((m_canvasGroupBuffer.Count == 0) ? s_NoCanvasGroups : m_canvasGroupBuffer.ToArray());
			if (count == 0)
			{
				sourceState.Modifiers = s_NoModifiers;
				sourceState.Behaviours = s_NoBehaviours;
				sourceState.ModifierScratch = s_NoModifierSnapshots;
				sourceState.SignatureModifiers = s_NoModifierSnapshots;
			}
			else
			{
				IMeshModifier[] array2 = new IMeshModifier[count];
				Behaviour[] array3 = new Behaviour[count];
				for (int k = 0; k < count; k++)
				{
					Component component2 = m_componentBuffer.get_Item(k);
					array2[k] = (IMeshModifier)component2;
					array3[k] = component2 as Behaviour;
					if (!(array2[k] is LImageVertIndexToUV1))
					{
						hasDynamicSource = true;
					}
				}
				sourceState.Modifiers = array2;
				sourceState.Behaviours = array3;
				sourceState.ModifierScratch = new ModifierSnapshot[count];
				sourceState.SignatureModifiers = new ModifierSnapshot[count];
			}
			array[i] = sourceState;
		}
		if (failure != null)
		{
			m_failure = failure;
			return false;
		}
		m_states = array;
		m_mainTexture = texture;
		m_sharedMaterial = material;
		m_alphaTexture = ((sprite != null) ? sprite.associatedAlphaSplitTexture : null);
		if (this.material != m_sharedMaterial)
		{
			this.material = m_sharedMaterial;
		}
		m_hasDynamicSource = hasDynamicSource;
		return true;
	}

	private void EnsureRuntimeState()
	{
		EnsureCaches();
		if (!m_hasBuilt)
		{
			RebuildRuntimeState(out var _);
		}
	}

	private static void ApplyModifiers(SourceState state, VertexHelper helper)
	{
		IMeshModifier[] modifiers = state.Modifiers;
		Behaviour[] behaviours = state.Behaviours;
		for (int i = 0; i < modifiers.Length; i++)
		{
			Behaviour behaviour = behaviours[i];
			if (behaviour == null || !behaviour.enabled || !behaviour.gameObject.activeInHierarchy)
			{
				continue;
			}
			IMeshModifier meshModifier = modifiers[i];
			if (meshModifier is LImageVertIndexToUV1 lImageVertIndexToUV)
			{
				UIVertex vertex = default;
				for (int j = 0; j < helper.currentVertCount; j++)
				{
					helper.PopulateUIVertex(ref vertex, j);
					Vector2 vector;
					if (lImageVertIndexToUV.useCustomUVValue)
					{
						vector = lImageVertIndexToUV.customUVValue;
					}
					else
					{
						vector = (lImageVertIndexToUV.useBattleText ? new Vector2(0f, 1.03125f - 0.0625f * lImageVertIndexToUV.TextIndex) : new Vector2(j >> 1, (j >> 1) ^ (j & 1)));
					}
					if (lImageVertIndexToUV.ChooseUVMode == LImageVertIndexToUV1.SelectionEnum.TexCoord1)
					{
						vertex.uv1 = new Vector4(vector.x, vector.y, vertex.uv1.z, vertex.uv1.w);
					}
					else
					{
						vertex.uv3 = new Vector4(vector.x, vector.y, vertex.uv3.z, vertex.uv3.w);
					}
					helper.SetUIVertex(vertex, j);
				}
			}
			else
			{
				meshModifier?.ModifyMesh(helper);
			}
		}
	}

	private static float EffectiveAlpha(SourceState state)
	{
		float num = 1f;
		CanvasGroup[] canvasGroups = state.CanvasGroups;
		foreach (CanvasGroup canvasGroup in canvasGroups)
		{
			if (!(canvasGroup == null) && canvasGroup.enabled)
			{
				num *= canvasGroup.alpha;
				if (canvasGroup.ignoreParentGroups)
				{
					break;
				}
			}
		}
		return num;
	}

	private static void ApplyVertexAlpha(ref UIVertex vertex, float alpha)
	{
		if (!(alpha >= 1f))
		{
			Color32 color = vertex.color;
			color.a = (byte)Mathf.Clamp(Mathf.RoundToInt((float)(int)color.a * alpha), 0, 255);
			vertex.color = color;
		}
	}

	private static void FillModifierSnapshot(SourceState state, ModifierSnapshot[] buffer)
	{
		if (buffer == null || buffer.Length == 0)
		{
			return;
		}
		IMeshModifier[] modifiers = state.Modifiers;
		if (modifiers == null)
		{
			return;
		}
		Behaviour[] behaviours = state.Behaviours;
		int num = ((modifiers.Length < buffer.Length) ? modifiers.Length : buffer.Length);
		for (int i = 0; i < num; i++)
		{
			LImageVertIndexToUV1 lImageVertIndexToUV = modifiers[i] as LImageVertIndexToUV1;
			if (lImageVertIndexToUV == null)
			{
				buffer[i] = new ModifierSnapshot
				{
					Mode = -1
				};
				continue;
			}
			Behaviour behaviour = ((behaviours != null && i < behaviours.Length) ? behaviours[i] : null);
			buffer[i] = new ModifierSnapshot
			{
				Active = (behaviour == null || (behaviour.enabled && behaviour.gameObject.activeInHierarchy)),
				Mode = (int)lImageVertIndexToUV.ChooseUVMode,
				CustomUV = lImageVertIndexToUV.useCustomUVValue,
				CustomValue = lImageVertIndexToUV.customUVValue,
				BattleText = lImageVertIndexToUV.useBattleText,
				TextIndex = lImageVertIndexToUV.TextIndex
			};
		}
	}

	private static void CopyModifierSnapshot(ModifierSnapshot[] source, ModifierSnapshot[] destination)
	{
		if (source != null && destination != null && source != destination)
		{
			int num = ((source.Length < destination.Length) ? source.Length : destination.Length);
			for (int i = 0; i < num; i++)
			{
				destination[i] = source[i];
			}
		}
	}

	private static bool ModifierSnapshotsEqual(ModifierSnapshot[] left, ModifierSnapshot[] right)
	{
		if (left == right)
		{
			return true;
		}
		if (left == null || right == null || left.Length != right.Length)
		{
			return false;
		}
		for (int i = 0; i < left.Length; i++)
		{
			ModifierSnapshot modifierSnapshot = left[i];
			ModifierSnapshot modifierSnapshot2 = right[i];
			if (modifierSnapshot.Active != modifierSnapshot2.Active || modifierSnapshot.Mode != modifierSnapshot2.Mode || modifierSnapshot.CustomUV != modifierSnapshot2.CustomUV || modifierSnapshot.CustomValue.x != modifierSnapshot2.CustomValue.x || modifierSnapshot.CustomValue.y != modifierSnapshot2.CustomValue.y || modifierSnapshot.BattleText != modifierSnapshot2.BattleText || modifierSnapshot.TextIndex != modifierSnapshot2.TextIndex)
			{
				return false;
			}
		}
		return true;
	}

	private static bool HasMaskingAncestor(Transform current)
	{
		while (current != null)
		{
			if (current.GetComponent<Mask>() != null || current.GetComponent<RectMask2D>() != null)
			{
				return true;
			}
			current = current.parent;
		}
		return false;
	}

	private void Fail(SourceState state, string message)
	{
		if (m_failure == null)
		{
			m_failure = message;
			if (state != null)
			{
				state.Failure = message;
			}
			GetComponentInParent<StackLiteInstance>()?.RefreshGraphics();
		}
	}

	private void EnsureCaches()
	{
		if (m_scratch == null)
		{
			m_scratch = new VertexHelper();
		}
		if (m_vertexStream == null)
		{
			m_vertexStream = new List<UIVertex>(256);
		}
		if (m_componentBuffer == null)
		{
			m_componentBuffer = new List<Component>(8);
		}
		if (m_canvasGroupBuffer == null)
		{
			m_canvasGroupBuffer = new List<CanvasGroup>(4);
		}
	}

	private static Action<LImage, VertexHelper> CreatePopulateMeshDelegate()
	{
		try
		{
			MethodInfo method = typeof(LImage).GetMethod("OnPopulateMesh", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(VertexHelper) }, null);
			if (method == null || method.ReturnType != typeof(void))
			{
				return null;
			}
			return (Action<LImage, VertexHelper>)Delegate.CreateDelegate(typeof(Action<LImage, VertexHelper>), null, method, throwOnBindFailure: true);
		}
		catch
		{
			return null;
		}
	}
}
