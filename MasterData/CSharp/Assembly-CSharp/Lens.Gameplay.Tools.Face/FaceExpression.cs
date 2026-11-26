using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Tools.Face;

[ExecuteInEditMode]
[ControlExecuteInEditor]
public class FaceExpression : MonoBehaviour
{
	public const string C_CHEEK_NODE_NAME = "mesh_exp_cheek";

	public const string C_LEFT_EYE_NODE_NAME = "mesh_exp_eyel";

	public const string C_RIGHT_EYE_NODE_NAME = "mesh_exp_eyer";

	public const string C_MOUTH_NODE_NAME = "mesh_exp_mouth";

	private const string C_EYE_NODE_NAME = "mesh_eye";

	private const string C_EYEL_NODE_NAME = "mesh_eyel";

	private const string C_EYER_NODE_NAME = "mesh_eyer";

	private const string C_EYES_SHADER_NAME = "Lens Render Pipeline/Character/Eyes";

	private const string C_PUPIL_TEXTURE_BASE_PATH = "Assets/ResourcesAssets/Character/Expression/Human/Common/Pupil";

	private const string C_HEAD_NODE_NAME = "mesh_head";

	private const string C_MAINHEAD_NODE_NAME = "mesh_eyelash";

	private const string C_BODY09_NODE_NAME = "mesh_body09";

	private const string C_HEAD_SHADER_NAME = "Lens Render Pipeline/Character/NewFace";

	private const string C_FACE_PROPERTY_BLOCK_OWNER = "FaceExpression";

	private static readonly int m_highLightTex3 = Shader.PropertyToID("_HighLightTex3");

	private static readonly int m_layer3Mode = Shader.PropertyToID("_Layer3Mode");

	private static readonly int m_expressionScale3Id = Shader.PropertyToID("_ExpressionScale3");

	private static readonly int m_rotateAngle3Id = Shader.PropertyToID("_RotateAngle3");

	private static readonly int m_expressionIntensityId = Shader.PropertyToID("_ExpressionIntensity");

	private static readonly int m_highlightIntensity3 = Shader.PropertyToID("_HighlightIntensity3");

	private static readonly int m_faceBlusher = Shader.PropertyToID("_FaceBlusher");

	public static readonly int m_expressionColorMask = Shader.PropertyToID("_ExpressionColorMask");

	public static readonly int m_expressionMaskIntensity = Shader.PropertyToID("_ExpressionMaskIntensity");

	public static readonly int m_expressionMaskColor = Shader.PropertyToID("_ExpressionMaskColor");

	public static readonly int m_expressionMaskChannel = Shader.PropertyToID("_ExpressionMaskChannel");

	public string genus;

	public string subgenus;

	public string character;

	public bool isCommon = true;

	public Transform2dPart cheek_m;

	public Transform2dPart eye_l;

	public Transform2dPart eye_r;

	public Transform2dPart mouth_m;

	private int pupilTextureIndex = -1;

	private float expressionScale3 = 1f;

	private float rotateAngle3;

	private float expressionIntensity = 1f;

	private bool faceBlusherEnabled;

	private bool enableExpressionMaskColor;

	private float expressionMaskIntensity;

	private Color expressionMaskColor = Color.white;

	private float expressionMaskChannel;

	private bool m_BindingTried;

	private bool m_PupilFaceBindingTried;

	private BiologyAvatar m_biologyAvatar;

	private List<SkinnedMeshRenderer> m_eyeRenderers = new List<SkinnedMeshRenderer>();

	private SkinnedMeshRenderer m_faceRenderer;

	private AssetOperation m_pupilTextureHandle;

	private int m_lastPupilTexIndex = -1;

	private float m_lastExpressionScale3 = 1f;

	private float m_lastRotateAngle3;

	private float m_lastExpressionIntensity = 1f;

	private bool m_lastExpressionColorMask;

	private float m_lastMaskIntensity;

	private Color m_lastMaskColor = Color.white;

	private float m_lastMaskChannel;

	private bool m_lastFaceBlusher;

	private bool m_pupilEverModified;

