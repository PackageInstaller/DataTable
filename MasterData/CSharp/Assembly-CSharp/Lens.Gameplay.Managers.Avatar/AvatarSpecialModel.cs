using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[ExecuteAlways]
public class AvatarSpecialModel : MonoBehaviour
{
	[Serializable]
	public class SpecialModel
	{
		public string modelType;

		[SerializeField]
		private Transform m_parent;

		[SerializeField]
		private GameObject m_modelObj;

		[SerializeField]
		private Renderer m_renderer;

		private AssetOperation m_assetOperation;

		private MaterialPropertyBlock m_materialBlock;

		private Material m_material;

		[SerializeField]
		private string m_colorName;

		private CustomColorData m_colorData;

		private MaterialPropertyBlock m_defaultMaterialBlock;

		public SpecialModel(string modelType)
		{
			this.modelType = modelType;
		}

		public void SetParent(Transform parent)
		{
			m_parent = parent;
			if (!m_modelObj.IsNull())
			{
				m_modelObj.transform.SetParent(parent);
				m_modelObj.transform.localPosition = Vector3.zero;
				m_modelObj.transform.localRotation = Quaternion.identity;
				m_modelObj.transform.localScale = Vector3.one;
			}
		}

		private MaterialPropertyBlock GetMaterialBlock()
		{
			if (m_materialBlock == null && m_renderer != null)
			{
				m_materialBlock = new MaterialPropertyBlock();
				m_renderer.AZGetPropertyBlock("AvatarSpecialModel", m_materialBlock);
			}
			if (m_defaultMaterialBlock == null && m_renderer != null)
			{
				m_defaultMaterialBlock = new MaterialPropertyBlock();
				m_renderer.AZGetPropertyBlock("AvatarSpecialModel", m_defaultMaterialBlock);
			}
			return m_materialBlock;
		}

		private Material GetMaterial()
		{
			return m_material;
		}

		public void ChangeObj(GameObject modelObj, bool isActive = false)
		{
			if (!m_modelObj.IsNull())
			{
				isActive = m_renderer.enabled;
				if (Application.isPlaying)
				{
					ExternalManager.Destroy(m_modelObj);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(m_modelObj);
				}
			}
			m_modelObj = modelObj;
			m_modelObj.hideFlags = HideFlags.DontSaveInEditor;
			m_modelObj.layer = LayerMask.NameToLayer("Character");
			m_modelObj.transform.SetParent(m_parent);
			m_modelObj.transform.localPosition = Vector3.zero;
			m_modelObj.transform.localRotation = Quaternion.identity;
			m_modelObj.transform.localScale = Vector3.one;
			m_renderer = modelObj.GetComponent<MeshRenderer>();
			m_renderer.enabled = isActive;
			ChangeColor(m_colorName);
		}

		public void ChangeTexture(string texturePath)
		{
			if (Singleton<AvatarManager>.isInstanced)
			{
				m_assetOperation.Dispose();
				m_assetOperation = AssetManager.Instance.LoadAssetSync<Texture>(texturePath, EAssetOperationModule.Unit);
				if (m_assetOperation.Success)
				{
					GetMaterialBlock().SetTexture("_DiffuseMap", m_assetOperation.GetAsset<Texture>());
				}
			}
			ResetMaterialBlock();
		}

		public void ChangeColor(string colorName)
		{
			if (!string.IsNullOrEmpty(colorName))
			{
				m_colorName = colorName;
				m_colorData = CustomColorIndexer.Instance.GetColorData(colorName);
				UpdateColor();
			}
		}

		public void UpdateColor()
		{
			if (m_colorData?.customColors == null)
			{
				return;
			}
			MaterialPropertyBlock materialBlock = GetMaterialBlock();
			if (materialBlock != null)
			{
				for (int i = 0; i < m_colorData.customColors.Length; i++)
				{
					materialBlock.SetColor(m_colorData.customColors[i].key, m_colorData.customColors[i].value);
				}
				for (int j = 0; j < m_colorData.customFloats.Length; j++)
				{
					materialBlock.SetFloat(m_colorData.customFloats[j].key, m_colorData.customFloats[j].value);
				}
			}
			ResetMaterialBlock();
		}

		public void ClearColor()
		{
			if (m_colorData?.customColors != null)
			{
				m_colorName = null;
				RestDefaultMaterialBlock();
			}
		}

		public void ResetMaterialBlock()
		{
			if (m_materialBlock != null && m_renderer != null)
			{
				m_renderer.AZSetPropertyBlock("AvatarSpecialModel", m_materialBlock);
			}
		}

		public void RestDefaultMaterialBlock()
		{
			if (m_defaultMaterialBlock != null && m_renderer != null)
			{
				m_renderer.AZSetPropertyBlock("AvatarSpecialModel", m_defaultMaterialBlock);
			}
		}

