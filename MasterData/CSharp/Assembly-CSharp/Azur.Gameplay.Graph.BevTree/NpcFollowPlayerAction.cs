using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using Lens.Gameplay.World;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Npc跟随玩家", 0)]
[Description("Npc跟随玩家移动")]
public class NpcFollowPlayerAction : EntityUpdateBaseAction
{
	private const float C_DEFAULT_CROSS_FADE_TIME = 0.5f;

	[Name("接近距离", 0)]
	public BBParameter<float> stopFollowDistance;

	private const float C_DEFAULT_FOLLOW_DIST = 3f;

	[Name("行走速度", 0)]
	public BBParameter<float> walkSpeed;

	[Name("强制跑动距离", 0)]
	public BBParameter<float> runDistance;

	private const float C_DEFAULT_RUN_DIST = 15f;

	[Name("跑动速度", 0)]
	public BBParameter<float> runSpeed;

	[Name("传送距离", 0)]
	public BBParameter<float> teleportDistance;

	private const float C_DEFAULT_TELEPORT_DIST = 30f;

	[Name("卡住传送时间", 0)]
	public BBParameter<float> stuckTeleportTime;

	private const float C_DEFAULT_STUCK_TELEPORT_TIME = 5f;

	[Name("传送地点选择距离-Min", 0)]
	public BBParameter<float> teleportRangeMin;

	[Name("传送地点选择距离-Max", 0)]
	public BBParameter<float> teleportRangeMax;

	[Name("静止播放动画", 0)]
	public BBParameter<string> idleAnimName = "Idle";

	[Name("是否进战隐藏", 0)]
	public BBParameter<int> shouldHideInBattle = 1;

	[Name("渐隐渐显时间", 0)]
	[ShowIf("shouldHideInBattleValue", 1, false)]
	public BBParameter<float> hideFadeInOutTime;

	[Name("进战后动画", 0)]
	[ShowIf("shouldHideInBattleValue", 0, false)]
	public BBParameter<string> inBattleAnim;

	[Name("可以被哪些单位攻击", 0)]
	[ShowIf("shouldHideInBattleValue", 0, false)]
	[Tooltip("0: None, 1: Player, 2: Enemy, 3: Both")]
	public BBParameter<int> canBeAttackedFrom = 0;

	[Name("受击表现动画", 0)]
	[ShowIf("canBeAttackedByAnyone", 1, false)]
	public BBParameter<string> onAttackedAnimName;

	[Name("额外受击表现类型", 0)]
	[ShowIf("canBeAttackedByAnyone", 1, false)]
	[Tooltip("0: None, 1: BubbleMsg, 2: FreedomDialog")]
	public BBParameter<int> onAttackedPerformType = 0;

	[Name("气泡消息文本Id", 0)]
	[ShowIf("isShowBubbleMsg", 1, false)]
	public BBParameter<int> onAttackedBubbleMsgTextId;

	[Name("气泡消息显示时间", 0)]
	[ShowIf("isShowBubbleMsg", 1, false)]
	public BBParameter<float> onAttackedBubbleMsgDuration;

	[Name("自由对话StoryId", 0)]
	[ShowIf("isShowFreedomDialog", 1, false)]
	public BBParameter<int> onAttackedFreedomDialogStoryId;

	private bool m_IsMovingStopped;

	private const float C_CHECK_INTERVAL = 1f;

	private const float C_CHECK_INTERVAL_RANDOM = 0.333f;

	private const float C_NORMAL_CHECK_INTERVAL_FACTOR = 1f;

	private const float C_RUN_CHECK_INTERVAL_FACTOR = 0.333f;

	private const float C_BATTLE_CHECK_INTERVAL_FACTOR = 0.5f;

	private float m_CheckIntervalTimer;

	private DoMoveHandler m_CurrentMoveHandler;

	private float m_SqrtFollowDist;

	private float m_SqrtRunDist;

	private float m_SqrtTeleportDist;

	private const float C_ANIM_PLAY_DELAY = 2f;

	private float m_AnimPlayDelayTimer;

	private Action<int> m_OnPlayWorldAnimStart;

	private int m_WorldAnimHandlerId;

	private bool m_IsInBattle;

	private bool m_IsFadeIn;

	private bool m_OnAttackedPerfoming;

	private float m_OnAttackedPerformanceTimer;

	private Action m_OnFadingComplete;

	private Action<DamageRecord> m_OnNpcAttacked;

	private Action<bool, StoryRealEndCallbackParam> m_OnAttackedFreedomDialogEndCallback;

	private int m_CachedCollisionType = -1;

	private ECampType m_CachedCampType;

