using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimpleResultPlayerUIController : UIControllerBase
{
	[AutoBind("./WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_resultStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetPlayer(ArenaReportPlayerSimpleInfo p1, bool p2)
	{
		m_resultStateCtrl.SetToUIStateExtra(p2 ? "Win" : "Lose");
		m_nameText.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.HeadIcon, p1.BattleShowIcon));
	}

	public void SetPlayer(FormationPlayerInfo p1, bool p2)
	{
		m_resultStateCtrl.SetToUIStateExtra(p2 ? "Win" : "Lose");
		m_nameText.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.HeadIcon, p1.BattleShowIcon));
	}

	public void SetPlayer(PeakArenaPlayerSimpleInfo p1, bool p2)
	{
		m_resultStateCtrl.SetToUIStateExtra(p2 ? "Win" : "Lose");
		m_nameText.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.HeadIcon, p1.BattleShowIcon));
	}

	public void SetPlayer(PlayerSimpleInfo p1, bool p2)
	{
		m_resultStateCtrl.SetToUIStateExtra(p2 ? "Win" : "Lose");
		m_nameText.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.HeadIcon, p1.BattleShowIcon));
	}
}