	private bool m_faceEverModified;

	protected Material m_pupilMat;

	private MaterialPropertyBlock m_faceMatPropBlock;

	private static readonly Dictionary<EmojiTransformSource, int> s_EmojiTransformPriority = new Dictionary<EmojiTransformSource, int>
	{
		{
			EmojiTransformSource.Expression,
			100
		},
		{
			EmojiTransformSource.Emoji,
			200
		}
	};

	private Dictionary<EmojiPropertyKey, Dictionary<EmojiTransformSource, float>> m_EmojiTransformValues = new Dictionary<EmojiPropertyKey, Dictionary<EmojiTransformSource, float>>();

	private int m_MouthOrgLayer = -1;

	private int m_LeftEyeOrgLayer = -1;

	private int m_RightEyeOrgLayer = -1;

	private int m_CheekOrgLayer = -1;

	private void Awake()
	{
		m_BindingTried = false;
		m_PupilFaceBindingTried = false;
		InitBindings();
		InitBiologyAvatar();
	}

	private void OnEnable()
	{
		WorldProxy.GetInstance()?.RegisterMonoLateUpdate<FaceExpression>(OnLateUpdate);
	}

	private void OnDisable()
	{
		WorldProxy.GetInstance()?.DeregisterMonoLateUpdate<FaceExpression>(OnLateUpdate);
	}

	private void OnDestroy()
	{
		WorldProxy.GetInstance()?.DeregisterMonoLateUpdate<FaceExpression>(OnLateUpdate);
		ResetBiologyAvatar();
		Release();
		ReleasePupil();
		ResetFace();
		DestroyMaterial();
	}

	private void LateUpdate()
	{
		if (!this.IsDisableExecute() && (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE || !WorldProxy._isInGame))
		{
			UpdateEmojiParts();
			UpdatePupil();
			UpdateFace();
		}
	}

	public void ForceUpdateForEditor()
	{
		if (!this.IsDisableExecute())
		{
			UpdateEmojiParts();
			UpdatePupil();
			UpdateFace();
		}
	}

