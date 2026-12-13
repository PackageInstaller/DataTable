using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ShareCardTenUICtrl : UIControllerBase
{
	private List<ShareCardTenHeroItem> m_HeroItems = new List<ShareCardTenHeroItem>(10);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./Detail/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < 10; i++)
		{
			GameObject gameObject = m_heroRoot.FindChild("ItemGroup" + (i + 1));
			if (gameObject != null)
			{
				ShareCardTenHeroItem item = GameObjectUtility.AddControllerToGameObject<ShareCardTenHeroItem>(gameObject);
				m_HeroItems.Add(item);
			}
		}
	}

	public void Show(List<ConfigDataCharacterInfo> _1, Action _1)
	{
		m_uiStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			_1();
		});
		_1.Sort((ConfigDataCharacterInfo configDataCharacterInfo2, ConfigDataCharacterInfo configDataCharacterInfo) => configDataCharacterInfo.Rarity - configDataCharacterInfo2.Rarity);
		for (int num = 0; num < _1.Count && num < m_HeroItems.Count; num++)
		{
			m_HeroItems.get_Item(num).Show(_1.get_Item(num));
		}
	}

	public void Hide()
	{
		m_uiStateCtrl.SetToUIStateExtra("Close", true);
	}
}
