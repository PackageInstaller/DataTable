using System.Collections.Generic;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class FormStateMgr : IResetable
{
	private IFormState currentState;

	private MonsterForm currentStateType;

	private Dictionary<MonsterForm, IFormState> states = new Dictionary<MonsterForm, IFormState>
	{
		{
			MonsterForm.Normal,
			new IdleState()
		},
		{
			MonsterForm.LeftArm,
			new LeftArmState()
		},
		{
			MonsterForm.RightArm,
			new RightArmState()
		},
		{
			MonsterForm.NoneArm,
			new NoneArmState()
		},
		{
			MonsterForm.Leg,
			new LegState()
		},
		{
			MonsterForm.Extra,
			new ExtraState()
		}
	};

	public void Excute(EFireColliderHardness hardness, int bodyPartID = 0)
	{
		currentState.OnExcute(this, hardness, bodyPartID);
	}

	public void Reset()
	{
		foreach (IFormState value in states.Values)
		{
			value.Reset();
		}
		currentStateType = MonsterForm.None;
		currentState = null;
	}

	public void SetStates(Dictionary<MonsterForm, IFormState> _states, MonsterDismembermentLogicSocket logicSocket)
	{
		states = _states;
		foreach (IFormState value in states.Values)
		{
			value.SetMonsterDismembermentLogicSocket(logicSocket);
		}
	}

	public void SetStates(MonsterDismembermentLogicSocket logicSocket)
	{
		foreach (IFormState value in states.Values)
		{
			value.SetMonsterDismembermentLogicSocket(logicSocket);
		}
	}

	public void Start(MonsterForm monsterForm = MonsterForm.Normal, EFireColliderHardness hardness = EFireColliderHardness.None)
	{
		TransitionState(monsterForm, hardness, init: true);
	}

	public MonsterForm GetMonstarForm()
	{
		if (currentState != null)
		{
			return currentState.MonsterForm;
		}
		return MonsterForm.None;
	}

	public void TransitionState(MonsterForm state, EFireColliderHardness hardness, bool init = false)
	{
		if (currentStateType != state)
		{
			if (currentState != null)
			{
				currentState.OnExitState();
			}
			currentStateType = state;
			currentState = states.get_Item(state);
			currentState.OnEnterState(init, hardness);
		}
	}
}
