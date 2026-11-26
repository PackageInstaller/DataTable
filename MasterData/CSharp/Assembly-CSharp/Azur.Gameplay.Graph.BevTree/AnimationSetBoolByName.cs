using Azur.Gameplay.WorldGraph;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("新动画状态设置bool值", 0)]
[Description("通过名字设置动画状态机的参数，切换动作，不需要策划重置")]
public class AnimationSetBoolByName : CommonUpdateBaseAction
{
	private const string IDLE = "Idle";

	[Name("需要设置动画状态参数的名字", 0)]
	public BBParameter<string> triggerName;

	[Name("是否等待结束", 0)]
	public bool isWaitEnd;

	[Name("等待时间", 0)]
	public BBParameter<float> waitTime;

	private bool isAddState;

	private float m_CurrentTime;

	protected override string info => $"设置动画状态机参数[{triggerName}]";

	protected override EStartStatus OnStart()
	{
		if (triggerName == null || string.IsNullOrEmpty(triggerName.value))
		{
			return EStartStatus.Failure;
		}
		return SetValue();
	}

	private EStartStatus SetValue()
	{
		if (entity == null)
		{
			return EStartStatus.Failure;
		}
		if (entity.GetEntity<AliveEntity>().data.animator == null)
		{
			return EStartStatus.Failure;
		}
		ClearAnimParam();
		SetBool(value: true);
		m_CurrentTime = Time.time;
		if (!isAddState)
		{
			entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Add(OnStateChange);
			isAddState = true;
		}
		return EStartStatus.Running;
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer == 0 && type == StateNotifyType.Enter && name == "Idle")
		{
			EndAction();
		}
	}

	protected override bool OnPlay()
	{
		if (!isWaitEnd || waitTime.value <= 0f)
		{
			return true;
		}
		if (Time.time - m_CurrentTime > waitTime.value)
		{
			EndAction();
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (isAddState)
		{
			entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Remove(OnStateChange);
			isAddState = false;
		}
		if (triggerName != null && !string.IsNullOrEmpty(triggerName.value) && entity != null && isWaitEnd)
		{
			SetBool(value: false);
		}
	}

	private void SetBool(bool value)
	{
		if (AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(rid, out var azurGraphOwner))
		{
			IGraphOperateComponent component = azurGraphOwner.GetComponent(EOperateType.GraphAnim);
			if (component != null)
			{
				GraphOwnerAnimSetBoolParam graphOwnerAnimSetBoolParam = ClassManager.Get<GraphOwnerAnimSetBoolParam>();
				graphOwnerAnimSetBoolParam.entityId = entity.GetEntity<AliveEntity>().data.entityId;
				graphOwnerAnimSetBoolParam.animKey = AnimParamHash.ToHash(triggerName.value);
				graphOwnerAnimSetBoolParam.animBool = value;
				component.SetParam(graphOwnerAnimSetBoolParam);
				ClassManager.Free(graphOwnerAnimSetBoolParam);
			}
		}
	}

	private void ClearAnimParam()
	{
		if (AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(rid, out var azurGraphOwner))
		{
			IGraphOperateComponent component = azurGraphOwner.GetComponent(EOperateType.GraphAnim);
			if (component != null)
			{
				GraphOwnerAnimClearParam graphOwnerAnimClearParam = ClassManager.Get<GraphOwnerAnimClearParam>();
				graphOwnerAnimClearParam.entityId = entity.GetEntity<AliveEntity>().data.entityId;
				component.SetParam(graphOwnerAnimClearParam);
				ClassManager.Free(graphOwnerAnimClearParam);
			}
		}
	}
}
