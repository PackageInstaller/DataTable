using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[ExecuteAlways]
[DisallowMultipleComponent]
public class ExpressionManager : MonoBehaviour
{
	[Serializable]
	public class BlendShapeParam
	{
		[Tooltip("所属Renderer名称")]
		public string sourceName;

		[Tooltip("BlendShape名称")]
		public string blendShapeName;

		[Tooltip("BlendShape索引")]
		public int blendShapeIndex = -1;

		[Range(0f, 100f)]
		[Tooltip("BlendShape权重值 (0-100)")]
		public float weight;
	}

	[Serializable]
	public class EmojiTarget
	{
		[Tooltip("用于修改材质贴图的Renderer")]
		public Renderer renderer;

		[Tooltip("使用的材质索引（sharedMaterials数组下标）")]
		public int materialIndex;

		[Tooltip("贴图参数列表（自动从材质同步）")]
		public List<TextureParam> textureParams = new List<TextureParam>();

		[NonSerialized]
		public MaterialPropertyBlock previewBlock;
	}

	[Serializable]
	public class TextureParam
	{
		[Tooltip("Shader中的贴图属性名（如 _MainTex、_BaseMap）")]
		public string propertyName = "_MainTex";

		[Tooltip("Shader中可读的属性显示名")]
		public string displayName;

		[Tooltip("当前贴图")]
		public Texture texture;

		[Tooltip("贴图Tiling")]
		public Vector2 tiling = Vector2.one;

		[Tooltip("贴图Offset")]
		public Vector2 offset = Vector2.zero;

		[Tooltip("贴图索引（根据贴图文件名后缀自动计算）")]
		public int index;

		[Tooltip("深度偏移")]
		public float depthOffset = -0.05f;

		[Tooltip("旋转角度")]
		public float rotate;

		[Tooltip("底部缩放")]
		public float scaleBottom = 1f;

		[Tooltip("左侧缩放")]
		public float scaleLeft = 1f;

		[Tooltip("右侧缩放")]
		public float scaleRight = 1f;

		[Tooltip("顶部缩放")]
		public float scaleTop = 1f;

		[Tooltip("X轴平移")]
		public float translateX;

		[Tooltip("Y轴平移")]
		public float translateY;

		[Tooltip("透明度")]
		public float transparency = 1f;
	}

	[Serializable]
	public class MaterialExpressionTarget
	{
		[Tooltip("目标类型：Eye 修改 mesh_eye 的瞳孔属性，Head 修改 mesh_head 的表情遮罩属性")]
		public ExpressionPresetAsset.MatExprTargetType targetType;

		[Tooltip("用于修改材质贴图的Renderer")]
		public Renderer renderer;

		[Tooltip("使用的材质索引（sharedMaterials数组下标）")]
		public int materialIndex;

		[Tooltip("瞳孔高光贴图（_HighLightTex3），指认后自动将 _Layer3Mode 设为 1")]
		public TextureParam pupilTextureParam = new TextureParam();

		[Tooltip("瞳孔贴图缩放（_ExpressionScale3）")]
		public float pupilScale = 1f;

		[Tooltip("瞳孔贴图旋转角度（_RotateAngle3），取值 -180~180")]
		public float pupilRotateAngle;

		[Tooltip("瞳孔表情混合强度（_ExpressionIntensity），取值 0~2")]
		public float pupilExpressionIntensity = 1f;

		[Tooltip("是否开启表情颜色遮罩（_ExpressionColorMask）")]
		public bool enableExpressionColorMask;

		[Tooltip("遮罩贴图采样通道（_ExpressionMaskChannel）")]
		public ExpressionPresetAsset.ExpressionMaskChannel expressionMaskChannel;

		[Tooltip("表情遮罩强度（_ExpressionMaskIntensity）")]
		public float expressionMaskIntensity;

		[Tooltip("表情遮罩着色（_ExpressionMaskColor），shader 侧只取 rgb")]
		public Color expressionMaskColor = Color.white;

		[NonSerialized]
		public MaterialPropertyBlock previewBlock;
	}

	[Header("BlendShape Mesh - 动态列表（仅预览）")]
	[Tooltip("用于调整BlendShape的SkinnedMeshRenderer列表（用户手动指认），仅作用于实例权重，不修改Mesh资产")]
	public List<SkinnedMeshRenderer> blendShapeMeshList = new List<SkinnedMeshRenderer>();

