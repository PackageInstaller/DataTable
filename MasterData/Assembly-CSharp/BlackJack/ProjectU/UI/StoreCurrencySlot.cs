using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreCurrencySlot : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private CurrencyType m_curCurrencytp;

	private int m_itemId;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnAdd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnAdd.onClick.AddListener(OnClickAdd);
	}

	public void ShowCurrency(CurrencyType _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		m_txtValue.text = playerContext.GamePlayer._0024BeD(_1).ToString();
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
		if (configDataItemInfo != null)
		{
			m_imgIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
		m_curCurrencytp = _1;
		if (m_curCurrencytp == CurrencyType.CurrencyType_Gold || m_curCurrencytp == CurrencyType.CurrencyType_Crystal)
		{
			m_btnAdd.SetActiveSafely(_1: true);
		}
		else
		{
			m_btnAdd.SetActiveSafely(_1: false);
		}
	}

	public void ShowItem(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
			{
				ShowCurrency((CurrencyType)_1);
				return;
			}
			int num = GameStaticVar.gamePlayer._0024MOd(_1, configDataItemInfo.ItemType);
			m_txtValue.text = num.ToString();
			m_imgIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_btnAdd.SetActiveSafely(_1: false);
			m_curCurrencytp = CurrencyType.CurrencyType_Unknow;
			m_itemId = _1;
		}
	}

	public void OnChange(CurrencyType _1, long _1)
	{
		if (_1 == m_curCurrencytp)
		{
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			m_txtValue.text = playerContext.GamePlayer._0024BeD(m_curCurrencytp).ToString();
		}
	}

	public void OnClickAdd()
	{
		if (m_curCurrencytp == CurrencyType.CurrencyType_Gold)
		{
			StoreUITask.StartUITask(StoreId.StoreId_Crystal);
		}
		else if (m_curCurrencytp == CurrencyType.CurrencyType_Crystal)
		{
			StoreUITask.StartUITask(StoreId.StoreId_Recharge);
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreUITask).Name, _1: false);
		UIIntent uIIntent = ((uITaskBase != null && uITaskBase.State == Task.TaskState.Running) ? uITaskBase.CurrentIntent : null);
		uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CommonActivityStoreUITask).Name, _1: false);
		uIIntent = ((uITaskBase != null && uITaskBase.State == Task.TaskState.Running) ? uITaskBase.CurrentIntent : uIIntent);
		if (m_curCurrencytp != CurrencyType.CurrencyType_Unknow)
		{
			ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Currency, (int)m_curCurrencytp, uIIntent);
		}
		else
		{
			ItemGetApproachUITask.StartFromCurrency(ConfigDataLoader.Instance.GetConfigDataItemInfo(m_itemId).ItemType, m_itemId, uIIntent);
		}
	}
}
