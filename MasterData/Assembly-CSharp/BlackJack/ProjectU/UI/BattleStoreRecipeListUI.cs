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

	public void RefreshUI(List<int> _1, bool _1, Action<int> _1)
	{
		m_recipeItemPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			int index = i;
			int num = _1.get_Item(i);
			BattleStoreRecipeItemUI battleStoreRecipeItemUI = m_recipeItemPool.Allocate(out var _2);
			if (_2)
			{
				battleStoreRecipeItemUI.m_btn.OnClick.AddListener(() =>
				{
					if (_1 != null)
					{
						_1(index);
					}
				});
			}
			battleStoreRecipeItemUI.RefreshUI(num, i);
		}
		if (_1)
		{
			m_scrollRect.ScrollToTop();
		}
	}
}
