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

	public void FillInfo(int p1, int p2, bool p3 = false)
	{
		m_itemId = p1;
		UIUtility.SetItemIcon(m_itemIcon, p1);
		m_itemCount.SetTextSafely(1);
		m_countInBag.SetTextSafely(p2);
		m_timeLimitTag.SetActiveSafely(SpecificMaterialUtility.IsTimeLimitItem(p1, out var _, out var p5));
		if (!string.IsNullOrEmpty(p5))
		{
			m_timeLimitTag.SetToUIStateExtra(p5);
		}
		m_specificTag.SetActiveSafely(p3);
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
