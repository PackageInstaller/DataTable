using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaLiBaiUIController : UIControllerBase
{
	public Action<ConfigDataUnrealSeaInfo> OnLevelClick;

	private GameObjectPool<UnRealSeaLiBaiLevelItemUIController> m_levelItemPool = new GameObjectPool<UnRealSeaLiBaiLevelItemUIController>();

	private UnRealSeaLiBaiLevelItemUIController m_selectedLevelItem;

	private List<Text> m_dingChangShiTxtList = new List<Text>();

	private int m_settingId;

	private PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currGameObj;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shopButton;

	[AutoBind("./Root/ShopButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_shopRedPoint;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_energeGroup;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energeTxt;

	[AutoBind("./Root/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Root/LevelListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_levelScroll;

	[AutoBind("./Root/LevelListPanel/Viewport/Content/LevelItem", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_levelTrans;

	[AutoBind("./DingChangShiPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dingchangShiStateCtrl;

	[AutoBind("./DingChangShiPanel/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_textGroup;

	[AutoBind("./DingChangShiPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dingChangShiCloseBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelItemPool.Setup(m_levelTrans.gameObject, m_levelScroll.content.gameObject);
		m_dingChangShiTxtList.Clear();
		for (int i = 0; i < m_textGroup.childCount; i++)
		{
			Transform child = m_textGroup.GetChild(i);
			m_dingChangShiTxtList.Add(child.Find("Text").GetComponent<Text>());
		}
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_currGameObj);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024npd(PlayerContext_OnEnergyChange);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024Npd(PlayerContext_OnEnergyChange);
		}
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
		m_currencyCtrl.UpdatePlayerResource();
	}

	public UIProcess GetShowUIProcess(bool p1)
	{
		m_dingchangShiStateCtrl.SetActiveSafely(p2: false);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", p3: false, p1));
	}

	public UIProcess GetCloseUIProcess(bool p1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", p1));
	}

	public UIProcess GetDingchangShiUIProcess(bool p1, bool p2, bool p3 = false)
	{
		string text = (p2 ? "Show" : "Show1");
		string text2 = (p2 ? "Close" : "Close1");
		if (!p1 && !m_dingchangShiStateCtrl.CheckCurrentUIState(text))
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_dingchangShiStateCtrl, p1 ? text : text2, p3));
	}

	public void UpdatePanel(bool p1, int p2, List<ConfigDataUnrealSeaInfo> p3)
	{
		m_settingId = p2;
		for (int i = 0; i < p3.Count; i++)
		{
			ConfigDataUnrealSeaInfo p4 = p3.get_Item(i);
			UnRealSeaLiBaiLevelItemUIController unRealSeaLiBaiLevelItemUIController = m_levelItemPool.Refresh(i, out var p5);
			if (p5)
			{
				unRealSeaLiBaiLevelItemUIController.OnLevelItemClick = OnLevelItemClick;
			}
			unRealSeaLiBaiLevelItemUIController.UpdateLevel(p2, p4);
		}
		m_levelItemPool.DeactiveFrom(p3.Count);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		m_shopRedPoint.SetActiveSafely(UnRealSeaLiBaiUITask.HaveStoreRedPoint(configDataUnrealSeaSetting.ActivityID));
		m_currencyCtrl.UpdatePlayerResource();
	}

	public void UpdateSelectLevel(ConfigDataUnrealSeaInfo p1, bool p2 = true)
	{
		List<UnRealSeaLiBaiLevelItemUIController> list = m_levelItemPool.GetList();
		int p3 = 0;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			UnRealSeaLiBaiLevelItemUIController unRealSeaLiBaiLevelItemUIController = list.get_Item(num);
			if (unRealSeaLiBaiLevelItemUIController.SeaInfoCnf == p1)
			{
				p3 = num;
				SelectLevelItem(unRealSeaLiBaiLevelItemUIController);
				break;
			}
		}
		if (p2)
		{
			m_levelScroll.ResetScrollNormalizedPosition(p3, p3: false);
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		bool flag = GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p1.ID, out var _) && !GameStaticVar.gamePlayer._0024Qae(p1.ID);
		m_energeGroup.SetActiveSafely(flag);
		if (flag)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ((configDataUnrealSeaBattleSectionInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel));
			m_energeTxt.SetTextSafely((configDataUnrealSeaLevelInfo != null) ? configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString() : "0");
		}
	}

	public void UpdateDingChangShi(ConfigDataUnrealSeaInfo p1)
	{
		string[] array = p1.Scenario.Split('|');
		m_dingChangShiTxtList.get_Item(0).SetActiveSafely(p2: true);
		m_dingChangShiTxtList.get_Item(0).SetTextSafely(p1.Name);
		for (int i = 1; i < m_dingChangShiTxtList.Count; i++)
		{
			bool flag = i - 1 < array.Length;
			string p2 = (flag ? array[i - 1] : string.Empty);
			if (null != m_dingChangShiTxtList.get_Item(i))
			{
				m_dingChangShiTxtList.get_Item(i).transform.parent.SetActiveSafely(flag);
			}
			m_dingChangShiTxtList.get_Item(i).SetTextSafely(p2);
		}
	}

	private void OnLevelItemClick(UnRealSeaLiBaiLevelItemUIController p1)
	{
		if (OnLevelClick != null)
		{
			OnLevelClick(p1.SeaInfoCnf);
		}
	}

	private void SelectLevelItem(UnRealSeaLiBaiLevelItemUIController p1)
	{
		if (!(m_selectedLevelItem == p1))
		{
			if (m_selectedLevelItem != p1 && null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(p1: false);
			}
			m_selectedLevelItem = p1;
			if (null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(p1: true);
			}
		}
	}
}
