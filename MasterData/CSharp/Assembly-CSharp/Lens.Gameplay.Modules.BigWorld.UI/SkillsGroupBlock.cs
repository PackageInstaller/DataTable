using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class SkillsGroupBlock : MonoBehaviour, IBlock, ITransmit
{
	public List<PressableStick> m_skillSticks = new List<PressableStick>();

	private List<int> skillSlots = new List<int>();

	private bool m_inited;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		if (WorldProxy.IsInitDone() && !m_inited)
		{
			LoadSkillData();
		}
		for (int i = 0; i < m_skillSticks.Count; i++)
		{
			m_skillSticks.get_Item(i).StartBattle();
		}
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
	}

	void IBlock.Dispose()
	{
		for (int i = 0; i < m_skillSticks.Count; i++)
		{
			m_skillSticks.get_Item(i).BattleDispose();
		}
	}

	public void LoadSkillData()
	{
		if (EntityManager.ControllingEntity != null)
		{
			skillSlots.Clear();
			skillSlots.Add(1);
			skillSlots.Add(2);
			skillSlots.Add(3);
			skillSlots.Add(4);
			skillSlots.Add(114);
			skillSlots.Add(101);
			for (int i = 0; i < m_skillSticks.Count; i++)
			{
				PressableStick pressableStick = m_skillSticks.get_Item(i);
				int index = i;
				pressableStick.slot = skillSlots.get_Item(index);
				pressableStick.Init();
				pressableStick.onStickPointerDownHandler = null;
				pressableStick.onStickPointerUpHandler = null;
				pressableStick.onStickPointerDragHandler = null;
				pressableStick.onDisableStickHandler = null;
				pressableStick.onStickPointerUpHandler = (Action<int, bool>)Delegate.Combine(pressableStick.onStickPointerUpHandler, new Action<int, bool>(OnCastSkill));
				pressableStick.onStickPointerDragHandler = (Action<int, Vector2>)Delegate.Combine(pressableStick.onStickPointerDragHandler, new Action<int, Vector2>(OnDrag));
				pressableStick.onDisableStickHandler = (Action)Delegate.Combine(pressableStick.onDisableStickHandler, new Action(OnCancelSkill));
			}
			m_inited = true;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	private void OnDrag(int slot, Vector2 vector2)
	{
	}

	private void OnCancelSkill()
	{
	}

	private void OnCastSkill(int slot, bool dragged)
	{
	}
}
