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
			GameStaticVar.gamePlayer._0024lod(PlayerContext_OnEnergyChange);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024Lod(PlayerContext_OnEnergyChange);
		}
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
		m_currencyCtrl.UpdatePlayerResource();
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		m_dingchangShiStateCtrl.SetActiveSafely(_1: false);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public UIProcess GetDingchangShiUIProcess(bool _1, bool _1, bool _1 = false)
	{
		string text = (_1 ? "Show" : "Show1");
		string text2 = (_1 ? "Close" : "Close1");
		if (!_1 && !m_dingchangShiStateCtrl.CheckCurrentUIState(text))
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_dingchangShiStateCtrl, _1 ? text : text2, _1));
	}

	public void UpdatePanel(bool _1, int _1, List<ConfigDataUnrealSeaInfo> _1)
	{
		m_settingId = _1;
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = _1.get_Item(i);
			UnRealSeaLiBaiLevelItemUIController unRealSeaLiBaiLevelItemUIController = m_levelItemPool.Refresh(i, out var _2);
			if (_2)
			{
				unRealSeaLiBaiLevelItemUIController.OnLevelItemClick = OnLevelItemClick;
			}
			unRealSeaLiBaiLevelItemUIController.UpdateLevel(_1, configDataUnrealSeaInfo);
		}
		m_levelItemPool.DeactiveFrom(_1.Count);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		m_shopRedPoint.SetActiveSafely(UnRealSeaLiBaiUITask.HaveStoreRedPoint(configDataUnrealSeaSetting.ActivityID));
		m_currencyCtrl.UpdatePlayerResource();
	}

	public void UpdateSelectLevel(ConfigDataUnrealSeaInfo _1, bool _1 = true)
	{
		List<UnRealSeaLiBaiLevelItemUIController> list = m_levelItemPool.GetList();
		int num = 0;
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			UnRealSeaLiBaiLevelItemUIController unRealSeaLiBaiLevelItemUIController = list.get_Item(num2);
			if (unRealSeaLiBaiLevelItemUIController.SeaInfoCnf == _1)
			{
				num = num2;
				SelectLevelItem(unRealSeaLiBaiLevelItemUIController);
				break;
			}
		}
		if (_1)
		{
			m_levelScroll.ResetScrollNormalizedPosition(num, _1: false);
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		bool flag = GameStaticVar.gamePlayer._0024PzD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _) && !GameStaticVar.gamePlayer._0024OzD(_1.ID);
		m_energeGroup.SetActiveSafely(flag);
		if (flag)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ((configDataUnrealSeaBattleSectionInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel));
			m_energeTxt.SetTextSafely((configDataUnrealSeaLevelInfo != null) ? configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString() : "0");
		}
	}

	public void UpdateDingChangShi(ConfigDataUnrealSeaInfo _1)
	{
		string[] array = _1.Scenario.Split('|');
		m_dingChangShiTxtList.get_Item(0).SetActiveSafely(_1: true);
		m_dingChangShiTxtList.get_Item(0).SetTextSafely(_1.Name);
		for (int i = 1; i < m_dingChangShiTxtList.Count; i++)
		{
			bool flag = i - 1 < array.Length;
			string text = (flag ? array[i - 1] : string.Empty);
			if (null != m_dingChangShiTxtList.get_Item(i))
			{
				m_dingChangShiTxtList.get_Item(i).transform.parent.SetActiveSafely(flag);
			}
			m_dingChangShiTxtList.get_Item(i).SetTextSafely(text);
		}
	}

	private void OnLevelItemClick(UnRealSeaLiBaiLevelItemUIController _1)
	{
		if (OnLevelClick != null)
		{
			OnLevelClick(_1.SeaInfoCnf);
		}
	}

	private void SelectLevelItem(UnRealSeaLiBaiLevelItemUIController _1)
	{
		if (!(m_selectedLevelItem == _1))
		{
			if (m_selectedLevelItem != _1 && null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(_1: false);
			}
			m_selectedLevelItem = _1;
			if (null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(_1: true);
			}
		}
	}
}
