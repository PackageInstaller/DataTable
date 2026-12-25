using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationSortUITask(string p1) : UITask("BotGameFormationSortUITask")
{
	private const string ParamKey_Formation = "Formation";

	private const string ParamKey_HiddenCharIds = "HiddenCharIds";

	private const string ParamKey_EntryId = "EntryId";

	private Dictionary<int, int> m_formation;

	private HashSet<int> m_hiddenCharIds;

	private int m_entryId;

	private BotGameFormationSortUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameFormationSortUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuPlayerSelectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameFormationSortUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameFormationSortUIController"),
			m_ctrlName = "BotGameFormationSortUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, int p2, Dictionary<int, int> p3, HashSet<int> p4)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "BotGameFormationSortUITask");
		uIIntentReturnable.SetParam("Formation", new Dictionary<int, int>(p3));
		uIIntentReturnable.SetParam("HiddenCharIds", new HashSet<int>(p4));
		uIIntentReturnable.SetParam("EntryId", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BotGameFormationSortUIController;
		m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
		m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		m_mainCtrl.EventOnSwap += OnSwap;
		m_mainCtrl.EventOnToggleHidden += OnToggleHidden;
		m_mainCtrl.SetButtonClickListener("m_toggleAllButton", OnToggleAll);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.EventOnSwap -= OnSwap;
			m_mainCtrl.EventOnToggleHidden -= OnToggleHidden;
			m_mainCtrl.SetButtonClickListener("m_toggleAllButton", null);
		}
		m_formation = null;
		base.OnStop();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
			m_formation = uIIntentCustom.GetClassParam<Dictionary<int, int>>("Formation");
			m_hiddenCharIds = uIIntentCustom.GetClassParam<HashSet<int>>("HiddenCharIds");
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_mainCtrl.InitPanel(m_formation.Count);
			RefreshPanel();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.BotGame_SorFormation, m_formation, m_hiddenCharIds);
		OnBackButtonClick(null);
	}

	private void OnSwap(int p1, int p2)
	{
		if (p1 != p2)
		{
			int value = m_formation.get_Item(p1);
			m_formation.set_Item(p1, m_formation.get_Item(p2));
			m_formation.set_Item(p2, value);
			RefreshPanel();
		}
	}

	private void OnToggleHidden(int p1)
	{
		if (CanHide())
		{
			if (!m_hiddenCharIds.Remove(p1))
			{
				m_hiddenCharIds.Add(p1);
			}
			RefreshPanel();
		}
	}

	private void OnToggleAll(UIControllerBase p1)
	{
		if (!CanHide())
		{
			return;
		}
		if (AreAllHeroesHidden())
		{
			m_hiddenCharIds.ExceptWith(m_formation.Values);
		}
		else
		{
			foreach (int value in m_formation.Values)
			{
				if (value != 0)
				{
					m_hiddenCharIds.Add(value);
				}
			}
		}
		RefreshPanel();
	}

	private bool AreAllHeroesHidden()
	{
		return m_formation.Values.All((int p1) => p1 == 0 || m_hiddenCharIds.Contains(p1));
	}

	private void RefreshPanel()
	{
		m_mainCtrl.UpdatePanel(m_formation, m_hiddenCharIds, CanHide(), AreAllHeroesHidden());
	}

	private bool CanHide()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer?._0024WlD();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.EntryId == m_entryId)
		{
			return botGameGSEntryInfo._0024zFb(GameStaticVar.gamePlayer._0024PUd()) == BotGameSeasonStage.MatchStage;
		}
		return false;
	}
}
