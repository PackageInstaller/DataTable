using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.UI;

public class GuildBattleStageSettleUITask(string _1) : UITask(_1)
{
	private bool m_isCustom;

	private bool m_isFinalRank;

	private GuildBattleStageSettleUIController m_mainCtrl;

	private int m_rankIndex;

	private GuildBattleStage m_stage;

	private int m_distance;

	private int m_defendDistance;

	private static string ParamKey_EventOnClose = "EventOnClose";

	private static string ParamKey_GuildBattleGrade = "GuildBattleGrade";

	private static string ParamKey_Distance = "Distance";

	private static string ParamKey_DefendDistance = "DefendDistance";

	private static string ParamKey_RankIndex = "RankIndex";

	private static string ParamKey_IsCustom = "IsCustom";

	private static string ParamKey_IsFinalRank = "IsFinalRank";

	private static readonly List<GuildBattleStage> m_AllowBattleStageList = new List<GuildBattleStage>
	{
		GuildBattleStage.Battle_1,
		GuildBattleStage.Battle_2,
		GuildBattleStage.Battle_3,
		GuildBattleStage.Battle_4
	};

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleStageSettleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleContestDefenseUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleStageSettleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleStageSettleUIController"),
			m_ctrlName = "GuildBattleStageSettleUIController"
		}
	};

	public static string TaskName = "GuildBattleStageSettleUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnClose;

	public static void ShowLastStageRank(UIIntent _1)
	{
		if (m_AllowBattleStageList.Contains(GuildBattleMainUIUtil.GetStage() - 1))
		{
			StartUITask(_1, 0, GuildBattleStage.Battle_1, 0, 0, null, _1: false);
		}
	}

	public static void StartUITask(UIIntent _1, int _1, GuildBattleStage _1, int _1, int _1, Action _1 = null, bool _1 = true, bool _1 = false)
	{
		if (!m_AllowBattleStageList.Contains(_1))
		{
			Debug.Log("GuildBattleStageSettleUITask.StartUITask not invalid stage");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_EventOnClose, _1);
		uIIntentReturnable.SetParam(ParamKey_RankIndex, _1);
		uIIntentReturnable.SetParam(ParamKey_GuildBattleGrade, _1);
		uIIntentReturnable.SetParam(ParamKey_Distance, _1);
		uIIntentReturnable.SetParam(ParamKey_DefendDistance, _1);
		uIIntentReturnable.SetParam(ParamKey_IsCustom, _1);
		uIIntentReturnable.SetParam(ParamKey_IsFinalRank, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is GuildBattleStageSettleUITask))
		{
			Debug.LogError("GuildBattleStageSettleUITask.StartUITask start fail");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_returnButton", null);
			m_mainCtrl.SetButtonClickListener("m_returnButton2", null);
			m_mainCtrl.SetButtonClickListener("m_showEndButton", null);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GuildBattleStageSettleUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_returnButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_returnButton2", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_showEndButton", OnShowEndButtonClick);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_isCustom)
		{
			return;
		}
		m_isFinalRank = false;
		IGuild guild = m_playerContext.GamePlayer._0024HSd();
		GuildBattleEntityScoreInfo guildBattleEntityScoreInfo = guild?.GetGuildBattleEntityDynamicInfo().ScoreInfo;
		int defendDistance = guildBattleEntityScoreInfo?.LastBattleStageDistanceAddByFormation ?? 0;
		int num = guildBattleEntityScoreInfo?.LastBattleStageRank ?? 0;
		if (num == 999)
		{
			m_isFinalRank = true;
			num = 1;
			using List<GuildBattleEntityGroupInfo.EntitySummary>.Enumerator enumerator = GuildBattleUtil.GetGuildBattleRankList(_1: true).GetEnumerator();
			while (enumerator.MoveNext() && enumerator.Current.GuildId != guild._0024aWc())
			{
				num++;
			}
		}
		ConfigDataGuildBattleBalanceInfo configDataGuildBattleBalanceInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleBalanceInfo(num);
		m_rankIndex = num;
		m_stage = GuildBattleMainUIUtil.GetStage() - 1;
		m_distance = configDataGuildBattleBalanceInfo?.BattleBalanceAddDistance ?? 0;
		m_defendDistance = defendDistance;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(_1: true);
			m_mainCtrl.UpdatePanel(m_rankIndex, m_stage, m_distance, m_defendDistance, m_isFinalRank);
			m_mainCtrl.SetMainState(_1: true, m_isFinalRank, () =>
			{
				m_mainCtrl.SetShowEndButtonShowOrHide(_1: false);
			});
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			EventOnClose = null;
			Action classParam = uIIntentCustom.GetClassParam<Action>(ParamKey_EventOnClose);
			if (classParam != null)
			{
				EventOnClose += classParam;
			}
			m_rankIndex = uIIntentCustom.GetStructParam<int>(ParamKey_RankIndex);
			m_stage = uIIntentCustom.GetStructParam<GuildBattleStage>(ParamKey_GuildBattleGrade);
			m_distance = uIIntentCustom.GetStructParam<int>(ParamKey_Distance);
			m_defendDistance = uIIntentCustom.GetStructParam<int>(ParamKey_DefendDistance);
			m_isCustom = uIIntentCustom.GetStructParam<bool>(ParamKey_IsCustom);
			m_isFinalRank = uIIntentCustom.GetStructParam<bool>(ParamKey_IsFinalRank);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleStageSettleUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: false, m_isFinalRank), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnShowEndButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleStageSettleUITask.OnShowEndButtonClick");
		m_mainCtrl.SetShowEndState(() =>
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(_1: false);
		}, m_isFinalRank);
	}
}
