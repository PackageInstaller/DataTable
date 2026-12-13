using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaUITopController : MonoBehaviour
{
	private ConfigDataItemInfo m_itemCnf;

	private GameObject m_energy;

	private GameObject m_consume;

	private Text m_consumeTxt;

	private Image m_consumeImg;

	private PlayerCurrencyUIController m_currencyCtrl;

	public event Action<ItemType, int> EventOnOpenItemGetPathTask;

	private void Awake()
	{
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(gameObject);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_energy = transform.Find("Energy").gameObject;
		m_consume = transform.Find("Consume").gameObject;
		m_consumeTxt = m_consume.transform.Find("Text").GetComponent<Text>();
		m_consumeImg = m_consume.transform.Find("CoinIcon").GetComponent<Image>();
		Button component = m_consume.transform.Find("ClickAreaButton").GetComponent<Button>();
		Button component2 = m_consume.transform.Find("AddButton").GetComponent<Button>();
		component.onClick.AddListener(onConsumeBtnClick);
		component2.onClick.AddListener(onConsumeBtnClick);
	}

	public void SetBelongUITask(UITaskBase _1)
	{
		m_currencyCtrl.m_belongTask = _1;
	}

	public void Show(ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_energy.SetActiveSafely(_1.LevelType == BuddhaLevelType.BuddhaLevelType_Daily);
		m_consume.SetActiveSafely(_1.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge);
		m_itemCnf = BuddhaUIUtil.GetBuddhaSurportItemCnf(_1.BuddhaId);
		if (_1.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			m_currencyCtrl.UpdatePlayerResource();
			return;
		}
		int num = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024pFD(_1.BuddhaId) : 0);
		m_consumeTxt.text = num.ToString();
		if (m_itemCnf != null && null != m_consumeImg)
		{
			m_consumeImg.sprite = AssetUtility.GetSprite(m_itemCnf.ItemIcon);
		}
	}

	private void onConsumeBtnClick()
	{
		if (EventOnOpenItemGetPathTask != null && m_itemCnf != null)
		{
			EventOnOpenItemGetPathTask(m_itemCnf.ItemType, m_itemCnf.ID);
		}
	}
}
