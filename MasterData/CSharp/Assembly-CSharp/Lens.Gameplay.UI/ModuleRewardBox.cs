using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRewardBox : UIModule, IUpdateSystem
{
	private const string ANI_BOX = "aniBox";

	private Animator m_aniBox;

	private HarvestBoxStateMachine machine;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniBox = bind.GetComponent<Animator>("aniBox");
	}

	public override void Created()
	{
		machine = new HarvestBoxStateMachine(this);
		HarvestBoxStateMachine harvestBoxStateMachine = machine;
		harvestBoxStateMachine.ExitEvent = (Action<string>)Delegate.Combine(harvestBoxStateMachine.ExitEvent, new Action<string>(OnEventMessageExit));
		machine.SetBlackboardValue("aniBox", m_aniBox);
		machine.Build();
		machine.Run();
	}

	public override void OnOpen()
	{
		gameObject.SetActive(value: true);
	}

	public override void OnShow()
	{
		if (machine != null && !(m_aniBox == null))
		{
			object blackboardValue = machine.GetBlackboardValue("hasRewards");
			bool value = blackboardValue is bool && (bool)blackboardValue;
			m_aniBox.SetBool(HarvestBoxState.st_key_harvest, value);
		}
	}

	public void Shake()
	{
		if (machine.CurrentNode == typeof(HarvestBoxShake).FullName || machine.CurrentNode == typeof(HarvestBoxIdle).FullName)
		{
			machine.ChangeState<HarvestBoxShake>();
		}
	}

	public void SetReward(bool hasReward)
	{
		machine.SetBlackboardValue("hasRewards", hasReward);
		if (machine.CurrentNode == typeof(HarvestBoxRandomAnim).FullName || machine.CurrentNode == typeof(HarvestBoxBomb).FullName)
		{
			machine.SetBlackboardValue("nextState", typeof(HarvestBoxIdle));
		}
		else
		{
			machine.ChangeState<HarvestBoxIdle>();
		}
	}

	public bool IsState(Type type)
	{
		return machine.CurrentNode == type.FullName;
	}

	public void OnUpdate(float time)
	{
		machine?.Update();
	}

	private void OnEventMessageExit(string fullName)
	{
		if (machine.CurrentNode == typeof(HarvestBoxBomb).FullName)
		{
			gameObject.SetActive(value: false);
		}
	}
}