	private void OnLateUpdate(float dt)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			UpdateEmojiParts();
			UpdatePupil();
			UpdateFace();
		}
	}

	private void UpdateEmojiParts()
	{
		GetHighestPriorityIndex(EmojiPart.Cheek, out var index, out var common);
		GetHighestPriorityIndex(EmojiPart.EyeL, out var index2, out var common2);
		GetHighestPriorityIndex(EmojiPart.EyeR, out var index3, out var common3);
		GetHighestPriorityIndex(EmojiPart.Mouth, out var index4, out var common4);
		ApplyAllTransformValues();
		cheek_m?.UpdatePart(genus, subgenus, character, index, common);
		eye_l?.UpdatePart(genus, subgenus, character, index2, common2);
		eye_r?.UpdatePart(genus, subgenus, character, index3, common3);
		mouth_m?.UpdatePart(genus, subgenus, character, index4, common4);
		SetFaceBlusher(((index2 >= 0) & common2) || ((index3 >= 0) & common3));
	}

	private bool IsAllSetUp()
	{
		if (IsPartSetUp(cheek_m) && IsPartSetUp(eye_l) && IsPartSetUp(eye_r))
		{
			return IsPartSetUp(mouth_m);
		}
		return false;
	}

	private bool IsPartSetUp(Transform2dPart part)
	{
		if (part != null)
		{
			return part.IsSetup();
		}
		return false;
	}

	private void InitBindings()
	{
		if (Application.isPlaying && m_BindingTried)
		{
			return;
		}
		m_BindingTried = true;
		if (!IsAllSetUp())
		{
			MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				switch (meshRenderer.name)
				{
				case "mesh_exp_cheek":
					cheek_m = meshRenderer.GetComponent<Transform2dPart>();
					if (cheek_m == null)
					{
						cheek_m = meshRenderer.gameObject.AddComponent<Transform2dPart>();
					}
					cheek_m.Part = "Cheek";
					cheek_m.Renderer = meshRenderer;
					isCommon &= cheek_m.common;
					break;
				case "mesh_exp_mouth":
					mouth_m = meshRenderer.GetComponent<Transform2dPart>();
					if (mouth_m == null)
					{
						mouth_m = meshRenderer.gameObject.AddComponent<Transform2dPart>();
					}
					mouth_m.Part = "Mouth";
					mouth_m.Renderer = meshRenderer;
					isCommon &= mouth_m.common;
					break;
				case "mesh_exp_eyel":
					eye_l = meshRenderer.GetComponent<Transform2dPart>();
					if (eye_l == null)
					{
						eye_l = meshRenderer.gameObject.AddComponent<Transform2dPart>();
					}
					eye_l.Part = "Eye";
					eye_l.Renderer = meshRenderer;
					isCommon &= eye_l.common;
					break;
				case "mesh_exp_eyer":
					eye_r = meshRenderer.GetComponent<Transform2dPart>();
					if (eye_r == null)
					{
						eye_r = meshRenderer.gameObject.AddComponent<Transform2dPart>();
					}
					eye_r.Part = "Eye";
					eye_r.Renderer = meshRenderer;
					isCommon &= eye_r.common;
					break;
				}
			}
		}
		if (!IsAllSetUp())
		{
			string arg = string.Empty;
			if (cheek_m == null || !cheek_m.IsSetup())
			{
				arg = StringTool.Concat(arg, "mesh_exp_cheek", " ");
			}
			if (mouth_m == null || !cheek_m.IsSetup())
			{
				arg = StringTool.Concat(arg, "mesh_exp_mouth", " ");
			}
			if (eye_l == null || !cheek_m.IsSetup())
			{
				arg = StringTool.Concat(arg, "mesh_exp_eyel", " ");
			}
			if (eye_r == null || !cheek_m.IsSetup())
			{
				arg = StringTool.Concat(arg, "mesh_exp_eyer", " ");
			}
		}
		eye_l?.UpdatePart(genus, subgenus, character, int.MinValue);
		eye_r?.UpdatePart(genus, subgenus, character, int.MinValue);
		cheek_m?.UpdatePart(genus, subgenus, character, int.MinValue);
		mouth_m?.UpdatePart(genus, subgenus, character, int.MinValue);
	}

	private void ReleaseTex()
	{
		if ((bool)eye_l)
		{
			eye_l.ReleaseTex();
		}
		if ((bool)eye_r)
		{
			eye_r.ReleaseTex();
		}
		if ((bool)cheek_m)
		{
			cheek_m.ReleaseTex();
		}
		if ((bool)mouth_m)
		{
			mouth_m.ReleaseTex();
		}
	}

	private void Release()
	{
		ReleaseTex();
	}

	private void InitBiologyAvatar()
	{
		m_biologyAvatar = GetComponentInParent<BiologyAvatar>();
		if (m_biologyAvatar != null)
		{
			m_biologyAvatar.AddAllPartUpdateListener(InitPupilFaceBinding);
		}
	}

	private void ResetBiologyAvatar()
	{
		if (m_biologyAvatar != null)
		{
			m_biologyAvatar.RemoveAllPartUpdateListener(InitPupilFaceBinding);
		}
	}

	private void InitPupilFaceBinding()
	{
		if (Application.isPlaying && m_PupilFaceBindingTried)
		{
			return;
		}
		m_eyeRenderers.Clear();
		m_faceRenderer = null;
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.sharedMaterial == null)
			{
				continue;
			}
			if (skinnedMeshRenderer.name == "mesh_eye" || skinnedMeshRenderer.name == "mesh_eyel" || skinnedMeshRenderer.name == "mesh_eyer")
			{
				if (skinnedMeshRenderer.sharedMaterial.shader.name == "Lens Render Pipeline/Character/Eyes")
				{
					m_eyeRenderers.Add(skinnedMeshRenderer);
				}
			}
			else if ((skinnedMeshRenderer.name == "mesh_head" || skinnedMeshRenderer.name == "mesh_eyelash" || skinnedMeshRenderer.name == "mesh_body09") && skinnedMeshRenderer.sharedMaterial.shader.name == "Lens Render Pipeline/Character/NewFace")
			{
				m_faceRenderer = skinnedMeshRenderer;
			}
		}
		m_PupilFaceBindingTried = true;
	}

	private void UpdatePupil()
	{
		if (!m_PupilFaceBindingTried || m_eyeRenderers.Count == 0)
		{
			return;
		}
		bool flag = pupilTextureIndex != m_lastPupilTexIndex;
		bool flag2 = !Mathf.Approximately(expressionScale3, m_lastExpressionScale3) || !Mathf.Approximately(rotateAngle3, m_lastRotateAngle3) || !Mathf.Approximately(expressionIntensity, m_lastExpressionIntensity);
		if (!flag && !flag2)
		{
			return;
		}
		m_lastPupilTexIndex = pupilTextureIndex;
		m_lastExpressionScale3 = expressionScale3;
		m_lastRotateAngle3 = rotateAngle3;
		m_lastExpressionIntensity = expressionIntensity;
		if (pupilTextureIndex < 0)
		{
			ResetPupilExpression();
			return;
		}
		if (flag)
		{
			UpdatePupilTexture();
		}
		UpdatePupilParams();
	}

	private void SetPupilShaderParams(int layer3Mode, float exprScale3, float rotAngle3, float exprIntensity)
	{
		m_pupilEverModified = true;
		foreach (SkinnedMeshRenderer eyeRenderer in m_eyeRenderers)
		{
			m_pupilMat = eyeRenderer.MaterialGet("mesh_eye");
			if (!(m_pupilMat == null))
			{
				m_pupilMat.SetFloat(m_layer3Mode, layer3Mode);
				m_pupilMat.SetFloat(m_expressionScale3Id, exprScale3);
				m_pupilMat.SetFloat(m_rotateAngle3Id, rotAngle3);
				m_pupilMat.SetFloat(m_expressionIntensityId, exprIntensity);
				m_pupilMat.SetFloat(m_highlightIntensity3, layer3Mode);
			}
		}
	}

	private void SetPupilShaderTexture(Texture texture)
	{
		m_pupilEverModified = true;
		foreach (SkinnedMeshRenderer eyeRenderer in m_eyeRenderers)
		{
			m_pupilMat = eyeRenderer.MaterialGet("mesh_eye");
			if (!(m_pupilMat == null))
			{
				m_pupilMat.SetTexture(m_highLightTex3, texture);
			}
		}
	}

	private void UpdatePupilTexture()
	{
		string address = string.Format("{0}/tex_{1}.tga", "Assets/ResourcesAssets/Character/Expression/Human/Common/Pupil", pupilTextureIndex);
		m_pupilTextureHandle.Dispose();
		m_pupilTextureHandle = AssetManager.Instance.LoadAssetSync<Texture>(address, EAssetOperationModule.Render);
		if (!(m_pupilTextureHandle.GetAsset<Texture>() == null))
		{
			SetPupilShaderTexture(m_pupilTextureHandle.GetAsset<Texture>());
		}
	}

	private void UpdatePupilParams()
	{
		SetPupilShaderParams(1, expressionScale3, rotateAngle3, expressionIntensity);
	}

	public void SetPupilTextureParams(int index, float scale, float rotate = 0f, float intensity = 1f)
	{
		pupilTextureIndex = index;
		expressionScale3 = scale;
		rotateAngle3 = rotate;
		expressionIntensity = intensity;
	}

	private void ResetPupilExpression()
	{
		if (m_eyeRenderers.Count != 0 && m_pupilEverModified)
		{
			m_lastPupilTexIndex = -1;
			SetPupilShaderParams(0, 1f, 0f, 1f);
		}
	}

	private void ReleasePupil()
	{
		m_pupilTextureHandle.Dispose();
		ResetPupilExpression();
		m_eyeRenderers.Clear();
	}

	private void UpdateFace()
	{
		if (m_PupilFaceBindingTried && !(m_faceRenderer == null) && !(m_faceRenderer.sharedMaterial == null))
		{
			SetFaceBlusherParam();
			if (m_lastExpressionColorMask != enableExpressionMaskColor || !Mathf.Approximately(m_lastMaskIntensity, expressionMaskIntensity) || !(m_lastMaskColor == expressionMaskColor) || !Mathf.Approximately(m_lastMaskChannel, expressionMaskChannel))
			{
				m_lastExpressionColorMask = enableExpressionMaskColor;
				m_lastMaskIntensity = expressionMaskIntensity;
				m_lastMaskColor = expressionMaskColor;
				m_lastMaskChannel = expressionMaskChannel;
				float colorMask = (enableExpressionMaskColor ? 1f : 0f);
				float maskIntensity = (enableExpressionMaskColor ? expressionMaskIntensity : 0f);
				SetFaceMaterialParams(colorMask, maskIntensity, expressionMaskColor, expressionMaskChannel);
			}
		}
	}

	public void SetFaceParams(bool enableMask, float Intensity, Color maskColor, float maskChannel)
	{
		enableExpressionMaskColor = enableMask;
		expressionMaskIntensity = Intensity;
		expressionMaskColor = maskColor;
		expressionMaskChannel = maskChannel;
	}

	private void ResetFace()
	{
		if (m_faceEverModified && !(m_faceRenderer == null) && !(m_faceRenderer.sharedMaterial == null))
		{
			faceBlusherEnabled = false;
			SetFaceBlusherParam();
			SetFaceMaterialParams(0f, 0f, Color.white, 0f);
		}
	}

	private void SetFaceMaterialParams(float colorMask, float maskIntensity, Color maskColor, float maskChannel)
	{
		m_faceEverModified = true;
		if (TryGetFacePropertyBlock())
		{
			m_faceMatPropBlock.SetFloat(m_expressionColorMask, colorMask);
			m_faceMatPropBlock.SetFloat(m_expressionMaskIntensity, maskIntensity);
			m_faceMatPropBlock.SetColor(m_expressionMaskColor, maskColor);
			m_faceMatPropBlock.SetFloat(m_expressionMaskChannel, maskChannel);
			m_faceRenderer.AZSetPropertyBlock("FaceExpression", m_faceMatPropBlock);
		}
	}

	private void SetFaceBlusherParam()
	{
		if (m_lastFaceBlusher != faceBlusherEnabled)
		{
			m_faceEverModified = true;
			m_lastFaceBlusher = faceBlusherEnabled;
			float value = (faceBlusherEnabled ? 1f : 0f);
			if (TryGetFacePropertyBlock())
			{
				m_faceMatPropBlock.SetFloat(m_faceBlusher, value);
				m_faceRenderer.AZSetPropertyBlock("FaceExpression", m_faceMatPropBlock);
			}
		}
	}

	private bool TryGetFacePropertyBlock()
	{
		if (m_faceRenderer == null)
		{
			return false;
		}
		if (m_faceMatPropBlock == null)
		{
			m_faceMatPropBlock = new MaterialPropertyBlock();
		}
		m_faceRenderer.AZGetPropertyBlock("FaceExpression", m_faceMatPropBlock);
		return true;
	}

	private void DestroyMaterial()
	{
		if (m_pupilMat != null)
		{
			m_pupilMat.DestroyRendererGet("mesh_eye");
		}
	}

	private int GetEmojiTransformPriority(EmojiTransformSource source)
	{
		return s_EmojiTransformPriority.GetValueOrDefault(source, 0);
	}

	public void SetEmojiTransformValue(EmojiPart part, EmojiProperty property, float value, EmojiTransformSource source)
	{
		InitBindings();
		EmojiPropertyKey key = new EmojiPropertyKey(part, property);
		if (!m_EmojiTransformValues.TryGetValue(key, out var value2))
		{
			value2 = new Dictionary<EmojiTransformSource, float>();
			m_EmojiTransformValues.set_Item(key, value2);
		}
		value2.set_Item(source, value);
	}

	public void ReleaseAllEmojiTransformBySource(EmojiTransformSource source)
	{
		foreach (KeyValuePair<EmojiPropertyKey, Dictionary<EmojiTransformSource, float>> emojiTransformValue in m_EmojiTransformValues)
		{
			emojiTransformValue.Value.Remove(source);
		}
	}

	public void ClearAllEmojiTransformValues()
	{
		m_EmojiTransformValues.Clear();
	}

	private void GetHighestPriorityIndex(EmojiPart part, out int index, out bool common)
	{
		bool flag = TryGetHighestPriorityValue(part, EmojiProperty.Index, out var value);
		TryGetHighestPriorityValue(part, EmojiProperty.Common, out var value2);
		index = (flag ? ((int)value) : int.MinValue);
		common = value2 > 0f;
	}

	private bool TryGetHighestPriorityValue(EmojiPart part, EmojiProperty property, out float value)
	{
		value = 0f;
		EmojiPropertyKey key = new EmojiPropertyKey(part, property);
		if (!m_EmojiTransformValues.TryGetValue(key, out var value2) || value2.Count == 0)
		{
			return false;
		}
		int num = -1;
		foreach (KeyValuePair<EmojiTransformSource, float> item in value2)
		{
			int emojiTransformPriority = GetEmojiTransformPriority(item.Key);
			if (emojiTransformPriority > num)
			{
				num = emojiTransformPriority;
				value = item.Value;
			}
		}
		return true;
	}

	private void ApplyAllTransformValues()
	{
		foreach (KeyValuePair<EmojiPropertyKey, Dictionary<EmojiTransformSource, float>> emojiTransformValue in m_EmojiTransformValues)
		{
			EmojiPropertyKey key = emojiTransformValue.Key;
			if (key.Property == EmojiProperty.Index || key.Property == EmojiProperty.Common)
			{
				continue;
			}
			Dictionary<EmojiTransformSource, float> value = emojiTransformValue.Value;
			if (value.Count == 0)
			{
				continue;
			}
			float value2 = 0f;
			int num = -1;
			foreach (KeyValuePair<EmojiTransformSource, float> item in value)
			{
				int emojiTransformPriority = GetEmojiTransformPriority(item.Key);
				if (emojiTransformPriority > num)
				{
					num = emojiTransformPriority;
					value2 = item.Value;
				}
			}
			ApplyEmojiTransformValue(key.Part, key.Property, value2);
		}
	}

	private void ApplyEmojiTransformValue(EmojiPart part, EmojiProperty property, float value)
	{
		Transform2dPart transform2dPart = part switch
		{
			EmojiPart.Cheek => cheek_m, 
			EmojiPart.EyeL => eye_l, 
			EmojiPart.EyeR => eye_r, 
			EmojiPart.Mouth => mouth_m, 
			_ => null, 
		};
		if (!(transform2dPart == null))
		{
			switch (property)
			{
			case EmojiProperty.TranslateX:
				transform2dPart.translateX = value;
				break;
			case EmojiProperty.TranslateY:
				transform2dPart.translateY = value;
				break;
			case EmojiProperty.Rotate:
				transform2dPart.rotate = value;
				break;
			case EmojiProperty.ScaleTop:
				transform2dPart.scaleTop = value;
				break;
			case EmojiProperty.ScaleBottom:
				transform2dPart.scaleBottom = value;
				break;
			case EmojiProperty.ScaleLeft:
				transform2dPart.scaleLeft = value;
				break;
			case EmojiProperty.ScaleRight:
				transform2dPart.scaleRight = value;
				break;
			case EmojiProperty.DepthOffset:
				transform2dPart.depthOffset = value;
				break;
			case EmojiProperty.Transparency:
				transform2dPart.transparency = value;
				break;
			}
		}
	}

	public void ResumeDefaultExpression()
	{
		ReleaseAllEmojiTransformBySource(EmojiTransformSource.Emoji);
	}

	public void SetOverrideCheekIndex(int index)
	{
		SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.Index, index, EmojiTransformSource.Emoji);
	}

	public void SetOverrideEyeIndex(int index)
	{
		SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.Index, index, EmojiTransformSource.Emoji);
		SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.Index, index, EmojiTransformSource.Emoji);
	}

	public void SetOverrideLeftEyeIndex(int index)
	{
		SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.Index, index, EmojiTransformSource.Emoji);
	}

	public void SetOverrideRightEyeIndex(int index)
	{
		SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.Index, index, EmojiTransformSource.Emoji);
	}

	public void SetOverrideMouthIndex(int index)
	{
		SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.Index, index, EmojiTransformSource.Emoji);
	}

	public void SetOverrideCommon(bool overrideCommon)
	{
		float value = (overrideCommon ? 1 : 0);
		SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.Common, value, EmojiTransformSource.Emoji);
		SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.Common, value, EmojiTransformSource.Emoji);
		SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.Common, value, EmojiTransformSource.Emoji);
		SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.Common, value, EmojiTransformSource.Emoji);
	}

	public void SetIsCommon(bool isCommonNew)
	{
		isCommon = isCommonNew;
		if ((bool)eye_r)
		{
			eye_r.common = isCommon;
		}
		if ((bool)eye_l)
		{
			eye_l.common = isCommon;
		}
		if ((bool)cheek_m)
		{
			cheek_m.common = isCommon;
		}
		if ((bool)mouth_m)
		{
			mouth_m.common = isCommon;
		}
	}

	public void SetPupilIndex(int index)
	{
		pupilTextureIndex = index;
	}

	public void SetPupilScale(float scale)
	{
		expressionScale3 = scale;
	}

	public void SetPupilRotate(float rotate)
	{
		rotateAngle3 = rotate;
	}

	public void SetPupilIntensity(float intensity)
	{
		expressionIntensity = intensity;
	}

	public void SetFaceMaskEnable(bool enableMask)
	{
		enableExpressionMaskColor = enableMask;
	}

	public void SetFaceMaskIntensity(float intensity)
	{
		expressionMaskIntensity = intensity;
	}

	public void SetFaceMaskColor(Color color)
	{
		expressionMaskColor = color;
	}

	public void SetFaceMaskChannel(float channel)
	{
		expressionMaskChannel = channel;
	}

	public void SetFaceBlusher(bool enabled)
	{
		faceBlusherEnabled = enabled;
	}

	public void Show()
	{
		if (m_MouthOrgLayer != -1 && (bool)mouth_m)
		{
			mouth_m.gameObject.layer = m_MouthOrgLayer;
			m_MouthOrgLayer = -1;
		}
		if (m_LeftEyeOrgLayer != -1 && (bool)eye_l)
		{
			eye_l.gameObject.layer = m_LeftEyeOrgLayer;
			m_LeftEyeOrgLayer = -1;
		}
		if (m_RightEyeOrgLayer != -1 && (bool)eye_r)
		{
			eye_r.gameObject.layer = m_RightEyeOrgLayer;
			m_RightEyeOrgLayer = -1;
		}
		if (m_CheekOrgLayer != -1 && (bool)cheek_m)
		{
			cheek_m.gameObject.layer = m_CheekOrgLayer;
			m_CheekOrgLayer = -1;
		}
	}

	public void Hide()
	{
		if ((bool)mouth_m)
		{
			if (m_MouthOrgLayer == -1)
			{
				m_MouthOrgLayer = mouth_m.gameObject.layer;
			}
			mouth_m.gameObject.layer = 13;
		}
		if ((bool)eye_l)
		{
			if (m_LeftEyeOrgLayer == -1)
			{
				m_LeftEyeOrgLayer = eye_l.gameObject.layer;
			}
			eye_l.gameObject.layer = 13;
		}
		if ((bool)eye_r)
		{
			if (m_RightEyeOrgLayer == -1)
			{
				m_RightEyeOrgLayer = eye_r.gameObject.layer;
			}
			eye_r.gameObject.layer = 13;
		}
		if ((bool)cheek_m)
		{
			if (m_CheekOrgLayer == -1)
			{
				m_CheekOrgLayer = cheek_m.gameObject.layer;
			}
			cheek_m.gameObject.layer = 13;
		}
	}
}
