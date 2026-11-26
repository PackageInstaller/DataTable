using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur.WorldHud;
using TMPro;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudStaminaChestComponent : HudSubBaseComponent
{
	public TextMeshProUGUI countdownText;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		gameObject.SetActive(value: false);
		gameObject.SetActive(value: true);
	}

	public override void Refresh()
	{
		StaminaChestToken staminaChestToken = (StaminaChestToken)m_UserToken;
		ShowCountdown(staminaChestToken.endTime);
	}

	public void ShowCountdown(long endTime)
	{
		countdownText.text = TimeUtility.LeftCountdownShow(endTime);
	}
}