	private int m_CachedElementType = -1;

	public bool shouldHideInBattleValue
	{
		get
		{
			BBParameter<int> bBParameter = shouldHideInBattle;
			if (bBParameter == null)
			{
				return false;
			}
			return bBParameter.value == 1;
		}
	}

	private float m_HideFadeInOutTime => hideFadeInOutTime?.value ?? 2f;

	private string m_InBattleAnim => inBattleAnim?.value ?? string.Empty;

	private int m_CanBeAttackedFrom => canBeAttackedFrom?.value ?? 0;

	private string m_OnAttackedAnimName => onAttackedAnimName?.value ?? string.Empty;

	public bool canBeAttackedByAnyone
	{
		get
		{
			if (!shouldHideInBattleValue)
			{
				return m_CanBeAttackedFrom != 0;
			}
			return false;
		}
	}

	private int m_OnAttackedPerformType => onAttackedPerformType?.value ?? 0;

	private int m_OnAttackedBubbleMsgTextId => onAttackedBubbleMsgTextId?.value ?? 0;

	public bool isShowBubbleMsg
	{
		get
		{
			if (canBeAttackedByAnyone)
			{
				return m_OnAttackedPerformType == 1;
			}
			return false;
		}
	}

	private float m_OnAttackedBubbleMsgDuration => onAttackedBubbleMsgDuration?.value ?? 3f;

	private int m_OnAttackedFreedomDialogStoryId => onAttackedFreedomDialogStoryId?.value ?? 0;

	public bool isShowFreedomDialog
	{
		get
		{
			if (canBeAttackedByAnyone)
			{
				return m_OnAttackedPerformType == 2;
			}
			return false;
		}
	}

	protected override EStartStatus OnStart()
	{
		PrepareData();
		m_WorldAnimHandlerId = -1;
		m_CheckIntervalTimer = 0f;
		m_IsInBattle = false;
		m_OnAttackedPerfoming = false;
		m_OnAttackedPerformanceTimer = 0f;
		m_IsFadeIn = false;
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_CurrentMoveHandler?.Kill();
		m_CurrentMoveHandler = null;
		StopWorldAnim();
		RestoreAllModification();
	}

	protected override bool OnPlay()
	{
		UpdateForOnAttackedBubbleMsg(deltaTime);
		if (!IntervalUpdate(deltaTime, out var outIntervalFactor))
		{
			return true;
		}
		CheckIdleAnim(deltaTime);
		CheckInBattle(deltaTime, ref outIntervalFactor);
		if (!m_IsInBattle)
		{
			CheckFollow(deltaTime, ref outIntervalFactor);
		}
		m_CheckIntervalTimer *= outIntervalFactor;
		return true;
	}

	private void PrepareData()
	{
		m_SqrtFollowDist = stopFollowDistance?.value ?? 3f;
		m_SqrtFollowDist *= m_SqrtFollowDist;
		m_SqrtRunDist = runDistance?.value ?? 15f;
		m_SqrtRunDist *= m_SqrtRunDist;
		m_SqrtTeleportDist = teleportDistance?.value ?? 30f;
		m_SqrtTeleportDist *= m_SqrtTeleportDist;
	}

	private void RestoreAllModification()
	{
		RestoreNpcEntityOriginalBattleSettings();
		StopFadeInOut();
	}

	private bool IntervalUpdate(float dt, out float outIntervalFactor)
	{
		outIntervalFactor = 1f;
		m_CheckIntervalTimer -= dt;
		if (m_CheckIntervalTimer > 0f)
		{
			return false;
		}
		m_CheckIntervalTimer = 1f + UnityEngine.Random.Range(-0.333f, 0.333f);
		return true;
	}