		public void OnDestroy()
		{
			m_assetOperation.Dispose();
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(m_modelObj);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_modelObj);
			}
		}
	}

	private Dictionary<string, AssetOperation> operations = new Dictionary<string, AssetOperation>();

	public List<SpecialModel> specialModelList = new List<SpecialModel>
	{
		new SpecialModel("mesh_eye_l"),
		new SpecialModel("mesh_eye_r"),
		new SpecialModel("mesh_sign_a_l"),
		new SpecialModel("mesh_sign_a_r"),
		new SpecialModel("mesh_sign_b_l"),
		new SpecialModel("mesh_sign_b_r"),
		new SpecialModel("mesh_cheek_m"),
		new SpecialModel("mesh_mouth_m")
	};

	public Dictionary<string, SpecialModel> specialModelDict = new Dictionary<string, SpecialModel>();

	public SpecialModel eyeLSpecialModel = new SpecialModel("eye_l");

	public SpecialModel eyeRSpecialModel = new SpecialModel("eye_r");

	public IModel iModel;

	private FacialExpression facialExpression;

	public GameObject expressionPrefab;

	public GameObject mouthPrefab;

	public GameObject eyePrefab;

	[NonSerialized]
	private bool isInit;

	public Transform headBone;

	public Transform eyeLBone;

	public Transform eyeRBone;

	public void ChangeEyeModel(string modelPath, bool isInstantiate = true)
	{
		if (!Singleton<AvatarManager>.isInstanced)
		{
			return;
		}
		AssetOperation value = AssetManager.Instance.LoadAssetSync<GameObject>(modelPath, EAssetOperationModule.Unit);
		if (value.Success)
		{
			if (operations.ContainsKey("eye"))
			{
				operations.get_Item("eys").Dispose();
			}
			operations.set_Item("eye", value);
			RefreshEyeObj(value.GetAsset<GameObject>());
		}
	}

	public void ClearEyeModel()
	{
		eyeLSpecialModel.OnDestroy();
		eyeRSpecialModel.OnDestroy();
	}

	public void ClearMouthModel()
	{
		specialModelDict.get_Item("mesh_cheek_m").OnDestroy();
		specialModelDict.get_Item("mesh_mouth_m").OnDestroy();
	}

	public void ChangeEyeLTexture(string textureName)
	{
		eyeLSpecialModel.ChangeTexture(textureName);
	}

	public void ChangeEyeRTexture(string textureName)
	{
		eyeRSpecialModel.ChangeTexture(textureName);
	}

	public void ChangeEyeLColor(string colorName)
	{
		eyeLSpecialModel.ChangeColor(colorName);
	}

	public void ChangeEyeRColor(string colorName)
	{
		eyeRSpecialModel.ChangeColor(colorName);
	}

	public void ClearEyeLColor()
	{
		eyeLSpecialModel.ClearColor();
	}

	public void ClearEyeRColor()
	{
		eyeRSpecialModel.ClearColor();
	}

	public void ChangeMouthModel(string modelPath)
	{
		if (!Singleton<AvatarManager>.isInstanced)
		{
			return;
		}
		AssetOperation value = AssetManager.Instance.LoadAssetSync<GameObject>(modelPath, EAssetOperationModule.Unit);
		if (value.Success)
		{
			if (operations.ContainsKey("mouth") && operations.get_Item("mouth").IsValid)
			{
				operations.get_Item("mouth").Dispose();
			}
			operations.set_Item("mouth", value);
			RefreshMouthObj(value.GetAsset<GameObject>());
		}
	}

	public void ChangeExpression(string expressionPath)
	{
		if (!Singleton<AvatarManager>.isInstanced)
		{
			return;
		}
		AssetOperation value = AssetManager.Instance.LoadAssetSync<GameObject>(expressionPath, EAssetOperationModule.Unit);
		if (value.Success)
		{
			if (operations.ContainsKey("expression"))
			{
				operations.get_Item("expression").Dispose();
			}
			operations.set_Item("expression", value);
			RefreshExpressionObj(value.GetAsset<GameObject>());
		}
	}

	public void RefreshExpressionObj(GameObject prefab)
	{
		expressionPrefab = prefab;
		if (expressionPrefab.IsNull())
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		for (int num = gameObject.transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject2 = gameObject.transform.GetChild(num).gameObject;
			string text = gameObject2.name;
			if (text.StartsWith("mesh_eye_l"))
			{
				specialModelDict.get_Item("mesh_eye_l").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_eye_r"))
			{
				specialModelDict.get_Item("mesh_eye_r").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_sign_a_l"))
			{
				specialModelDict.get_Item("mesh_sign_a_l").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_sign_a_r"))
			{
				specialModelDict.get_Item("mesh_sign_a_r").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_sign_b_l"))
			{
				specialModelDict.get_Item("mesh_sign_b_l").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_sign_b_r"))
			{
				specialModelDict.get_Item("mesh_sign_b_r").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_cheek_m"))
			{
				specialModelDict.get_Item("mesh_cheek_m").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_mouth_m"))
			{
				specialModelDict.get_Item("mesh_mouth_m").ChangeObj(gameObject2);
			}
		}
		if (Application.isPlaying)
		{
			ExternalManager.Destroy(gameObject);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	public void RefreshMouthObj(GameObject prefab)
	{
		mouthPrefab = prefab;
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		for (int num = gameObject.transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject2 = gameObject.transform.GetChild(num).gameObject;
			string text = gameObject2.name;
			if (text.StartsWith("mesh_cheek_m"))
			{
				specialModelDict.get_Item("mesh_cheek_m").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_mouth_m"))
			{
				specialModelDict.get_Item("mesh_mouth_m").ChangeObj(gameObject2);
			}
		}
		if (Application.isPlaying)
		{
			ExternalManager.Destroy(gameObject);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	public void RefreshEyeObj(GameObject prefab, bool isInstantiate = true)
	{
		eyePrefab = prefab;
		if (!isInstantiate)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		for (int num = gameObject.transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject2 = gameObject.transform.GetChild(num).gameObject;
			string text = gameObject2.name;
			if (text.Contains("_l_") || text.Contains("_eyel_"))
			{
				eyeLSpecialModel.ChangeObj(gameObject2, isActive: true);
			}
			else if (text.Contains("_r_") || text.Contains("_eyer_"))
			{
				eyeRSpecialModel.ChangeObj(gameObject2, isActive: true);
			}
		}
		if (Application.isPlaying)
		{
			ExternalManager.Destroy(gameObject);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	private Transform FindTran(string tranName, Transform parent)
	{
		if (parent.name == tranName)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindTran(tranName, parent.GetChild(i));
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void Awake()
	{
		if (TryGetComponent<FacialExpression>(out facialExpression))
		{
			facialExpression.changeIndexEvent.AddListener(ChangeIndex);
		}
		Init();
	}

	public void Init()
	{
		if (!isInit)
		{
			isInit = true;
			specialModelDict.Clear();
			for (int i = 0; i < specialModelList.Count; i++)
			{
				specialModelDict.Add(specialModelList.get_Item(i).modelType, specialModelList.get_Item(i));
			}
		}
	}

	public void CharacterUpdated(AvatarData avatarData)
	{
		RefreshModel();
	}

	public void RefreshBones()
	{
		if (iModel == null)
		{
			TryGetComponent<IModel>(out iModel);
		}
		if (iModel != null)
		{
			if (headBone == null)
			{
				headBone = iModel.Get("Head");
			}
			if (eyeLBone == null)
			{
				eyeLBone = iModel.Get("LeftEyeOffset");
			}
			if (eyeRBone == null)
			{
				eyeRBone = iModel.Get("RightEyeOffset");
			}
		}
		else
		{
			if (headBone == null)
			{
				headBone = FindTran("Head", transform);
			}
			if (eyeLBone == null)
			{
				eyeLBone = FindTran("LeftEyeOffset", transform);
			}
			if (eyeRBone == null)
			{
				eyeRBone = FindTran("RightEyeOffset", transform);
			}
		}
	}

	public void RefreshModel()
	{
		Init();
		RefreshBones();
		eyeLSpecialModel.SetParent(eyeLBone);
		eyeRSpecialModel.SetParent(eyeRBone);
		for (int i = 0; i < specialModelList.Count; i++)
		{
			specialModelList.get_Item(i).SetParent(headBone);
		}
		if (!expressionPrefab.IsNull())
		{
			RefreshExpressionObj(expressionPrefab);
		}
		else if (operations.ContainsKey("expression"))
		{
			RefreshExpressionObj(operations.get_Item("expression").GetAsset<GameObject>());
		}
		if (!mouthPrefab.IsNull())
		{
			RefreshMouthObj(mouthPrefab);
		}
		else if (operations.ContainsKey("mouth"))
		{
			RefreshMouthObj(operations.get_Item("mouth").GetAsset<GameObject>());
		}
		if (!eyePrefab.IsNull())
		{
			RefreshEyeObj(eyePrefab);
		}
		else if (operations.ContainsKey("eye"))
		{
			RefreshEyeObj(operations.get_Item("eye").GetAsset<GameObject>());
		}
		facialExpression.SetupComponent();
	}

	private void OnDestroy()
	{
		foreach (SpecialModel specialModel in specialModelList)
		{
			specialModel.OnDestroy();
		}
		eyeLSpecialModel.OnDestroy();
		eyeRSpecialModel.OnDestroy();
		foreach (AssetOperation value in operations.Values)
		{
			value.Dispose();
		}
	}

	private void ChangeIndex(int indexL, int indexR)
	{
		if (indexL == -1)
		{
			eyeLSpecialModel.ResetMaterialBlock();
		}
		else if (indexR == -1)
		{
			eyeRSpecialModel.ResetMaterialBlock();
		}
	}
}
