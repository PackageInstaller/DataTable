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

	public void SetPlayer(ArenaReportPlayerSimpleInfo _1, bool _1)
	{
		m_resultStateCtrl.SetToUIStateExtra(_1 ? "Win" : "Lose");
		m_nameText.text = _1.Name;
		m_levelText.text = _1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(_1.HeadIcon, _1.BattleShowIcon));
	}

	public void SetPlayer(FormationPlayerInfo _1, bool _1)
	{
		m_resultStateCtrl.SetToUIStateExtra(_1 ? "Win" : "Lose");
		m_nameText.text = _1.Name;
		m_levelText.text = _1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(_1.HeadIcon, _1.BattleShowIcon));
	}

	public void SetPlayer(PeakArenaPlayerSimpleInfo _1, bool _1)
	{
		m_resultStateCtrl.SetToUIStateExtra(_1 ? "Win" : "Lose");
		m_nameText.text = _1.Name;
		m_levelText.text = _1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(_1.HeadIcon, _1.BattleShowIcon));
	}

	public void SetPlayer(PlayerSimpleInfo _1, bool _1)
	{
		m_resultStateCtrl.SetToUIStateExtra(_1 ? "Win" : "Lose");
		m_nameText.text = _1.Name;
		m_levelText.text = _1.Level.ToString();
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(_1.HeadIcon, _1.BattleShowIcon));
	}
}