	private void CheckFollow(float dt, ref float checkIntervalFactor)
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || !TryGetNpcEntity(out var npcEntity))
		{
			return;
		}
		Vector3 position = heroEntity.transform.position;
		float sqrMagnitude = (position - npcEntity.transform.position).sqrMagnitude;
		if (sqrMagnitude >= m_SqrtTeleportDist || (m_CurrentMoveHandler != null && m_CurrentMoveHandler.IsValid && !m_CurrentMoveHandler.IsFinish() && m_CurrentMoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior && worldPathMoveBehavior.IsInStuck()))
		{
			TeleportTo(heroEntity, npcEntity);
			sqrMagnitude = (position - npcEntity.transform.position).sqrMagnitude;
			m_CurrentMoveHandler?.Kill();
			m_CurrentMoveHandler = null;
		}
		if (sqrMagnitude < m_SqrtFollowDist)
		{
			if (m_CurrentMoveHandler != null)
			{
				m_CurrentMoveHandler.Kill();
				m_CurrentMoveHandler = null;
			}
			StartPlayIdleAnim();
		}
		else
		{
			if (!(sqrMagnitude < m_SqrtTeleportDist))
			{
				return;
			}
			StopPlayIdleAnim();
			EWorldMoveSpeedType type = EWorldMoveSpeedType.Walk;
			float customSpeed = walkSpeed?.value ?? 2f;
			if (heroEntity.state.currentFsmStateType == EFsmStateType.FastRun || heroEntity.state.currentFsmStateType == EFsmStateType.Evade || (heroEntity.state.currentFsmStateType == EFsmStateType.Run && !heroEntity.data.onWalk) || sqrMagnitude >= m_SqrtRunDist)
			{
				type = EWorldMoveSpeedType.Run;
				customSpeed = runSpeed?.value ?? 5f;
				checkIntervalFactor *= 0.333f;
			}
			bool flag = false;
			if (m_CurrentMoveHandler == null || !m_CurrentMoveHandler.IsValid || m_CurrentMoveHandler.IsFinish())
			{
				m_CurrentMoveHandler?.Kill();
				m_CurrentMoveHandler = null;
				m_CurrentMoveHandler = npcEntity.DoMoveToWorldPoint(position);
				m_CurrentMoveHandler.WithHandlerAutoFinish(autoFinish: false);
				m_CurrentMoveHandler.WithAutoFinish(autoFinish: true);
				m_CurrentMoveHandler.WithAngularVelocity(0f);
				m_CurrentMoveHandler.WithDirChangeSlerpTime(0f);
				flag = true;
			}
			if (m_CurrentMoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior2)
			{
				if (flag)
				{
					worldPathMoveBehavior2.SetWorldMoveSpeed(type, customSpeed);
					worldPathMoveBehavior2.NearWaypointThresh = stopFollowDistance?.value ?? 3f;
					worldPathMoveBehavior2.StuckMaxTime = stuckTeleportTime?.value ?? 5f;
					worldPathMoveBehavior2.FindPathInternalTime = 500f;
				}
				else if (worldPathMoveBehavior2.IsInStuck())
				{
					TeleportTo(heroEntity, npcEntity);
				}
				else
				{
					worldPathMoveBehavior2.Destination = position;
					worldPathMoveBehavior2.SetWorldMoveSpeed(type, customSpeed);
					worldPathMoveBehavior2.TriggerFindPath();
				}
			}
		}
	}

	private void TeleportTo(HeroEntity playerEntity, NpcEntity thisEntity)
	{
		Vector3 position = playerEntity.transform.position;
		Vector2 vector = new Vector2(teleportRangeMin?.value ?? 2f, teleportRangeMax?.value ?? 3f);
		float minInclusive = Mathf.Min(vector.x, vector.y);
		float maxInclusive = Mathf.Max(vector.x, vector.y);
		float num = UnityEngine.Random.Range(minInclusive, maxInclusive);
		float angle = UnityEngine.Random.Range(90f, 270f);
		Vector3 forward = playerEntity.transform.forward;
		Vector3 up = playerEntity.transform.up;
		Vector3 vector2 = Quaternion.AngleAxis(angle, up) * forward;
		if (NavmeshHelper.SamplePosition(position + num * vector2, out var nearest))
		{
			thisEntity.SafeSetPosition(nearest);
		}
	}

	private bool GetNpcUnitId(out ulong worldUnitId)
	{
		worldUnitId = 0uL;
		if (!TryGetNpcEntity(out var npcEntity))
		{
			return false;
		}
		worldUnitId = npcEntity.worldData.worldUnitId;
		return true;
	}

	private bool GetNpcUnit(out WorldNpc npcUnit)
	{
		npcUnit = null;
		if (!TryGetNpcEntity(out var npcEntity))
		{
			return false;
		}
		ulong worldUnitId = npcEntity.worldData.worldUnitId;
		npcUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId) as WorldNpc;
		return npcUnit != null;
	}

	private void StartPlayIdleAnim()
	{
		if (!m_IsMovingStopped)
		{
			m_IsMovingStopped = true;
			m_AnimPlayDelayTimer = 2f;
		}
	}

	private void StopPlayIdleAnim()
	{
		if (m_IsMovingStopped)
		{
			m_IsMovingStopped = false;
			if (m_WorldAnimHandlerId != -1)
			{
				StopWorldAnim();
			}
		}
	}

	private void OnWorldAnimStart(int handlerId)
	{
		m_WorldAnimHandlerId = handlerId;
	}

	private void CheckIdleAnim(float dt)
	{
		if (!m_IsInBattle && m_IsMovingStopped)
		{
			if (m_AnimPlayDelayTimer > 0f)
			{
				m_AnimPlayDelayTimer -= dt;
			}
			else if (m_WorldAnimHandlerId == -1)
			{
				PlayWorldAnim();
			}
		}
	}

	private void PlayWorldAnim()
	{
		if (!TryGetNpcEntity(out var npcEntity))
		{
			return;
		}
		string text = idleAnimName?.value;
		if (!string.IsNullOrEmpty(text))
		{
			if (m_OnPlayWorldAnimStart == null)
			{
				m_OnPlayWorldAnimStart = OnWorldAnimStart;
			}
			npcEntity.PlayWorldAnimation(text, 0f, null, m_OnPlayWorldAnimStart);
		}
	}

	private void StopWorldAnim()
	{
		if (m_WorldAnimHandlerId != -1 && TryGetNpcEntity(out var npcEntity))
		{
			npcEntity.StopWorldAnimation(m_WorldAnimHandlerId);
			m_WorldAnimHandlerId = -1;
		}
	}

	private bool TryGetNpcEntity(out NpcEntity npcEntity)
	{
		npcEntity = null;
		if (entity == null)
		{
			return false;
		}
		npcEntity = entity.GetEntity<NpcEntity>();
		return npcEntity != null;
	}

	private void CheckInBattle(float dt, ref float checkIntervalFactor)
	{
		bool flag = BattleRelationUtil.IsInBattle(EntityManager.ControllingHeroEntity);
		if (m_IsInBattle)
		{
			checkIntervalFactor *= 0.5f;
		}
		if (m_IsInBattle != flag)
		{
			m_IsInBattle = flag;
			if (shouldHideInBattleValue)
			{
				StartFadeInOut(!flag);
			}
			else if (m_IsInBattle)
			{
				StartForNpcOnAttacked();
			}
			else
			{
				StopForNpcOnAttacked();
			}
		}
	}

	private void StartFadeInOut(bool visible)
	{
		if (visible)
		{
			m_IsFadeIn = true;
			if (GetNpcUnit(out var npcUnit))
			{
				SetVisible(visible: true);
				if (m_OnFadingComplete == null)
				{
					m_OnFadingComplete = OnFadingComplete;
				}
				float fadeTime = m_HideFadeInOutTime;
				npcUnit.StartFade(fadeTime, isShow: true, m_OnFadingComplete);
			}
			return;
		}
		m_IsFadeIn = false;
		if (GetNpcUnit(out var npcUnit2))
		{
			if (m_OnFadingComplete == null)
			{
				m_OnFadingComplete = OnFadingComplete;
			}
			float fadeTime2 = m_HideFadeInOutTime;
			npcUnit2.StartFade(fadeTime2, isShow: false, m_OnFadingComplete);
		}
	}

	private void StopFadeInOut()
	{
		if (GetNpcUnit(out var npcUnit))
		{
			SetVisible(visible: true);
			npcUnit.SetFade(1f);
		}
	}

	private void OnFadingComplete()
	{
		if (!m_IsFadeIn)
		{
			SetVisible(visible: false);
		}
	}

	private void SetVisible(bool visible)
	{
		if (GetNpcUnitId(out var worldUnitId))
		{
			AzurWorld.visbleMgr.SetWorldNpcVisibleForNpcFollow(visible, worldUnitId);
		}
	}

	private void StartForNpcOnAttacked()
	{
		if (TryGetNpcEntity(out var npcEntity))
		{
			if (m_CurrentMoveHandler != null)
			{
				m_CurrentMoveHandler.Kill();
				m_CurrentMoveHandler = null;
			}
			SetAttackCheckFrom(npcEntity);
			if (m_OnNpcAttacked == null)
			{
				m_OnNpcAttacked = OnNpcAttacked;
			}
			npcEntity.handler.onCommonDamageRecordHandler.Add(m_OnNpcAttacked);
			if (!string.IsNullOrEmpty(m_InBattleAnim) && npcEntity.data.animator.HasState(m_InBattleAnim))
			{
				npcEntity.CrossFade(m_InBattleAnim, -1, 0.5f);
			}
		}
	}

	private void StopForNpcOnAttacked()
	{
		RestoreNpcEntityOriginalBattleSettings();
		if (TryGetNpcEntity(out var npcEntity))
		{
			string text = idleAnimName?.value;
			if (!string.IsNullOrEmpty(text) && npcEntity.data.animator.HasState(text))
			{
				npcEntity.CrossFade(text, -1, 0.5f);
			}
		}
		m_OnAttackedPerfoming = false;
	}

	private void SetAttackCheckFrom(NpcEntity npcEntity)
	{
		m_CachedCollisionType = npcEntity.data.collisionType;
		m_CachedCampType = npcEntity.data.campType;
		m_CachedElementType = npcEntity.data.elementProperty.entityElementType;
		int num = canBeAttackedFrom?.value ?? 0;
		switch (num)
		{
		case 1:
			npcEntity.data.SetCollisionType(2);
			npcEntity.data.SetCampType(ECampType.Player);
			break;
		case 2:
			npcEntity.data.SetCollisionType(4);
			npcEntity.data.SetCampType(ECampType.Monster);
			break;
		case 3:
			npcEntity.data.SetCollisionType(64);
			npcEntity.data.SetCampType(ECampType.Neutrality);
			break;
		default:
			MJLog.LogError("NpcFollowPlayerAction: 未实现的受击来源: {0} : {1}", canBeAttackedFrom, num, ELogModule.WorldNpc);
			break;
		case 0:
			break;
		}
		npcEntity.data.elementProperty.SetElementType(0);
	}

	private void RestoreNpcEntityOriginalBattleSettings()
	{
		if (TryGetNpcEntity(out var npcEntity))
		{
			if (m_CachedCollisionType != -1)
			{
				npcEntity.data.SetCollisionType(m_CachedCollisionType);
			}
			if (m_CachedCampType != ECampType.None)
			{
				npcEntity.data.SetCampType(m_CachedCampType);
			}
			if (m_CachedElementType != -1)
			{
				npcEntity.data.elementProperty.SetElementType(m_CachedElementType);
			}
			if (m_OnNpcAttacked != null)
			{
				npcEntity.handler.onCommonDamageRecordHandler.Remove(m_OnNpcAttacked);
			}
			m_CachedCollisionType = -1;
			m_CachedCampType = ECampType.None;
			m_CachedElementType = -1;
		}
	}

	private void OnNpcAttacked(DamageRecord dmgRecord)
	{
		PlayOnAttackedPerformance();
	}

	private void PlayOnAttackedPerformance()
	{
		PlayOnAttackAnim();
		if (!m_OnAttackedPerfoming)
		{
			switch (m_OnAttackedPerformType)
			{
			case 1:
				PlayOnAttackBubbleMsg();
				break;
			case 2:
				PlayOnAttackedFreedomDialog();
				break;
			default:
				MJLog.LogError("NpcFollowPlayerAction: 未实现的受击表现: {0} : {1}", onAttackedPerformType, m_OnAttackedPerformType, ELogModule.WorldNpc);
				break;
			case 0:
				break;
			}
		}
	}

	private void PlayOnAttackAnim()
	{
		if (TryGetNpcEntity(out var npcEntity))
		{
			string text = m_OnAttackedAnimName;
			if (!string.IsNullOrEmpty(text))
			{
				npcEntity.CrossFade(text, -1, 0.5f);
			}
		}
	}

	private void PlayOnAttackBubbleMsg()
	{
		if (entity != null && m_OnAttackedBubbleMsgTextId != 0)
		{
			m_OnAttackedPerfoming = true;
			float num = ((m_OnAttackedBubbleMsgDuration == 0f) ? 3f : m_OnAttackedBubbleMsgDuration);
			WorldHelper.ShowBubbleMsg(entity, m_OnAttackedBubbleMsgTextId, num);
			m_OnAttackedPerformanceTimer = num;
		}
	}

	private void UpdateForOnAttackedBubbleMsg(float dt)
	{
		if (!(m_OnAttackedPerformanceTimer <= 0f))
		{
			m_OnAttackedPerformanceTimer -= dt;
			if (m_OnAttackedPerformanceTimer <= 0f)
			{
				m_OnAttackedPerfoming = false;
			}
		}
	}

	private void PlayOnAttackedFreedomDialog()
	{
		if (entity == null)
		{
			return;
		}
		int num = m_OnAttackedFreedomDialogStoryId;
		if (num != 0)
		{
			TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(num);
			m_OnAttackedPerfoming = true;
			if (m_OnAttackedFreedomDialogEndCallback == null)
			{
				m_OnAttackedFreedomDialogEndCallback = OnAttackedFreedomDialogEndCallback;
			}
			AzurWorld.FreedomDialogMgr.TryPlayFreedomDialogStory(num, data.storyType, m_OnAttackedFreedomDialogEndCallback);
		}
	}

	private void OnAttackedFreedomDialogEndCallback(bool isOver, StoryRealEndCallbackParam param)
	{
		m_OnAttackedPerfoming = false;
	}
}
