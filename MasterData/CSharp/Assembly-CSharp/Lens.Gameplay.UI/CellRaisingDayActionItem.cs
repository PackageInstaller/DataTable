using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRaisingDayActionItem : UIModule
{
	protected const string GO_DOWN = "go_down";

	protected const string GO_NO_DO = "go_noDo";

	protected GameObjectBinderWrapBool m_goDown;

	protected GameObjectBinderWrapBool m_goNoDo;

	protected const string ANIM_TODO = "anim_todo";

	protected Animation m_animTodo;

	private int _index;

	public const string ANIM_LOOP = "anim_scenario_raisingmain_cell_actionItem_loop";

	public const string ANIM_COST = "anim_scenario_raisingmain_cell_actionItem_cost";

	public override void BindComponent()
	{
		base.BindComponent();
		m_animTodo = bind.GetComponent<Animation>("anim_todo");
		m_goDown = new GameObjectBinderWrapBool("go_down", bind);
		m_goNoDo = new GameObjectBinderWrapBool("go_noDo", bind);
	}

	public override void Created()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDayChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDayChange);
	}

	public void Init(int index)
	{
		_index = index;
		UpdateView();
	}

	public void PlayAnimBtnOn()
	{
		AnimationState animationState = m_animTodo.get_Item("anim_scenario_raisingmain_cell_actionItem_loop");
		if (animationState != null)
		{
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.time = 0f;
			animationState.speed = 1f;
			m_animTodo.Play("anim_scenario_raisingmain_cell_actionItem_loop");
		}
	}

	public void PlayAnimCost()
	{
		m_animTodo.Play("anim_scenario_raisingmain_cell_actionItem_cost");
	}

	public void StopAnim()
	{
		AnimationState animationState = m_animTodo.get_Item("anim_scenario_raisingmain_cell_actionItem_loop");
		if (!(animationState != null))
		{
			return;
		}
		m_animTodo.Stop();
		foreach (AnimationState item in m_animTodo)
		{
			item.enabled = false;
			item.weight = 0f;
		}
		animationState.enabled = true;
		animationState.weight = 1f;
		animationState.time = 0f;
		animationState.speed = 0f;
		m_animTodo.Sample();
		animationState.enabled = false;
	}

	private void OnDayChange(EScenarioEvent id, VarList data)
	{
	}

	private void UpdateView()
	{
		int actionCount = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID).actionCount;
		int actionDoCount = AzurWorld.scenarioManager.RuntimeData.ActionDoCount;
		bool flag = actionCount - actionDoCount > _index;
		m_goDown.Value = !flag;
		m_goNoDo.Value = flag;
	}
}
