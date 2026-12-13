using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufExplainUITask(string _1) : UITask("BattleCTriditionalStyleBufExplainUITask")
{
	private BattleCTriditionalStyleBufExplainUIController m_mainCtrl;

	private List<int> m_bufIds = new List<int>();

	protected LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleCTriditionalStyleBufExplainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoPrefab_ABS/SanGuoHeChengListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleCTriditionalStyleBufExplainUILayer",
			m_attachPath = "./",
			m_ctrlName = "BattleCTriditionalStyleBufExplainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCTriditionalStyleBufExplainUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattleCTriditionalStyleBufExplainUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("BattleCTriditionalStyleBufExplainUITask");
		return UIManager.Instance.StartUITask(uIIntentCustom) as BattleCTriditionalStyleBufExplainUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		MainLayer.SetLayerPriority(100);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattleCTriditionalStyleBufExplainUIController;
		}
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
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
		m_bufIds.Clear();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			Debug.LogError("BattleCTriditionalStyleBufExplainUITask: UpdateDataCache: activityInfo is null or not in operation");
			return;
		}
		ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe());
		if (entryConfigByActivityId == null)
		{
			Debug.LogError("BattleCTriditionalStyleBufExplainUITask: UpdateDataCache: entryCnf is null for activityId=" + iLBOperationalActivityBase._0024pIe());
			return;
		}
		foreach (int levelId in entryConfigByActivityId.LevelIds)
		{
			ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(levelId);
			if (configDataCTriditionalStyleLevelInfo == null)
			{
				continue;
			}
			foreach (int bufGroup in configDataCTriditionalStyleLevelInfo.BufGroupList)
			{
				ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(bufGroup);
				if (configDataCTriditionalStyleBufGroupInfo == null)
				{
					continue;
				}
				foreach (int buf in configDataCTriditionalStyleBufGroupInfo.BufList)
				{
					ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(buf);
					if (configDataCTriditionalStyleBufInfo != null && configDataCTriditionalStyleBufInfo.Type == CTriditionalStyleBufType.CTriditionalStyleBufType_HighLevel && configDataCTriditionalStyleBufInfo.PreBufList != null && configDataCTriditionalStyleBufInfo.PreBufList.Count >= 2 && !m_bufIds.Contains(buf))
					{
						m_bufIds.Add(buf);
					}
				}
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl?.UpdatePanel(m_bufIds);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
