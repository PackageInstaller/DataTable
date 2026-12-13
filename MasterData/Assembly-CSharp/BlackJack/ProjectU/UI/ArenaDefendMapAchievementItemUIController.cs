using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaDefendMapAchievementItemUIController : UIControllerBase
{
	private ConfigDataArenaDefendAchievementInfo m_defendAchievementInfo;

	private readonly List<CommonItemIconUIController> m_items = new List<CommonItemIconUIController>();

	[AutoBind("./BGImages", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bgUIState;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_title;

	[AutoBind("./Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	[AutoBind("./ItemContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemConent;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_expProgressBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_textNum;

	[AutoBind("./GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_getRewardButton;

	[AutoBind("./GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_getRewardUIState;

	[AutoBind("./Completed", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_completed;

	public event Action<int> EventOnGetDefendAchievementRewardClickCallBack;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_getRewardButton", OnGetRewardsButtonClick);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (CommonItemIconUIController item in m_items)
		{
			if (item != null)
			{
				item.Clear();
			}
		}
		m_items.Clear();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public void UpdateView(int _1, int _1, int _1, bool _1)
	{
		gameObject.SetActiveSafely(_1: true);
		m_bgUIState.SetToUIStateExtra((_1 % 2 == 0) ? "One" : "Two");
		m_defendAchievementInfo = ConfigDataLoader.Instance.GetConfigDataArenaDefendAchievementInfo(_1);
		m_title.text = m_defendAchievementInfo.Title;
		m_descText.text = m_defendAchievementInfo.Description;
		int defendSuccessTimes = m_defendAchievementInfo.DefendSuccessTimes;
		m_textNum.text = $"{((_1 > defendSuccessTimes) ? defendSuccessTimes : _1)}/{defendSuccessTimes}";
		m_expProgressBar.fillAmount = ((_1 > defendSuccessTimes) ? 1f : ((float)_1 * 1f / (float)defendSuccessTimes));
		if (_1)
		{
			m_getRewardButton.SetActiveSafely(_1: false);
			m_completed.SetActiveSafely(_1: true);
		}
		else
		{
			m_getRewardButton.interactable = _1 >= defendSuccessTimes;
			m_getRewardButton.SetActiveSafely(_1: true);
			m_completed.SetActiveSafely(_1: false);
			m_getRewardUIState.SetToUIStateExtra((_1 >= defendSuccessTimes) ? "Normal" : "Grey");
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_defendAchievementInfo.Reward, out var _2);
		if (_2 == null)
		{
			return;
		}
		int i;
		for (i = 0; i < _2.Count; i++)
		{
			if (i >= m_items.Count)
			{
				CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemConent));
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetActiveSafely(_1: false);
				m_items.Add(commonItemIconUIController);
			}
			m_items.get_Item(i).SetItemInfo(_2.get_Item(i), _2.get_Item(i).m_count != 0);
			m_items.get_Item(i).SetActiveSafely(_1: true);
		}
		while (i < m_items.Count)
		{
			m_items.get_Item(i++).SetActiveSafely(_1: false);
		}
	}

	private void OnGetRewardsButtonClick(UIControllerBase _1)
	{
		if (EventOnGetDefendAchievementRewardClickCallBack != null)
		{
			EventOnGetDefendAchievementRewardClickCallBack(m_defendAchievementInfo.ID);
		}
	}
}
