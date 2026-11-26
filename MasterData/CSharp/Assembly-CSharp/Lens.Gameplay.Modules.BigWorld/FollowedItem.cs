using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;

namespace Lens.Gameplay.Modules.BigWorld;

public class FollowedItem : ItemEntity
{
	private uint m_DieTimer;

	public override void OnReset()
	{
		base.OnReset();
		handler?.boardCastEventHandler.Remove(OnReceiveBroadCastEvent);
		if (m_DieTimer != 0)
		{
			InvokeManager.Cancel(m_DieTimer);
			m_DieTimer = 0u;
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl)
		{
			handler.boardCastEventHandler.Add(OnReceiveBroadCastEvent);
			ItemBehaviourUtil.CastSkill(this);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_hasLoadedConfig && data.isMainControl)
		{
			ItemBehaviourUtil.FollowOwner(this);
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		data.behaviourData.SetValue("skillSlot", 1);
	}

	private void OnReceiveBroadCastEvent(EBoardCastEventType type, int value)
	{
		if (type == EBoardCastEventType.CastSkill && value == 48012202 && m_DieTimer == 0)
		{
			m_DieTimer = InvokeManager.Call((int a) =>
			{
				ItemBehaviourUtil.GoDie(this);
				m_DieTimer = 0u;
			}, 0, 1000);
		}
	}
}
