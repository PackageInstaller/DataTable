using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;

namespace Lens.Gameplay.Story;

public class StorySwitchMountProcess : StoryProcess
{
	private List<Action> m_ActionList = new List<Action>();

	private int m_ActionIndex = -1;

	public override void OnReset()
	{
		base.OnReset();
		m_ActionList.Clear();
		m_ActionIndex = -1;
	}

	protected override void OnStart(VarList args = null)
	{
		m_ActionList.Clear();
		m_ActionList.Add(DealOnReady);
		m_ActionIndex = -1;
		CallNext();
	}

	private void CallNext()
	{
		m_ActionIndex++;
		if (m_ActionIndex <= m_ActionList.Count - 1)
		{
			m_ActionList.get_Item(m_ActionIndex)();
		}
	}

	private void DealOnReady()
	{
		controller.SetStoryState(EStoryState.PrepareProcessEnd);
		state = EStoryProcessState.Ready;
	}

	public void Revert()
	{
		if (!isComplete)
		{
			if (controller.isForceDispose)
			{
				DealOnComplete();
				return;
			}
			m_ActionList.Clear();
			m_ActionList.Add(DealOnComplete);
			m_ActionIndex = -1;
			CallNext();
		}
	}

	private void DealOnComplete()
	{
		controller.SetStoryState(EStoryState.RecoverProcessEnd);
		state = EStoryProcessState.Complete;
	}
}
