using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameCommentUITask(string p1) : UITask("SimulationGameCommentUITask")
{
	private SimulationGameCommentUIController m_mainCtrl;

	private int m_entryId;

	private readonly List<SimulationGameCommentData> m_commentList = new List<SimulationGameCommentData>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGameCommentUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameMessageOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGameCommentUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameCommentUIController"),
			m_ctrlName = "SimulationGameCommentUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGameCommentUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, "SimulationGameCommentUITask");
		if (!(UIManager.Instance.StartUITask(p2, p2: true) is SimulationGameCommentUITask result))
		{
			Debug.LogError("start SimulationGameCommentUITask error! ");
			return null;
		}
		return result;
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
		m_entryId = SimulationGameUtility.GetSimulationGameEntryId(p1: true);
		if (m_entryId == 0)
		{
			m_commentList.Clear();
			return;
		}
		m_commentList.Clear();
		IEnumerable<KeyValuePair<int, bool>> enumerable = GameStaticVar.gamePlayer._0024AcD(m_entryId);
		if (enumerable == null)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> item in enumerable)
		{
			ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(item.Key);
			if (configDataSimulationGameCommentInfo != null)
			{
				m_commentList.Add(new SimulationGameCommentData(item.Key, item.Value, configDataSimulationGameCommentInfo));
			}
		}
		m_commentList.Sort((SimulationGameCommentData p1, SimulationGameCommentData p2) =>
		{
			int num = p1.IsLiked.CompareTo(p2.IsLiked);
			return (num != 0) ? num : p1.CommentId.CompareTo(p2.CommentId);
		});
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGameCommentUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackCb);
			SimulationGameCommentUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnLikeClick = (Action<int>)Delegate.Combine(mainCtrl.EventOnLikeClick, new Action<int>(OnLikeClick));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			SimulationGameCommentUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnLikeClick = (Action<int>)Delegate.Remove(mainCtrl.EventOnLikeClick, new Action<int>(OnLikeClick));
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
		}
		m_mainCtrl.UpdateView(m_commentList, flag);
	}

	private void OnBackCb(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnLikeClick(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024Mfe(m_entryId, p1, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		new SimulationGameLikeCommentNetTask(m_entryId, p1).Send((SimulationGameLikeCommentNetTask simulationGameLikeCommentNetTask) =>
		{
			if (simulationGameLikeCommentNetTask != null)
			{
				if (simulationGameLikeCommentNetTask.Result == 0)
				{
					int count = m_commentList.Count;
					int i;
					for (i = 0; i < count && m_commentList.get_Item(i).CommentId != p1; i++)
					{
					}
					SimulationGameCommentData value = m_commentList.get_Item(i);
					value.IsLiked = true;
					m_commentList.set_Item(i, value);
					m_commentList.Sort((SimulationGameCommentData simulationGameCommentData, SimulationGameCommentData simulationGameCommentData2) =>
					{
						int num = simulationGameCommentData.IsLiked.CompareTo(simulationGameCommentData2.IsLiked);
						return (num != 0) ? num : simulationGameCommentData.CommentId.CompareTo(simulationGameCommentData2.CommentId);
					});
					m_mainCtrl.UpdateView(m_commentList, p2: true);
					m_mainCtrl.LikeExpShow(value.Conf.RewardInCome);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(simulationGameLikeCommentNetTask.Result);
				}
			}
		});
	}
}
