using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaIntegralRankUIController : UIControllerBase
{
	private List<ArenaTopRankUserSummary> m_arenaRankInfos;

	private readonly List<ConfigDataArenaRankRewardInfo> m_arenaRankRawardInfos = new List<ConfigDataArenaRankRewardInfo>();

	private readonly List<ConfigDataArenaLevelInfo> m_arenaIntegralRewardInfos = new List<ConfigDataArenaLevelInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/PlayerInfo/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Detail/PlayerInfo/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_charImage;

	[AutoBind("./Detail/PlayerInfo/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_headFrameDummy;

	[AutoBind("./Detail/PlayerInfo/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Detail/PlayerInfo/RunkNumState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_runkNumState;

	[AutoBind("./Detail/PlayerInfo/RunkNumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_num;

	[AutoBind("./Detail/PlayerInfo/Integral/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_integralValue;

	[AutoBind("./Detail/ToggleLightGroup/IntegralRank", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_integralRankToggle;

	[AutoBind("./Detail/ToggleLightGroup/IntegralRankReward", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_integralRankRewardToggle;

	[AutoBind("./Detail/ToggleLightGroup/IntegralReward", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_integralRewardToggle;

	[AutoBind("./Detail/Panels/IntegralRank/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_integralRank;

	[AutoBind("./Detail/Panels/IntegralRank/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_integralRankPool;

	[AutoBind("./Detail/Panels/IntegralRankReward/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_integralRankReward;

	[AutoBind("./Detail/Panels/IntegralRankReward/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_integralRankRewardPool;

	[AutoBind("./Detail/Panels/IntegralReward/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_integralReward;

	[AutoBind("./Detail/Panels/IntegralReward/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_integralRewardPool;

	[AutoBind("./Detail/Panels/Prefabs/RankRewardItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rankRewardItem;

	[AutoBind("./Detail/Panels/Prefabs/RankItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rankItem;

	[AutoBind("./Detail/Panels/Prefabs/IntegralRewardItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_integralRewardItem;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public bool IsEnable => m_mainUIState.gameObject.activeSelf;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_rankItem);
		PrefabControllerCreater.CreateAllControllers(m_rankRewardItem);
		PrefabControllerCreater.CreateAllControllers(m_integralRewardItem);
		SetButtonClickListener("m_blackBGButton", OnCloseButtonClickCallBack);
		SetButtonClickListener("m_closeButton", OnCloseButtonClickCallBack);
		UpdateStaticItemInfo();
		m_mainUIState.SetActiveSafely(_1: false);
		SetToggleValueChangedListener("m_integralRankToggle", OnIntegralRankToggleClick);
		SetToggleValueChangedListener("m_integralRankRewardToggle", OnIntegralRankRewardToggleClick);
		SetToggleValueChangedListener("m_integralRewardToggle", OnIntegralRewardToggleClick);
	}

	public override void Clear()
	{
		base.Clear();
		m_integralRankPool.EventOnPoolObjectCreated -= OnRankItemPoolObjectCreated;
		m_integralRankRewardPool.EventOnPoolObjectCreated -= OnRankItemPoolObjectCreated;
		m_integralRewardPool.EventOnPoolObjectCreated -= OnRankItemPoolObjectCreated;
		if (m_arenaRankInfos != null)
		{
			m_arenaRankInfos.Clear();
		}
		m_arenaIntegralRewardInfos.Clear();
		m_arenaRankRawardInfos.Clear();
	}

	public void UpdateStaticItemInfo()
	{
		m_arenaIntegralRewardInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataArenaLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaLevelInfo())
		{
			if (item.Value.UpgradePoints != 0)
			{
				m_arenaIntegralRewardInfos.Add(item.Value);
			}
		}
		m_arenaIntegralRewardInfos.Sort((ConfigDataArenaLevelInfo configDataArenaLevelInfo, ConfigDataArenaLevelInfo configDataArenaLevelInfo2) =>
		{
			if (configDataArenaLevelInfo.UpgradePoints > configDataArenaLevelInfo2.UpgradePoints)
			{
				return -1;
			}
			return (configDataArenaLevelInfo.UpgradePoints < configDataArenaLevelInfo2.UpgradePoints) ? 1 : 0;
		});
		m_integralReward.totalCount = m_arenaIntegralRewardInfos.Count;
		m_integralReward.RefillCells();
		m_arenaRankRawardInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataArenaRankRewardInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataArenaRankRewardInfo())
		{
			m_arenaRankRawardInfos.Add(item2.Value);
		}
		m_integralRankPool.EventOnPoolObjectCreated += OnRankItemPoolObjectCreated;
		m_integralRankPool.CreatePools();
		m_integralRankRewardPool.EventOnPoolObjectCreated += OnRankItemPoolObjectCreated;
		m_integralRankRewardPool.CreatePools();
		m_integralRewardPool.EventOnPoolObjectCreated += OnRankItemPoolObjectCreated;
		m_integralRewardPool.CreatePools();
		m_integralRankReward.totalCount = m_arenaRankRawardInfos.Count;
		m_integralRankReward.RefillCells();
	}

	public void UpdateRankItemList(ArenaPlayerInfo _1, List<ArenaTopRankUserSummary> _1)
	{
		m_mainUIState.SetToUIStateExtra("Show");
		m_levelText.text = PlayerContext.GamePlayer._0024VdD().ToString();
		m_integralValue.text = _1.Points.ToString();
		m_num.text = _1.MineRank.ToString();
		m_runkNumState.SetToUIStateExtra(ArenaHelper._0024fDb(_1.MineRank), true);
		UIUtility.SetSelfPlayerHeadIcon(PlayerContext.GamePlayer._0024XdD(), m_charImage, m_rarityImage, m_headFrameDummy);
		m_arenaRankInfos = _1;
		m_integralRank.totalCount = m_arenaRankInfos.Count;
		m_integralRank.RefillCells();
	}

	private void OnCloseButtonClickCallBack(UIControllerBase _1)
	{
		m_mainUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_mainUIState.SetActiveSafely(_1: false);
		});
	}

	private void OnRankItemPoolObjectCreated(string _1, GameObject _1)
	{
		switch (_1)
		{
		case "RankItem":
		{
			ArenaRankItemUIController component3 = _1.gameObject.GetComponent<ArenaRankItemUIController>();
			component3.Init();
			component3.RegisterItemNeedFillEvent(OnRankItemNeedFill);
			break;
		}
		case "RankRewardItem":
		{
			ArenaRankRewardItemUIController component2 = _1.gameObject.GetComponent<ArenaRankRewardItemUIController>();
			component2.Init();
			component2.RegisterItemNeedFillEvent(OnRankRewardItemNeedFill);
			break;
		}
		case "IntegralRewardItem":
		{
			ArenaIntegralItemUIController component = _1.gameObject.GetComponent<ArenaIntegralItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnIntegralRewardItemNeedFill);
			break;
		}
		}
	}

	private void OnRankItemNeedFill(UIControllerBase _1)
	{
		ArenaRankItemUIController arenaRankItemUIController = _1 as ArenaRankItemUIController;
		if (!(arenaRankItemUIController == null))
		{
			int itemIndex = arenaRankItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_arenaRankInfos.Count)
			{
				arenaRankItemUIController.UpdateView(m_arenaRankInfos.get_Item(itemIndex), itemIndex + 1);
			}
			else
			{
				Debug.LogError("[arena] rank index out of range exception");
			}
		}
	}

	private void OnRankRewardItemNeedFill(UIControllerBase _1)
	{
		ArenaRankRewardItemUIController arenaRankRewardItemUIController = _1 as ArenaRankRewardItemUIController;
		if (!(arenaRankRewardItemUIController == null))
		{
			int itemIndex = arenaRankRewardItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_arenaRankRawardInfos.Count)
			{
				arenaRankRewardItemUIController.UpdateView(m_arenaRankRawardInfos.get_Item(itemIndex), itemIndex + 1);
			}
			else
			{
				Debug.LogError("[arena] arenaRankRawardindex out of range exception");
			}
		}
	}

	private void OnIntegralRewardItemNeedFill(UIControllerBase _1)
	{
		ArenaIntegralItemUIController arenaIntegralItemUIController = _1 as ArenaIntegralItemUIController;
		if (!(arenaIntegralItemUIController == null))
		{
			int itemIndex = arenaIntegralItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_arenaIntegralRewardInfos.Count)
			{
				arenaIntegralItemUIController.UpdateView(m_arenaIntegralRewardInfos.get_Item(itemIndex), itemIndex + 1);
			}
			else
			{
				Debug.LogError("[arena] arenaIntegralReward index out of range exception");
			}
		}
	}

	private void OnIntegralRankToggleClick(UIControllerBase _1, bool _1)
	{
		m_integralRank.RefillCells();
	}

	private void OnIntegralRankRewardToggleClick(UIControllerBase _1, bool _1)
	{
		m_integralRankReward.RefillCells();
	}

	private void OnIntegralRewardToggleClick(UIControllerBase _1, bool _1)
	{
		m_integralReward.RefillCells();
	}
}
