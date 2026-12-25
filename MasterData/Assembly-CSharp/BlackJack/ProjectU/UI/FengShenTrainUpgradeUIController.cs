using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainUpgradeUIController : UIControllerBase
{
	private FengshenTrainAttributesUIController m_attributeCtrl;

	private GameObjectPool<FengShenTrainUpgradeItemUIController> m_itemPool = new GameObjectPool<FengShenTrainUpgradeItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BlackButtonBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/CenterDetail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/LeftTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commandAttriTrans;

	[AutoBind("./Root/CenterDetail/Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commandTrans;

	[AutoBind("./Root/CenterDetail/Layout/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_commandItemTrans;

	[AutoBind("./Root/CenterDetail/BG/PatternGroup/EnergyGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_goldIconImage;

	[AutoBind("./Root/CenterDetail/BG/PatternGroup/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goldTxt;

	public event Action<int> OnLevelUpClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_attributeCtrl = GameObjectUtility.AddControllerToGameObject<FengshenTrainAttributesUIController>(m_commandAttriTrans);
		m_itemPool.Setup(m_commandItemTrans, m_commandTrans);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(FengShenTrainingInfo p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		m_attributeCtrl.UpdatePanel(p1.Properties);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(FengShenGameUtil.GetEntryInfo().CurrencyId);
		m_goldIconImage.sprite = AssetUtility.GetAsset<Sprite>(configDataItemInfo.ItemIcon);
		m_goldTxt.text = p2.ToString();
		int num = 0;
		foreach (FengShenTrainingInstructionInfo instructionInfo in p1.InstructionInfos)
		{
			if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(instructionInfo.Id).Type == FengShenTrainingInstructionType.FengShenTrainingInstructionType_Normal)
			{
				FengShenTrainUpgradeItemUIController fengShenTrainUpgradeItemUIController = m_itemPool.Refresh(num, out var p3);
				if (p3)
				{
					fengShenTrainUpgradeItemUIController.OnLevelUpClick += OnLevelUpBtnClick;
				}
				fengShenTrainUpgradeItemUIController.UpdateItem(instructionInfo, p2);
				num++;
			}
		}
		m_itemPool.DeactiveFrom(num);
	}

	private void OnLevelUpBtnClick(int p1)
	{
		if (OnLevelUpClick != null)
		{
			OnLevelUpClick(p1);
		}
	}
}
