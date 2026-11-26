using Azur.Gameplay.Core;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Abyss;

public class AbyssSkillInputIgnoreComponent : AzurUnitComponent
{
	private PlayerInputIgnoreHandle m_InputIgnoreHandler;

	private AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	protected override void OnCreate()
	{
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssSkillInputIgnore, OnAbyssSkillInputIgnore);
	}

	protected override void OnDispose()
	{
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssSkillInputIgnore, OnAbyssSkillInputIgnore);
		ReleaseIgnoreHandle();
	}

	private void OnAbyssSkillInputIgnore(EAbyssEvent type, VarList args)
	{
		if (type == EAbyssEvent.AbyssSkillInputIgnore)
		{
			switch ((EAbyssSkillInputIgnoreOperateType)args.GetInt(0))
			{
			case EAbyssSkillInputIgnoreOperateType.Forbid:
				ForbidSkillInputs();
				break;
			case EAbyssSkillInputIgnoreOperateType.Enable:
				ReleaseIgnoreHandle();
				break;
			}
		}
	}

	private void ForbidSkillInputs()
	{
		if (m_InputIgnoreHandler == null)
		{
			m_InputIgnoreHandler = ClassManager.Get<PlayerInputIgnoreHandle>();
			m_InputIgnoreHandler.IgnoreInput(EPlayerInputType.ignoreSkill);
			m_InputIgnoreHandler.IgnoreInput(EPlayerInputType.ignoreUltimateSkill);
			m_InputIgnoreHandler.IgnoreInput(EPlayerInputType.ignorePetSkill);
			m_InputIgnoreHandler.IgnoreInput(EPlayerInputType.ignoreJointStrikeSkill);
		}
	}

	private void ReleaseIgnoreHandle()
	{
		if (m_InputIgnoreHandler != null)
		{
			ClassManager.Free(m_InputIgnoreHandler);
			m_InputIgnoreHandler = null;
		}
	}
}
