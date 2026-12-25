using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlopGameEnterLevelUIController : UIControllerBase
{
	private TearlessGateBattleGridInfo m_gridInfo;

	private ConfigDataTearlessGateEventInfo m_eventConf;

	public ConfigDataTearlessGateBattleEventInfo m_battleEventInfo;

	private List<CommonItemIconUIController> m_itemCtrl = new List<CommonItemIconUIController>();

	private GameObjectPool<FlopGameEnterLevelRwdUIController> m_artifactPool = new GameObjectPool<FlopGameEnterLevelRwdUIController>();

	private List<BagItem> m_selectItems = new List<BagItem>();

	public FlopGameEnterItemDescUIController m_descCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_detailPanel;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./RightPanelGroup/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./RightPanelGroup/Life/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_liftNumText;

	[AutoBind("./RightPanelGroup/Life/WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_expProgressBar;

	[AutoBind("./RightPanelGroup/Characteristic/TitleGroup/ScrollRect/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeText;

	[AutoBind("./RightPanelGroup/Reward/DummyGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./RightPanelGroup/Reward/DummyGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./RightPanelGroup/Reward/DummyGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy3;

	[AutoBind("./RightPanelGroup/Reward/DummyGroup/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy4;

	[AutoBind("./RightPanelGroup/Usetreasure/ScrollRect/ViewPort/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	[AutoBind("./RightPanelGroup/Usetreasure/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./RightPanelGroup/Usetreasure", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_usetreasure;

	[AutoBind("./RightPanelGroup/Usetreasure/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_attackButton;

	[AutoBind("./RightPanelGroup/Usetreasure/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_attackButtonCtrl;

	[AutoBind("./RightPanelGroup/Usetreasure/EnergyItem/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costNum;

	[AutoBind("./RightPanelGroup/RecomandScore/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recommandText;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(TearlessGateBattleGridInfo p1)
	{
		m_gridInfo = p1;
		m_eventConf = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(m_gridInfo.EventId);
		m_battleEventInfo = p1._0024Jnb();
		if (m_battleEventInfo == null)
		{
			Debug.LogError("in FlopGameEnterLevelUIController, get conf error !!! " + m_gridInfo.EventId);
			return;
		}
		m_descCtrl.SetActiveSafely(p2: false);
		ShowInternal();
		ShowDropRwd();
		ShowArtifact();
	}

	public List<int> GetSelectIds()
	{
		List<int> list = new List<int>();
		foreach (BagItem selectItem in m_selectItems)
		{
			list.Add(selectItem.m_itemId);
		}
		return list;
	}

	public void CleanCache()
	{
		m_selectItems.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddRewardCtrl(m_dummy1);
		AddRewardCtrl(m_dummy2);
		AddRewardCtrl(m_dummy3);
		AddRewardCtrl(m_dummy4);
		m_artifactPool.Setup(m_itemDummy, m_iconGroup);
		m_descCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameEnterItemDescUIController>(m_detailPanel.gameObject);
		m_descCtrl.OnItemSel = OnItemSel;
	}

	private void OnItemSel(BagItem p1, bool p2)
	{
		if (p2)
		{
			if (!m_selectItems.Contains(p1))
			{
				m_selectItems.Add(p1);
			}
		}
		else
		{
			m_selectItems.Remove(p1);
		}
		ShowArtifact();
	}

	private void AddRewardCtrl(GameObject p1)
	{
		CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(p1.transform, null);
		m_itemCtrl.Add(item);
	}

	private void ShowInternal()
	{
		m_titleText.text = ConfigDataUtils._0024Shb(m_battleEventInfo.NameStrKey);
		m_liftNumText.text = $"{m_gridInfo.Hp}/{m_gridInfo.MaxHp}";
		m_attributeText.text = ConfigDataUtils._0024Shb(m_battleEventInfo.DescStrKey);
		m_expProgressBar.fillAmount = (float)m_gridInfo.Hp / (float)m_gridInfo.MaxHp;
		m_costNum.text = FlopGameUtils.GetFatigueCost().ToString();
		m_attackButtonCtrl.SetToUIStateExtra("normal");
		TearlessGateMonster tearlessGateMonster = GameStaticVar.gamePlayer._0024lde(m_gridInfo.Pos);
		if (tearlessGateMonster != null && tearlessGateMonster._0024uNc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattle))
		{
			m_attackButtonCtrl.SetToUIStateExtra("Gray");
		}
		m_recommandText.text = m_battleEventInfo.Score.ToString();
	}

	private void ShowDropRwd()
	{
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrl, m_battleEventInfo.DropId, p3: true);
		foreach (CommonItemIconUIController item in m_itemCtrl)
		{
			item.RegisterDefaultItemClick();
		}
	}

	private void ShowArtifact()
	{
		IEnumerable<BagItem> enumerable = GameStaticVar.gamePlayer._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret);
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in enumerable)
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo != null && configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_BattleActive)
			{
				list.Add(item);
			}
		}
		list.Sort(BagUtilty.BagItemRareCompare);
		m_artifactPool.Deactive();
		foreach (BagItem item2 in list)
		{
			FlopGameEnterLevelRwdUIController flopGameEnterLevelRwdUIController = m_artifactPool.Allocate(out var p);
			if (p)
			{
				flopGameEnterLevelRwdUIController.EventOnClick = OnItemClick;
			}
			flopGameEnterLevelRwdUIController.transform.localScale = m_itemDummy.transform.localScale;
			flopGameEnterLevelRwdUIController.ShowView(item2);
			flopGameEnterLevelRwdUIController.ShowCheckFrame(m_selectItems.Contains(item2));
		}
		m_usetreasure.SetToUIStateExtra((list.Count == 0) ? "None" : "Normal");
	}

	private void OnItemClick(FlopGameEnterLevelRwdUIController p1)
	{
		bool p2 = m_selectItems.Contains(p1.m_item);
		m_descCtrl.ShowView(p1.m_item, p2);
	}
}