	[Tooltip("BlendShape参数列表（自动从Head和Eyelash同步）")]
	public List<BlendShapeParam> blendShapeParams = new List<BlendShapeParam>();

	[Header("颜表情 列表 - 材质贴图修改（仅预览）")]
	[Tooltip("颜表情子对象下的Mesh列表。通过 MaterialPropertyBlock 实现预览，不修改原材质")]
	public List<EmojiTarget> emojiList = new List<EmojiTarget>();

	[Header("材质表情 - _HighLightTex3 / _ExpressionScale3 / _RotateAngle3 / _ExpressionIntensity（仅预览）")]
	[Tooltip("材质表情列表，默认目标 mesh_eye；通过 MaterialPropertyBlock 预览，不修改原材质")]
	public List<MaterialExpressionTarget> materialExpressionList = new List<MaterialExpressionTarget>();

	private static readonly int s_HighLightTex3 = Shader.PropertyToID("_HighLightTex3");

	private static readonly int s_ExpressionScale3 = Shader.PropertyToID("_ExpressionScale3");

	private static readonly int s_RotateAngle3 = Shader.PropertyToID("_RotateAngle3");

	private static readonly int s_ExpressionIntensity = Shader.PropertyToID("_ExpressionIntensity");

	private static readonly int s_Layer3Mode = Shader.PropertyToID("_Layer3Mode");

	private static readonly int s_ExpressionColorMask = Shader.PropertyToID("_ExpressionColorMask");

	private static readonly int s_ExpressionMaskChannel = Shader.PropertyToID("_ExpressionMaskChannel");

	private static readonly int s_ExpressionMaskIntensity = Shader.PropertyToID("_ExpressionMaskIntensity");

	private static readonly int s_ExpressionMaskColor = Shader.PropertyToID("_ExpressionMaskColor");

	private static readonly int s_TranslateX = Shader.PropertyToID("_TranslateX");

	private static readonly int s_TranslateY = Shader.PropertyToID("_TranslateY");

	private static readonly int s_Rotate = Shader.PropertyToID("_Rotate");

	private static readonly int s_ScaleTop = Shader.PropertyToID("_ScaleTop");

	private static readonly int s_ScaleBottom = Shader.PropertyToID("_ScaleBottom");

	private static readonly int s_ScaleLeft = Shader.PropertyToID("_ScaleLeft");

	private static readonly int s_ScaleRight = Shader.PropertyToID("_ScaleRight");

	private static readonly int s_DepthOffset = Shader.PropertyToID("_Offset");

	private static readonly int s_Transparency = Shader.PropertyToID("_Transparency");

	[HideInInspector]
	public string genusID = "";

	[HideInInspector]
	public string subgenusID = "";

	[HideInInspector]
	public string avatarID = "";

	[HideInInspector]
	public string saveFolderPath = "Assets/ResourcesAssets/Character/Part/Presets";

	[HideInInspector]
	public string saveFileName = "AdjustPreset";

	[Tooltip("已加载/保存的Preset资产（可拖入来加载）")]
	public ExpressionPresetAsset presetAsset;

	[Tooltip("当前选中的配置索引")]
	public int selectedPresetIndex;

	[NonSerialized]
	private Dictionary<SkinnedMeshRenderer, float[]> _blendShapeSnapshotMap = new Dictionary<SkinnedMeshRenderer, float[]>();

	[NonSerialized]
	private Dictionary<GameObject, bool> _originalMeshActive = new Dictionary<GameObject, bool>();

	[NonSerialized]
	private Transform _expressionRoot;

	[NonSerialized]
	private bool _expressionRootOriginalActive;

	[NonSerialized]
	private CustomMatGenMono _customMatGenMono;

	private void OnEnable()
	{
		SnapshotBlendShapeWeights();
		ApplyAllBlendShape();
		ApplyAllTexture();
		ApplyAllMaterialExpression();
	}

	private void OnDisable()
	{
		RestoreBlendShapeWeights();
		ClearAllTexturePreview();
		ClearAllMaterialExpressionPreview();
	}

