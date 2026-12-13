using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectBattleReportUITask(string _1) : UITask(typeof(SBSectBattleReportUITask).Name)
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

	public static void StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectBattleReportUITask).Name);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (!projectUPlayerContext.GamePlayer._0024NVd())
			{
				if (_1 != null)
				{
					_1(obj: true);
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
				if (_1 != null)
				{
					_1(sBSectGetAllChallengeReportNetWork2.Result == 0);
				}
			};
			sBSectGetAllChallengeReportNetWork.Start();
		}
		else if (_1 != null)
		{
			_1(obj: false);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnRevengeBtnClick(ulong _1)
	{
		SBSectAttackDefenseUtility.StartSBSectAttackRevenge(_1, CurrentIntent, (int num) =>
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

	private void OnShareReport(ulong _1, ulong _1, int _1)
	{
		if (_1 == 0 || _1 == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
			return;
		}
		SBSecthareBattleRecordNetWork sBSecthareBattleRecordNetWork = new SBSecthareBattleRecordNetWork(_1, _1, _1);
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

	private void OnReplayReport(SBSectChallengeReportInfo _1, SBSectChallengeReportCityInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && _1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			string text = projectUPlayerContext.GamePlayer._0024PeD();
			if (_1.BattleReportId == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
				return;
			}
			PeakArenaUtils.PlayBackReport(new BattleReportSharedCommonInfo
			{
				InstanceId = _1.BattleReportId,
				AttackerInfo = _1.AttackPlayer,
				DefenderInfo = _1.DefencePlayer,
				WinnerUserId = _1._0024slb(_1.BattleReportId, text),
				BattleType = BattleType.BattleType_SelfBuildSect
			}, PeakArenaBattleReportPlaybackSource.None);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
