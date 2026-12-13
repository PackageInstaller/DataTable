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

	public void CreatePanel(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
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
				child.SetActiveSafely(_1: false);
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
		m_selectUICtrl.SetActiveSafely(_1: false);
		m_selectUICtrl.OnConfirmAction = null;
		m_selectUICtrl.OnConfirmAction = OnConfirmButtonClick;
	}

	public void Show(bool _1)
	{
		BelongTask.ShowWishSel(_1);
	}

	public void Show(ConfigDataCardPoolInfo _1, List<int> _1)
	{
		Show(_1: true);
		m_selectUICtrl.Show(_1, _1);
	}

	private void OnConfirmButtonClick(List<int> _1)
	{
		if (OnConfirmAction != null)
		{
			OnConfirmAction(_1);
		}
	}
}
