using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.BRG;
using Azur.Gameplay.World.Service.Map;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using AzurEngine.Streaming.Utils;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class BreakItemComponent : MonoBehaviour
{
	public enum SimulationType
	{
		ByProgress,
		BySpeed
	}

	private EntityHandle m_BreakEntityHandle;

	private IBreakableItem m_BreakableItem;

	[SerializeField]
	private BreakItemPropertyData m_PropertyData = new BreakItemPropertyData();

	[HideInInspector]
	public int breakItemId;

	[HideInInspector]
	public int isOverwrite;

	[HideInInspector]
	public string breakableName;

	[SerializeField]
	public int listCount;

	public List<GameObject> loopEffect;

	public GameObject breakEffect;

	public List<string> m_ColliderName = new List<string> { "pre_collider" };

	private bool m_ShowHud;

	private bool m_IsHudEnabled = true;

	private DamageRecord m_DamageRecord;

	private Vector3 m_CurEffectScaleV3 = Vector3.one;

	private float m_CurEffectScale = 1f;

	private float m_ModelEffectScale = 1f;

	private float m_TableEffectScale = 1f;

	private bool m_HasBroken;

	private const float CHECK_INTERVAL = 0.05f;

	private const float CHECK_INTERNAL_RANDOM = 0.25f;

	private float m_EffectTimer;

	private float m_EffectCheckInterval;

	private int m_LastEffectUpdateFrame = -1;

	private readonly List<ItemEffectControl> m_LoopItemEffectControls = new List<ItemEffectControl>();

	private static float m_MaxEffectVisibleDistance = 10f;

	public static bool canPlayAttackShape = false;

	public float duration = 2f;

	public float hudDuration = 10.5f;

	public float dropTime = 0.05f;

	public float breakHudHideTime = 0.55f;

	public float maxProgressTime = 2f;

	public bool debugMode;

	public SimulationType simulationType;

	public float simulateSpeed = 2f;

	public AnimationCurve simulateTime = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private FractureComponent m_fractureComponent;

	private ComponentShake m_shakeComponent;

	private float m_enterTime;

	private BreakItemRenderer m_CurBreakItemRenderer;

	private bool m_IsRemoveDynamicBreakableItemBrgData;

	private bool m_IsTriggerSwitchBrgData;

	private bool m_IsSwitchBrgDataSucc;

	private BreakItemRenderer m_PrevStepRenderer;

	private BreakItemRenderer m_CurStepRenderer;

	private bool m_IsTriggerSwitchStepBrgData;

	private float m_hudShowTime;

	private bool m_isRequestDrop;

	private bool m_isBreaked;

	private bool m_isHUDShow;

	private WorldObjInteractType m_InteractType = WorldObjInteractType.InteractAttacked;

	private int m_ToolTypeId;

	private int m_ToolCfgId;

	private int m_ElementalRewardType;

	private bool m_IsElementMediaPlayed;

	private List<long> m_CoroutineIdList = new List<long>();

	private const double DailyRefreshBlockPreSeconds = 2.0;

	private const double DailyRefreshBlockPostSeconds = 10.0;

	private AliveEntity m_GetEntity
	{
		get
		{
			if (m_BreakEntityHandle == null || m_BreakEntityHandle.entity == null)
			{
				return null;
			}
			return m_BreakEntityHandle.GetEntity<AliveEntity>();
		}
	}

	public int m_BreakEntityId
	{
		get
		{
			if (m_GetEntity == null)
			{
				return 0;
			}
			return m_GetEntity.data.entityId;
		}
	}

	public BreakItemPropertyData propertyData => m_PropertyData;

	public static float MaxEffectVisibleAOIDistance => m_MaxEffectVisibleDistance;

	public int CurSkillId
	{
		get
		{
			if (!CheckBreakEntityIsValid())
			{
				return 0;
			}
			return m_GetEntity.data.skillSyncInfo.curSkillId;
		}
	}

	public float EnterTime
	{
		get
		{
			return m_enterTime;
		}
		set
		{
			m_enterTime = value;
		}
	}

	public static void GMSetMaxEffectVisibleDistance(float distance)
	{
	}

	private void InitLoopItemEffectControls(EntityHandle entityHandle)
	{
		m_EffectCheckInterval = 0.05f;
		m_LoopItemEffectControls.Clear();
		if (loopEffect == null || loopEffect.Count == 0)
		{
			return;
		}
		if (m_BreakableItem is WorldUnit worldUnit)
		{
			worldUnit.GetComponent<WorldItemEffectComponent>()?.SetDistanceCullingEnabled(enabled: false);
		}
		bool flag = TryGetWorldItemId(out var worldItemId);
		for (int i = 0; i < loopEffect.Count; i++)
		{
			GameObject gameObject = loopEffect.get_Item(i);
			if (gameObject == null)
			{
				continue;
			}
			ItemEffectControl component = gameObject.GetComponent<ItemEffectControl>();
			if (!(component == null))
			{
				if (flag)
				{
					component.Init(worldItemId, entityHandle);
				}
				m_LoopItemEffectControls.Add(component);
			}
		}
	}

	private bool TryGetWorldItemId(out int worldItemId)
	{
		worldItemId = -1;
		if (m_BreakableItem == null)
		{
			return false;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_BreakableItem.SpawnerId);
		if (data == null)
		{
			return false;
		}
		worldItemId = data.resourceId;
		return worldItemId > 0;
	}

	private void CheckAllLoopEffectShouldBeCulled()
	{
		if (m_LoopItemEffectControls.Count != 0 && TryGetAoiDist2D(out var aoiDistance))
		{
			bool shouldBeCulled = aoiDistance > LoaderConfigs.AoiFadeDist + 0.45f;
			for (int i = 0; i < m_LoopItemEffectControls.Count; i++)
			{
				m_LoopItemEffectControls.get_Item(i).SetShouldBeCulled(shouldBeCulled, isImmediatelyRelease: true);
			}
		}
	}

	private bool TryGetAoiDist2D(out float aoiDistance)
	{
		aoiDistance = float.MinValue;
		AliveEntity getEntity = m_GetEntity;
		if (getEntity == null || !getEntity.IsValid())
		{
			return false;
		}
		aoiDistance = getEntity.AOICamDist3D;
		return aoiDistance >= 0f;
	}

	public void SetBreakEffect(bool show, bool sinceBroken = false)
	{
		if (m_HasBroken)
		{
			return;
		}
		if (sinceBroken)
		{
			show = false;
			m_HasBroken = true;
		}
		if (loopEffect != null)
		{
			for (int i = 0; i < loopEffect.Count; i++)
			{
				if (loopEffect.get_Item(i) != null)
				{
					loopEffect.get_Item(i)?.SetActive(show);
				}
			}
		}
		if (breakEffect != null)
		{
			breakEffect.SetActive(show);
		}
	}

	public void Init(EntityHandle entity, IBreakableItem breakableItem, int tdBreakTemp, int tdBreakOver, float effectScale)
	{
		m_BreakEntityHandle = entity;
		m_BreakableItem = breakableItem;
		if (m_PropertyData == null)
		{
			ResetPropertyData();
		}
		SetModelEffectScale(effectScale);
		if (tdBreakTemp != 0 && TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(tdBreakTemp) != null)
		{
			if (tdBreakOver != 0)
			{
				m_PropertyData.InsetTemplate(tdBreakTemp, tdBreakOver);
			}
			else
			{
				m_PropertyData.InsetTemplate(tdBreakTemp);
			}
		}
		else
		{
			m_PropertyData.InsetOverwrite(tdBreakOver);
		}
		BreakItemRenderer breakItemBrgRenderer = m_BreakableItem.GetBreakItemBrgRenderer();
		m_PropertyData.nowStep = GetState();
		m_PropertyData.nowBlood = GetInitBlood();
		SetTableEffectScale(m_PropertyData.mediaPack_scale);
		InitPrefabMode();
		InitPrefabShark();
		InitLoopItemEffectControls(entity);
		InitPrefabEffect();
		InitFracture(breakItemBrgRenderer);
		SetCanLocked(canLocked: true);
		SetColliderEnable(active: true);
		m_EffectTimer = 0f;
		m_isBreaked = false;
		CheckAllLoopEffectShouldBeCulled();
	}

	private void InitFracture(BreakItemRenderer breakItemRenderer = null)
	{
		IModel model = m_GetEntity.model;
		if (model != null)
		{
			m_fractureComponent = model.Get<FractureComponent>();
			if (!(m_fractureComponent == null))
			{
				m_fractureComponent.Recover(breakItemRenderer);
			}
		}
	}

	public void InitPrefabShark()
	{
		m_shakeComponent = m_GetEntity.transform.GetComponent(typeof(ComponentShake)) as ComponentShake;
		if (m_shakeComponent != null)
		{
			m_shakeComponent.speed = m_PropertyData.speed;
			m_shakeComponent.duration = m_PropertyData.duration;
			m_shakeComponent.amount = m_PropertyData.amount;
			m_shakeComponent.useBlink = m_PropertyData.useBlink;
			m_shakeComponent.blinkColor = m_PropertyData.blinkColor;
			m_shakeComponent.blinkRange = m_PropertyData.blinkRange;
			BreakItemRenderer breakItemBrgRenderer = m_BreakableItem.GetBreakItemBrgRenderer();
			m_shakeComponent.SetPosition(breakItemBrgRenderer);
		}
	}

	private void InitPrefabEffect()
	{
		if (loopEffect != null)
		{
			for (int i = 0; i < loopEffect.Count; i++)
			{
				if (loopEffect.get_Item(i) != null)
				{
					if (!Mathf.Approximately(m_CurEffectScale, 1f))
					{
						loopEffect.get_Item(i).transform.SetScale(m_CurEffectScale, m_CurEffectScale, m_CurEffectScale);
					}
					loopEffect.get_Item(i)?.SetActive(value: true);
				}
			}
		}
		if (breakEffect != null)
		{
			if (!Mathf.Approximately(m_CurEffectScale, 1f))
			{
				breakEffect.transform.SetScale(m_CurEffectScale, m_CurEffectScale, m_CurEffectScale);
			}
			breakEffect.SetActive(value: false);
		}
	}

	private void InitPrefabMode()
	{
		if (m_PropertyData.allStep > 0 && m_ShowHud)
		{
			SendItemBreakAttackEvent(0);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		BreakItemRunning();
		BreakHUDHide();
		m_shakeComponent?.Tick();
		CheckSwitchBreakBrgData();
		CheckSwitchStepBrgData();
		m_CurBreakItemRenderer?.TickScaleGuard();
	}

	public void OnUpdateLoopEffect(float deltaTime)
	{
		m_EffectTimer += deltaTime;
		if (m_EffectTimer >= m_EffectCheckInterval)
		{
			CheckAllLoopEffectShouldBeCulled();
			m_EffectTimer = 0f;
		}
	}

	public void SetDamageRecord(DamageRecord record)
	{
		m_DamageRecord = record;
		if (m_PropertyData.isAttacked || !CheckBreakEntityIsValid())
		{
			return;
		}
		HeroEntity entity = record.attacker.GetEntity<HeroEntity>();
		if (entity != null)
		{
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(entity.data.configId);
			m_PropertyData.nowWeaponType = data.weaponType;
			m_PropertyData.attackPoint = entity.data.transform.position;
		}
		else
		{
			Entity entity2 = record.attacker.entity;
			m_PropertyData.nowWeaponType = TDGameTable.QueryInt(ConstType.BREAKABLE_DEFAULT_WEAPON, 400);
			if (record.attacker == null || entity2.data.transform.GetRawTransform() == null)
			{
				m_PropertyData.attackPoint = record.position;
			}
			else
			{
				m_PropertyData.attackPoint = entity2.data.transform.position;
			}
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(entity2.data.configId);
			if (data2 != null)
			{
				bool flag = data2.enemyType == 1;
				m_PropertyData.isDestroyInstant = flag;
				if (flag)
				{
					AliveEntity entity3 = record.attacker.GetEntity<AliveEntity>();
					if (entity3 != null && entity3.IsValid())
					{
						m_PropertyData.enemyBossUUid = entity3.data.UUID;
					}
				}
			}
		}
		m_PropertyData.nowElementalType = (int)record.damageElementalType;
		CheckDamageType();
	}

	public void SetDamageRecord(Vector3 hitPoint, int damage, int toolTypeId, int toolCfgId, WorldObjInteractType interactType)
	{
		if (CheckBreakEntityIsValid() && !m_PropertyData.isAttacked)
		{
			m_PropertyData.attackPoint = hitPoint;
			ToAttackBreak(toolTypeId, toolCfgId, damage, interactType);
		}
	}

	public bool IsBreakItemFullHp()
	{
		if (m_PropertyData == null || m_PropertyData.fullBlood <= 0)
		{
			return false;
		}
		return m_PropertyData.fullBlood == m_PropertyData.nowBlood;
	}

	public int GetCurBreakItemHp()
	{
		if (m_PropertyData != null)
		{
			return m_PropertyData.nowBlood;
		}
		return 0;
	}

	public int GetCurBreakItemStep()
	{
		if (m_PropertyData != null)
		{
			return m_PropertyData.nowStep;
		}
		return 0;
	}

	public void ResetCurrentStepFromSync()
	{
		if (m_PropertyData == null || m_BreakableItem == null)
		{
			return;
		}
		int state = GetState();
		if (m_PropertyData.nowStep != state)
		{
			m_PropertyData.nowStep = state;
			if (m_BreakableItem.HasBreakItemBRGRenderer)
			{
				m_shakeComponent?.ChangeBreakItemRenderer(m_BreakableItem.GetBreakItemBrgRenderer());
			}
		}
	}

	public void ResetCurrentBloodFromSync()
	{
		if (m_PropertyData != null && m_BreakableItem != null)
		{
			int initBlood = GetInitBlood();
			if (m_PropertyData.nowBlood != initBlood)
			{
				m_PropertyData.nowBlood = initBlood;
			}
		}
	}

	public void ResetPropertyData()
	{
		m_PropertyData = new BreakItemPropertyData();
	}

	public int GetEatHpCost()
	{
		if (m_PropertyData != null)
		{
			return m_PropertyData.eatHpCost;
		}
		return 0;
	}

	public void StopShake()
	{
		m_shakeComponent?.StopTick();
	}

	public void SetBreakableHudEnabled(bool enabled)
	{
		m_IsHudEnabled = enabled;
		if (!enabled && m_isHUDShow)
		{
			SendItemBreakAttackEvent(0, isShow: false);
		}
	}

	public bool GetBreakableHudShowState()
	{
		return m_isHUDShow;
	}

	public void SendItemBreakAttackEvent(int reduceHp, bool isShow = true)
	{
		if ((!isShow || m_IsHudEnabled) && m_GetEntity != null && CheckBreakEntityIsValid() && (isShow || m_isHUDShow))
		{
			WorldItemBreakAttackArgs worldItemBreakAttackArgs = ClassManager.Get<WorldItemBreakAttackArgs>();
			worldItemBreakAttackArgs.isShow = isShow;
			worldItemBreakAttackArgs.maxHp = m_PropertyData.fullBlood;
			worldItemBreakAttackArgs.nowHp = m_PropertyData.nowBlood;
			worldItemBreakAttackArgs.reduceHp = reduceHp;
			worldItemBreakAttackArgs.step = m_PropertyData.nowStep;
			m_GetEntity.Transmit(ETransmitType.WorldItemBreakAttackEvent, worldItemBreakAttackArgs);
			worldItemBreakAttackArgs.Free();
			m_hudShowTime = TimeManager.localTime;
			m_isHUDShow = isShow;
		}
	}

	public bool IsTriggerBreak()
	{
		return m_isBreaked;
	}

	public void Dispose()
	{
		ForceRemoveBRGData();
		m_EffectTimer = 0f;
		m_EffectCheckInterval = 0f;
		m_LastEffectUpdateFrame = -1;
		if (m_LoopItemEffectControls.Count > 0)
		{
			foreach (ItemEffectControl loopItemEffectControl in m_LoopItemEffectControls)
			{
				loopItemEffectControl.ReleaseEffectImmediately();
			}
		}
		m_LoopItemEffectControls.Clear();
		if (m_isHUDShow)
		{
			SendItemBreakAttackEvent(0, isShow: false);
		}
		m_DamageRecord = null;
		m_ShowHud = false;
		m_IsHudEnabled = true;
		m_BreakEntityHandle = null;
		m_BreakableItem = null;
		if (m_fractureComponent != null)
		{
			m_fractureComponent.progress = 0f;
		}
		m_fractureComponent = null;
		m_shakeComponent = null;
		m_enterTime = 0f;
		m_isRequestDrop = false;
		m_isBreaked = false;
		m_HasBroken = false;
		m_CurEffectScaleV3 = Vector3.one;
		m_CurEffectScale = 1f;
		m_ModelEffectScale = 1f;
		m_TableEffectScale = 1f;
		m_CurBreakItemRenderer = null;
		m_IsRemoveDynamicBreakableItemBrgData = false;
		m_IsTriggerSwitchBrgData = false;
		m_IsSwitchBrgDataSucc = false;
		m_PrevStepRenderer = null;
		m_CurStepRenderer = null;
		m_IsTriggerSwitchStepBrgData = false;
		m_ElementalRewardType = 0;
		if (m_PropertyData != null)
		{
			m_PropertyData.OnReset();
		}
		if (m_CoroutineIdList.Count <= 0)
		{
			return;
		}
		foreach (long coroutineId in m_CoroutineIdList)
		{
			if (CoroutineManager.IsRunning(coroutineId))
			{
				CoroutineManager.Stop(coroutineId);
			}
		}
		m_CoroutineIdList.Clear();
	}

	public void SetColliderEnable(bool active)
	{
		if (!(m_GetEntity.model is ICollider collider))
		{
			return;
		}
		foreach (string item in m_ColliderName)
		{
			Collider collider2 = collider.GetCollider(item);
			if (collider2 != null)
			{
				collider2.enabled = active;
				continue;
			}
			Transform transform = m_GetEntity.model.Get(item);
			if (transform != null)
			{
				transform.gameObject.SetActive(active);
			}
		}
		collider.GetAllCollider((Collider collider3) =>
		{
			collider3.enabled = active;
		});
	}

	private bool CheckBreakEntityIsValid()
	{
		if (m_GetEntity == null || !m_GetEntity.IsValid())
		{
			return false;
		}
		return true;
	}

	private void SetCanLocked(bool canLocked)
	{
		m_GetEntity.data.banishProperty.SetCanBeSelected(canLocked);
		m_GetEntity.data.SetCanBeCollisionChecked(canLocked);
	}

	private void SetModelEffectScale(float scale)
	{
		if (!(scale <= 0f))
		{
			m_ModelEffectScale = scale;
			RecalcEffectScale();
		}
	}

	private void SetTableEffectScale(float scale)
	{
		if (!(scale <= 0f))
		{
			m_TableEffectScale = scale;
			RecalcEffectScale();
		}
	}

	private void RecalcEffectScale()
	{
		float num = m_ModelEffectScale * m_TableEffectScale;
		if (!Mathf.Approximately(m_CurEffectScale, num))
		{
			m_CurEffectScale = num;
			m_CurEffectScaleV3 = Vector3.one * num;
		}
	}

	private int GetState()
	{
		return m_BreakableItem.GetInitStateStep();
	}

	private int GetInitBlood()
	{
		int initBlood = m_BreakableItem.GetInitBlood();
		if (initBlood == 0)
		{
			return GetStepBlood(m_BreakableItem.GetInitStateStep());
		}
		return initBlood;
	}

	private int GetStepBlood(int step)
	{
		return m_PropertyData.allBloodList.SafeGetData(step, 0);
	}

	private void CastSkill(int slotId)
	{
		if (CheckBreakEntityIsValid())
		{
			SkillProperty.Skill skillBySlot = m_GetEntity.data.skillProperty.GetSkillBySlot(slotId);
			if (skillBySlot != null)
			{
				Vector3 zero = Vector3.zero;
				m_GetEntity.data.SetLockTarget(m_BreakEntityHandle);
				zero = m_GetEntity.data.transform.position;
				m_GetEntity.data.SetLockPosition(zero);
				SkillStart(m_BreakEntityHandle, skillBySlot);
			}
		}
	}

	private void SkillStart(EntityHandle entity, SkillProperty.Skill skill)
	{
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.isRotateToTarget = false;
		entity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
	}

	private void CheckDamageType()
	{
		m_IsElementMediaPlayed = false;
		if (m_PropertyData.breakableType == WorldConst.BreakItemType.ElementRelated)
		{
			CheckElementType();
		}
		ToAttackBreak(0, 0, 0, WorldObjInteractType.InteractAttacked, m_ElementalRewardType == 1);
		m_IsElementMediaPlayed = false;
	}

	private void CheckElementType()
	{
		int nowElementalType = m_PropertyData.nowElementalType;
		int slotId;
		if (ContainsElemental(m_PropertyData.advElemental, nowElementalType))
		{
			m_ElementalRewardType = 1;
			slotId = m_PropertyData.rightSkillId;
		}
		else
		{
			if (!ContainsElemental(m_PropertyData.disElemental, nowElementalType))
			{
				m_ElementalRewardType = 0;
				OnInvalidAttack();
				return;
			}
			m_ElementalRewardType = 2;
			slotId = m_PropertyData.wrongSkillId;
		}
		CastSkill(slotId);
		if (m_PropertyData.TryGetElementMedia(m_ElementalRewardType, out var media))
		{
			AliveEntity getEntity = m_GetEntity;
			if (getEntity != null)
			{
				Vector3 position = getEntity.data.transform.rotation * new Vector3(0f, m_PropertyData.mediaPack_offset, 0f);
				m_IsElementMediaPlayed = DoCreateBreakEffect(media, 5, position);
			}
		}
	}

	private static bool ContainsElemental(IReadOnlyList<int> list, int elemental)
	{
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == elemental)
			{
				return true;
			}
		}
		return false;
	}

	private void OnInvalidAttack()
	{
		if (m_GetEntity != null && m_GetEntity.IsValid())
		{
			DuangManualComponent orAddComponent = m_GetEntity.transform.gameObject.GetOrAddComponent<DuangManualComponent>();
			orAddComponent.autoDestroy = true;
			orAddComponent.PlayAnim(m_GetEntity.transform.position - m_PropertyData.attackPoint);
		}
	}

	private static bool IsInDailyRefreshBlockWindow()
	{
		double now = TimeUtility.Now;
		int num = TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME"));
		if (num <= 0)
		{
			num = 4;
		}
		double num2 = TimeUtility.TimestampOfDate(now) + (double)num * 3600.0;
		double num3 = now - num2;
		if (num3 >= -2.0)
		{
			return num3 <= 10.0;
		}
		return false;
	}

	private void ToAttackBreak(int toolTypeId, int toolCfgId, int damage = 0, WorldObjInteractType interactType = WorldObjInteractType.InteractAttacked, bool skipBrgBreak = false)
	{
		if (IsInDailyRefreshBlockWindow())
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.CollectionBreak);
		}
		else
		{
			if (m_isBreaked)
			{
				return;
			}
			IReadOnlyList<int> allBloodList = m_PropertyData.allBloodList;
			int stepBlood = GetStepBlood(m_PropertyData.nowStep + 1);
			int num = m_PropertyData.nowBlood - stepBlood;
			if (damage > 0)
			{
				if (damage > num)
				{
					damage = num;
				}
				m_PropertyData.nowBlood -= damage;
				SendItemBreakAttackEvent(damage);
			}
			else
			{
				if (m_PropertyData.isDestroyInstant)
				{
					damage = m_PropertyData.nowBlood;
				}
				else
				{
					int damage2 = m_PropertyData.GetDamage(m_DamageRecord);
					damage = ((damage2 > num) ? num : damage2);
				}
				m_PropertyData.nowBlood -= damage;
				SendItemBreakAttackEvent(damage);
			}
			m_ToolTypeId = toolTypeId;
			m_ToolCfgId = toolCfgId;
			m_InteractType = interactType;
			if (m_PropertyData.allStep > 1)
			{
				CreatAttackEffect();
			}
			if (m_PropertyData.nowBlood <= 0 || allBloodList == null || allBloodList.Count <= 0)
			{
				CsSyncState(isBreak: true);
				TakeBreak(interactType, skipBrgBreak);
				CreatBreakEffect();
				SetCanLocked(canLocked: false);
				SetColliderEnable(active: false);
				SetBreakEffect(show: false, sinceBroken: true);
				m_PropertyData.isAttacked = true;
				return;
			}
			bool stepChange = false;
			for (int i = 0; i < allBloodList.Count; i++)
			{
				if (allBloodList.get_Item(i) >= m_PropertyData.nowBlood && i > m_PropertyData.nowStep)
				{
					stepChange = true;
					m_PropertyData.nowStep = i;
					CreatBreakEffect(i - 1);
				}
			}
			CsSyncState(isBreak: false, stepChange);
			if (AppConfigManager.IsMobilePlatform)
			{
				TriggerBreakableItemShake(canPlayAttackShape);
			}
			else
			{
				TriggerBreakableItemShake();
			}
		}
	}

	public void PlayRemoteHitEffect()
	{
		if (!m_isBreaked && m_PropertyData != null)
		{
			if (m_PropertyData.allStep > 1)
			{
				CreatAttackEffect();
			}
			if (AppConfigManager.IsMobilePlatform)
			{
				TriggerBreakableItemShake(canPlayAttackShape);
			}
			else
			{
				TriggerBreakableItemShake();
			}
		}
	}

	private void TriggerBreakableItemShake(bool canPosShake = true)
	{
		if (!(m_shakeComponent == null))
		{
			m_shakeComponent.triggerShake = true;
			m_shakeComponent.triggerShakePosChange = canPosShake;
			m_shakeComponent.triggerShakeBlink = true;
			if (!canPosShake)
			{
				m_shakeComponent.triggerShakeBlinkJustFire = false;
			}
		}
	}

	private bool DoCreateBreakEffect(string mediaStr, int time, Vector3 position, bool playAudio = true)
	{
		if (string.IsNullOrEmpty(mediaStr))
		{
			return false;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaStr);
		if (mediaPack == null)
		{
			return false;
		}
		EntityHandle bindHandle = m_GetEntity.BindHandle;
		float time2 = time;
		Vector3 zero = Vector3.zero;
		Vector3 curEffectScaleV = m_CurEffectScaleV3;
		bool playAudio2 = playAudio;
		MediaPackUtility.MediaPackPlay(mediaPack, bindHandle, time2, zero, curEffectScaleV, EEffectBindType.World, "", position, EEffectBindTarget.Self, null, default, 1f, playAudio2);
		return true;
	}

	private void CreatAttackEffect()
	{
		AliveEntity getEntity = m_GetEntity;
		if (getEntity != null)
		{
			Vector3 position = getEntity.data.transform.rotation * new Vector3(0f, m_PropertyData.mediaPack_offset, 0f);
			string mediaPack_Attack = m_PropertyData.mediaPack_Attack;
			DoCreateBreakEffect(mediaPack_Attack, 5, position);
		}
	}

	public void CreatBreakEffect(int step = -1)
	{
		AliveEntity getEntity = m_GetEntity;
		if (getEntity != null)
		{
			Vector3 position = getEntity.data.transform.rotation * new Vector3(0f, m_PropertyData.mediaPack_offset, 0f);
			int num = ((step == -1) ? (m_PropertyData.mediaPack.Count - 1) : step);
			if (num + 1 <= m_PropertyData.mediaPack.Count)
			{
				string mediaStr = m_PropertyData.mediaPack.get_Item(num);
				bool playAudio = step != -1 || !m_IsElementMediaPlayed;
				DoCreateBreakEffect(mediaStr, 5, position, playAudio);
			}
		}
	}

	private void CsSyncState(bool isBreak, bool stepChange = false)
	{
		int nowStep = m_PropertyData.nowStep;
		if (!isBreak & stepChange)
		{
			if (m_BreakableItem.HasBreakItemBRGRenderer)
			{
				m_BreakableItem.ChangeStepreakItemBrgRenderer(nowStep);
				m_shakeComponent?.ChangeBreakItemRenderer(m_BreakableItem.GetBreakItemBrgRenderer());
			}
			else
			{
				for (int i = 0; i < m_PropertyData.allStep; i++)
				{
					Transform transform = m_GetEntity?.model.Get(StringTool.Format("step{0}", i));
					if (transform != null && transform?.gameObject.activeSelf != (i == nowStep))
					{
						transform?.gameObject?.SetActive(i == nowStep);
					}
				}
			}
		}
		m_BreakableItem.SyncBreakableState(nowStep, m_InteractType, m_ToolTypeId, m_ToolCfgId, isBreak, m_PropertyData.enemyBossUUid);
	}

	private void TakeBreak(WorldObjInteractType interactType = WorldObjInteractType.InteractNormal, bool skipBrgBreak = false)
	{
		IModel model = m_GetEntity?.model;
		if (model == null)
		{
			return;
		}
		m_fractureComponent = model.Get<FractureComponent>();
		if (m_fractureComponent == null)
		{
			return;
		}
		m_enterTime = TimeManager.localTime;
		m_isRequestDrop = false;
		m_isBreaked = true;
		AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(m_BreakEntityHandle);
		m_CurBreakItemRenderer = m_BreakableItem.GetBreakItemBrgRenderer();
		if (skipBrgBreak)
		{
			m_CurBreakItemRenderer.TrySingleRemoveArtBRGData();
			return;
		}
		if (simulationType == SimulationType.BySpeed)
		{
			m_fractureComponent.simulateSpeedScale = simulateSpeed;
		}
		else if (simulationType == SimulationType.ByProgress)
		{
			m_fractureComponent.simulateSpeedScale = 0f;
			m_fractureComponent.progress = simulateTime.Evaluate((TimeManager.localTime - m_enterTime) / dropTime) * maxProgressTime;
		}
		m_fractureComponent.explosionTranslateEnergy = (m_PropertyData.forceMin + m_PropertyData.forceMax) / 2f;
		m_fractureComponent.explosionRotationalEnergy = (m_PropertyData.rForceMin + m_PropertyData.rForceMax) / 2f;
		m_fractureComponent.shrinkSpeed = m_PropertyData.shrink;
		m_fractureComponent.explosionMassInfluence = m_PropertyData.messChaos;
		Vector3 bornPos = m_BreakableItem.BornPos;
		bornPos += Vector3.up * m_PropertyData.attackYDelta;
		m_fractureComponent.explosionPoint = Vector3.LerpUnclamped(m_PropertyData.attackPoint, bornPos, 0.8f);
		Vector3 vector = (bornPos - m_PropertyData.attackPoint).normalized * 2.6f * m_PropertyData.attackForceScale;
		m_fractureComponent.extraVelocity = (vector + new Vector3(0f, m_PropertyData.yForceSpeed, 0f)) * 1.2f;
		m_fractureComponent.acceleration = new Vector3(0f, m_PropertyData.gravity, 0f);
		if (m_CurBreakItemRenderer.HasArtPrefabId)
		{
			m_CurBreakItemRenderer.TrySwitchBrokenBrg();
			m_IsTriggerSwitchBrgData = true;
		}
		else
		{
			m_fractureComponent.EnableFracture(enable: true, m_CurBreakItemRenderer);
			m_fractureComponent.StartFracture();
		}
	}

	private void CheckSwitchBreakBrgData()
	{
		if (m_IsTriggerSwitchBrgData && !(m_CurBreakItemRenderer == null) && m_CurBreakItemRenderer.CheckNEnableFractureMats())
		{
			m_IsTriggerSwitchBrgData = false;
			m_IsSwitchBrgDataSucc = true;
			m_CurBreakItemRenderer.TrySingleRemoveArtBRGData();
			m_fractureComponent.EnableFracture(enable: true, m_CurBreakItemRenderer);
			m_fractureComponent.StartFracture();
		}
	}

	private void ForceRemoveBRGData()
	{
		if (!(m_CurBreakItemRenderer == null))
		{
			m_CurBreakItemRenderer.TrySingleRemoveArtBRGData();
			m_CurBreakItemRenderer.TrySingleRemoveBRGData();
		}
	}

	public void DeferRemoveStepBrgData(BreakItemRenderer prevStepRenderer, BreakItemRenderer curStepRenderer)
	{
		if (m_IsTriggerSwitchStepBrgData)
		{
			if (m_CurStepRenderer != null && m_CurStepRenderer != curStepRenderer)
			{
				m_CurStepRenderer.TrySingleRemoveBRGData();
				m_CurStepRenderer.gameObject.SetActive(value: false);
			}
			m_CurStepRenderer = curStepRenderer;
		}
		else
		{
			m_PrevStepRenderer = prevStepRenderer;
			m_CurStepRenderer = curStepRenderer;
			m_IsTriggerSwitchStepBrgData = true;
		}
		CheckSwitchStepBrgData();
	}

	private void CheckSwitchStepBrgData()
	{
		if (m_IsTriggerSwitchStepBrgData)
		{
			if (m_PrevStepRenderer == m_CurStepRenderer)
			{
				FinishSwitchStepBrgData(removePrev: false);
			}
			else if (m_CurStepRenderer == null || !m_CurStepRenderer.ArtAdded)
			{
				FinishSwitchStepBrgData(removePrev: true);
			}
			else if (Singleton<BrgManager>.Get().CheckAoiAssetsReady(m_CurStepRenderer.AOIArtObjID))
			{
				FinishSwitchStepBrgData(removePrev: true);
			}
		}
	}

	private void FinishSwitchStepBrgData(bool removePrev)
	{
		if (removePrev && m_PrevStepRenderer != null)
		{
			m_PrevStepRenderer.TrySingleRemoveBRGData();
			m_PrevStepRenderer.gameObject.SetActive(value: false);
		}
		m_PrevStepRenderer = null;
		m_CurStepRenderer = null;
		m_IsTriggerSwitchStepBrgData = false;
	}

	private void BreakHUDHide()
	{
		if (m_isHUDShow && !(TimeManager.localTime - m_hudShowTime <= hudDuration))
		{
			SendItemBreakAttackEvent(0, isShow: false);
		}
	}

	private void OnRewardResult()
	{
		AliveEntity getEntity = m_GetEntity;
		if (getEntity == null)
		{
			return;
		}
		IBreakableItem breakableItem = m_BreakableItem;
		if (breakableItem != null && breakableItem.Dynamic)
		{
			AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(m_BreakEntityHandle, active: false);
			AzurWorld.TaskMgr.CheckIsTaskSpecialNpc(getEntity.data.entityId);
			m_IsRemoveDynamicBreakableItemBrgData = true;
			m_CurBreakItemRenderer = m_BreakableItem.GetBreakItemBrgRenderer();
		}
		else
		{
			if (!(getEntity is WorldEntity worldEntity))
			{
				return;
			}
			int worldMapId = worldEntity.worldData.worldMapId;
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
			if (serverData == null || !serverData.complete)
			{
				uint elementId = 0u;
				if (m_DamageRecord != null)
				{
					elementId = (uint)m_DamageRecord.elementId;
				}
				AzurWorld.service.map.TryInteractObject(worldMapId, getEntity.data.entityId, isAddList: true, m_InteractType, isCache: true, null, m_ToolTypeId, m_ToolCfgId, null, elementId, (uint)m_ElementalRewardType);
			}
		}
	}

	public void BreakItemRunning()
	{
		if (!m_isBreaked || m_fractureComponent == null)
		{
			return;
		}
		if (TimeManager.localTime - m_enterTime >= duration)
		{
			if (m_CurBreakItemRenderer != null)
			{
				m_CurBreakItemRenderer.TrySingleRemoveBRGData();
				m_CurBreakItemRenderer.TrySingleRemoveArtBRGData();
			}
			return;
		}
		if (TimeManager.localTime - m_enterTime >= dropTime && !m_isRequestDrop)
		{
			m_isRequestDrop = true;
			OnRewardResult();
		}
		if (TimeManager.localTime - m_enterTime >= breakHudHideTime)
		{
			SendItemBreakAttackEvent(0, isShow: false);
		}
		if (simulationType == SimulationType.BySpeed)
		{
			m_fractureComponent.simulateSpeedScale = simulateSpeed;
		}
		else if (simulationType == SimulationType.ByProgress)
		{
			m_fractureComponent.simulateSpeedScale = 0f;
			float progress = simulateTime.Evaluate((TimeManager.localTime - m_enterTime) / duration) * maxProgressTime;
			m_fractureComponent.progress = progress;
		}
		m_fractureComponent.Tick();
	}
}
