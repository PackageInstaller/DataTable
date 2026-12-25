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
			m_rewardItemCtrl = CommonItemIconUIController.CreateItemIcon(m_composeSuccessItemDummy, null, p3: true, p4: true);
		}
	}

	public void SetItemInfo(BagItem p1 = null, ConfigDataWeaponGradeInfo p2 = null)
	{
		m_rewardItemCtrl.SetActiveSafely(p2: false);
		m_weaponImage.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			m_rewardItemCtrl.SetItemInfo(p1);
			m_composeSuccessItemText.SetTextSafely(UIUtility.GetItemName(p1.m_itemId, p1.m_type));
			m_rewardItemCtrl.SetActiveSafely(p2: true);
		}
		else if (p2 != null)
		{
			if (!string.IsNullOrEmpty(p2.Image))
			{
				m_weaponImage.SetSpriteSafely(AssetUtility.GetSprite(p2.Image));
				m_weaponImage.SetActiveSafely(p2: true);
			}
			m_composeSuccessItemText.SetTextSafely(p2.Name);
		}
	}
}
