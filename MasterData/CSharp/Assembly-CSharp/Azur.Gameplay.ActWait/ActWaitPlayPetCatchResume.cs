using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.ActWait;

public class ActWaitPlayPetCatchResume : ActWaitBase
{
	private bool m_IsComplate;

	private ActWaitResumeData m_ResumeData;

	public override void OnCreate()
	{
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchEnd, OnPetCatchEnd);
	}

	public override void OnInit(ActWaitGroupData initData = null)
	{
		base.OnInit(initData);
		m_ResumeData = initData as ActWaitResumeData;
	}

	private void OnPetCatchEnd(EActWait id, VarList args)
	{
		if (args.GetBool(0))
		{
			m_IsComplate = true;
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		AzurWorld.PetCatchManagerMgr.SetFractalPetCatch(value: false);
		if (PetCatchManager.UseRealTimePetCatch)
		{
			AzurWorld.PetCatchManagerMgr.TryRealTimePetCatch();
		}
		else
		{
			AzurWorld.PetCatchManagerMgr.TriggerHeroCatchChange(EPetCatchEventType.Catch_ResumCatch);
			EntityManager.ControllingEntity.entity.state.ChangeState(EFsmStateType.PetCatch);
			AzurWorld.PetCatchManagerMgr.SingleSendPetCatch();
		}
		StoreManager.GetStore<TaskStore>().ReqFractalSetp(m_ResumeData.conditionId, m_ResumeData.taskId, m_ResumeData.createNpcId, m_ResumeData.uniKey, 1);
	}

	public override void OnClear()
	{
	}

	public override void OnDestroy()
	{
		m_IsComplate = false;
		m_ResumeData = null;
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnPetCatchEnd, OnPetCatchEnd);
	}

	public override bool IsComplete()
	{
		return m_IsComplate;
	}
}
