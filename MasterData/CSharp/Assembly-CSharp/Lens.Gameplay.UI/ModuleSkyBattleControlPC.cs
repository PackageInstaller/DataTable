using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleControlPC : UIModule
{
	public override void Created()
	{
		AddModule<ModuleSkyBattleDodgeSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transDodge").gameObject);
		AddModule<ModuleSkyBattleRushSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transRushSkill").gameObject);
		if (moduleCtrl == null)
		{
			moduleCtrl = new UIModulesCtrl(this);
			moduleCtrl.Init();
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		base.OnClose();
		moduleCtrl.CloseAllSubModules();
	}
}
