using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeLianHuaMultiSuccessItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_rewardItemCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_composeSuccessItemText;

	[AutoBind("./ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_composeSuccessItemDummy;

	[AutoBind("./ItemGroup/WeaponIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemCtrl = m_composeSuccessItemDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (m_rewardItemCtrl == null)
		{
			m_rewardItemCtrl = CommonItemIconUIController.CreateItemIcon(m_composeSuccessItemDummy, null, true, true);
		}
	}

	public void SetItemInfo(BagItem _1 = null, ConfigDataWeaponGradeInfo _1 = null)
	{
		m_rewardItemCtrl.SetActiveSafely(_1: false);
		m_weaponImage.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			m_rewardItemCtrl.SetItemInfo(_1);
			m_composeSuccessItemText.SetTextSafely(UIUtility.GetItemName(_1.m_itemId, _1.m_type));
			m_rewardItemCtrl.SetActiveSafely(_1: true);
		}
		else if (_1 != null)
		{
			if (!string.IsNullOrEmpty(_1.Image))
			{
				m_weaponImage.SetSpriteSafely(AssetUtility.GetSprite(_1.Image));
				m_weaponImage.SetActiveSafely(_1: true);
			}
			m_composeSuccessItemText.SetTextSafely(_1.Name);
		}
	}
}
