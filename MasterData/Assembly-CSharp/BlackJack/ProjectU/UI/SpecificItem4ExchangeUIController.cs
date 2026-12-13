using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpecificItem4ExchangeUIController : UIControllerBase
{
	private int m_itemId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./ZhuanShu", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_specificTag;

	[AutoBind("./LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_timeLimitTag;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./AlreadyHaveGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countInBag;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void FillInfo(int _1, int _1, bool _1 = false)
	{
		m_itemId = _1;
		UIUtility.SetItemIcon(m_itemIcon, _1);
		m_itemCount.SetTextSafely(1);
		m_countInBag.SetTextSafely(_1);
		m_timeLimitTag.SetActiveSafely(SpecificMaterialUtility.IsTimeLimitItem(_1, out var _, out var _3));
		if (!string.IsNullOrEmpty(_3))
		{
			m_timeLimitTag.SetToUIStateExtra(_3);
		}
		m_specificTag.SetActiveSafely(_1);
	}

	private void OnItemClick()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_itemId);
		if (configDataItemInfo != null)
		{
			CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, gameObject);
		}
	}
}
