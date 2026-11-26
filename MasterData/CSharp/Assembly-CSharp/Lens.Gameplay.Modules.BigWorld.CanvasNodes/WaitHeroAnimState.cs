using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待主控英雄触发动画状态")]
[Name("等待主控英雄触发动画状态", 0)]
public class WaitHeroAnimState : WaitTriggerBase
{
	[Name("动画状态名", 0)]
	public string stateName;

	[Name("通知类型", 0)]
	public StateNotifyType notifyType = StateNotifyType.Enter;

	private AliveEntity m_hero;

	protected override void OnRegister()
	{
		m_hero = EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>();
		m_hero?.handler.animatorStateChangeHandler.Add(OnAnimStateChange);
	}

	protected override void OnUnregister()
	{
		m_hero?.handler.animatorStateChangeHandler.Remove(OnAnimStateChange);
		m_hero = null;
	}

	private void OnAnimStateChange(int layer, StateNotifyType type, string name)
	{
		if (type == notifyType && name == stateName)
		{
			Trigger();
		}
	}
}
