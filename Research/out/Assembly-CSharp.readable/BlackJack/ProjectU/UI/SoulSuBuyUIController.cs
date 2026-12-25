using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuBuyUIController : UIControllerBase
{
	private ConfigDataItemInfo m_confItem;

	private int m_soulId;

	private int m_curCount;

	private int m_maxCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/RecoveryGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/RecoveryGroup/ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reduceButton;

	[AutoBind("./Detail/RecoveryGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./Detail/RecoveryGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maxButton;

	[AutoBind("./Detail/RecoveryGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buyButton;

	[AutoBind("./Detail/RecoveryGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	public ConfigDataItemInfo ConfItem
	{
		get
		{
			if (m_confItem == null || m_confItem.ID != m_soulId)
			{
				m_confItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_soulId);
			}
			return m_confItem;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reduceButton.onClick.AddListener(OnReduceCb);
		m_addButton.onClick.AddListener(OnAddCb);
		m_maxButton.onClick.AddListener(OnMaxCb);
	}

	private void ShowInternal()
	{
		m_iconImage.sprite = AssetUtility.GetSprite(ConfItem.ItemIcon);
		m_valueText.text = m_curCount.ToString();
	}

	private void OnReduceCb()
	{
		if (m_curCount > 1)
		{
			m_curCount--;
			ShowInternal();
		}
	}

	private void OnAddCb()
	{
		if (m_curCount < 1)
		{
			m_curCount++;
			ShowInternal();
		}
	}

	private void OnMaxCb()
	{
		m_curCount = m_maxCount;
		ShowInternal();
	}
}
