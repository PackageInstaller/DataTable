using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class BotGamePopularityWinnersUITask(string p1) : UITask("BotGamePopularityWinnersUITask")
{
	private const string ParamKey_EntryId = "EntryId";

	private const string ParamKey_Pages = "Pages";

	private const string ParamKey_PreviewEntryId = "PreviewEntryId";

	private List<BotGamePopularityWinnerInfo> m_pages;

	private int m_previewEntryId;

	private int m_pageIndex;

	private BotGamePopularityWinnersUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGamePopularityWinnersUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuHeadUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGamePopularityWinnersUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGamePopularityWinnersUIController"),
			m_ctrlName = "BotGamePopularityWinnersUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("BotGamePopularityWinnersUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentCustom, null);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = (UIIntentCustom)p1;
		int structParam = customIntent.GetStructParam<int>("EntryId");
		ConfigDataBotGameEntryInfo entry = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(structParam);
		if (entry == null)
		{
			p2(obj: false);
			return;
		}
		BotGamePopularityWinnersNetTask request = new BotGamePopularityWinnersNetTask((int)entry.GameModeType);
		request.EventOnStop += (Task task) =>
		{
			if (request.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(request.Result);
				p2(obj: false);
			}
			else
			{
				List<BotGamePopularityWinnerInfo> p3 = BuildPages(entry, request.Winners, out var p4);
				customIntent.SetParam("Pages", p3);
				customIntent.SetParam("PreviewEntryId", p4);
				p2(obj: true);
			}
		};
		if (!request.Start() && request.State == TaskState.Init)
		{
			CommonUtility.ShowErrorCodeStringInfo(request.Result);
			p2(obj: false);
		}
	}

	private List<BotGamePopularityWinnerInfo> BuildPages(ConfigDataBotGameEntryInfo p1, List<BotGamePopularityWinnerInfo> p2, out int p3)
	{
		Dictionary<(DateTime, int), BotGamePopularityWinnerInfo> dictionary = new Dictionary<(DateTime, int), BotGamePopularityWinnerInfo>();
		DateTime p4 = GameStaticVar.gamePlayer._0024PUd();
		if (p2 != null)
		{
			foreach (BotGamePopularityWinnerInfo item in p2)
			{
				if (item != null)
				{
					ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(item.EntryId);
					if (configDataBotGameEntryInfo?.GameModeType == p1.GameModeType && TryGetPageStartTime(configDataBotGameEntryInfo, p4, out var p5))
					{
						dictionary.set_Item((p5, item.EntryId), item);
					}
				}
			}
		}
		p3 = 0;
		if (TryGetPageStartTime(p1, p4, out var p6) && !dictionary.ContainsKey((p6, p1.ID)))
		{
			p3 = p1.ID;
			dictionary.Add((p6, p1.ID), new BotGamePopularityWinnerInfo
			{
				EntryId = p1.ID
			});
		}
		List<(DateTime, int)> list = new List<(DateTime, int)>(dictionary.Keys);
		list.Sort();
		List<BotGamePopularityWinnerInfo> list2 = new List<BotGamePopularityWinnerInfo>(dictionary.Count);
		foreach (var item2 in list)
		{
			list2.Add(dictionary.get_Item(item2));
		}
		if (list2.Count % 2 != 0)
		{
			list2.Insert(0, null);
		}
		return list2;
	}

	private bool TryGetPageStartTime(ConfigDataBotGameEntryInfo p1, DateTime p2, out DateTime p3)
	{
		if (DateTime.TryParse(p1.StartTime, out p3) && p3 <= p2)
		{
			return BotGameUtility.GetPopularityRewardItem(p1) != null;
		}
		return false;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = (BotGamePopularityWinnersUIController)m_uiCtrlArray[0];
		m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
		m_mainCtrl.SetButtonClickListener("m_previousButton", OnPreviousClick);
		m_mainCtrl.SetButtonClickListener("m_nextButton", OnNextClick);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_previousButton", null);
			m_mainCtrl.SetButtonClickListener("m_nextButton", null);
		}
		base.OnStop();
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		m_pages = uIIntentCustom.GetClassParam<List<BotGamePopularityWinnerInfo>>("Pages");
		m_previewEntryId = uIIntentCustom.GetStructParam<int>("PreviewEntryId");
		m_pageIndex = Math.Max(0, m_pages.Count - 2);
		RefreshPages();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseProcess(p1: true));
		}
	}

	private void OnBackClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnPreviousClick(UIControllerBase p1)
	{
		TurnPages(-2);
	}

	private void OnNextClick(UIControllerBase p1)
	{
		TurnPages(2);
	}

	private void TurnPages(int p1)
	{
		int num = m_pageIndex + p1;
		if (num >= 0 && num < m_pages.Count)
		{
			m_pageIndex = num;
			RefreshPages();
			PlayUIProcess(m_mainCtrl.GetTurnProcess());
		}
	}

	private void RefreshPages()
	{
		if (m_pages.Count == 0)
		{
			m_mainCtrl.ShowPages(null, null, m_previewEntryId, p4: false, p5: false);
		}
		else
		{
			m_mainCtrl.ShowPages(m_pages.get_Item(m_pageIndex), m_pages.get_Item(m_pageIndex + 1), m_previewEntryId, m_pageIndex > 0, m_pageIndex + 2 < m_pages.Count);
		}
	}
}
