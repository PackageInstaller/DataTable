using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseRedPointComponent : RedPointComponent
{
	public CommonUIStateController m_redPointState;

	public ButtonEx m_explainBtn;

	public GameObject m_rewardItemDummy;

	private CommonItemIconUIController m_iconCtrl;

	protected new void Awake()
	{
		base.Awake();
		if (m_explainBtn != null)
		{
			m_explainBtn.AddClickListener(OnExplainBtnClick);
		}
	}

	public void SetRewardItemInfo(BagItem _1)
	{
		if (!(m_rewardItemDummy == null) && !(m_iconCtrl != null))
		{
			m_iconCtrl = CommonItemIconUIController.CreateItemIcon(m_rewardItemDummy.transform, _1);
			m_iconCtrl.Init();
			m_iconCtrl.RegisterItemClickEvent(OnRewardItemClick);
		}
	}

	private void OnRewardItemClick(UIControllerBase _1)
	{
		if (m_iconCtrl == null)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024aYD(out var _))
		{
			m_iconCtrl.OnDefaultItemIconClickEvent(m_iconCtrl);
			return;
		}
		SBSectDefenseRewardNetTask sBSectDefenseRewardNetTask = new SBSectDefenseRewardNetTask();
		sBSectDefenseRewardNetTask.EventOnStop += (Task task) =>
		{
			if (task is SBSectDefenseRewardNetTask { Result: 0 } sBSectDefenseRewardNetTask2)
			{
				ShowRewardUITask.StartUITask(sBSectDefenseRewardNetTask2.RewardBagItems, _1: false, () =>
				{
					SBSectAttackDefenseUtility.UpdateCityDefenseRedPoint();
					RefreshUI();
				});
			}
		};
		sBSectDefenseRewardNetTask.Start();
	}

	private void OnExplainBtnClick()
	{
		if (!GameStaticVar.gamePlayer._0024IVd() && !GameStaticVar.gamePlayer._0024aYD(out var _))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectDeployReward);
		}
	}

	protected override void RefreshUI()
	{
		int num = Singleton<RedPointSystem>.Instance._0024mpb(msTreeNodeName);
		UpdateRedPointState(num);
	}

	protected override void OnNotifyChangeNum(RedPointNode _1)
	{
		UpdateRedPointState(_1.PointNum);
	}

	private void UpdateRedPointState(int _1)
	{
		int _2;
		if (m_redPointState == null)
		{
			Debug.LogWarning("m_redPointState == nul");
		}
		else if (GameStaticVar.gamePlayer._0024aYD(out _2))
		{
			m_redPointState.SetActiveSafely(_1: true);
			m_redPointState.SetToUIStateExtra("CanGet");
		}
		else if (_1 <= 0)
		{
			m_redPointState.SetActiveSafely(_1: false);
		}
		else
		{
			bool flag = GameStaticVar.gamePlayer._0024IVd();
			m_redPointState.SetActiveSafely(_1: true);
			m_redPointState.SetToUIStateExtra(flag ? "StillEmpty" : "Common");
		}
	}
}
