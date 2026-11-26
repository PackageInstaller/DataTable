using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudItemAlertComponent : HudSubBaseComponent
{
	public GameObject alertIcon;

	public override void Refresh()
	{
		bool visble = m_UserToken is ItemAlertToken itemAlertToken && itemAlertToken.showAlert;
		m_View.DataHandler.SetVisible(visble, WorldHudDefine.EHudHideReason.Common);
	}
}
