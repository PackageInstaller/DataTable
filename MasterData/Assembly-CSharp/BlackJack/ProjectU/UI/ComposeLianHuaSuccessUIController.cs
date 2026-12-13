using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeLianHuaSuccessUIController : UIControllerBase
{
	private CommonItemIconUIController m_rewardItemCtrl;

	private List<BagItem> m_bagRecipeInfoCache = new List<BagItem>();

	private Action m_weaponSueecssEndAction;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeSuccessStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_composeSuccessItemText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_composeSuccessItemDummy;

	[AutoBind("./WeaponIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_composeSuccessCloseButton;

	public void ShowComposeSuccess(List<BagItem> _1)
	{
		if (_1.Count <= 0)
		{
			return;
		}
		BagItem bagItem = _1.get_Item(0);
		m_composeSuccessStateCtrl.SetToUIStateExtra("Show");
		m_weaponImage.SetActiveSafely(_1: false);
		int num = 0;
		foreach (BagItem item in _1)
		{
			num += item.m_count;
		}
		bagItem.m_count = num;
		m_rewardItemCtrl.SetItemInfo(bagItem);
		m_rewardItemCtrl.RegisterDefaultItemClick();
		m_composeSuccessItemText.text = UIUtility.GetItemName(bagItem.m_itemId, bagItem.m_type);
	}

	public void ShowWeaponSuccess(StaticActor _1, Action _1 = null)
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024siC();
		m_weaponSueecssEndAction = _1;
		m_composeSuccessStateCtrl.SetToUIStateExtra("Show");
		m_rewardItemCtrl.SetActiveSafely(_1: false);
		m_weaponImage.SetActiveSafely(_1: true);
		m_composeSuccessItemText.text = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey);
		if (!string.IsNullOrEmpty(configDataWeaponGradeInfo.Image))
		{
			m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		}
	}

	private void OnComposeSuccessCloseCb()
	{
		m_composeSuccessStateCtrl.SetToUIStateExtra("Close");
		m_rewardItemCtrl.SetActiveSafely(_1: false);
		m_weaponImage.SetActiveSafely(_1: false);
		if (m_weaponSueecssEndAction != null)
		{
			m_weaponSueecssEndAction();
		}
		m_weaponSueecssEndAction = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_composeSuccessCloseButton.onClick.AddListener(OnComposeSuccessCloseCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		gameObject.transform.SetParent(m_composeSuccessItemDummy.transform, worldPositionStays: false);
		m_rewardItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_weaponImage.SetActiveSafely(_1: false);
	}
}
