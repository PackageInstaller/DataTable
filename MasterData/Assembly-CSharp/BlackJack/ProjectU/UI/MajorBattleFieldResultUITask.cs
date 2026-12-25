using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldResultUITask(string p1) : UITask(p1)
{
	private MajorBattleFieldResultUIController m_ctrl;

	private ConfigDataMajorBattleFieldEntryInfo m_entry;

	private MajorBattleFieldRunInfo m_run;

	private int m_commanderId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoSettleUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldResultUIController"),
			m_ctrlName = "MajorBattleFieldResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MajorBattleFieldResultUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "MajorBattleFieldResultUITask");
		uIIntentReturnable.SetParam("EntryId", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as MajorBattleFieldResultUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldResultUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_backgroundButton", OnContinue);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && m_run != null)
		{
			return;
		}
		int structParam = ((UIIntentCustom)m_currIntent).GetStructParam<int>("EntryId");
		m_entry = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(structParam);
		m_run = m_playerContext.GamePlayer._0024pDe(structParam);
		m_commanderId = 0;
		if (m_run != null)
		{
			m_commanderId = (from p1 in m_run.CommanderCharIds
				where m_run.Teams.ContainsKey(p1)
				orderby m_run.Teams.get_Item(p1).BattleWinCount descending
				select p1).FirstOrDefault();
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		if (m_commanderId != 0)
		{
			CollectSprite(m_assets, ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_commanderId).GetCharacterCircleHeadIconPath());
		}
		return m_assets;
	}

	protected override void UpdateView()
	{
		m_ctrl.Refresh(m_entry, m_run, m_commanderId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
		}
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			new MajorBattleFieldRunResetReqNetTask(m_entry.ID).Send(null);
		}
	}

	private void OnContinue(UIControllerBase p1)
	{
		if (m_playerContext.GamePlayer._0024pDe(m_entry.ID) == null)
		{
			ReturnToStage();
			return;
		}
		new MajorBattleFieldRunResetReqNetTask(m_entry.ID).Send((MajorBattleFieldRunResetReqNetTask majorBattleFieldRunResetReqNetTask) =>
		{
			if (majorBattleFieldRunResetReqNetTask.Result == 0 && State == TaskState.Running)
			{
				ReturnToStage();
			}
		});
	}

	private void ReturnToStage()
	{
		MajorBattleFieldStageUITask.StartUITask((!(((UIIntentReturnable)m_currIntent).PrevTaskIntent is UIIntentReturnable uIIntentReturnable)) ? null : uIIntentReturnable.PrevTaskIntent, m_entry.ID, (bool p1) =>
		{
			if (p1)
			{
				UIManager.Instance.FindUITaskWithName("MajorBattleFieldMapUITask", p2: false)?.Stop();
				PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					Stop();
				});
			}
		});
	}
}
