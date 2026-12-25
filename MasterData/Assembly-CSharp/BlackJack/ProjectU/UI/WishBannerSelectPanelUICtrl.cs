using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishBannerSelectPanelUICtrl : UIControllerBase
{
	public SelectCardUITask BelongTask;

	public Action<List<int>> OnConfirmAction;

	private WishBannerSelectUICtrl m_selectUICtrl;

	public void CreatePanel(int p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null || !configDataCardPoolInfo.IsCustom)
		{
			return;
		}
		string text = ((configDataCardPoolInfo.WishSelectPanelPrefab != string.Empty) ? configDataCardPoolInfo.WishSelectPanelPrefab : "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/BannerPrefab/Wish_BannerPrefab.prefab");
		string text2 = text.Split('/').Last().Replace(".prefab", string.Empty);
		bool flag = false;
		if (base.gameObject.GetChildren() != null)
		{
			foreach (GameObject child in base.gameObject.GetChildren())
			{
				child.SetActiveSafely(p2: false);
				if (child.name == text2)
				{
					m_selectUICtrl = GameObjectUtility.AddControllerToGameObject<WishBannerSelectUICtrl>(child);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(text), transform);
			gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
			m_selectUICtrl = GameObjectUtility.AddControllerToGameObject<WishBannerSelectUICtrl>(gameObject);
		}
		m_selectUICtrl.SetActiveSafely(p2: false);
		m_selectUICtrl.OnConfirmAction = null;
		m_selectUICtrl.OnConfirmAction = OnConfirmButtonClick;
	}

	public void Show(bool p1)
	{
		BelongTask.ShowWishSel(p1);
	}

	public void Show(ConfigDataCardPoolInfo p1, List<int> p2)
	{
		Show(p1: true);
		m_selectUICtrl.Show(p1, p2);
	}

	private void OnConfirmButtonClick(List<int> p1)
	{
		if (OnConfirmAction != null)
		{
			OnConfirmAction(p1);
		}
	}
}
