using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectBattleReportUITask(string p1) : UITask(typeof(SBSectBattleReportUITask).Name)
{
	private SBSectBattleReportUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectBattleReportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SVBBttleReportPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectBattleReportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectBattleReportUIController"),
			m_ctrlName = "SBSectBattleReportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(SBSectBattleReportUITask).Name);
		UIManager.Instance.StartUITaskWithPrepare(p2, null);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (!projectUPlayerContext.GamePlayer._0024ZbD())
			{
				if (p2 != null)
				{
					p2(obj: true);
				}
				return;
			}
			SBSectGetAllChallengeReportNetWork sBSectGetAllChallengeReportNetWork = new SBSectGetAllChallengeReportNetWork();
			sBSectGetAllChallengeReportNetWork.EventOnStop += (Task task) =>
			{
				SBSectGetAllChallengeReportNetWork sBSectGetAllChallengeReportNetWork2 = task as SBSectGetAllChallengeReportNetWork;
				if (sBSectGetAllChallengeReportNetWork2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(sBSectGetAllChallengeReportNetWork2.Result);
				}
				if (p2 != null)
				{
					p2(sBSectGetAllChallengeReportNetWork2.Result == 0);
				}
			};
			sBSectGetAllChallengeReportNetWork.Start();
		}
		else if (p2 != null)
		{
			p2(obj: false);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectBattleReportUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.ActionOnRevengeClick = OnRevengeBtnClick;
			m_mainCtrl.ActionOnShareClick = OnShareReport;
			m_mainCtrl.ActionOnReplayClick = OnReplayReport;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		SBSectHomeUIUtil.UpdateBattleReportLocalData();
		SBSectHomeUIUtil.UpdateBattleReportRedMark();
		m_mainCtrl.UpdatePanelInfo(flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnRevengeBtnClick(ulong p1)
	{
		SBSectAttackDefenseUtility.StartSBSectAttackRevenge(p1, CurrentIntent, (int num) =>
		{
			if (num != 0)
			{
				TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			}
			else
			{
				Pause();
			}
		});
	}

	private void OnShareReport(ulong p1, ulong p2, int p3)
	{
		if (p2 == 0 || p1 == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
			return;
		}
		SBSecthareBattleRecordNetWork sBSecthareBattleRecordNetWork = new SBSecthareBattleRecordNetWork(p1, p2, p3);
		sBSecthareBattleRecordNetWork.EventOnStop += (Task task) =>
		{
			SBSecthareBattleRecordNetWork sBSecthareBattleRecordNetWork2 = task as SBSecthareBattleRecordNetWork;
			if (sBSecthareBattleRecordNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSecthareBattleRecordNetWork2.Result);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_6);
			}
		};
		sBSecthareBattleRecordNetWork.Start();
	}

	private void OnReplayReport(SBSectChallengeReportInfo p1, SBSectChallengeReportCityInfo p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p2 != null && p1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			string p3 = projectUPlayerContext.GamePlayer._0024qkD();
			if (p2.BattleReportId == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
				return;
			}
			PeakArenaUtils.PlayBackReport(new BattleReportSharedCommonInfo
			{
				InstanceId = p2.BattleReportId,
				AttackerInfo = p1.AttackPlayer,
				DefenderInfo = p1.DefencePlayer,
				WinnerUserId = p1._0024Bmb(p2.BattleReportId, p3),
				BattleType = BattleType.BattleType_SelfBuildSect
			}, PeakArenaBattleReportPlaybackSource.None);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
