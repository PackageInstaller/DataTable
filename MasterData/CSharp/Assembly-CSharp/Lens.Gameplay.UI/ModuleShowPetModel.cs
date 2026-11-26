using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleShowPetModel : UIModule
{
	protected const string PET_MODEL_HEAD_ROOT = "petModelHeadRoot";

	protected RectTransform m_petModelHeadRoot;

	private const string SCENE_PREFAB_PATH_test = "Program/UIScene/petCatalogScene.prefab";

	private const string SCENE_PREFAB_PATH_1 = "Program/UIScene/pre_home_stand_ui_01.prefab";

	private const string DEFAULT_IDLE_ANIM = "Idle";

	private LuaTable _luaUIModelMgr;

	private GameObject _showPetSceneGo;

	private Transform _petParent;

	private PetData petData;

	private int _petConfigId;

	private int _specialParam;

	private int _skinId;

	private int _starColorId;

	private bool _flashParam;

	private bool _bPetModLoaded;

	private EntityHandle _entityHandle;

	private int _entityId;

	private int _loadVersion;

	private PlayableAnimator _animator;

	private float _modelScale = 1f;

	private Vector3 _modelLocalPos = Vector3.zero;

	private const float MODEL_ROTATE_SPEED = 0.3f;

	private float _modelYaw;

	private bool _dragRegistered;

	public Action OnModelLoaded;

	private string SCENE_PREFAB_PATH => "Program/UIScene/pre_home_stand_ui_01.prefab";

	public GameObject PreviewSceneGo => _showPetSceneGo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_petModelHeadRoot = bind.GetComponent<RectTransform>("petModelHeadRoot");
	}

	public override void Created()
	{
		_luaUIModelMgr = LuaShitManager.GetTable("L_UIModelMgr");
		_bPetModLoaded = false;
		OpenShowPetScene();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (_showPetSceneGo != null && (bool)_showPetSceneGo)
		{
			UISceneManager.SetSceneVisible();
			CommonUtil.SetObjActive(_showPetSceneGo, active: true);
		}
		else
		{
			OpenShowPetScene();
		}
		ChangeDragRegister(register: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		ChangeDragRegister(register: false);
		if (_showPetSceneGo != null && (bool)_showPetSceneGo)
		{
			CommonUtil.SetObjActive(_showPetSceneGo, active: false);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		ChangeDragRegister(register: false);
		DisposePetEntity();
		LuaTable luaUIModelMgr = _luaUIModelMgr;
		if (luaUIModelMgr != null)
		{
			luaUIModelMgr.DoAction("RecycleHeroEnvironment");
		}
		UISceneManager.SetSceneVisible();
	}

	public override void Destroy()
	{
		ChangeDragRegister(register: false);
		DisposePetEntity();
		base.Destroy();
	}

	public bool SetPetConfig(PetData pd)
	{
		if (pd == null)
		{
			return false;
		}
		int configId = pd.configId;
		int specialParam = pd.GetSpecialParam();
		int wearSkinId = (int)pd.wearSkinId;
		int colorMatId = (int)pd.colorMatId;
		bool flag = pd.HasFlashGene();
		if (petData != null && _petConfigId == configId && _specialParam == specialParam && _skinId == wearSkinId && _starColorId == colorMatId && _flashParam == flag)
		{
			return false;
		}
		petData = pd;
		_petConfigId = configId;
		_specialParam = specialParam;
		_skinId = wearSkinId;
		_starColorId = colorMatId;
		_flashParam = flag;
		return true;
	}

	public void ReloadPet(PetData pd)
	{
		if (SetPetConfig(pd))
		{
			DisposePetEntity();
			if (_petParent != null)
			{
				LoadUIPetEntity();
			}
		}
	}

	private void DisposePetEntity()
	{
		_loadVersion++;
		_entityHandle?.GetEntity<UIPetEntity>()?.SetUIPetActive(active: false);
		if (_entityId != 0)
		{
			EntityManager.ClearUIPetEntityByConfigId(petData.configId, _entityId);
			_entityId = 0;
		}
		_entityHandle = null;
		_animator = null;
		_bPetModLoaded = false;
	}

	private void OpenShowPetScene()
	{
		UISceneManager.SetSceneVisible();
		LuaTable luaUIModelMgr = _luaUIModelMgr;
		if (luaUIModelMgr != null)
		{
			luaUIModelMgr.DoAction<string, Action<GameObject>>("LoadHeroScenePrefabAsync", SCENE_PREFAB_PATH, OnSceneLoaded);
		}
	}

	private void OnSceneLoaded(GameObject go)
	{
		if (go == null)
		{
			MJLog.LogError("奇波展示场景加载失败: {0}", SCENE_PREFAB_PATH);
			return;
		}
		_showPetSceneGo = go;
		_petParent = go.transform.Find("ModelRoot");
		CharacterAnchorFit component = _petParent.GetComponent<CharacterAnchorFit>();
		if (component != null && m_petModelHeadRoot != null)
		{
			component.followTrans = m_petModelHeadRoot;
			component.deltaFollowY = 0f;
		}
		LoadUIPetEntity();
	}

	public void LoadUIPetEntity()
	{
		if (petData == null)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petData.configId);
		if (data == null)
		{
			MJLog.LogError("找不到奇波配置: petConfigId={0}", petData.configId);
			return;
		}
		int unitId = data.unitId;
		_modelScale = CalcModelScale(data, unitId);
		_modelLocalPos = CalcModelLocalPos(data);
		EntityManager.CreateUIPetEntityData createData = default;
		createData.unitId = unitId;
		createData.petConfigId = petData.configId;
		createData.name = petData.configId.ToString();
		createData.specialParam = petData.GetSpecialParam();
		createData.skinId = (int)petData.wearSkinId;
		createData.starColorId = (int)petData.colorMatId;
		createData.flashParam = petData.HasFlashGene();
		createData.entityEntranceType = EUIEntityEntranceType.PetDetail;
		createData.animatorType = AnimatorControllerType.UIPreview;
		createData.modelPath = TDUnitTable.GetModelPath(unitId, createData.specialParam, createData.skinId);
		int loadVersion = ++_loadVersion;
		int entityId = EntityManager.CreateUIPetEntity(createData, (EntityHandle entityHandle) =>
		{
			OnPetEntityCreated(entityHandle, loadVersion, createData.petConfigId);
		}, ExternalManager.ELoadMode.Async, (UIPetEntityData entityData) =>
		{
			entityData.deferPreviewDisplay = true;
		});
		if (loadVersion == _loadVersion)
		{
			_entityId = entityId;
		}
	}

	private float CalcModelScale(TDPet petConfig, int unitId)
	{
		float num = 1f;
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		if (data.modelScale != null && data.modelScale.Count > 0)
		{
			num = data.modelScale.get_Item(0);
		}
		int num2 = petConfig.unitScale;
		if (num2 <= 0)
		{
			num2 = 10000;
		}
		float num3 = (float)num2 / 10000f;
		float num4 = 1f;
		int bodyType = petConfig.bodyType;
		IReadOnlyList<int> listVal = TDGameTable.GetData("KIBO_HANDBOOK_PETROOT_SCALE_PARAM").listVal;
		if (listVal != null && bodyType >= 1 && bodyType <= listVal.Count)
		{
			num4 = (float)listVal.get_Item(bodyType - 1) / 10000f;
		}
		return num * num3 * num4;
	}

	private Vector3 CalcModelLocalPos(TDPet petConfig)
	{
		List<float> showPetUIOffset = petConfig.showPetUIOffset;
		if (showPetUIOffset == null || showPetUIOffset.Count < 3)
		{
			return Vector3.zero;
		}
		return new Vector3(showPetUIOffset.get_Item(0), showPetUIOffset.get_Item(1), showPetUIOffset.get_Item(2));
	}

	private void OnPetEntityCreated(EntityHandle entityHandle, int loadVersion, int petConfigId)
	{
		if (entityHandle?.entity != null)
		{
			if (loadVersion != _loadVersion)
			{
				EntityManager.ClearUIPetEntityByConfigId(petConfigId, entityHandle.entity.data.entityId);
				return;
			}
			_entityId = entityHandle.entity.data.entityId;
			_entityHandle = entityHandle;
			SetUIPetEntityData();
		}
	}

	private void SetUIPetEntityData()
	{
		if (_entityHandle == null || _entityHandle.entity == null)
		{
			return;
		}
		GameObject go = _entityHandle.entity.data.transform.gameObject;
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), go) as BiologyAvatar;
		if (biologyAvatar != null)
		{
			biologyAvatar.isSync = true;
			biologyAvatar.magicaClothActive = false;
			biologyAvatar.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(EUIEntityEntranceType.PetDetail));
		}
		if (_petParent != null)
		{
			CharacterAnchorFit component = _petParent.GetComponent<CharacterAnchorFit>();
			if (component != null && biologyAvatar != null)
			{
				component.SetModelHeight(biologyAvatar.halfHeight * 2f);
			}
		}
		if (_petParent != null)
		{
			_entityHandle.entity.data.transform.SetParent(_petParent.transform);
		}
		_entityHandle.entity.data.SetLocalScale(Vector3.one * _modelScale);
		_entityHandle.entity.data.SetLocalPosition(_modelLocalPos);
		_modelYaw = 65f;
		_entityHandle.entity.data.SetRotation(Quaternion.Euler(0f, _modelYaw, 0f));
		_animator = _entityHandle.entity.data.animator;
		if (_animator != null)
		{
			_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			_animator.updateMode = PlayableAnimator.UpdateMode.Normal;
		}
		_bPetModLoaded = true;
		PlayAnim("Idle");
		_animator?.UpdatePlayable(withEvaluate: true);
		_entityHandle.GetEntity<UIPetEntity>()?.ShowPreviewModel();
		OnModelLoaded?.Invoke();
	}

	public void PlayAnim(string animName)
	{
		if (_bPetModLoaded && !(_animator == null) && !string.IsNullOrEmpty(animName))
		{
			_animator.Play(animName);
		}
	}

	private void ChangeDragRegister(bool register)
	{
		if (_dragRegistered != register)
		{
			_dragRegistered = register;
			if (register)
			{
				ScreenTouch.On_Drag += OnModelDrag;
			}
			else
			{
				ScreenTouch.On_Drag -= OnModelDrag;
			}
		}
	}

	private void OnModelDrag(Gesture gesture)
	{
		if (_bPetModLoaded && _entityHandle != null && _entityHandle.entity != null)
		{
			float x = gesture.deltaPosition.x;
			if (!Mathf.Approximately(x, 0f))
			{
				_modelYaw -= x * 0.3f;
				_entityHandle.entity.data.SetRotation(Quaternion.Euler(0f, _modelYaw, 0f));
			}
		}
	}
}