	private void OnDestroy()
	{
		RestoreBlendShapeWeights();
		ClearAllTexturePreview();
		ClearAllMaterialExpressionPreview();
	}

	private SkinnedMeshRenderer GetBlendShapeRenderer(string sourceName)
	{
		if (string.IsNullOrEmpty(sourceName))
		{
			return null;
		}
		for (int i = 0; i < blendShapeMeshList.Count; i++)
		{
			if (blendShapeMeshList.get_Item(i) != null && blendShapeMeshList.get_Item(i).name == sourceName)
			{
				return blendShapeMeshList.get_Item(i);
			}
		}
		return null;
	}

	public void SnapshotBlendShapeWeights()
	{
		_blendShapeSnapshotMap.Clear();
		for (int i = 0; i < blendShapeMeshList.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = blendShapeMeshList.get_Item(i);
			if (!(skinnedMeshRenderer == null) && !(skinnedMeshRenderer.sharedMesh == null))
			{
				int blendShapeCount = skinnedMeshRenderer.sharedMesh.blendShapeCount;
				float[] array = new float[blendShapeCount];
				for (int j = 0; j < blendShapeCount; j++)
				{
					array[j] = skinnedMeshRenderer.GetBlendShapeWeight(j);
				}
				_blendShapeSnapshotMap.set_Item(skinnedMeshRenderer, array);
			}
		}
	}

	public void RestoreBlendShapeWeights()
	{
		foreach (KeyValuePair<SkinnedMeshRenderer, float[]> item in _blendShapeSnapshotMap)
		{
			SkinnedMeshRenderer key = item.Key;
			float[] value = item.Value;
			if (!(key == null) && !(key.sharedMesh == null))
			{
				int num = Mathf.Min(key.sharedMesh.blendShapeCount, value.Length);
				for (int i = 0; i < num; i++)
				{
					key.SetBlendShapeWeight(i, value[i]);
				}
			}
		}
	}

	public void ApplyBlendShape(int paramIndex)
	{
		if (paramIndex < 0 || paramIndex >= blendShapeParams.Count)
		{
			return;
		}
		BlendShapeParam blendShapeParam = blendShapeParams.get_Item(paramIndex);
		SkinnedMeshRenderer blendShapeRenderer = GetBlendShapeRenderer(blendShapeParam.sourceName);
		if (!(blendShapeRenderer == null) && !(blendShapeRenderer.sharedMesh == null))
		{
			int blendShapeCount = blendShapeRenderer.sharedMesh.blendShapeCount;
			if (blendShapeParam.blendShapeIndex >= 0 && blendShapeParam.blendShapeIndex < blendShapeCount)
			{
				blendShapeRenderer.SetBlendShapeWeight(blendShapeParam.blendShapeIndex, blendShapeParam.weight);
			}
		}
	}

	public void ApplyAllBlendShape()
	{
		for (int i = 0; i < blendShapeParams.Count; i++)
		{
			BlendShapeParam blendShapeParam = blendShapeParams.get_Item(i);
			SkinnedMeshRenderer blendShapeRenderer = GetBlendShapeRenderer(blendShapeParam.sourceName);
			if (!(blendShapeRenderer == null) && !(blendShapeRenderer.sharedMesh == null))
			{
				int blendShapeCount = blendShapeRenderer.sharedMesh.blendShapeCount;
				if (blendShapeParam.blendShapeIndex >= 0 && blendShapeParam.blendShapeIndex < blendShapeCount)
				{
					blendShapeRenderer.SetBlendShapeWeight(blendShapeParam.blendShapeIndex, blendShapeParam.weight);
				}
			}
		}
	}

	public void RefreshBlendShapeParams()
	{
		RestoreBlendShapeWeights();
		List<BlendShapeParam> list = new List<BlendShapeParam>();
		SnapshotBlendShapeWeights();
		for (int i = 0; i < blendShapeMeshList.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = blendShapeMeshList.get_Item(i);
			if (skinnedMeshRenderer == null || skinnedMeshRenderer.sharedMesh == null)
			{
				continue;
			}
			Mesh sharedMesh = skinnedMeshRenderer.sharedMesh;
			int blendShapeCount = sharedMesh.blendShapeCount;
			string srcName = skinnedMeshRenderer.name;
			for (int j = 0; j < blendShapeCount; j++)
			{
				string shapeName = sharedMesh.GetBlendShapeName(j);
				float blendShapeWeight = skinnedMeshRenderer.GetBlendShapeWeight(j);
				BlendShapeParam blendShapeParam = blendShapeParams.Find((BlendShapeParam p) => p.sourceName == srcName && (p.blendShapeIndex == j || p.blendShapeName == shapeName));
				list.Add(new BlendShapeParam
				{
					sourceName = srcName,
					blendShapeName = shapeName,
					blendShapeIndex = j,
					weight = (blendShapeParam?.weight ?? blendShapeWeight)
				});
			}
		}
		blendShapeParams = list;
	}

