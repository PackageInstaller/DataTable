using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoPlayerSkillEffectSystem : ISystem, IClass, IUpdate, ITransmit
{
	private const string m_GreenEffectPath = "Effect/Battle/Common/pre_KiboBattleChangeGreen.prefab";

	private const string m_RedEffectPath = "Effect/Battle/Common/pre_KiboBattleChangeRed.prefab";

	private EntityHandle m_entity;

	private TDPet m_petConfig;

	private EffectPool.EffectHandleRef m_greenEffect;

	private EffectPool.EffectHandleRef m_redEffect;

	private EffectPool.EffectHandleRef m_AimEffect;

	private Vector3 m_curSelectPos;

	private bool? m_IsPosValid;

	private bool m_isRunning;

	private float m_AimRange;

	private bool m_IsOutOfRange;

	private TDSkillsubLogic m_SkillSubLogic;

	private EffectPool.EffectHandleRef m_BornSkillRangeEffect;

	private EarlyWarningController m_earlyWarningController;

	private Dictionary<EntityHandle, EffectPool.EffectHandleRef> m_entity2EffectHandleRefMap = new Dictionary<EntityHandle, EffectPool.EffectHandleRef>();

	private List<EntityHandle> m_lastFriends = new List<EntityHandle>();

	private List<EntityHandle> m_currentFriends = new List<EntityHandle>();

	private List<EntityHandle> m_lastEnemies = new List<EntityHandle>();

	private List<EntityHandle> m_currentEnemies = new List<EntityHandle>();

	private Transform heroTrans;

	public string className { get; set; } = "KiBoPlayerSkillEffectSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_entity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Remove(OnControlSwitch);
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_entity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Add(OnControlSwitch);
		OnControlSwitch();
	}

	private void OnControlSwitch(EntityHandle lastEntity = null, EntityHandle nextEntity = null)
	{
		heroTrans = m_entity.GetEntity<PlayerEntity>().data.controllingEntity?.entity.data.transform.GetRawTransform();
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		UpdateBornSkillRange();
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.KiBoPlayerSkillEnter:
			CreateBornSkillRange(((args is GenericIntTransmitArgs) ? ((GenericIntTransmitArgs)(object)args) : default(GenericIntTransmitArgs)).value);
			break;
		case ETransmitType.KiBoPlayerSkillOut:
			DestroyBornSkillRange();
			break;
		}
	}

	private void CreateBornSkillRange(int skillId)
	{
		DestroyBornSkillRange();
		m_SkillSubLogic = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId);
		if (m_SkillSubLogic == null || m_SkillSubLogic.startSkillListShape == 0)
		{
			return;
		}
		Vector3 pos = heroTrans.position;
		Quaternion rot = heroTrans.gameObject.transform.rotation;
		List<float> startSkillListOffset = m_SkillSubLogic.GetStartSkillListOffset();
		Vector3 vector = Vector3.zero;
		if (startSkillListOffset.Count > 0)
		{
			vector = new Vector3(startSkillListOffset.get_Item(0), 0f, startSkillListOffset.get_Item(1));
		}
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
		case 3:
			mediaPackName = "pre_warning_startskill_range";
			break;
		}
		if (!TDMediaPackTable.TryGetVfxPrefab(mediaPackName, out var vfxPrefab))
		{
			return;
		}
		m_BornSkillRangeEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(null);
			e.transform.localPosition = pos;
			e.transform.localRotation = rot;
			e.Play();
			m_earlyWarningController = ClassManager.Get<EarlyWarningController>();
			if (e.gameObject.TryGetComponent<EffectWarningHelper>(out var component))
			{
				m_earlyWarningController.Init(e, component);
			}
			ClearMaskEffect();
		});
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

	private void UpdateBornSkillRange()
	{
		IEffect effect = m_BornSkillRangeEffect.effect;
		if (effect == null)
		{
			return;
		}
		Vector3 position = heroTrans.position;
		Quaternion rotation = heroTrans.gameObject.transform.rotation;
		List<float> startSkillListOffset = m_SkillSubLogic.GetStartSkillListOffset();
		Vector3 vector = Vector3.zero;
		if (startSkillListOffset.Count > 0)
		{
			vector = new Vector3(startSkillListOffset.get_Item(0), 0f, startSkillListOffset.get_Item(1));
		}
		position += rotation * vector;
		effect.transform.position = position;
		effect.transform.rotation = rotation;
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
				dir = (rotation * Vector3.forward).normalized,
				topPos = position + Vector3.down * 50f,
				botPos = position + Vector3.up * 50f,
				angle = m_earlyWarningController.circleAngle,
				rot = rotation
			}, filter, null))
			{
				if (LockUtility.IsAlly(item.entity.entity.data.campType, KiboDuelDefine.SelfCamp))
				{
					m_currentFriends.Add(item.entity);
				}
				else if (LockUtility.IsEnemy(item.entity.entity.data.campType, KiboDuelDefine.SelfCamp))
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
				center = position,
				rot = rotation,
				halfExtents = new Vector3(m_earlyWarningController.rectangleWidth / 2f, 50f, m_earlyWarningController.rectangleHeight / 2f)
			}, filter))
			{
				if (LockUtility.IsAlly(item2.entity.entity.data.campType, KiboDuelDefine.SelfCamp))
				{
					m_currentFriends.Add(item2.entity);
				}
				else if (LockUtility.IsEnemy(item2.entity.entity.data.campType, KiboDuelDefine.SelfCamp))
				{
					m_currentEnemies.Add(item2.entity);
				}
			}
			break;
		case 3:
			m_currentFriends.Add(m_entity.GetEntity<PlayerEntity>().data.controllingEntity);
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
		foreach (EntityHandle currentEnemy in m_currentEnemies)
		{
			m_lastEnemies.Add(currentEnemy);
			CreateMaskEffect(currentEnemy, friend: false);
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
}
