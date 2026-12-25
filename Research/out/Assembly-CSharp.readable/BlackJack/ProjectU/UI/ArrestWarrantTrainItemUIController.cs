using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantTrainItemUIController : UnchartedDailyTrainItemUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/MissionDescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Detail/OfficerNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_officerNameText;

	[AutoBind("./Detail/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyCostText;

	[AutoBind("./Detail/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./Detail/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sweepBtn;

	[AutoBind("./Detail/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Detail/BookValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_ticketCountText;

	[AutoBind("./Detail/LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unlockText;

	protected override CommonUIStateController mainStateCtrl => m_mainStateCtrl;

	protected override Button sweepBtn => m_sweepBtn;

	protected override Button startBtn => m_startBtn;

	protected override Text energyCostText => m_energyCostText;

	protected override Text levelText => m_levelText;

	protected override Text nameText => null;

	protected override Button blessBtn => null;

	protected override GameObject entrustObj => null;

	protected override CommonUIStateController tipStateCtrl => null;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_startBtn.onClick.AddListener(OnStartBtnClicked);
		m_sweepBtn.onClick.AddListener(OnSweepBtnClicked);
	}

	public override void UpdateView(UnchartedDailyGroupItemInfo p1)
	{
		base.UpdateView(p1);
		ConfigDataArrestWarrantLevelInfo config = (p1 as ArrestWarrantInfo).config;
		m_titleText.text = config.TitleName;
		m_officerNameText.text = config.OfficerName;
		m_nameText.text = config.TargetName;
		m_descText.text = config.Strategy;
		m_unlockText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SeaArrestLevelUnlock), p1.openedLevel);
		m_ticketCountText.text = config.TicketCost.ToString();
		m_iconImage.sprite = AssetUtility.GetAsset<Sprite>(config.Icon);
	}
}
