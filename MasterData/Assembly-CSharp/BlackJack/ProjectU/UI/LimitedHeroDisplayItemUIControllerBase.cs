using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LimitedHeroDisplayItemUIControllerBase : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void UpdateView(ConfigDataCharacterInfo _1, bool _1)
	{
		UIUtility.SetSmallHeadIconWithoutSkin(m_charImage, m_rarityImage, _1.ID);
		UIUtility.SetCircleRarityImgByCharId(_1.ID, _1.Rarity, m_rarityImage);
		m_mainUIStateController.SetToUIStateExtra((!_1) ? "Dark" : "Normal", true);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}
}
