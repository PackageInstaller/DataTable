using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RewardItemSlot : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemIconRoot;

	[AutoBind("./ItemValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIconCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemIconRoot, true, false);
		m_itemIconCtrl.transform.localScale = Vector3.one;
	}

	public void FillItemInfo(CatBoxRewardItem _1)
	{
		m_itemIconCtrl.SetItemInfo(_1.RewardBagItem);
		m_itemIconCtrl.RegisterDefaultItemClick();
		m_mainStateCtrl.SetToUIStateExtra((_1.RemainAmount > 0) ? "normal" : "Gray");
		m_remainText.SetTextSafely(string.Format(StringTableId.StringTableId_CatBoxRemainAmount.GetString(), _1.RemainAmount));
	}
}