	public void ResetBlendShapeToOriginal()
	{
		RestoreBlendShapeWeights();
		for (int i = 0; i < blendShapeParams.Count; i++)
		{
			BlendShapeParam blendShapeParam = blendShapeParams.get_Item(i);
			SkinnedMeshRenderer blendShapeRenderer = GetBlendShapeRenderer(blendShapeParam.sourceName);
			float[] value;
			if (blendShapeRenderer == null || blendShapeRenderer.sharedMesh == null)
			{
				blendShapeParam.weight = 0f;
			}
			else if (_blendShapeSnapshotMap.TryGetValue(blendShapeRenderer, out value) && blendShapeParam.blendShapeIndex >= 0 && blendShapeParam.blendShapeIndex < value.Length)
			{
				blendShapeParam.weight = value[blendShapeParam.blendShapeIndex];
			}
			else
			{
				blendShapeParam.weight = 0f;
			}
		}
	}

	public Material GetTargetMaterial(int expressionIndex)
	{
		if (expressionIndex < 0 || expressionIndex >= emojiList.Count)
		{
			return null;
		}
		return GetTargetMaterial(emojiList.get_Item(expressionIndex));
	}

	public Material GetTargetMaterial(EmojiTarget target)
	{
		if (target == null || target.renderer == null)
		{
			return null;
		}
		Material[] sharedMaterials = target.renderer.sharedMaterials;
		if (sharedMaterials == null || sharedMaterials.Length == 0)
		{
			return null;
		}
		if (target.materialIndex < 0 || target.materialIndex >= sharedMaterials.Length)
		{
			return null;
		}
		return sharedMaterials[target.materialIndex];
	}

	private MaterialPropertyBlock GetOrCreateBlock(EmojiTarget target)
	{
		if (target == null || target.renderer == null)
		{
			return null;
		}
		if (target.previewBlock == null)
		{
			target.previewBlock = new MaterialPropertyBlock();
		}
		target.renderer.AZGetPropertyBlock("ExpressionManager", target.previewBlock, target.materialIndex);
		return target.previewBlock;
	}

	public void ApplyTexture(int expressionIndex, int paramIndex)
	{
		if (expressionIndex < 0 || expressionIndex >= emojiList.Count)
		{
			return;
		}
		EmojiTarget emojiTarget = emojiList.get_Item(expressionIndex);
		if (emojiTarget.renderer == null)
		{
			return;
		}
		Material targetMaterial = GetTargetMaterial(emojiTarget);
		if (targetMaterial == null || paramIndex < 0 || paramIndex >= emojiTarget.textureParams.Count)
		{
			return;
		}
		TextureParam textureParam = emojiTarget.textureParams.get_Item(paramIndex);
		if (string.IsNullOrEmpty(textureParam.propertyName) || !targetMaterial.HasProperty(textureParam.propertyName))
		{
			return;
		}
		MaterialPropertyBlock orCreateBlock = GetOrCreateBlock(emojiTarget);
		if (orCreateBlock != null)
		{
			if (textureParam.texture != null)
			{
				orCreateBlock.SetTexture(textureParam.propertyName, textureParam.texture);
			}
			orCreateBlock.SetVector(value: new Vector4(textureParam.tiling.x, textureParam.tiling.y, textureParam.offset.x, textureParam.offset.y), name: textureParam.propertyName + "_ST");
			ApplyTextureTransformParams(orCreateBlock, textureParam);
			emojiTarget.renderer.AZSetPropertyBlock("ExpressionManager", orCreateBlock, emojiTarget.materialIndex);
			UpdateExpressionVisibility();
		}
	}

