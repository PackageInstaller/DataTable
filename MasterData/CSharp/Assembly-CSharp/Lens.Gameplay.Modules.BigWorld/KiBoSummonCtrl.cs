using System.Collections.Generic;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonCtrl
{
	public const string VALID_SELECT_EFFECT_MEDIA_PACK_NAME = "pre_kibo_summon_mark_green";

	public const string INVALID_SELECT_EFFECT_MEDIA_PACK_NAME = "pre_kibo_summon_mark_red";

	public const string AIM_RANGE_EFFECT_MEDIA_PACK_NAME = "pre_warning_garrison_range";

	public const string DRAG_RANGE_EFFECT_MEDIA_PACK_NAME = "pre_kibo_summon_range";

	public const string CIRCLE_SKILL_RANGE_EFFECT_MEDIA_PACK_NAME = "pre_warning_startskill_range";

	public const string SQUARE_SKILL_RANGE_EFFECT_MEDIA_PACK_NAME = "pre_warning_startskill_range_cube";

	public const string EFFECT_ALPHA_PATH = "Effect/Battle/Common/pre_kibobattle_effectfade.prefab";

	private const string m_GreenEffectPath = "Effect/Battle/Common/pre_KiboBattleChangeGreen.prefab";

	private const string m_RedEffectPath = "Effect/Battle/Common/pre_KiboBattleChangeRed.prefab";

	public const int GLOBAL_TAG_1 = 0;

	public const int GLOBAL_TAG_2 = 0;

	private TDPet m_petConfig;

	private float m_petColliderParam;

	private EffectPool.EffectHandleRef m_greenEffect;

	private EffectPool.EffectHandleRef m_redEffect;

	private string m_validSelectEffectPath;

	private string m_invalidSelectEffectPath;

	private EffectPool.EffectHandleRef m_dragRangeEffect;

	private EffectPool.EffectHandleRef m_AimEffect;

	private EffectPool.EffectHandleRef m_ModelAlphaEffect;

	private EffectAutoMultiCol m_MutilCol;

	private Vector3 m_curSelectPos;

	private Quaternion m_curSelectRot;

	private EntityHandle m_curSelectTarget;

	private bool? m_IsPosValid;

	private bool m_isRunning;

	private bool m_isDragging;

	private bool m_isGlobalSummon;

	private Transform m_KiBoTrans;

	private IModel m_KiBoModel;

	private float m_AimRange;

	private float m_DrageRange;

	private bool m_IsOutOfRange;

	private bool m_LockPosition;

	private int m_DragInputIndex;

	private Vector3 blueToRedDir;

	private RaycastHit[] hits = new RaycastHit[8];

	private Vector3 m_gamepadStickPos = Vector3.zero;

	private readonly int DEFAULT_LAYER = 1 << LayerMask.NameToLayer("Default");

	private TDSkillsubLogic m_SkillSubLogic;

	private EffectPool.EffectHandleRef m_BornSkillRangeEffect;

	private EarlyWarningController m_earlyWarningController;

	private Dictionary<EntityHandle, EffectPool.EffectHandleRef> m_entity2EffectHandleRefMap = new Dictionary<EntityHandle, EffectPool.EffectHandleRef>();

	private List<EntityHandle> m_lastFriends = new List<EntityHandle>();

	private List<EntityHandle> m_currentFriends = new List<EntityHandle>();

	private List<EntityHandle> m_lastEnemies = new List<EntityHandle>();

	private List<EntityHandle> m_currentEnemies = new List<EntityHandle>();

	private Lens.Gameplay.UI.PetData m_petData;

	private List<EntityHandle> enemyKibos = new List<EntityHandle>();

	private ShowRestrainTP showRestrainTp = new ShowRestrainTP();

	public EntityHandle CurrentSummonTarget => m_curSelectTarget;

	public bool IsGlobalSummon => m_isGlobalSummon;

	public void Init()
	{
		m_ModelAlphaEffect = EffectManager.GetEffectHandleRef("Effect/Battle/Common/pre_kibobattle_effectfade.prefab", Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef handle) =>
		{
			e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
			m_MutilCol = e.gameObject.GetComponentInChildren<EffectAutoMultiCol>();
		});
		if (TDMediaPackTable.TryGetVfxPrefab("pre_kibo_summon_mark_green", out m_validSelectEffectPath))
		{
			EffectManager.StoreOneByPath(new EffectStoreData
			{
				path = m_validSelectEffectPath,
				index = m_validSelectEffectPath.GetHashCode(),
				ignoreFlag = Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator
			});
		}
		if (TDMediaPackTable.TryGetVfxPrefab("pre_kibo_summon_mark_red", out m_invalidSelectEffectPath))
		{
			EffectManager.StoreOneByPath(new EffectStoreData
			{
				path = m_invalidSelectEffectPath,
				index = m_invalidSelectEffectPath.GetHashCode(),
				ignoreFlag = Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator
			});
		}
	}

	public void KiBoSummonStart(Lens.Gameplay.UI.PetData petData, KiboSummonInitData data = default(KiboSummonInitData))
	{
		m_DrageRange = TDGameExtend.floatVal(TDGameTable.GetData("KIBO_DUEL_SUMMONING_RANGE"));
		m_AimRange = -1f;
		m_isGlobalSummon = false;
		m_KiBoTrans = null;
		m_LockPosition = data.lockPos;
		RefreshAlphaEffect();
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(petData.configId);
		m_AimRange = -1f;
		m_petColliderParam = 0f;
		m_petColliderParam = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId).colliderParm;
		foreach (int item in data2.kiboDuelTag)
		{
			if (item == 0)
			{
				m_isGlobalSummon = true;
				break;
			}
		}
		m_petConfig = data2;
		if (data.lockPos)
		{
			m_curSelectPos = data.curSelectPos;
			m_curSelectRot = data.curSelectRot;
			m_IsPosValid = data.isPosValid;
			Transform rawTransform = EntityManager.ControllingEntity.entity.transform.GetRawTransform();
			if (null != rawTransform)
			{
				m_IsOutOfRange = Mathf.Abs(m_curSelectPos.y - rawTransform.position.y) > 5f;
			}
		}
		else
		{
			UpdatePosAndRot();
		}
		UpdateEffectPos();
		m_petData = petData;
		UpdateBornSkillRange();
		CreateRestraintEffect();
		m_isRunning = true;
	}

	private void RefreshAlphaEffect()
	{
		if (m_ModelAlphaEffect.IsValid() && !(null == m_MutilCol))
		{
			if (null == m_KiBoTrans)
			{
				m_ModelAlphaEffect.effect.transform.SetParent(GlobalEffectManager.globalEffectNode.transform);
				m_MutilCol.UnBindTarget();
				return;
			}
			m_ModelAlphaEffect.effect.transform.SetParent(m_KiBoTrans);
			m_MutilCol.BindTarget(m_KiBoModel);
			m_MutilCol.enabled = false;
			m_MutilCol.enabled = true;
		}
	}

	public void SetKiboTrans(IModel trans)
	{
		m_KiBoModel = trans;
		m_KiBoTrans = trans.transform;
		RefreshAlphaEffect();
	}

	public void Destroy()
	{
		KiBoSummonCancel();
		EffectManager.FreeEffectHandleRef(m_ModelAlphaEffect);
		m_ModelAlphaEffect = default;
		m_MutilCol = null;
	}

	public void KiBoSummonCancel()
	{
		if (m_ModelAlphaEffect.IsValid())
		{
			m_ModelAlphaEffect.effect.transform.SetParent(GlobalEffectManager.globalEffectNode.transform);
			m_MutilCol.UnBindTarget();
		}
		if (m_greenEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_greenEffect);
			m_greenEffect = default;
		}
		if (m_redEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_redEffect);
			m_redEffect = default;
		}
		if (m_AimEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_AimEffect);
			m_AimEffect = default;
		}
		if (m_dragRangeEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_dragRangeEffect);
			m_dragRangeEffect = default;
		}
		DestroyBornSkillRange();
		DestroyRestraintEffect();
		m_DragInputIndex = 0;
		m_KiBoTrans = null;
		m_curSelectTarget = null;
		m_isRunning = false;
		m_isDragging = false;
		m_isGlobalSummon = false;
		m_IsPosValid = null;
		m_LockPosition = false;
	}

	public bool TryGetSummonPos(out Vector3 pos, out Quaternion rot)
	{
		pos = Vector3.zero;
		rot = Quaternion.identity;
		if (m_IsPosValid != true)
		{
			return false;
		}
		pos = m_curSelectPos;
		rot = m_curSelectRot;
		return true;
	}

	public void Update()
	{
		if (m_isRunning)
		{
			UpdateGamepadStickPosition();
			UpdatePosAndRot();
			UpdateEffectPos();
			UpdateBornSkillRange();
			UpdateRestraintEffect();
		}
	}

	public void SetLockPosition(bool flag)
	{
		m_LockPosition = flag;
	}

	public void SetLockPositionData(Vector3 pos)
	{
		m_curSelectPos = pos;
		Quaternion identity = Quaternion.identity;
		if (CalcRotation(m_curSelectPos, out var dir, out m_curSelectTarget))
		{
			Vector3 forward = dir;
			forward.y = 0f;
			identity = Quaternion.LookRotation(forward);
			m_curSelectRot = identity;
		}
		bool flag = KiboDuelAPI.IsInSelfSummonArea(m_curSelectPos, m_petColliderParam, m_isGlobalSummon);
		if (!m_IsPosValid.HasValue || flag != m_IsPosValid)
		{
			m_IsPosValid = flag;
			AzurWorld.KiboDuelSystemMgr.RefreshKiBoSummonFieldStatus(flag);
		}
	}

	public void StartDrag(int pointerId = 0)
	{
		m_DragInputIndex = pointerId;
		m_isDragging = true;
		InitGamepadStickPosition();
	}

	private void UpdatePosAndRot()
	{
		if (m_LockPosition)
		{
			TryGetNearestEnemyKiboDir(m_curSelectPos, out var _, out m_curSelectTarget);
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid() || controllingEntity.entity.transform == null)
		{
			return;
		}
		Transform rawTransform = EntityManager.ControllingEntity.entity.transform.GetRawTransform();
		if (null == rawTransform)
		{
			return;
		}
		using (new ProfilerScopeName("UpdatePositionValid"))
		{
			Vector3 forward = Camera.main.transform.forward;
			if (CameraManager.IsCurrentCamera(ECameraType.BirdView))
			{
				if (blueToRedDir == Vector3.zero)
				{
					Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
					Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
					blueToRedDir = endPos2 - endPos;
				}
				forward = blueToRedDir;
			}
			forward.y = 0f;
			float z = TDGameTable.QueryFloat(ConstType.KIBO_DUEL_SELECT_EFFECT_DIST, 2.5f);
			m_curSelectPos = rawTransform.position + Quaternion.LookRotation(forward) * new Vector3(0f, 0f, z);
			RaycastHit hitInfo;
			if (m_isDragging)
			{
				Vector3 pos = Input.mousePosition;
				if (Input.touchCount > m_DragInputIndex)
				{
					pos = Input.GetTouch(m_DragInputIndex).position;
				}
				if (InputManager.IsEnableGamePad)
				{
					pos = ((!InputManager.IsEnableVirtualMouse) ? m_gamepadStickPos : InputManager.GetVirtualMousePosition());
				}
				Ray ray = Camera.main.ScreenPointToRay(pos);
				int num = Physics.RaycastNonAlloc(ray, hits, 200f, DEFAULT_LAYER);
				if (num <= 0)
				{
					return;
				}
				int num2 = -1;
				float num3 = float.PositiveInfinity;
				for (int i = 0; i < num; i++)
				{
					ref RaycastHit reference = ref hits[i];
					RaycastHit raycastHit = reference;
					Collider collider = raycastHit.collider;
					if ((bool)collider && !collider.gameObject.name.StartsWith("Plane"))
					{
						raycastHit = reference;
						if (raycastHit.distance < num3)
						{
							raycastHit = reference;
							num3 = raycastHit.distance;
							num2 = i;
						}
					}
				}
				if (num2 >= 0)
				{
					m_curSelectPos = hits[num2].point;
				}
			}
			else if (Physics.Raycast(new Ray
			{
				origin = m_curSelectPos + new Vector3(0f, 2f, 0f),
				direction = -Vector3.up
			}, out hitInfo, 200f, DEFAULT_LAYER))
			{
				m_curSelectPos = hitInfo.point;
			}
			Quaternion identity = Quaternion.identity;
			if (CalcRotation(m_curSelectPos, out var dir2, out m_curSelectTarget))
			{
				Vector3 forward2 = dir2;
				forward2.y = 0f;
				identity = Quaternion.LookRotation(forward2);
			}
			else
			{
				identity = Quaternion.LookRotation(forward);
			}
			m_curSelectRot = identity;
			m_IsOutOfRange = Mathf.Abs(m_curSelectPos.y - rawTransform.position.y) > 5f;
			bool flag = KiboDuelAPI.IsInSelfSummonArea(m_curSelectPos, m_petColliderParam, m_isGlobalSummon);
			if (m_isDragging)
			{
				bool flag2 = (rawTransform.position - m_curSelectPos).sqrMagnitude < m_DrageRange * m_DrageRange;
				flag &= flag2;
			}
			if (!m_IsPosValid.HasValue || flag != m_IsPosValid)
			{
				m_IsPosValid = flag;
				AzurWorld.KiboDuelSystemMgr.RefreshKiBoSummonFieldStatus(flag);
			}
		}
	}

	private void UpdateEffectPos()
	{
		if (m_IsPosValid == true)
		{
			if (!string.IsNullOrEmpty(m_validSelectEffectPath))
			{
				UpdateEffect(ref m_greenEffect, ref m_redEffect, m_validSelectEffectPath);
			}
		}
		else if (!string.IsNullOrEmpty(m_invalidSelectEffectPath))
		{
			UpdateEffect(ref m_redEffect, ref m_greenEffect, m_invalidSelectEffectPath);
		}
		UpdateKiboPosition();
		UpdateAimRangeEffect();
		UpdateDragRangeEffect();
	}

	private void UpdateDragRangeEffect()
	{
		if (m_isDragging && EntityManager.ControllingEntity != null && !KiboDuelAPI.IsInKiBoArena())
		{
			string vfxPrefab;
			if (m_dragRangeEffect.IsValid())
			{
				IEffect effect = m_dragRangeEffect.effect;
				if (effect != null)
				{
					effect.transform.position = EntityManager.ControllingEntity.entity.transform.position;
				}
			}
			else if (TDMediaPackTable.TryGetVfxPrefab("pre_kibo_summon_range", out vfxPrefab))
			{
				m_dragRangeEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
				{
					e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
					e.Play();
					e.transform.position = EntityManager.ControllingEntity.entity.transform.position;
					e.transform.localScale = Vector3.one;
				}, Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator);
			}
		}
		else if (m_dragRangeEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_dragRangeEffect);
			m_dragRangeEffect = default;
		}
	}

	private void UpdateAimRangeEffect()
	{
		if (m_AimRange > 0f && !m_IsOutOfRange)
		{
			string vfxPrefab;
			if (m_AimEffect.IsValid())
			{
				IEffect effect = m_AimEffect.effect;
				if (effect != null)
				{
					effect.transform.position = m_curSelectPos;
				}
			}
			else if (TDMediaPackTable.TryGetVfxPrefab("pre_warning_garrison_range", out vfxPrefab))
			{
				m_AimEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
				{
					e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
					e.Play();
					e.transform.position = m_curSelectPos;
					e.transform.localScale = new Vector3(m_AimRange, m_AimRange, m_AimRange);
				}, Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator);
			}
		}
		else if (m_AimEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_AimEffect);
			m_AimEffect = default;
		}
	}

	private void UpdateEffect(ref EffectPool.EffectHandleRef usedEffect, ref EffectPool.EffectHandleRef noUsedEffect, string path)
	{
		if (noUsedEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(noUsedEffect);
			noUsedEffect = default;
		}
		if (!usedEffect.IsValid())
		{
			usedEffect = EffectManager.GetEffectHandleRef(path, isAsync: true, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				e.SetLayer(LayerMask.NameToLayer("Fx"));
				e.Play();
			}, Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator);
		}
		if (usedEffect.IsValid())
		{
			IEffect effectGo = usedEffect.effectHandle.effectGo;
			if (effectGo != null)
			{
				effectGo.transform.position = m_curSelectPos;
			}
		}
	}

	private void UpdateKiboPosition()
	{
		if (m_KiBoTrans != null)
		{
			m_KiBoTrans.gameObject.transform.position = m_curSelectPos;
			m_KiBoTrans.gameObject.transform.rotation = m_curSelectRot;
		}
	}

	private bool CalcRotation(Vector3 pos, out Vector3 dir, out EntityHandle target)
	{
		target = null;
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVP)
		{
			EntityHandle entity = EntityManager.GetEntity(AzurWorld.NestCoopKiboDuelMgr.GetBossEntityId());
			dir = Vector3.zero;
			if (entity != null && entity.IsValid())
			{
				Vector3 position = entity.GetEntity<Entity>().transform.position;
				dir = position - pos;
				target = entity;
				return true;
			}
			return false;
		}
		if (TryGetNearestEnemyKiboDir(pos, out dir, out target))
		{
			return true;
		}
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(KiboDuelDefine.EnemyCamp);
		dir = endPos - pos;
		return true;
	}

	private bool TryGetNearestEnemyKiboDir(Vector3 pos, out Vector3 dir, out EntityHandle target)
	{
		dir = Vector3.zero;
		target = null;
		if (KiboDuelDefine.SelfCamp == ECampType.Blue)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, enemyKibos);
		}
		else
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Blue, enemyKibos);
		}
		if (enemyKibos.Count == 0)
		{
			return false;
		}
		float num = float.MaxValue;
		Vector3 vector = Vector3.zero;
		EntityHandle entityHandle = null;
		bool flag = false;
		foreach (EntityHandle enemyKibo in enemyKibos)
		{
			if (enemyKibo == null || !enemyKibo.IsValid())
			{
				continue;
			}
			AliveEntity entity = enemyKibo.GetEntity<AliveEntity>();
			if (entity != null && entity.data.kiBoCardProperty.state == KiBoCardProperty.State.Battle)
			{
				Vector3 position = enemyKibo.entity.transform.position;
				float sqrMagnitude = (position - pos).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					vector = position;
					entityHandle = enemyKibo;
					flag = true;
				}
			}
		}
		if (flag)
		{
			dir = vector - pos;
			dir.y = 0f;
			target = entityHandle;
			return dir.sqrMagnitude > 0.001f;
		}
		return false;
	}

	private void CreateBornSkillRange(Lens.Gameplay.UI.PetData petData)
	{
		DestroyBornSkillRange();
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in petData.inherentSkills)
		{
			if (inherentSkill.Value.skillSlot == 206)
			{
				m_SkillSubLogic = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(inherentSkill.Value.skillId);
			}
		}
		if (Macro.IsKiboRingSimulator)
		{
			SkillProperty.Skill skillBySlot = KiboDuelSimulatorManager.instance.GetEntityByUid(petData.guid).GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(206);
			if (skillBySlot != null)
			{
				m_SkillSubLogic = skillBySlot.config;
			}
		}
		if (m_SkillSubLogic.startSkillListShape == 0)
		{
			return;
		}
		Vector3 pos = m_curSelectPos;
		Quaternion rot = m_curSelectRot;
		Vector3 vector = new Vector3(m_SkillSubLogic.GetStartSkillListOffset().get_Item(0), 0f, m_SkillSubLogic.GetStartSkillListOffset().get_Item(1));
		pos += rot * vector;
		string mediaPackName = "";
		switch (m_SkillSubLogic.startSkillListShape)
		{
		case 1:
			mediaPackName = "pre_warning_startskill_range";
			break;
		case 2:
			mediaPackName = "pre_warning_startskill_range_cube";
			break;
		}
		if (!TDMediaPackTable.TryGetVfxPrefab(mediaPackName, out var vfxPrefab))
		{
			return;
		}
		m_BornSkillRangeEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
		{
			if (effect == null)
			{
				Debug.LogError($"{m_SkillSubLogic.skillId} CreateBornSkillRange effect is null");
			}
			else
			{
				effect.transform.SetParent(null);
				effect.transform.localPosition = pos;
				effect.transform.localRotation = rot;
				effect.Play();
				m_earlyWarningController = ClassManager.Get<EarlyWarningController>();
				if (effect.gameObject.TryGetComponent<EffectWarningHelper>(out var component))
				{
					m_earlyWarningController.Init(effect, component);
				}
				ClearMaskEffect();
				UpdateBornSkillRange(checkCreate: false);
			}
		}, Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator);
	}

	private bool IsShowRange()
	{
		if (m_petData == null)
		{
			return false;
		}
		if (Macro.IsKiboRingSimulator)
		{
			KiBoEntity entity = KiboDuelSimulatorManager.instance.GetEntityByUid(m_petData.guid).GetEntity<KiBoEntity>();
			SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(206);
			if (skillBySlot == null)
			{
				return false;
			}
			int kiBoSpMax = skillBySlot.config.kiBoSpMax;
			if (entity.data.aliveProperty.sp < (float)kiBoSpMax)
			{
				return false;
			}
			if (!entity.data.config.kiboAutoCastSkill)
			{
				return false;
			}
		}
		if (AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
		{
			EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(m_petData.guid);
			SkillProperty.Skill skillBySlot2 = kiBoBySourcePetUid.GetEntity<KiBoEntity>().data.skillProperty.GetSkillBySlot(206);
			if (skillBySlot2 == null)
			{
				return false;
			}
			int kiBoSpMax2 = skillBySlot2.config.kiBoSpMax;
			if (kiBoBySourcePetUid.GetEntity<KiBoEntity>().data.aliveProperty.sp < (float)kiBoSpMax2)
			{
				return false;
			}
			if (!kiBoBySourcePetUid.GetEntity<KiBoEntity>().data.config.kiboAutoCastSkill)
			{
				return false;
			}
		}
		return true;
	}

	private void DestroyBornSkillRange()
	{
		if (m_BornSkillRangeEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_BornSkillRangeEffect);
			m_BornSkillRangeEffect = default;
			if (m_earlyWarningController != null)
			{
				ClassManager.Free(m_earlyWarningController);
				m_earlyWarningController = null;
			}
			ClearMaskEffect();
		}
	}

	private void UpdateBornSkillRange(bool checkCreate = true)
	{
		if (m_BornSkillRangeEffect.IsValid())
		{
			IEffect effectGo = m_BornSkillRangeEffect.effectHandle.effectGo;
			if (effectGo != null)
			{
				Vector3 curSelectPos = m_curSelectPos;
				Quaternion curSelectRot = m_curSelectRot;
				Vector3 vector = new Vector3(m_SkillSubLogic.GetStartSkillListOffset().get_Item(0), 0f, m_SkillSubLogic.GetStartSkillListOffset().get_Item(1));
				curSelectPos += curSelectRot * vector;
				effectGo.transform.position = curSelectPos;
				effectGo.transform.rotation = curSelectRot;
				m_currentFriends.Clear();
				m_currentEnemies.Clear();
				CollisionFilter filter = new CollisionFilter
				{
					typeFilter = 16777216L,
					campMask = LockUtility.GetTargetCampType(KiboDuelDefine.SelfCamp, (ETargetType)m_SkillSubLogic.targetType)
				};
				switch (m_SkillSubLogic.startSkillListShape)
				{
				case 1:
					m_earlyWarningController.warningType = SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle;
					m_earlyWarningController.circleRadius = m_SkillSubLogic.GetStartSkillListParameter().get_Item(0);
					m_earlyWarningController.circleInnerRadius = 0f;
					m_earlyWarningController.circleAngle = m_SkillSubLogic.GetStartSkillListParameter().get_Item(1);
					m_earlyWarningController.scanPercent = 1f;
					m_earlyWarningController.fadeControl = 1f;
					m_earlyWarningController.SetProps();
					foreach (CollisionInfo item in CollisionManager.SectorOverlap(new SectorRaycastInfo
					{
						radius = m_earlyWarningController.circleRadius,
						dir = (curSelectRot * Vector3.forward).normalized,
						topPos = curSelectPos,
						botPos = curSelectPos + Vector3.up * 50f,
						angle = m_earlyWarningController.circleAngle,
						rot = curSelectRot
					}, filter, null))
					{
						Entity entity2 = item.entity.entity;
						if (LockUtility.IsAlly(entity2.data.campType, KiboDuelDefine.SelfCamp))
						{
							m_currentFriends.Add(item.entity);
						}
						else if (LockUtility.IsEnemy(entity2.data.campType, KiboDuelDefine.SelfCamp))
						{
							m_currentEnemies.Add(item.entity);
						}
					}
					break;
				case 2:
					m_earlyWarningController.warningType = SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange;
					m_earlyWarningController.rectangleHeight = m_SkillSubLogic.GetStartSkillListParameter().get_Item(0);
					m_earlyWarningController.rectangleWidth = m_SkillSubLogic.GetStartSkillListParameter().get_Item(1);
					m_earlyWarningController.scanPercent = 1f;
					m_earlyWarningController.fadeControl = 1f;
					m_earlyWarningController.SetProps();
					foreach (CollisionInfo item2 in CollisionManager.BoxOverlap(new BoxRaycast
					{
						center = curSelectPos,
						rot = curSelectRot,
						halfExtents = new Vector3(m_earlyWarningController.rectangleWidth / 2f, 50f, m_earlyWarningController.rectangleHeight / 2f)
					}, filter))
					{
						Entity entity = item2.entity.entity;
						if (LockUtility.IsAlly(entity.data.campType, KiboDuelDefine.SelfCamp))
						{
							m_currentFriends.Add(item2.entity);
						}
						else if (LockUtility.IsEnemy(entity.data.campType, KiboDuelDefine.SelfCamp))
						{
							m_currentEnemies.Add(item2.entity);
						}
					}
					break;
				}
				for (int num = m_lastFriends.Count - 1; num >= 0; num--)
				{
					EntityHandle entityHandle = m_lastFriends.get_Item(num);
					if (!m_currentFriends.Contains(entityHandle))
					{
						m_lastFriends.Remove(entityHandle);
						DestroyMaskEffect(entityHandle);
					}
					else
					{
						m_currentFriends.Remove(entityHandle);
					}
				}
				foreach (EntityHandle currentFriend in m_currentFriends)
				{
					m_lastFriends.Add(currentFriend);
					CreateMaskEffect(currentFriend, friend: true);
				}
				for (int num2 = m_lastEnemies.Count - 1; num2 >= 0; num2--)
				{
					EntityHandle entityHandle2 = m_lastEnemies.get_Item(num2);
					if (!m_currentEnemies.Contains(entityHandle2))
					{
						m_lastEnemies.Remove(entityHandle2);
						DestroyMaskEffect(entityHandle2);
					}
					else
					{
						m_currentEnemies.Remove(entityHandle2);
					}
				}
				{
					foreach (EntityHandle currentEnemy in m_currentEnemies)
					{
						m_lastEnemies.Add(currentEnemy);
						CreateMaskEffect(currentEnemy, friend: false);
					}
					return;
				}
			}
		}
		if (checkCreate && IsShowRange() && m_petData != null)
		{
			CreateBornSkillRange(m_petData);
			m_petData = null;
		}
	}

	private void CreateMaskEffect(EntityHandle entityHandle, bool friend)
	{
		AliveEntity aliveEntity = entityHandle.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(friend ? "Effect/Battle/Common/pre_KiboBattleChangeGreen.prefab" : "Effect/Battle/Common/pre_KiboBattleChangeRed.prefab", Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect go, EffectPool.EffectHandleRef effectRef) =>
			{
				go.Bind(aliveEntity.model, aliveEntity.transform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, aliveEntity.data.campType, aliveEntity.data.entityType, effectRef);
				go.Play();
			});
			m_entity2EffectHandleRefMap.Add(entityHandle, effectHandleRef);
		}
	}

	private void DestroyMaskEffect(EntityHandle entityHandle)
	{
		if (m_entity2EffectHandleRefMap.TryGetValue(entityHandle, out var value))
		{
			EffectManager.FreeEffectHandleRef(value, -1);
			m_entity2EffectHandleRefMap.Remove(entityHandle);
		}
	}

	private void ClearMaskEffect()
	{
		foreach (EffectPool.EffectHandleRef value in m_entity2EffectHandleRefMap.Values)
		{
			EffectManager.FreeEffectHandleRef(value, -1);
		}
		m_entity2EffectHandleRefMap.Clear();
		m_lastFriends.Clear();
		m_currentFriends.Clear();
		m_lastEnemies.Clear();
		m_currentEnemies.Clear();
	}

	private void CreateRestraintEffect()
	{
		if (KiboDuelDefine.SelfCamp == ECampType.Blue)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, enemyKibos);
		}
		else
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Blue, enemyKibos);
		}
		foreach (EntityHandle enemyKibo in enemyKibos)
		{
			TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(m_petConfig.element.get_Item(0));
			int type = 0;
			float num = FormulaUtility.Restraint(data, enemyKibo.GetEntity<AliveEntity>().data);
			if (num < 0f)
			{
				type = 2;
			}
			else if (num > 0f)
			{
				type = 1;
			}
			showRestrainTp.entityId = enemyKibo.entity.data.entityId;
			showRestrainTp.type = type;
			SmartTriggerManager.Trigger(ETriggerType.ShowRestrain, showRestrainTp);
		}
	}

	private void UpdateRestraintEffect()
	{
		if (KiboDuelDefine.SelfCamp == ECampType.Blue)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, enemyKibos);
		}
		else
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Blue, enemyKibos);
		}
		foreach (EntityHandle enemyKibo in enemyKibos)
		{
			TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(m_petConfig.element.get_Item(0));
			int type = 0;
			float num = FormulaUtility.Restraint(data, enemyKibo.GetEntity<AliveEntity>().data);
			if (num < 0f)
			{
				type = 2;
			}
			else if (num > 0f)
			{
				type = 1;
			}
			showRestrainTp.entityId = enemyKibo.entity.data.entityId;
			showRestrainTp.type = type;
			SmartTriggerManager.Trigger(ETriggerType.ShowRestrain, showRestrainTp);
		}
	}

	private void DestroyRestraintEffect()
	{
		if (KiboDuelDefine.SelfCamp == ECampType.Blue)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, enemyKibos);
		}
		else
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Blue, enemyKibos);
		}
		foreach (EntityHandle enemyKibo in enemyKibos)
		{
			showRestrainTp.entityId = enemyKibo.entity.data.entityId;
			showRestrainTp.type = 0;
			SmartTriggerManager.Trigger(ETriggerType.ShowRestrain, showRestrainTp);
		}
	}

	private void InitGamepadStickPosition()
	{
		m_gamepadStickPos = new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f);
	}

	private void UpdateGamepadStickPosition()
	{
		if (!InputManager.IsEnableGamePad)
		{
			m_gamepadStickPos = Input.mousePosition;
		}
		else if (InputManager.IsEnableVirtualMouse)
		{
			m_gamepadStickPos = InputManager.GetVirtualMousePosition();
		}
		else if (InputManager.GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad)
		{
			Vector3 vector = (AzurWorld.KiboArenaSystemMgr.isInArena ? gamepad.leftStick.ReadValue() : gamepad.rightStick.ReadValue());
			m_gamepadStickPos += vector * 10f;
		}
	}
}
