using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudKiboDuelPvpCenterComponent : HudSubBaseComponent
{
	public LImage imgIcon;

	public LImage imgBackground;

	public Transform reddot;

	public override void Init(HudSysView view)
	{
		base.Init(view);
	}

	public override void Reset2Cache()
	{
		base.Reset2Cache();
	}

	public override void Refresh()
	{
		if (m_UserToken != null && m_UserToken is KiboDuelPvpCenterToken kiboDuelPvpCenterToken)
		{
			imgIcon.LoadSprite(kiboDuelPvpCenterToken.iconPath);
		}
	}
}
