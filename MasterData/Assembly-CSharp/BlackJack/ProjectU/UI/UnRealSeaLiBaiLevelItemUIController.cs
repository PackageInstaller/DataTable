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

public class UnRealSeaLiBaiLevelItemUIController : UIControllerBase
{
	public Action<UnRealSeaLiBaiLevelItemUIController> OnLevelItemClick;

	private int m_dropId;

	private List<CommonUIStateController> m_rewardItemStateCtrls = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./SlectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./PosState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_posStateCtrl;

	[AutoBind("./LevelDetails", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelDetail;

	[AutoBind("./LevelDetails/RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward1;

	[AutoBind("./LevelDetails/RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward2;

	[AutoBind("./LevelDetails/RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward3;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LevelTitle/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	public ConfigDataUnrealSeaInfo SeaInfoCnf { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnItemClick);
		m_rewardItemStateCtrls.Add(m_levelReward1);
		m_rewardItemStateCtrls.Add(m_levelReward2);
		m_rewardItemStateCtrls.Add(m_levelReward3);
	}

	public void UpdateLevel(int _1, ConfigDataUnrealSeaInfo _1)
	{
		SeaInfoCnf = _1;
		m_title.text = _1.Name;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		bool flag = GameStaticVar.gamePlayer._0024xTD(_1.ID);
		bool flag2 = GameStaticVar.gamePlayer._0024yTD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _);
		bool flag3 = transform.GetSiblingIndex() % 2 == 0;
		CommonUIStateController mainStateController = m_mainStateController;
		string text;
		if (flag)
		{
			text = "Complete";
		}
		else
		{
			text = (flag2 ? "Normal" : "Lock");
		}
		mainStateController.SetToUIStateExtra(text);
		m_posStateCtrl.SetToUIStateExtra(flag3 ? "Up" : "Down", false, false);
		m_selectStateCtrl.SetToUIStateExtra("Normal", true);
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ((_1.BattleSectionId > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId) : null);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ((configDataUnrealSeaBattleSectionInfo != null && configDataUnrealSeaBattleSectionInfo.StartLevel > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel) : null);
		if (configDataUnrealSeaLevelInfo == null || configDataUnrealSeaLevelInfo.FirstRewardDropId <= 0)
		{
			return;
		}
		int firstRewardDropId = configDataUnrealSeaLevelInfo.FirstRewardDropId;
		if (m_dropId == firstRewardDropId)
		{
			return;
		}
		m_dropId = firstRewardDropId;
		CommonLogicUtil.ConvertDropIdToBagItemBase(firstRewardDropId, out var _3);
		int num = Mathf.Min(m_rewardItemStateCtrls.Count, _3.Count);
		for (int i = 0; i < num; i++)
		{
			BagItem bagItem = _3.get_Item(i);
			CommonUIStateController commonUIStateController = m_rewardItemStateCtrls.get_Item(i);
			CommonItemIconUIController componentInChildren = commonUIStateController.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				componentInChildren = CommonItemIconUIController.CreateItemIcon(commonUIStateController.transform, bagItem, true, true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
			commonUIStateController.SetToUIStateExtra(flag ? "Got" : "Normal");
		}
	}

	public void SetSelected(bool _1)
	{
		bool flag = _1 || transform.GetSiblingIndex() % 2 == 0;
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal", false, false);
		m_posStateCtrl.SetToUIStateExtra(flag ? "Up" : "Down", false, false);
		m_levelDetail.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: true, delegate
		{
			m_levelDetail.SetActiveSafely(_1);
		});
	}

	private void OnItemClick()
	{
		OnLevelItemClick?.Invoke(this);
	}
}
