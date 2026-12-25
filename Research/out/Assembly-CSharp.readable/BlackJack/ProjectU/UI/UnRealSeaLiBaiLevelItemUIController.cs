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

	public void UpdateLevel(int p1, ConfigDataUnrealSeaInfo p2)
	{
		SeaInfoCnf = p2;
		m_title.text = p2.Name;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		bool flag = GameStaticVar.gamePlayer._0024Qae(p2.ID);
		bool flag2 = GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p2.ID, out var _);
		bool flag3 = transform.GetSiblingIndex() % 2 == 0;
		CommonUIStateController mainStateController = m_mainStateController;
		string p4;
		if (flag)
		{
			p4 = "Complete";
		}
		else
		{
			p4 = (flag2 ? "Normal" : "Lock");
		}
		mainStateController.SetToUIStateExtra(p4);
		m_posStateCtrl.SetToUIStateExtra(flag3 ? "Up" : "Down", p2: false, p3: false);
		m_selectStateCtrl.SetToUIStateExtra("Normal", p2: true);
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ((p2.BattleSectionId > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p2.BattleSectionId) : null);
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
		CommonLogicUtil.ConvertDropIdToBagItemBase(firstRewardDropId, out var p5);
		int num = Mathf.Min(m_rewardItemStateCtrls.Count, p5.Count);
		for (int i = 0; i < num; i++)
		{
			BagItem bagItem = p5.get_Item(i);
			CommonUIStateController commonUIStateController = m_rewardItemStateCtrls.get_Item(i);
			CommonItemIconUIController componentInChildren = commonUIStateController.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				componentInChildren = CommonItemIconUIController.CreateItemIcon(commonUIStateController.transform, bagItem, p3: true, p4: true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
			commonUIStateController.SetToUIStateExtra(flag ? "Got" : "Normal");
		}
	}

	public void SetSelected(bool p1)
	{
		bool flag = p1 || transform.GetSiblingIndex() % 2 == 0;
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Normal", p2: false, p3: false);
		m_posStateCtrl.SetToUIStateExtra(flag ? "Up" : "Down", p2: false, p3: false);
		m_levelDetail.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, (bool flag2) =>
		{
			m_levelDetail.SetActiveSafely(p1);
		});
	}

	private void OnItemClick()
	{
		OnLevelItemClick?.Invoke(this);
	}
}
