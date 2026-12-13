using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BagBoxInfoItemCtrl : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_dummy.transform, true, false);
	}

	public void UpdateInfo(ItemInfo _1)
	{
		m_itemCtrl.SetItemInfo(_1, _1.Count > 0);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		m_nameText.text = configDataItemInfo.ItemName;
	}
}