	public void ApplyAllTexture()
	{
		for (int i = 0; i < emojiList.Count; i++)
		{
			EmojiTarget emojiTarget = emojiList.get_Item(i);
			if (emojiTarget == null || emojiTarget.renderer == null)
			{
				continue;
			}
			Material targetMaterial = GetTargetMaterial(emojiTarget);
			if (targetMaterial == null)
			{
				continue;
			}
			MaterialPropertyBlock orCreateBlock = GetOrCreateBlock(emojiTarget);
			if (orCreateBlock == null)
			{
				continue;
			}
			for (int j = 0; j < emojiTarget.textureParams.Count; j++)
			{
				TextureParam textureParam = emojiTarget.textureParams.get_Item(j);
				if (!string.IsNullOrEmpty(textureParam.propertyName) && targetMaterial.HasProperty(textureParam.propertyName))
				{
					if (textureParam.texture != null)
					{
						orCreateBlock.SetTexture(textureParam.propertyName, textureParam.texture);
					}
					orCreateBlock.SetVector(value: new Vector4(textureParam.tiling.x, textureParam.tiling.y, textureParam.offset.x, textureParam.offset.y), name: textureParam.propertyName + "_ST");
					ApplyTextureTransformParams(orCreateBlock, textureParam);
				}
			}
			emojiTarget.renderer.AZSetPropertyBlock("ExpressionManager", orCreateBlock, emojiTarget.materialIndex);
		}
		UpdateExpressionVisibility();
	}

	private static void ApplyTextureTransformParams(MaterialPropertyBlock block, TextureParam param)
	{
		block.SetFloat(s_TranslateX, param.translateX);
		block.SetFloat(s_TranslateY, param.translateY);
		block.SetFloat(s_Rotate, param.rotate);
		block.SetFloat(s_ScaleTop, param.scaleTop);
		block.SetFloat(s_ScaleBottom, param.scaleBottom);
		block.SetFloat(s_ScaleLeft, param.scaleLeft);
		block.SetFloat(s_ScaleRight, param.scaleRight);
		block.SetFloat(s_DepthOffset, param.depthOffset);
		block.SetFloat(s_Transparency, param.transparency);
	}

	public void ClearTexturePreview(int expressionIndex)
	{
		if (expressionIndex < 0 || expressionIndex >= emojiList.Count)
		{
			return;
		}
		EmojiTarget emojiTarget = emojiList.get_Item(expressionIndex);
		if (emojiTarget != null && !(emojiTarget.renderer == null))
		{
			if (emojiTarget.previewBlock == null)
			{
				emojiTarget.previewBlock = new MaterialPropertyBlock();
			}
			emojiTarget.previewBlock.Clear();
			emojiTarget.renderer.AZSetPropertyBlock("ExpressionManager", emojiTarget.previewBlock, emojiTarget.materialIndex);
			for (int i = 0; i < emojiTarget.textureParams.Count; i++)
			{
				emojiTarget.textureParams.get_Item(i).texture = null;
			}
			UpdateExpressionVisibility();
		}
	}

	public void ClearAllTexturePreview()
	{
		for (int i = 0; i < emojiList.Count; i++)
		{
			ClearTexturePreview(i);
		}
		RestoreExpressionVisibility();
	}

	private void UpdateExpressionVisibility()
	{
		foreach (KeyValuePair<GameObject, bool> item in _originalMeshActive)
		{
			if (item.Key != null)
			{
				item.Key.SetActive(value: false);
			}
		}
		for (int i = 0; i < emojiList.Count; i++)
		{
			EmojiTarget emojiTarget = emojiList.get_Item(i);
			if (emojiTarget == null || emojiTarget.renderer == null)
			{
				continue;
			}
			GameObject gameObject = emojiTarget.renderer.gameObject;
			if (!_originalMeshActive.ContainsKey(gameObject))
			{
				_originalMeshActive.set_Item(gameObject, gameObject.activeSelf);
			}
			bool active = false;
			for (int j = 0; j < emojiTarget.textureParams.Count; j++)
			{
				if (emojiTarget.textureParams.get_Item(j).texture != null)
				{
					active = true;
					break;
				}
			}
			gameObject.SetActive(active);
		}
		if (!(_expressionRoot != null) || _expressionRoot.gameObject.activeSelf)
		{
			return;
		}
		bool flag = false;
		for (int k = 0; k < emojiList.Count; k++)
		{
			EmojiTarget emojiTarget2 = emojiList.get_Item(k);
			if (emojiTarget2 != null && emojiTarget2.renderer != null && emojiTarget2.renderer.gameObject.activeSelf)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_expressionRoot.gameObject.SetActive(value: true);
		}
	}

