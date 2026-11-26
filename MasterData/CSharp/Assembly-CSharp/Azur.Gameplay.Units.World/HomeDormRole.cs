using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Gameplay.Modules.HomeDorm;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools.Face;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class HomeDormRole : WorldUnit
{
	private const int INTERACT_STORY_BRANCH_ID = 116;

	private int m_CurTalkId;

	private Dictionary<int, WorldInteractObject> m_interactDic;

	public List<Renderer> npcRendererList;

	public List<MaterialPropertyBlock> npcRendererMaterialPropertyBlockList;

	public override string ClassName => "HomeDormRole";

	public int RoleId { get; private set; }

	public EntityHandle Entity { get; private set; }

	public void Populate(int roleId)
	{
		RoleId = roleId;
	}

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
	}

	public override void GenAOIObjectData()
	{
		base.GenAOIObjectData();
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		WorldEntity worldEntity = worldInstance as WorldEntity;
		Entity = EntityManager.GetEntity(worldEntity.data.entityId);
		PlayableAnimator animator = worldEntity.data.animator;
		animator.enabled = false;
		animator.applyRootMotion = false;
		animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		InitWorldEntitySystem();
		InitModelHomeDormSettings();
		OnRefreshRegisterInteract(force: true);
		AzurWorld.HomeDormMgr.Dispatch(EHomeDormEvents.RoleEntityChange);
	}

	protected void InitWorldEntitySystem()
	{
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
		OnRemoveAllInteract();
		DisposeMaterial();
	}

	public void OnRefreshRegisterInteract(bool force = false)
	{
		int curTalkId = OnGetRoleTalkId();
		int curTalkId2 = m_CurTalkId;
		m_CurTalkId = curTalkId;
		if ((m_CurTalkId != curTalkId2) | force)
		{
			if (curTalkId2 > 0)
			{
				OnRemoveInteractByInteractId(116);
			}
			OnAddInteractData(116, m_CurTalkId.ToString());
		}
	}

	private WorldInteractData OnAddInteractData(int interactId, string interactParam = null, LangString btnName = null, string btnIcon = null)
	{
		if (m_interactDic == null)
		{
			m_interactDic = new Dictionary<int, WorldInteractObject>(4);
		}
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data == null)
		{
			return null;
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(Entity, interactId);
		if (worldInteractObject == null)
		{
			return null;
		}
		m_interactDic.TryAdd(interactId, worldInteractObject);
		WorldInteractData data2 = worldInteractObject.GetData();
		data2.SetLangString((btnName == null) ? data.desc : btnName);
		data2.OverrideBtnIcon = (string.IsNullOrEmpty(btnIcon) ? null : btnIcon);
		HomeDormStoryBranchAction.ActionParams actionParams = new HomeDormStoryBranchAction.ActionParams
		{
			inDormStoryId = int.Parse(interactParam),
			outDormStoryId = 0,
			heroId = RoleId
		};
		string overrideParam = HomeDormStoryBranchAction.ActionParams2Json(ref actionParams);
		data2.overrideParam = overrideParam;
		return data2;
	}

	private void OnRemoveAllInteract()
	{
		if (m_interactDic == null)
		{
			return;
		}
		foreach (KeyValuePair<int, WorldInteractObject> item in m_interactDic)
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(Entity, item.Key);
		}
		m_interactDic.Clear();
	}

	private void OnRemoveInteractByInteractId(int interactId)
	{
		if (m_interactDic != null && m_interactDic.TryGetValue(interactId, out var value))
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(Entity, value.GetConfigId());
			m_interactDic.Remove(interactId);
		}
	}

	private int OnGetRoleTalkId()
	{
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(AzurWorld.HomeDormMgr.OnGetCurRoleId());
		if (data == null)
		{
			return 0;
		}
		int result = data.regularTalkId;
		TDHomeDormFurniture value = AzurWorld.HomeDormMgr.OnGetFurnitureConfig();
		if (value == null)
		{
			return result;
		}
		switch (value.type)
		{
		case 4:
			result = data.sleepTalkId;
			break;
		case 3:
			result = data.bathTalkId;
			break;
		}
		return result;
	}

	private void InitModelHomeDormSettings()
	{
		if (AzurWorld.HomeDormMgr.IsInDorm)
		{
			Transform rawTransform = Entity.GetEntity<WorldEntity>().transform.GetRawTransform();
			CharacterFakeLightDir characterFakeLightDir = new GameObject("CharacterFakeLightDir").transform.gameObject.AddComponent<CharacterFakeLightDir>();
			characterFakeLightDir.transform.parent = rawTransform.FindInChildrenTransform("Spine", includeHidden: true) ?? rawTransform;
			characterFakeLightDir.transform.ResetLocal();
			characterFakeLightDir.transform.localEulerAngles = new Vector3(120f, -40f, 0f);
			characterFakeLightDir.SetCharacterList(rawTransform.FindInChildrenTransform("Global", includeHidden: true).parent.gameObject);
			characterFakeLightDir.isGlobal = false;
			characterFakeLightDir.fakeLightMode = CharacterFakeLightDir.EFakeLightMode.Mul;
			characterFakeLightDir.lightColor = new Color(0.85f, 0.85f, 0.85f, 1f);
			CharacterShadowReceiveSetter characterShadowReceiveSetter = new GameObject("CharacterShadowReceiveSetter").transform.gameObject.AddComponent<CharacterShadowReceiveSetter>();
			characterShadowReceiveSetter.transform.parent = rawTransform.FindInChildrenTransform("Global", includeHidden: true).parent;
			characterShadowReceiveSetter.transform.ResetLocal();
			characterShadowReceiveSetter.characterList.Clear();
			characterShadowReceiveSetter.characterList.Add(rawTransform.FindInChildrenTransform("Global", includeHidden: true).parent.gameObject);
			BiologyAvatar componentInChildren = rawTransform.GetComponentInChildren<BiologyAvatar>();
			componentInChildren?.UsePreviewLevel();
			componentInChildren.skinRenderer.UseHighQuality = true;
			InitMaterial();
			InitMaterialWetnessParams();
			rawTransform.GetComponentInChildren<BiologyAvatar>().animator.gameObject.AddComponent<PupilControl>();
		}
	}

	public void InitMaterial()
	{
		Transform rawTransform = Entity.GetEntity<WorldEntity>().transform.GetRawTransform();
		npcRendererList = rawTransform.GetComponentsInChildren<Renderer>().ToList();
		npcRendererMaterialPropertyBlockList = new List<MaterialPropertyBlock>();
		while (npcRendererMaterialPropertyBlockList.Count < npcRendererList.Count)
		{
			npcRendererMaterialPropertyBlockList.Add(new MaterialPropertyBlock());
		}
	}

	private void DisposeMaterial()
	{
		npcRendererList.Clear();
		npcRendererList = null;
		npcRendererMaterialPropertyBlockList.Clear();
		npcRendererMaterialPropertyBlockList = null;
	}

	private void InitMaterialWetnessParams()
	{
		for (int i = 0; i < npcRendererList.Count; i++)
		{
			MaterialPropertyBlock materialPropertyBlock = npcRendererMaterialPropertyBlockList.get_Item(i);
			Renderer r = npcRendererList.get_Item(i);
			r.AZGetPropertyBlock("HomeDormRole", materialPropertyBlock);
			materialPropertyBlock.SetFloat("_Wet", 0f);
			materialPropertyBlock.SetFloat("_Wetness", 0f);
			r.AZSetPropertyBlock("HomeDormRole", materialPropertyBlock);
		}
	}

	public void ResetMaterialWetnessParams()
	{
		InitMaterialWetnessParams();
	}

	public float GetWetness()
	{
		if (npcRendererList.Count == 0 || npcRendererMaterialPropertyBlockList.Count == 0)
		{
			MJLog.LogError("HomeDormRole 材质功能部分初始化异常");
			return 0f;
		}
		MaterialPropertyBlock materialPropertyBlock = npcRendererMaterialPropertyBlockList.get_Item(0);
		npcRendererList.get_Item(0).AZGetPropertyBlock("HomeDormRole", materialPropertyBlock);
		return materialPropertyBlock.GetFloat("_Wetness");
	}

	public void SetWetness(float wetness)
	{
		if (npcRendererList.Count == 0 || npcRendererMaterialPropertyBlockList.Count == 0)
		{
			MJLog.LogError("HomeDormRole 材质功能部分初始化异常");
			return;
		}
		for (int i = 0; i < npcRendererList.Count; i++)
		{
			MaterialPropertyBlock materialPropertyBlock = npcRendererMaterialPropertyBlockList.get_Item(i);
			Renderer r = npcRendererList.get_Item(i);
			r.AZGetPropertyBlock("HomeDormRole", materialPropertyBlock);
			materialPropertyBlock.SetFloat("_Wet", 1f);
			materialPropertyBlock.SetFloat("_Wetness", wetness);
			r.AZSetPropertyBlock("HomeDormRole", materialPropertyBlock);
		}
	}

	public void SetLookAtIkEnableStatus(bool isEnable)
	{
		if (isEnable)
		{
			Entity?.GetEntity<WorldEntity>()?.Transmit(ETransmitType.EnableLookAtIK, null);
			Entity?.GetEntity<WorldEntity>()?.Transmit(ETransmitType.EnableNPCLookAtPlayer, null);
		}
		else
		{
			Entity?.GetEntity<WorldEntity>()?.Transmit(ETransmitType.DisableLookAtIK, null);
			Entity?.GetEntity<WorldEntity>()?.Transmit(ETransmitType.DisableNPCLookAtPlayer, null);
		}
	}
}
