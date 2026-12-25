using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleTeamSelectEditItemUIController : UIControllerBase
{
	private const string m_editState = "Edit";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/EditButton/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/EditButton/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIconImage;

	[AutoBind("./Detail/EditButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stateCtrl.SetToUIStateExtra("Edit", p2: true);
	}

	public void UpdateItem(GuildExpeditionTeamInfo p1)
	{
		if (p1 != null && p1.CharIds.Count > 0 && p1.CharIds.get_Item(0) > 0)
		{
			m_heroIconImage.SetActiveSafely(p2: true);
			m_qualityImage.SetActiveSafely(p2: true);
			UIUtility.SetSmallHeadIcon(m_heroIconImage, m_qualityImage, p1.CharIds.get_Item(0));
		}
		else
		{
			m_heroIconImage.SetActiveSafely(p2: false);
			m_qualityImage.SetActiveSafely(p2: false);
		}
	}
}
