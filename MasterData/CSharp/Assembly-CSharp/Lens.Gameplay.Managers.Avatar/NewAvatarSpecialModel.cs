using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[ExecuteAlways]
public class NewAvatarSpecialModel : MonoBehaviour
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

		private AssetOperation m_textureHandle;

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
		}

		public void ResetMaterialBlock()
		{
			if (m_materialBlock != null && m_renderer != null)
			{
				m_renderer.AZSetPropertyBlock("NewAvatarSpecialModel", m_materialBlock);
			}
		}

		public void RestDefaultMaterialBlock()
		{
			if (m_defaultMaterialBlock != null && m_renderer != null)
			{
				m_renderer.AZSetPropertyBlock("NewAvatarSpecialModel", m_defaultMaterialBlock);
			}
		}

		public void OnDestroy()
		{
			m_textureHandle.Dispose();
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

	private Dictionary<string, AssetOperation> m_assetOperations = new Dictionary<string, AssetOperation>();

	public List<SpecialModel> specialModelList = new List<SpecialModel>
	{
		new SpecialModel("mesh_eye_l"),
		new SpecialModel("mesh_eye_r"),
		new SpecialModel("mesh_sign_l"),
		new SpecialModel("mesh_sign_r"),
		new SpecialModel("mesh_pupil_l"),
		new SpecialModel("mesh_pupil_r"),
		new SpecialModel("mesh_cheek_m"),
		new SpecialModel("mesh_mouth_m")
	};

	public Dictionary<string, SpecialModel> specialModelDict = new Dictionary<string, SpecialModel>();

	public IModel iModel;

	private FacialExpression facialExpression;

	public GameObject expressionPrefab;

	[NonSerialized]
	private bool isInit;

	public Transform headBone;

	public void ChangeExpression(string expressionPath)
	{
		if (!Singleton<AvatarManager>.isInstanced)
		{
			return;
		}
		AssetOperation value = AssetManager.Instance.LoadAssetSync<GameObject>(expressionPath, EAssetOperationModule.Unit);
		if (value.Success)
		{
			if (m_assetOperations.ContainsKey("expression"))
			{
				m_assetOperations.get_Item("expression").Dispose();
			}
			m_assetOperations.set_Item("expression", value);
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
			else if (text.StartsWith("mesh_sign_l"))
			{
				specialModelDict.get_Item("mesh_sign_l").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_sign_r"))
			{
				specialModelDict.get_Item("mesh_sign_r").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_pupil_l"))
			{
				specialModelDict.get_Item("mesh_pupil_l").ChangeObj(gameObject2);
			}
			else if (text.StartsWith("mesh_pupil_r"))
			{
				specialModelDict.get_Item("mesh_pupil_r").ChangeObj(gameObject2);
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

	public void BiologyBoneDataUpdated(BiologyAvatar biologyData)
	{
		RefreshModel();
	}

	public void RefreshBones()
	{
		if (iModel == null)
		{
			iModel = GetComponent<IModel>();
		}
		if (iModel != null)
		{
			if (headBone == null)
			{
				headBone = iModel.Get("Head");
			}
		}
		else if (headBone == null)
		{
			headBone = FindTran("Head", transform);
		}
	}

	public void RefreshModel()
	{
		Init();
		RefreshBones();
		for (int i = 0; i < specialModelList.Count; i++)
		{
			specialModelList.get_Item(i).SetParent(headBone);
		}
		if (!expressionPrefab.IsNull())
		{
			RefreshExpressionObj(expressionPrefab);
		}
		else if (m_assetOperations.ContainsKey("expression"))
		{
			RefreshExpressionObj(m_assetOperations.get_Item("expression").GetAsset<GameObject>());
		}
		if (facialExpression != null)
		{
			facialExpression.SetupComponent();
		}
	}

	private void OnDestroy()
	{
		foreach (SpecialModel specialModel in specialModelList)
		{
			specialModel.OnDestroy();
		}
		foreach (AssetOperation value in m_assetOperations.Values)
		{
			value.Dispose();
		}
	}
}