	public void RestoreExpressionVisibility()
	{
		foreach (KeyValuePair<GameObject, bool> item in _originalMeshActive)
		{
			if (item.Key != null)
			{
				item.Key.SetActive(item.Value);
			}
		}
		_originalMeshActive.Clear();
		if (_expressionRoot != null)
		{
			_expressionRoot.gameObject.SetActive(_expressionRootOriginalActive);
		}
	}

	private MaterialPropertyBlock GetOrCreateMatExprBlock(MaterialExpressionTarget target)
	{
		if (target == null || target.renderer == null)
		{
			return null;
		}
		if (target.previewBlock == null)
		{
			target.previewBlock = new MaterialPropertyBlock();
		}
		target.renderer.AZGetPropertyBlock("ExpressionManager", target.previewBlock, target.materialIndex);
		return target.previewBlock;
	}

	public void ApplyMaterialExpression(int index)
	{
		if (index < 0 || index >= materialExpressionList.Count)
		{
			return;
		}
		MaterialExpressionTarget materialExpressionTarget = materialExpressionList.get_Item(index);
		if (materialExpressionTarget == null || materialExpressionTarget.renderer == null)
		{
			return;
		}
		MaterialPropertyBlock orCreateMatExprBlock = GetOrCreateMatExprBlock(materialExpressionTarget);
		if (orCreateMatExprBlock == null)
		{
			return;
		}
		if (materialExpressionTarget.targetType == ExpressionPresetAsset.MatExprTargetType.Eye)
		{
			if (materialExpressionTarget.pupilTextureParam.texture != null)
			{
				orCreateMatExprBlock.SetTexture(s_HighLightTex3, materialExpressionTarget.pupilTextureParam.texture);
				orCreateMatExprBlock.SetFloat(s_Layer3Mode, 1f);
			}
			else
			{
				orCreateMatExprBlock.SetFloat(s_Layer3Mode, 0f);
			}
			orCreateMatExprBlock.SetFloat(s_ExpressionScale3, materialExpressionTarget.pupilScale);
			orCreateMatExprBlock.SetFloat(s_RotateAngle3, materialExpressionTarget.pupilRotateAngle);
			orCreateMatExprBlock.SetFloat(s_ExpressionIntensity, materialExpressionTarget.pupilExpressionIntensity);
		}
		else
		{
			orCreateMatExprBlock.SetFloat(s_ExpressionColorMask, materialExpressionTarget.enableExpressionColorMask ? 1f : 0f);
			orCreateMatExprBlock.SetFloat(s_ExpressionMaskChannel, (float)materialExpressionTarget.expressionMaskChannel);
			orCreateMatExprBlock.SetFloat(s_ExpressionMaskIntensity, materialExpressionTarget.expressionMaskIntensity);
			orCreateMatExprBlock.SetColor(s_ExpressionMaskColor, materialExpressionTarget.expressionMaskColor);
		}
		materialExpressionTarget.renderer.AZSetPropertyBlock("ExpressionManager", orCreateMatExprBlock, materialExpressionTarget.materialIndex);
	}

	public void ApplyAllMaterialExpression()
	{
		for (int i = 0; i < materialExpressionList.Count; i++)
		{
			ApplyMaterialExpression(i);
		}
	}

