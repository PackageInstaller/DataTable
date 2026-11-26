using System;
using System.Collections.Generic;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(5)]
public class EffectMaterialHelper : SubEffectBase, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	public enum RendererMode
	{
		CharacterSkinnedMesh,
		NonCharacterMesh,
		NonCharacterSkinnedMesh
	}

	[Header("Renderer")]
	public GameObject characterRoot;

	public bool useSelfRoot;

	public RendererMode rendererMode;

	[HideInInspector]
	public bool useMeshRender;

	public List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer>();

	public List<MeshRenderer> meshrenderers = new List<MeshRenderer>();

	public string[] cullings = new string[0];

	public bool cullWeapon;

	public string[] weaponCullings = new string[0];

	public string[] weaponAllowlist = new string[0];

	public bool cullNonWeapon;

	public string[] nonWeaponCullings = new string[0];

	public string[] nonWeaponAllowlist = new string[0];

	[Tooltip("默认剔除名称包含 mesh_bodyeffect 的 Renderer（如 mesh_bodyeffect01、mesh_bodyeffect02），勾选后保留")]
	public bool keepBodyFace;

	[Tooltip("默认剔除名称包含 mesh_bodytrans 的 Renderer（如 mesh_bodytrans、mesh_bodytrans01），勾选后保留")]
	public bool keepBodyTrans;

	public Material material;

	public bool removeNullMat;

	public bool useSharedMaterial;

	[Header("Character Fade")]
	public bool UseCharacterFade;

	public Renderer[] renderersfade;

	[Space(8f)]
	public List<AvatarBehaviour> targets = new List<AvatarBehaviour>();

	[Range(0f, 1f)]
	public float visibility;

	private readonly Dictionary<Material, int> maskIndexs = new Dictionary<Material, int>();

	private bool m_LastUseCharacterFade;

	private bool m_CharacterFadeInitialized;

	private GameObject m_CharacterFadeRoot;

	private readonly List<BiologyAvatar> m_ObservedAvatars = new List<BiologyAvatar>();

	private GameObject m_AvatarListenerRoot;

	private bool m_InitializePending;

	private bool hasUpdated;

	public List<int?> materialIDs = new List<int?>();

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	private Material m_insMaterial;

	private float last_visibility = -114514f;

	private readonly HashSet<SkinnedMeshRenderer> cantRemoveRenderers = new HashSet<SkinnedMeshRenderer>();

	private readonly HashSet<MeshRenderer> cantRemoveMeshRenderers = new HashSet<MeshRenderer>();

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (characterRoot != null)
			{
				return characterRoot.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	public Material insMaterial
	{
		get
		{
			if (!m_insMaterial && (bool)material)
			{
				if (Application.isPlaying)
				{
					m_insMaterial = new Material(material);
				}
				else
				{
					m_insMaterial = material;
				}
			}
			return m_insMaterial;
		}
	}

	private bool IsUsingNewCullingMode
	{
		get
		{
			if (!cullWeapon && !cullNonWeapon && (weaponCullings == null || weaponCullings.Length == 0) && (nonWeaponCullings == null || nonWeaponCullings.Length == 0) && (weaponAllowlist == null || weaponAllowlist.Length == 0))
			{
				if (nonWeaponAllowlist != null)
				{
					return nonWeaponAllowlist.Length != 0;
				}
				return false;
			}
			return true;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.EffectMaterialHelper;

	public void ReTarget(GameObject newTarget)
	{
		ClearAvatarListeners();
		DisableCharacterFade();
		RemoveMaterial();
		MeshRenderRemoveMaterial();
		renderers.Clear();
		meshrenderers.Clear();
		characterRoot = newTarget;
		Initialize();
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		ClearAvatarListeners();
		if ((bool)m_insMaterial)
		{
			UnityEngine.Object.DestroyImmediate(m_insMaterial);
		}
	}

	private void ResolveRoot()
	{
		if (useSelfRoot)
		{
			characterRoot = gameObject;
		}
		else if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ResolveRoot();
		SyncAvatarListeners();
		renderers.Clear();
		meshrenderers.Clear();
		if (gameObject.activeSelf)
		{
			CollectRenderer();
			if (rendererMode == RendererMode.NonCharacterMesh)
			{
				MeshRenderAddMaterial();
			}
			else
			{
				AddMaterial();
			}
		}
		SyncCharacterFadeState(force: true);
	}

	public void Initialize()
	{
		RemoveMaterial();
		MeshRenderRemoveMaterial();
		ResolveRoot();
		SyncAvatarListeners();
		renderers.Clear();
		meshrenderers.Clear();
		if (gameObject.activeSelf)
		{
			CollectRenderer();
			if (rendererMode == RendererMode.NonCharacterMesh)
			{
				MeshRenderAddMaterial();
			}
			else
			{
				AddMaterial();
			}
			SyncCharacterFadeState(force: true);
		}
	}

	private void OnDisable()
	{
		ClearAvatarListeners();
		RemoveMaterial();
		MeshRenderRemoveMaterial();
		renderers.Clear();
		meshrenderers.Clear();
		DisableCharacterFade();
		m_CharacterFadeInitialized = false;
	}

	protected override void Bind(IModel model)
	{
		ClearAvatarListeners();
		DisableCharacterFade();
		if (gameObject.activeSelf)
		{
			RemoveMaterial();
			MeshRenderRemoveMaterial();
		}
		renderers.Clear();
		meshrenderers.Clear();
		characterRoot = model.gameObject;
		ResolveRoot();
		SyncAvatarListeners();
		if (!gameObject.activeSelf)
		{
			return;
		}
		if (Application.isPlaying)
		{
			if ((bool)m_insMaterial && (object)m_insMaterial != material)
			{
				UnityEngine.Object.Destroy(m_insMaterial);
			}
			m_insMaterial = ((material != null) ? new Material(material) : null);
		}
		else
		{
			m_insMaterial = material;
		}
		CollectRenderer();
		if (rendererMode == RendererMode.NonCharacterMesh)
		{
			MeshRenderAddMaterial();
		}
		else
		{
			AddMaterial();
		}
		SyncCharacterFadeState(force: true);
	}

	[Obsolete("Use EffectAutoMultiCol.effectFadeControl for effect visibility.")]
	public void SetFade(float value)
	{
	}

	protected override void UnBind()
	{
		ClearAvatarListeners();
		DisableCharacterFade();
		RemoveMaterial();
		MeshRenderRemoveMaterial();
		renderers.Clear();
		meshrenderers.Clear();
		characterRoot = null;
	}

	private void SyncAvatarListeners()
	{
		if (!isActiveAndEnabled)
		{
			ClearAvatarListeners();
		}
		else
		{
			if (m_AvatarListenerRoot == characterRoot)
			{
				return;
			}
			ClearAvatarListeners();
			m_AvatarListenerRoot = characterRoot;
			if (characterRoot == null)
			{
				return;
			}
			characterRoot.GetComponentsInChildren(includeInactive: true, m_ObservedAvatars);
			foreach (BiologyAvatar observedAvatar in m_ObservedAvatars)
			{
				if ((bool)observedAvatar)
				{
					observedAvatar.AddPartUpdateListener(OnAvatarPartUpdated);
					observedAvatar.AddAllPartUpdateListener(OnAvatarPartsUpdated);
				}
			}
		}
	}

	private void ClearAvatarListeners()
	{
		foreach (BiologyAvatar observedAvatar in m_ObservedAvatars)
		{
			if ((bool)observedAvatar)
			{
				observedAvatar.RemovePartUpdateListener(OnAvatarPartUpdated);
				observedAvatar.RemoveAllPartUpdateListener(OnAvatarPartsUpdated);
			}
		}
		m_ObservedAvatars.Clear();
		m_AvatarListenerRoot = null;
		m_InitializePending = false;
	}

	private void OnAvatarPartUpdated(PartAsset.PartType partType, PartAsset.LodLv lodLv)
	{
		OnAvatarPartsUpdated();
	}

	private void OnAvatarPartsUpdated()
	{
		if (isActiveAndEnabled)
		{
			m_InitializePending = true;
		}
	}

	private void CharacterRoot()
	{
		if (!(characterRoot != null))
		{
			return;
		}
		if (targets == null)
		{
			targets = new List<AvatarBehaviour>();
		}
		AvatarBehaviour[] componentsInChildren = characterRoot.GetComponentsInChildren<AvatarBehaviour>();
		foreach (AvatarBehaviour avatarBehaviour in componentsInChildren)
		{
			if (!targets.Contains(avatarBehaviour) && avatarBehaviour != null)
			{
				targets.Add(avatarBehaviour);
			}
		}
	}

	private void LateUpdate()
	{
		SyncAvatarListeners();
		if (m_InitializePending)
		{
			m_InitializePending = false;
			Initialize();
			if (TryGetComponent<ImmuneBuffHelper>(out var component) && component.isActiveAndEnabled && component.GetCharacterRoot() == characterRoot)
			{
				component.ReTarget(characterRoot);
			}
		}
		SyncCharacterFadeState(force: false);
		BiologyDataFadeOn();
	}

	private void SyncCharacterFadeState(bool force)
	{
		bool flag = UseCharacterFade && m_CharacterFadeRoot != characterRoot;
		if (force || !m_CharacterFadeInitialized || m_LastUseCharacterFade != UseCharacterFade || flag)
		{
			if (UseCharacterFade)
			{
				EnableCharacterFade();
			}
			else
			{
				DisableCharacterFade();
			}
			m_LastUseCharacterFade = UseCharacterFade;
			m_CharacterFadeInitialized = true;
		}
	}

	private void EnableCharacterFade()
	{
		DisableCharacterFade();
		if (!(characterRoot == null))
		{
			m_CharacterFadeRoot = characterRoot;
			renderersfade = characterRoot.GetComponentsInChildren<Renderer>();
			CharacterRoot();
			maskIndexs.Clear();
			SetFadeOn();
			last_visibility = float.MinValue;
			BiologyDataFadeOn();
		}
	}

	private void DisableCharacterFade()
	{
		ClearFadeOn();
		if (targets != null)
		{
			foreach (AvatarBehaviour target in targets)
			{
				if ((bool)target)
				{
					target.renderBev.CancelFade(ERenderLayer.EffectMaterialHelper);
				}
			}
			targets.Clear();
		}
		maskIndexs.Clear();
		renderersfade = null;
		m_CharacterFadeRoot = null;
		last_visibility = float.MinValue;
	}

	private void BiologyDataFadeOn()
	{
		if (!UseCharacterFade || targets == null || targets.Count < 1 || Mathf.Approximately(last_visibility, visibility))
		{
			return;
		}
		foreach (AvatarBehaviour target in targets)
		{
			if ((bool)target)
			{
				target.renderBev.ApplyFade(visibility, ERenderLayer.EffectMaterialHelper);
			}
		}
		last_visibility = visibility;
	}

	private bool HasLegacyCullings()
	{
		if (cullings != null)
		{
			return cullings.Length != 0;
		}
		return false;
	}

	private static bool MatchesPattern(string name, string pattern)
	{
		int num = name.IndexOf(pattern, StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		int num2 = num + pattern.Length;
		if (num2 != name.Length && name.get_Chars(num2) != '_')
		{
			return char.IsDigit(name.get_Chars(num2));
		}
		return true;
	}

	private bool IsCulledByName(string rendererName)
	{
		if (!keepBodyFace && rendererName.Contains("mesh_bodyeffect"))
		{
			return true;
		}
		if (!keepBodyTrans && rendererName.Contains("mesh_bodytrans"))
		{
			return true;
		}
		bool flag = rendererName.Contains("mesh_weapon_battle");
		if (IsUsingNewCullingMode)
		{
			if (flag)
			{
				if (weaponAllowlist != null && weaponAllowlist.Length != 0)
				{
					for (int i = 0; i < weaponAllowlist.Length; i++)
					{
						string text = weaponAllowlist[i];
						if (!string.IsNullOrEmpty(text) && MatchesPattern(rendererName, text))
						{
							return false;
						}
					}
					return true;
				}
				if (cullWeapon)
				{
					return true;
				}
				if (weaponCullings != null)
				{
					for (int j = 0; j < weaponCullings.Length; j++)
					{
						string text2 = weaponCullings[j];
						if (!string.IsNullOrEmpty(text2) && MatchesPattern(rendererName, text2))
						{
							return true;
						}
					}
				}
			}
			else
			{
				if (nonWeaponAllowlist != null && nonWeaponAllowlist.Length != 0)
				{
					for (int k = 0; k < nonWeaponAllowlist.Length; k++)
					{
						string text3 = nonWeaponAllowlist[k];
						if (!string.IsNullOrEmpty(text3) && MatchesPattern(rendererName, text3))
						{
							return false;
						}
					}
					return true;
				}
				if (cullNonWeapon)
				{
					return true;
				}
				if (nonWeaponCullings != null)
				{
					for (int l = 0; l < nonWeaponCullings.Length; l++)
					{
						string text4 = nonWeaponCullings[l];
						if (!string.IsNullOrEmpty(text4) && MatchesPattern(rendererName, text4))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		if (cullings != null)
		{
			for (int m = 0; m < cullings.Length; m++)
			{
				string text5 = cullings[m];
				if (!string.IsNullOrEmpty(text5) && MatchesPattern(rendererName, text5))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CollectRenderer()
	{
		renderers.Clear();
		meshrenderers.Clear();
		if (characterRoot == null)
		{
			return;
		}
		switch (rendererMode)
		{
		case RendererMode.NonCharacterMesh:
		{
			List<MeshRenderer> list2 = CollectionPool<List<MeshRenderer>, MeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list2);
			for (int j = 0; j < list2.Count; j++)
			{
				MeshRenderer meshRenderer = list2.get_Item(j);
				if (!(meshRenderer == null) && !IsCulledByName(meshRenderer.name))
				{
					meshrenderers.Add(meshRenderer);
				}
			}
			CollectionPool<List<MeshRenderer>, MeshRenderer>.Release(list2);
			return;
		}
		case RendererMode.NonCharacterSkinnedMesh:
		{
			List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list);
			for (int i = 0; i < list.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = list.get_Item(i);
				if (!(skinnedMeshRenderer == null) && !IsCulledByName(skinnedMeshRenderer.name))
				{
					renderers.Add(skinnedMeshRenderer);
				}
			}
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
			return;
		}
		}
		List<SkinnedMeshRenderer> list3 = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
		characterRoot.GetComponentsInChildren(list3);
		for (int k = 0; k < list3.Count; k++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer2 = list3.get_Item(k);
			if (!(skinnedMeshRenderer2 == null))
			{
				string text = skinnedMeshRenderer2.name;
				if (!IsCulledByName(text) && text.Contains("mesh_"))
				{
					renderers.Add(skinnedMeshRenderer2);
				}
			}
		}
		CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list3);
	}

	private Material GetActiveMaterial()
	{
		if (!Application.isPlaying)
		{
			return material;
		}
		return insMaterial;
	}

	private void AddMaterial()
	{
		Material activeMaterial = GetActiveMaterial();
		if (activeMaterial == null)
		{
			return;
		}
		string value = activeMaterial.name;
		bool flag = false;
		int count = renderers.Count;
		for (int i = 0; i < count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = renderers.get_Item(i);
			tempSharedMaterials.Clear();
			skinnedMeshRenderer.GetSharedMaterials(tempSharedMaterials);
			bool flag2 = true;
			for (int j = 0; j < tempSharedMaterials.Count; j++)
			{
				Material material = tempSharedMaterials.get_Item(j);
				if (material == null)
				{
					flag = true;
				}
				else if (material.name.Contains(value))
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				tempSharedMaterials.Add(activeMaterial);
				skinnedMeshRenderer.SetSharedMaterials(tempSharedMaterials);
			}
		}
		if (flag && removeNullMat)
		{
			RemoveNullMaterials();
		}
	}

	private void MeshRenderAddMaterial()
	{
		Material activeMaterial = GetActiveMaterial();
		if (activeMaterial == null)
		{
			return;
		}
		string value = activeMaterial.name;
		bool flag = false;
		int count = meshrenderers.Count;
		for (int i = 0; i < count; i++)
		{
			MeshRenderer meshRenderer = meshrenderers.get_Item(i);
			tempSharedMaterials.Clear();
			meshRenderer.GetSharedMaterials(tempSharedMaterials);
			bool flag2 = true;
			for (int j = 0; j < tempSharedMaterials.Count; j++)
			{
				Material material = tempSharedMaterials.get_Item(j);
				if (material == null)
				{
					flag = true;
				}
				else if (material.name.Contains(value))
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				tempSharedMaterials.Add(activeMaterial);
				meshRenderer.SetSharedMaterials(tempSharedMaterials);
			}
		}
		if (flag && removeNullMat)
		{
			MeshRenderRemoveNullMaterials();
		}
	}

	private void RemoveNullMaterials()
	{
		int count = renderers.Count;
		for (int i = 0; i < count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = renderers.get_Item(i);
			tempSharedMaterials.Clear();
			skinnedMeshRenderer.GetSharedMaterials(tempSharedMaterials);
			int num = tempSharedMaterials.Count;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (tempSharedMaterials.get_Item(num2) == null)
				{
					num--;
					tempSharedMaterials.set_Item(num2, tempSharedMaterials.get_Item(num));
				}
			}
			if (num != tempSharedMaterials.Count)
			{
				tempSharedMaterials.RemoveRange(num, tempSharedMaterials.Count - num);
				skinnedMeshRenderer.SetSharedMaterials(tempSharedMaterials);
			}
		}
	}

	private void MeshRenderRemoveNullMaterials()
	{
		int count = meshrenderers.Count;
		for (int i = 0; i < count; i++)
		{
			MeshRenderer meshRenderer = meshrenderers.get_Item(i);
			tempSharedMaterials.Clear();
			meshRenderer.GetSharedMaterials(tempSharedMaterials);
			int num = tempSharedMaterials.Count;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (tempSharedMaterials.get_Item(num2) == null)
				{
					num--;
					tempSharedMaterials.set_Item(num2, tempSharedMaterials.get_Item(num));
				}
			}
			if (num != tempSharedMaterials.Count)
			{
				tempSharedMaterials.RemoveRange(num, tempSharedMaterials.Count - num);
				meshRenderer.SetSharedMaterials(tempSharedMaterials);
			}
		}
	}

	private void RemoveMaterial()
	{
		Material activeMaterial = GetActiveMaterial();
		if (activeMaterial == null || characterRoot == null)
		{
			return;
		}
		string value = activeMaterial.name;
		int instanceID = GetInstanceID();
		EffectMaterialHelper[] componentsInChildren = characterRoot.GetComponentsInChildren<EffectMaterialHelper>();
		foreach (EffectMaterialHelper effectMaterialHelper in componentsInChildren)
		{
			if (effectMaterialHelper == null || effectMaterialHelper.GetInstanceID() == instanceID || !effectMaterialHelper.isActiveAndEnabled || !IsSameSourceMaterial(effectMaterialHelper, this.material))
			{
				continue;
			}
			int count = renderers.Count;
			for (int j = 0; j < count; j++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = renderers.get_Item(j);
				if (skinnedMeshRenderer != null && effectMaterialHelper.renderers.Contains(skinnedMeshRenderer))
				{
					cantRemoveRenderers.Add(skinnedMeshRenderer);
				}
			}
		}
		int count2 = renderers.Count;
		for (int k = 0; k < count2; k++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer2 = renderers.get_Item(k);
			if (skinnedMeshRenderer2 == null)
			{
				continue;
			}
			if (cantRemoveRenderers.Contains(skinnedMeshRenderer2))
			{
				EffectMaterialHelper effectMaterialHelper2 = null;
				foreach (EffectMaterialHelper effectMaterialHelper3 in componentsInChildren)
				{
					if (!(effectMaterialHelper3 == null) && effectMaterialHelper3.GetInstanceID() != instanceID && effectMaterialHelper3.isActiveAndEnabled && IsSameSourceMaterial(effectMaterialHelper3, this.material) && effectMaterialHelper3.renderers != null && effectMaterialHelper3.renderers.Contains(skinnedMeshRenderer2))
					{
						effectMaterialHelper2 = effectMaterialHelper3;
						break;
					}
				}
				Material material = ((effectMaterialHelper2 != null) ? effectMaterialHelper2.GetActiveMaterial() : null);
				if (!(material != null) || (object)material == activeMaterial)
				{
					continue;
				}
				tempSharedMaterials.Clear();
				skinnedMeshRenderer2.GetSharedMaterials(tempSharedMaterials);
				bool flag = false;
				for (int m = 0; m < tempSharedMaterials.Count; m++)
				{
					if ((object)tempSharedMaterials.get_Item(m) == activeMaterial)
					{
						tempSharedMaterials.set_Item(m, material);
						flag = true;
					}
				}
				if (flag)
				{
					skinnedMeshRenderer2.SetSharedMaterials(tempSharedMaterials);
				}
				continue;
			}
			tempSharedMaterials.Clear();
			skinnedMeshRenderer2.GetSharedMaterials(tempSharedMaterials);
			int num = tempSharedMaterials.Count;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Material material2 = tempSharedMaterials.get_Item(num2);
				if (!(material2 == null) && material2.name.Contains(value))
				{
					num--;
					tempSharedMaterials.set_Item(num2, tempSharedMaterials.get_Item(num));
				}
			}
			if (num != tempSharedMaterials.Count)
			{
				tempSharedMaterials.RemoveRange(num, tempSharedMaterials.Count - num);
				skinnedMeshRenderer2.SetSharedMaterials(tempSharedMaterials);
			}
		}
		cantRemoveRenderers.Clear();
	}

	private static bool IsSameSourceMaterial(EffectMaterialHelper other, Material selfSourceMaterial)
	{
		if (other != null && other.material != null && selfSourceMaterial != null)
		{
			return (object)other.material == selfSourceMaterial;
		}
		return false;
	}

	private void MeshRenderRemoveMaterial()
	{
		Material activeMaterial = GetActiveMaterial();
		if (activeMaterial == null || characterRoot == null)
		{
			return;
		}
		string value = activeMaterial.name;
		int instanceID = GetInstanceID();
		EffectMaterialHelper[] componentsInChildren = characterRoot.GetComponentsInChildren<EffectMaterialHelper>();
		foreach (EffectMaterialHelper effectMaterialHelper in componentsInChildren)
		{
			if (effectMaterialHelper == null || effectMaterialHelper.GetInstanceID() == instanceID || !effectMaterialHelper.isActiveAndEnabled || !IsSameSourceMaterial(effectMaterialHelper, this.material))
			{
				continue;
			}
			int count = meshrenderers.Count;
			for (int j = 0; j < count; j++)
			{
				MeshRenderer meshRenderer = meshrenderers.get_Item(j);
				if (meshRenderer != null && effectMaterialHelper.meshrenderers.Contains(meshRenderer))
				{
					cantRemoveMeshRenderers.Add(meshRenderer);
				}
			}
		}
		int count2 = meshrenderers.Count;
		for (int k = 0; k < count2; k++)
		{
			MeshRenderer meshRenderer2 = meshrenderers.get_Item(k);
			if (meshRenderer2 == null)
			{
				continue;
			}
			if (cantRemoveMeshRenderers.Contains(meshRenderer2))
			{
				EffectMaterialHelper effectMaterialHelper2 = null;
				foreach (EffectMaterialHelper effectMaterialHelper3 in componentsInChildren)
				{
					if (!(effectMaterialHelper3 == null) && effectMaterialHelper3.GetInstanceID() != instanceID && effectMaterialHelper3.isActiveAndEnabled && IsSameSourceMaterial(effectMaterialHelper3, this.material) && effectMaterialHelper3.meshrenderers != null && effectMaterialHelper3.meshrenderers.Contains(meshRenderer2))
					{
						effectMaterialHelper2 = effectMaterialHelper3;
						break;
					}
				}
				Material material = ((effectMaterialHelper2 != null) ? effectMaterialHelper2.GetActiveMaterial() : null);
				if (!(material != null) || (object)material == activeMaterial)
				{
					continue;
				}
				tempSharedMaterials.Clear();
				meshRenderer2.GetSharedMaterials(tempSharedMaterials);
				bool flag = false;
				for (int m = 0; m < tempSharedMaterials.Count; m++)
				{
					if ((object)tempSharedMaterials.get_Item(m) == activeMaterial)
					{
						tempSharedMaterials.set_Item(m, material);
						flag = true;
					}
				}
				if (flag)
				{
					meshRenderer2.SetSharedMaterials(tempSharedMaterials);
				}
				continue;
			}
			tempSharedMaterials.Clear();
			meshRenderer2.GetSharedMaterials(tempSharedMaterials);
			int num = tempSharedMaterials.Count;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Material material2 = tempSharedMaterials.get_Item(num2);
				if (!(material2 == null) && material2.name.Contains(value))
				{
					num--;
					tempSharedMaterials.set_Item(num2, tempSharedMaterials.get_Item(num));
				}
			}
			if (num != tempSharedMaterials.Count)
			{
				tempSharedMaterials.RemoveRange(num, tempSharedMaterials.Count - num);
				meshRenderer2.SetSharedMaterials(tempSharedMaterials);
			}
		}
		cantRemoveMeshRenderers.Clear();
	}

	private void SetFadeOn()
	{
		if (renderersfade == null)
		{
			return;
		}
		for (int i = 0; i < renderersfade.Length; i++)
		{
			Renderer renderer = renderersfade[i];
			if (renderer == null)
			{
				continue;
			}
			Material sharedMaterial = renderer.sharedMaterial;
			if (((!sharedMaterial || !sharedMaterial.shader || !(sharedMaterial.shader.name == "Lens Render Pipeline/CharacterShadowProxy")) && !CharacterShaderUtility.IsCharacterMaterialShader(sharedMaterial)) || !RendererMaterialInstanceManager.TryGetWritableMaterials(renderer, "EffectMaterialHelper", tempSharedMaterials))
			{
				continue;
			}
			Material material = tempSharedMaterials.get_Item(0);
			if ((bool)material && !maskIndexs.ContainsKey(material))
			{
				int num = material.EnableKeyword("_FADE_ON", "_FadeOnMask");
				if (num >= 0)
				{
					maskIndexs.set_Item(material, num);
				}
			}
		}
		tempSharedMaterials.Clear();
	}

	private void ClearFadeOn()
	{
		foreach (KeyValuePair<Material, int> maskIndex in maskIndexs)
		{
			if ((bool)maskIndex.Key)
			{
				maskIndex.Key.DisableKeyword("_FADE_ON", "_FadeOnMask", maskIndex.Value);
			}
		}
		maskIndexs.Clear();
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!useSelfRoot && !(characterRoot == null) && !(characterRoot == gameObject))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = characterRoot.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform target)
	{
		if (slot == 0)
		{
			ReTarget(target.gameObject);
		}
	}
}
