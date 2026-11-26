using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Graph.BevTree;

[Name("动画状态设置int值", 0)]
[Description("设置动画状态机的参数，切换动作")]
public class AnimationSetInt : CommonUpdateBaseAction
{
	[Name("需要设置动画状态参数的名字", 0)]
	public BBParameter<string> triggerName;

	[Name("需要设置动画int值", 0)]
	public BBParameter<int> value;

	[Name("需要等待结束的动画名字", 0)]
	public BBParameter<string> waitName;

	private bool isAddState;

	protected override string info => $"设置动画状态机参数[{triggerName}]为[{value}]";

	protected override bool OnPlay()
	{
		return true;
	}

	protected override EStartStatus OnStart()
	{
		if (triggerName == null || string.IsNullOrEmpty(triggerName.value))
		{
			return EStartStatus.Failure;
		}
		if (!SetValue())
		{
			return EStartStatus.Failure;
		}
		if (waitName == null || string.IsNullOrEmpty(waitName.value))
		{
			OnEndPlay();
			return EStartStatus.Success;
		}
		if (value != null && value.value == 0 && entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == waitName.value)
		{
			OnEndPlay();
			return EStartStatus.Success;
		}
		entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Add(OnStateChange);
		isAddState = true;
		return EStartStatus.Running;
	}

	private bool SetValue()
	{
		if (entity == null)
		{
			return false;
		}
		if (entity.GetEntity<AliveEntity>().data.animator == null)
		{
			return false;
		}
		if (entity.entity is AliveEntity aliveEntity)
		{
			if (value == null)
			{
				aliveEntity.SetAnimatorInteger(AnimParamHash.ToHash(triggerName.value), 0);
				return true;
			}
			aliveEntity.SetAnimatorInteger(AnimParamHash.ToHash(triggerName.value), value.value);
			return true;
		}
		return false;
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer == 0 && type == StateNotifyType.Enter && name == waitName.value)
		{
			EndAction();
		}
	}

	protected override void OnEnd(bool interrupted)
	{
		if (isAddState)
		{
			entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Remove(OnStateChange);
			isAddState = false;
		}
	}
}
