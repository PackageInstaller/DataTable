using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleBattleDetailHeroUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_propertyDummy;

	[AutoBind("./LingqiGroup/LingQi", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_lingQi;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(CharSimpleInfo p1, int p2)
	{
		if (p1 == null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Empty", p2: true);
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Normal", p2: true);
		m_levelText.SetTextSafely(p1.CharLevel);
		UIUtility.SetSmallHeadIconWithCharSimpleInfo(m_charImage, m_rarityImage, p1);
		ActorSignCareerCtrl.SetInfo(p1.CharId, m_propertyDummy);
		m_lingQi.SetActiveSafely(p1.CharId == p2);
	}
}