	public void ClearMaterialExpressionPreview(int index)
	{
		if (index < 0 || index >= materialExpressionList.Count)
		{
			return;
		}
		MaterialExpressionTarget materialExpressionTarget = materialExpressionList.get_Item(index);
		if (materialExpressionTarget == null || materialExpressionTarget.renderer == null)
		{
			return;
		}
		if (materialExpressionTarget.previewBlock == null)
		{
			materialExpressionTarget.previewBlock = new MaterialPropertyBlock();
		}
		materialExpressionTarget.renderer.AZGetPropertyBlock("ExpressionManager", materialExpressionTarget.previewBlock, materialExpressionTarget.materialIndex);
		Material material = null;
		if (materialExpressionTarget.renderer.sharedMaterials != null && materialExpressionTarget.materialIndex < materialExpressionTarget.renderer.sharedMaterials.Length)
		{
			material = materialExpressionTarget.renderer.sharedMaterials[materialExpressionTarget.materialIndex];
		}
		if (materialExpressionTarget.targetType == ExpressionPresetAsset.MatExprTargetType.Eye)
		{
			if (material != null && material.HasProperty("_HighLightTex3"))
			{
				materialExpressionTarget.previewBlock.SetTexture(s_HighLightTex3, material.GetTexture("_HighLightTex3") ?? Texture2D.blackTexture);
			}
			materialExpressionTarget.previewBlock.SetFloat(s_ExpressionScale3, (material != null && material.HasProperty("_ExpressionScale3")) ? material.GetFloat("_ExpressionScale3") : 1f);
			materialExpressionTarget.previewBlock.SetFloat(s_RotateAngle3, (material != null && material.HasProperty("_RotateAngle3")) ? material.GetFloat("_RotateAngle3") : 0f);
			materialExpressionTarget.previewBlock.SetFloat(s_ExpressionIntensity, (material != null && material.HasProperty("_ExpressionIntensity")) ? material.GetFloat("_ExpressionIntensity") : 1f);
			materialExpressionTarget.previewBlock.SetFloat(s_Layer3Mode, (material != null && material.HasProperty("_Layer3Mode")) ? material.GetFloat("_Layer3Mode") : 0f);
			materialExpressionTarget.pupilTextureParam.texture = null;
			materialExpressionTarget.pupilScale = 1f;
			materialExpressionTarget.pupilRotateAngle = 0f;
			materialExpressionTarget.pupilExpressionIntensity = 1f;
		}
		else
		{
			materialExpressionTarget.previewBlock.SetFloat(s_ExpressionColorMask, (material != null && material.HasProperty("_ExpressionColorMask")) ? material.GetFloat("_ExpressionColorMask") : 0f);
			materialExpressionTarget.previewBlock.SetFloat(s_ExpressionMaskChannel, (material != null && material.HasProperty("_ExpressionMaskChannel")) ? material.GetFloat("_ExpressionMaskChannel") : 0f);
			materialExpressionTarget.previewBlock.SetFloat(s_ExpressionMaskIntensity, (material != null && material.HasProperty("_ExpressionMaskIntensity")) ? material.GetFloat("_ExpressionMaskIntensity") : 0f);
			materialExpressionTarget.previewBlock.SetColor(s_ExpressionMaskColor, (material != null && material.HasProperty("_ExpressionMaskColor")) ? material.GetColor("_ExpressionMaskColor") : Color.white);
			materialExpressionTarget.enableExpressionColorMask = false;
			materialExpressionTarget.expressionMaskChannel = ExpressionPresetAsset.ExpressionMaskChannel.R;
			materialExpressionTarget.expressionMaskIntensity = 0f;
			materialExpressionTarget.expressionMaskColor = Color.white;
		}
		materialExpressionTarget.renderer.AZSetPropertyBlock("ExpressionManager", materialExpressionTarget.previewBlock, materialExpressionTarget.materialIndex);
	}

	public void ClearAllMaterialExpressionPreview()
	{
		for (int i = 0; i < materialExpressionList.Count; i++)
		{
			ClearMaterialExpressionPreview(i);
		}
	}

	public void RefreshTextureParams(int expressionIndex)
	{
		if (expressionIndex >= 0 && expressionIndex < emojiList.Count)
		{
			EmojiTarget emojiTarget = emojiList.get_Item(expressionIndex);
			ClearTexturePreview(expressionIndex);
			List<TextureParam> textureParams = new List<TextureParam>();
			Material targetMaterial = GetTargetMaterial(emojiTarget);
			if (!(targetMaterial == null))
			{
				_ = targetMaterial.shader == null;
			}
			emojiTarget.textureParams = textureParams;
		}
	}

	public void RefreshAllTextureParams()
	{
		for (int i = 0; i < emojiList.Count; i++)
		{
			RefreshTextureParams(i);
		}
	}
}
