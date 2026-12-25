using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ShareCardTenHeroItem : UIControllerBase
{
	private ShareCardTenHeroShowItem m_ssrCtrl;

	private ShareCardTenHeroShowItem m_nossrCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./SSR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ssrRoot;

	[AutoBind("./Other", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nossrRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ssrCtrl = GameObjectUtility.AddControllerToGameObject<ShareCardTenHeroShowItem>(m_ssrRoot);
		m_nossrCtrl = GameObjectUtility.AddControllerToGameObject<ShareCardTenHeroShowItem>(m_nossrRoot);
	}

	public void Show(ConfigDataCharacterInfo p1)
	{
		if (p1.Rarity == Rarity.Rarity_SSR)
		{
			m_state.SetToUIStateExtra("SSR");
			m_ssrCtrl.Show(p1);
		}
		else
		{
			m_state.SetToUIStateExtra("Other");
			m_nossrCtrl.Show(p1);
		}
	}
}
