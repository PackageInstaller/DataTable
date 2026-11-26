using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.World.PerformAction;

namespace Azur.Gameplay.Graph.BevTree;

[Name("怪物动画状态设置Int值", 0)]
[Description("通过名字设置动画状态机的参数，切换动作，不需要策划重置")]
public class MonsterAnimationSetIntByName : CommonUpdateBaseAction
{
	private enum EAnimStatus
	{
		ENone,
		EStart,
		ERunning,
		EEnd
	}

	[Name("需要设置动画状态参数的名字", 0)]
	public BBParameter<string> triggerName;

	[Name("等待时间", 0)]
	public BBParameter<float> waitTime;

	[Name("隐藏Hud", 0)]
	public BBParameter<bool> hideHud;

	[Name("是否要自动结束", 0)]
	public bool needAutoStop = true;

	private bool isAddState;

	private EAnimStatus m_AnimStatus;

	private float m_CurrentTime;

	private bool m_IsLoop;

	private bool m_IsAnimLoop;

	private bool m_IsIdle;

	private string m_AnimName;

	private bool m_IsExitIdle;

	private bool m_HaveEnterPerformState;

	private int m_PerformID;

	private bool m_UsePerformAction;

	private int m_UnitKiboHandlerId;

	protected override EStartStatus OnStart()
	{
		if (triggerName == null || string.IsNullOrEmpty(triggerName.value))
		{
			return EStartStatus.Failure;
		}
		if (unitId != 0)
		{
			return OnUnitStart();
		}
		if (entity == null)
		{
			return EStartStatus.Failure;
		}
		if (entity.GetEntity<AliveEntity>().data.animator == null)
		{
			return EStartStatus.Failure;
		}
		if (!TDWorldMonsterActionMapTable.TryGetActionActId(entity.GetEntity<AliveEntity>().data.unitConfig.id, triggerName.value, out var _))
		{
			return EStartStatus.Success;
		}
		if (entity.entity is WorldEntity worldEntity && worldEntity.worldData.PerformProperty != null && !worldEntity.state.Paused)
		{
			m_PerformID = PresentationUtility.SyncSetPerformAction(entity, PresentationUtility.EPerformActionType.PlayAnimBySetInt, triggerName.GetValue(), 0f, waitTime.GetValue(), hideHud?.GetValue() ?? false, needAutoStop, OnPerformEnd);
			m_UsePerformAction = true;
			entity.GetEntity<AliveEntity>().state.SetTrigger(entity.GetEntity<AliveEntity>().state.globalData.Perform);
			return EStartStatus.Running;
		}
		return EStartStatus.Failure;
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer != 0)
		{
			return;
		}
		switch (type)
		{
		case StateNotifyType.PrepEnter:
			if (m_AnimStatus == EAnimStatus.ERunning && !m_IsLoop && name.Contains("_Loop"))
			{
				m_IsLoop = true;
			}
			if (m_AnimStatus == EAnimStatus.ERunning && name != "Idle")
			{
				m_AnimName = name;
			}
			break;
		case StateNotifyType.Exit:
			if (m_AnimStatus == EAnimStatus.ERunning && name == m_AnimName)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				OnEndPlay();
			}
			if (m_AnimStatus == EAnimStatus.ERunning && name == "Idle")
			{
				m_IsExitIdle = true;
			}
			break;
		case StateNotifyType.Enter:
		case StateNotifyType.PrepExit:
			break;
		}
	}

	protected override void OnEnd(bool interrupted)
	{
		if (unitId != 0)
		{
			OnUnitEnd(interrupted);
			return;
		}
		if (m_UsePerformAction)
		{
			if (entity.entity is WorldEntity worldEntity && worldEntity.worldData.PerformProperty != null)
			{
				if (interrupted)
				{
					BasePerformAction currentPerformAction = worldEntity.worldData.PerformProperty.CurrentPerformAction;
					if (currentPerformAction != null && currentPerformAction.ID == m_PerformID && !currentPerformAction.IsEnd && currentPerformAction is PlayAnimBySetIntAction playAnimBySetIntAction)
					{
						currentPerformAction.SetEndCall(null);
						playAnimBySetIntAction.RequestGracefulStop();
					}
					else
					{
						PresentationUtility.SyncStopPerformAction(worldEntity, m_PerformID);
					}
				}
				else
				{
					PresentationUtility.SyncStopPerformAction(worldEntity, m_PerformID);
				}
			}
			m_PerformID = 0;
			m_UsePerformAction = false;
			return;
		}
		if (m_HaveEnterPerformState)
		{
			m_HaveEnterPerformState = false;
			entity.GetEntity<AliveEntity>().state.SetTrigger(entity.GetEntity<AliveEntity>().state.globalData.Idle);
		}
		m_AnimStatus = EAnimStatus.ENone;
		m_CurrentTime = 0f;
		m_IsLoop = false;
		m_IsIdle = false;
		m_AnimName = string.Empty;
		m_IsAnimLoop = false;
		m_IsExitIdle = false;
		if (isAddState)
		{
			entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Remove(OnStateChange);
			isAddState = false;
		}
		BBParameter<bool> bBParameter = hideHud;
		if (bBParameter != null && bBParameter.value)
		{
			entity.entity.Transmit(ETransmitType.ShowAllHud, null);
		}
		if (triggerName != null && entity != null)
		{
			SetInt(0);
		}
	}

	protected override bool OnPlay()
	{
		if (unitId != 0)
		{
			return OnUnitUpdate();
		}
		if (m_UsePerformAction)
		{
			return true;
		}
		if (entity == null || entity.GetEntity<AliveEntity>().data == null)
		{
			return false;
		}
		if (m_AnimStatus == EAnimStatus.ENone && entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "Idle")
		{
			m_AnimStatus = EAnimStatus.EStart;
		}
		if (m_AnimStatus == EAnimStatus.EStart)
		{
			ClearAnimParam();
			SetInt(GetAnimInt());
			if (!isAddState)
			{
				entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Add(OnStateChange);
				isAddState = true;
			}
			BBParameter<bool> bBParameter = hideHud;
			if (bBParameter != null && bBParameter.value)
			{
				entity.entity.Transmit(ETransmitType.HideAllHud, null);
			}
			m_AnimStatus = EAnimStatus.ERunning;
		}
		if (m_AnimStatus == EAnimStatus.ERunning)
		{
			if (!m_IsLoop || !m_IsExitIdle)
			{
				return true;
			}
			if (needAutoStop && m_CurrentTime > waitTime.value)
			{
				SetInt(0);
				if (m_IsIdle)
				{
					m_AnimStatus = EAnimStatus.EEnd;
					OnEndPlay();
				}
			}
			m_CurrentTime += entity.entity.deltaTimeFrame;
		}
		return true;
	}

	private void OnPerformEnd(int entityId, bool success)
	{
		m_PerformID = 0;
		OnEndPlay(success);
	}

	private void SetInt(int value)
	{
		if (!AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(rid, out var azurGraphOwner))
		{
			return;
		}
		IGraphOperateComponent component = azurGraphOwner.GetComponent(EOperateType.GraphAnim);
		if (component != null)
		{
			GraphOwnerAnimSetIntParam graphOwnerAnimSetIntParam = PoolManager.Instance.FastGet<GraphOwnerAnimSetIntParam>();
			graphOwnerAnimSetIntParam.entityId = entity.GetEntity<AliveEntity>().data.entityId;
			graphOwnerAnimSetIntParam.animKey = AnimParamHash.WorldAct;
			graphOwnerAnimSetIntParam.animInt = value;
			component.SetParam(graphOwnerAnimSetIntParam);
			graphOwnerAnimSetIntParam.OnReset();
			PoolManager.Instance.FastRecycle(graphOwnerAnimSetIntParam);
			if (TDWorldMonsterActionMapTable.GetActionOpenRootMotion(entity.GetEntity<AliveEntity>().data.unitConfig.id, triggerName.value) && value > 0)
			{
				m_HaveEnterPerformState = true;
				entity.GetEntity<AliveEntity>().state.SetTrigger(entity.GetEntity<AliveEntity>().state.globalData.Perform);
			}
		}
	}

	private void ClearAnimParam()
	{
		if (AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(rid, out var azurGraphOwner))
		{
			IGraphOperateComponent component = azurGraphOwner.GetComponent(EOperateType.GraphAnim);
			GraphOwnerAnimSetIntParam graphOwnerAnimSetIntParam = PoolManager.Instance.FastGet<GraphOwnerAnimSetIntParam>();
			graphOwnerAnimSetIntParam.entityId = entity.GetEntity<AliveEntity>().data.entityId;
			component.SetParam(graphOwnerAnimSetIntParam);
			graphOwnerAnimSetIntParam.OnReset();
			PoolManager.Instance.FastRecycle(graphOwnerAnimSetIntParam);
		}
	}

	private int GetAnimInt()
	{
		string value = triggerName.value;
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		int actionActId = TDWorldMonsterActionMapTable.GetActionActId(entity.GetEntity<AliveEntity>().data.unitConfig.id, value);
		if (actionActId <= 100)
		{
			m_IsAnimLoop = true;
		}
		else
		{
			m_IsLoop = true;
		}
		if (actionActId == 0)
		{
			m_IsLoop = true;
			m_IsIdle = true;
			m_IsExitIdle = true;
		}
		return actionActId;
	}

	protected EStartStatus OnUnitStart()
	{
		if (triggerName == null || string.IsNullOrEmpty(triggerName.value))
		{
			return EStartStatus.Failure;
		}
		if (!(AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc))
		{
			return EStartStatus.Failure;
		}
		if (!worldNpc.IsVATNPC)
		{
			return EStartStatus.Failure;
		}
		WorldUnitAnimComponent component = worldNpc.GetComponent<WorldUnitAnimComponent>();
		if (component != null)
		{
			m_CurrentTime = 0f;
			m_UnitKiboHandlerId = component.PlayKiboAction(triggerName.GetValue(), waitTime.GetValue(), hideHud?.GetValue() ?? false, needAutoStop);
			if (m_UnitKiboHandlerId == 0)
			{
				return EStartStatus.Failure;
			}
			return EStartStatus.Running;
		}
		return EStartStatus.Failure;
	}

	protected void OnUnitEnd(bool interrupted)
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc { IsVATNPC: not false } worldNpc)
		{
			WorldUnitAnimComponent component = worldNpc.GetComponent<WorldUnitAnimComponent>();
			if (component != null)
			{
				m_CurrentTime = 0f;
				component.StopKiboAction(m_UnitKiboHandlerId);
				m_UnitKiboHandlerId = 0;
			}
		}
	}

	protected bool OnUnitUpdate()
	{
		if (elapsedTime > waitTime.GetValue())
		{
			EndAction(success: true);
		}
		return true;
	}
}
