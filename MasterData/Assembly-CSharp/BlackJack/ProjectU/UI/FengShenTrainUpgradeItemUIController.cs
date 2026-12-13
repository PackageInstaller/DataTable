using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainUpgradeItemUIController : UIControllerBase
{
	private int m_instructionId;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./DetailDescription/CurrentDescription/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curDescTxt;

	[AutoBind("./DetailDescription/NextLevelDescription/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nexDescTxt;

	[AutoBind("./DetailDescription/NextLevelDescription/FullLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nexFullObj;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnStateCtrl;

	[AutoBind("./RightGroup/LevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelUpBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_instructionImg;

	[AutoBind("./RightGroup/EnergyGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_goldIconImage;

	[AutoBind("./RightGroup/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goldTxt;

	[AutoBind("./FullLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fullObj;

	public event Action<int> OnLevelUpClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelUpBtn.onClick.AddListener(OnLevelUpBtnClick);
	}

	public void UpdateItem(FengShenTrainingInstructionInfo _1, int _1)
	{
		m_instructionId = _1.Id;
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Id);
		string text = ConfigDataUtils._0024kGb(configDataFengShenTrainingInstructionInfo.NameStrKey);
		m_titleTxt.text = text;
		m_instructionImg.sprite = AssetUtility.GetSprite(configDataFengShenTrainingInstructionInfo.Icon);
		string text2 = ConfigDataUtils._0024kGb(configDataFengShenTrainingInstructionInfo.DescStrKey);
		m_curDescTxt.text = text2;
		int nextLevel = configDataFengShenTrainingInstructionInfo.NextLevel;
		if (nextLevel == 0)
		{
			m_nexDescTxt.SetActiveSafely(_1: false);
			m_nexFullObj.SetActiveSafely(_1: true);
			m_fullObj.SetActiveSafely(_1: true);
			m_btnStateCtrl.SetActiveSafely(_1: false);
			return;
		}
		m_btnStateCtrl.SetActiveSafely(_1: true);
		m_nexFullObj.SetActiveSafely(_1: false);
		m_fullObj.SetActiveSafely(_1: false);
		string text3 = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(nextLevel).DescStrKey);
		m_nexDescTxt.SetActiveSafely(_1: true);
		m_nexDescTxt.text = text3;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(FengShenGameUtil.GetEntryInfo().CurrencyId);
		m_goldIconImage.sprite = AssetUtility.GetAsset<Sprite>(configDataItemInfo.ItemIcon);
		m_goldTxt.text = configDataFengShenTrainingInstructionInfo.UpgradeCostGold.ToString();
		m_btnStateCtrl.SetToUIStateExtra((_1 < configDataFengShenTrainingInstructionInfo.UpgradeCostGold) ? "Gray" : "Normal");
	}

	private void OnLevelUpBtnClick()
	{
		if (OnLevelUpClick != null)
		{
			OnLevelUpClick(m_instructionId);
		}
	}
}
