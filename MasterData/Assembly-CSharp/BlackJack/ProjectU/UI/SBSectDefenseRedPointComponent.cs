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

	public void SetRewardItemInfo(BagItem p1)
	{
		if (!(m_rewardItemDummy == null) && !(m_iconCtrl != null))
		{
			m_iconCtrl = CommonItemIconUIController.CreateItemIcon(m_rewardItemDummy.transform, p1);
			m_iconCtrl.Init();
			m_iconCtrl.RegisterItemClickEvent(OnRewardItemClick);
		}
	}

	private void OnRewardItemClick(UIControllerBase p1)
	{
		if (m_iconCtrl == null)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024Gfe(out var _))
		{
			m_iconCtrl.OnDefaultItemIconClickEvent(m_iconCtrl);
			return;
		}
		SBSectDefenseRewardNetTask sBSectDefenseRewardNetTask = new SBSectDefenseRewardNetTask();
		sBSectDefenseRewardNetTask.EventOnStop += (Task task) =>
		{
			if (task is SBSectDefenseRewardNetTask { Result: 0 } sBSectDefenseRewardNetTask2)
			{
				ShowRewardUITask.StartUITask(sBSectDefenseRewardNetTask2.RewardBagItems, p2: false, () =>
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
		if (!GameStaticVar.gamePlayer._0024UbD() && !GameStaticVar.gamePlayer._0024Gfe(out var _))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectDeployReward);
		}
	}

	protected override void RefreshUI()
	{
		int p = Singleton<RedPointSystem>.Instance._0024xPb(msTreeNodeName);
		UpdateRedPointState(p);
	}

	protected override void OnNotifyChangeNum(RedPointNode p1)
	{
		UpdateRedPointState(p1.PointNum);
	}

	private void UpdateRedPointState(int p1)
	{
		int p2;
		if (m_redPointState == null)
		{
			Debug.LogWarning("m_redPointState == nul");
		}
		else if (GameStaticVar.gamePlayer._0024Gfe(out p2))
		{
			m_redPointState.SetActiveSafely(p2: true);
			m_redPointState.SetToUIStateExtra("CanGet");
		}
		else if (p1 <= 0)
		{
			m_redPointState.SetActiveSafely(p2: false);
		}
		else
		{
			bool flag = GameStaticVar.gamePlayer._0024UbD();
			m_redPointState.SetActiveSafely(p2: true);
			m_redPointState.SetToUIStateExtra(flag ? "StillEmpty" : "Common");
		}
	}
}
