using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using TMPro;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudRogueTransferComponent : HudSubBaseComponent
{
	public TextMeshProUGUI txtName;

	public TextMeshProUGUI txtOrigin;

	public LImage imgIcon;

	public LImage imgBg;

	public override void Refresh()
	{
		TDRogueRoomsubtype roomTypeConfigData = RogueUtil.GetRoomTypeConfigData(((RogueTransferToken)m_UserToken).roomGuid);
		txtName.text = roomTypeConfigData.name.value;
	}
}
