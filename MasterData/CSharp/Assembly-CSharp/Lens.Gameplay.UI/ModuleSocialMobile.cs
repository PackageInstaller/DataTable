using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSocialMobile : UIModule
{
	private const string ON_CLICK_SOCIAL = "ON_CLICK_SOCIAL";

	private const int SYSTEM_ID = 174;

	public override void Created()
	{
		bind.GetComponent<LButton>("btnSocial").onClick.AddListener(SocialClick);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		bind.GetComponent<RectTransform>("reddotSmall").gameObject.SetActive(value: false);
	}

	public override void OnHide()
	{
		base.OnHide();
		LuaShitManager.BattleDataManager.DoAction("sendEvent", "refreshPageMainLeftBottomLayout");
	}

	public override void OnClose()
	{
		base.OnClose();
		LuaShitManager.BattleDataManager.DoAction("sendEvent", "refreshPageMainLeftBottomLayout");
	}

	private void SocialClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(174))
		{
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_FunctionPanel_Click_Mobile");
			}
			UIManager.Open("pageSocialQuickRoulette");
		}
	}
}
