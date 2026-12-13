using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectReputationItemUIController : ScrollItemBaseUIController
{
	public Action<ConfigDataSBSectReputationInfo> EventOnGetReward;

	public Action<ConfigDataSBSectReputationInfo, GameObject> EventOnUnlockTip;

	private List<BagItem> m_tempList = new List<BagItem>();

	private GameObjectPool<SBSectReputationItemRewardUIController> m_pool = new GameObjectPool<SBSectReputationItemRewardUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./LevelDummy/LevelItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_levelParent;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardParent;

	[AutoBind("./RewardGroup/Item", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_rewardPrefab;

	public ConfigDataSBSectReputationInfo Config { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(OnClick);
		m_pool.Setup(m_rewardPrefab.gameObject, m_rewardParent.gameObject);
	}

	public void UpdateView(ConfigDataSBSectReputationInfo _1)
	{
		Config = _1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || Config == null)
		{
			return;
		}
		int num = projectUPlayerContext.GamePlayer._0024UDe();
		bool flag = _1.Level <= num;
		bool flag2 = SBSectHomeUIUtil.CanGetReputationLevelReward(_1);
		m_stateCtrl.SetToUIStateExtra(flag ? "Already" : "Normal");
		m_selectCtrl.SetToUIStateExtra(flag2 ? "Select" : "Normal");
		SBSectHomeUIUtil.UpdateReputationIconInfo(m_levelParent, _1);
		m_tempList.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(_1.Reward, m_tempList);
		m_pool.Deactive();
		int num2 = ((flag2 | flag) ? m_tempList.Count : (m_tempList.Count + ((_1.UnlockFunction.Count > 0) ? 1 : 0)));
		for (int i = 0; i < num2; i++)
		{
			SBSectReputationItemRewardUIController sBSectReputationItemRewardUIController = m_pool.Allocate(out var _2);
			if (_2)
			{
				sBSectReputationItemRewardUIController.EventOnItemClick = OnRewardItemClick;
			}
			if (i < m_tempList.Count)
			{
				sBSectReputationItemRewardUIController.UpdateView(m_tempList.get_Item(i));
			}
			else
			{
				sBSectReputationItemRewardUIController.UpdateView();
			}
		}
	}

	private void OnClick()
	{
		if (SBSectHomeUIUtil.CanGetReputationLevelReward(Config) && EventOnGetReward != null)
		{
			EventOnGetReward(Config);
		}
	}

	private void OnRewardItemClick(SBSectReputationItemRewardUIController _1)
	{
		if (SBSectHomeUIUtil.CanGetReputationLevelReward(Config))
		{
			if (EventOnGetReward != null)
			{
				EventOnGetReward(Config);
			}
		}
		else if (_1.RewardItem != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(_1.RewardItem.m_type, _1.RewardItem.m_itemId, _1.gameObject);
		}
		else if (EventOnUnlockTip != null)
		{
			EventOnUnlockTip(Config, _1.gameObject);
		}
	}
}
