using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningSkillBtnMobile : UIModule
{
	private const string MODULE_SKILL_BTN = "moduleSkillBtn";

	private LButton m_moduleSkillBtn;

	protected ESkillSlotType m_slotType = ESkillSlotType.Skill2;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleSkillBtn = bind.GetComponent<LButton>("moduleSkillBtn");
	}

	public override void Created()
	{
		m_moduleSkillBtn.onClick.AddListener(OnClickSkill);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_moduleSkillBtn.onClick.RemoveListener(OnClickSkill);
	}

	public void InitSlot(ESkillSlotType slot)
	{
		m_slotType = slot;
	}

	private void OnClickSkill()
	{
		LuaShitManager.PlayerManager.DoAction("fireSkillDown");
		LuaShitManager.PlayerManager.DoAction("fireSkillUp");
	}
}
