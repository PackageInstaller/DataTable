using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleStoreRecipeListUI : UIControllerBase
{
	public GameObjectPool<BattleStoreRecipeItemUI> m_recipeItemPool = new GameObjectPool<BattleStoreRecipeItemUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Viewport/Content/ShopItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_shopItem;

	[AutoBind("./Viewport/Content/ShopItem (1)", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_shopItem2;

	[AutoBind("./Viewport/Content/ShopItem (2)", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_shopItem3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recipeItemPool.Setup(m_shopItem, m_content);
	}

	public void RefreshUI(List<int> p1, bool p2, Action<int> p3)
	{
		m_recipeItemPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			int index = i;
			int p4 = p1.get_Item(i);
			BattleStoreRecipeItemUI battleStoreRecipeItemUI = m_recipeItemPool.Allocate(out var p5);
			if (p5)
			{
				battleStoreRecipeItemUI.m_btn.OnClick.AddListener(() =>
				{
					if (p3 != null)
					{
						p3(index);
					}
				});
			}
			battleStoreRecipeItemUI.RefreshUI(p4, i);
		}
		if (p2)
		{
			m_scrollRect.ScrollToTop();
		}
	}
}
