using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LiuYanBanUIController : UIControllerBase
{
	protected ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected List<DanmuInfo> m_danmus = new List<DanmuInfo>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Root/Image", AutoBindAttribute.InitState.NotInit, true)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Root/InfoScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_scrollViewPanel;

	[AutoBind("./Root/InfoScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_easyPool;

	[AutoBind("./Root/InfoScrollViewPanel/MessagePrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_messagePrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_blackBGButton", OnQuitButtonClickCallBack);
		SetButtonClickListener("m_closeButton", OnQuitButtonClickCallBack);
		m_mainUIState.SetToUIStateExtra("Close", p2: true);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_messagePrefab);
		GameObjectUtility.AddControllerToGameObject<DanmakuItemUIController>(m_messagePrefab);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
	}

	public void UpdateViewWithUserDanmu(LevelDanmaku p1)
	{
		m_playerContext.GamePlayer._0024Twd();
		m_danmus.Clear();
		foreach (TurnDanmaku turnDanmaku in p1.TurnDanmakus)
		{
			foreach (DanmakuEntry entry in turnDanmaku.Entries)
			{
				m_danmus.Add(new DanmuInfo
				{
					m_turn = turnDanmaku.Turn,
					m_danmakuEntry = entry
				});
			}
		}
		m_mainUIState.SetToUIStateExtra("Show");
		m_scrollViewPanel.totalCount = m_danmus.Count;
		m_scrollViewPanel.RefillCells();
	}

	public void UpdateViewWithSystemDanmu()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		ConfigDataStrategyInfo configDataStrategyInfo = ConfigDataLoader.Instance.GetConfigDataStrategyInfo(configDataBattleSceneInfo.Strategy);
		if (configDataStrategyInfo == null)
		{
			return;
		}
		m_danmus.Clear();
		int num = 1;
		foreach (int danmu in configDataStrategyInfo.DanmuList)
		{
			if (danmu == 0)
			{
				num++;
				continue;
			}
			ConfigDataDanmuInfo configDataDanmuInfo = ConfigDataLoader.Instance.GetConfigDataDanmuInfo(danmu);
			if (configDataDanmuInfo != null)
			{
				m_danmus.Add(new DanmuInfo
				{
					m_turn = num,
					m_danmakuEntry = new DanmakuEntry
					{
						Content = ConfigDataUtils._0024Shb(configDataDanmuInfo.DescStrKey)
					}
				});
			}
		}
		m_mainUIState.SetToUIStateExtra("Show");
		m_scrollViewPanel.totalCount = m_danmus.Count;
		m_scrollViewPanel.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		DanmakuItemUIController component = p2.gameObject.GetComponent<DanmakuItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnMissionItemNeedFill);
	}

	private void OnMissionItemNeedFill(UIControllerBase p1)
	{
		DanmakuItemUIController danmakuItemUIController = p1 as DanmakuItemUIController;
		if (!(danmakuItemUIController == null))
		{
			int itemIndex = danmakuItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_danmus.Count)
			{
				danmakuItemUIController.UpdateDanmakuItemInfo(itemIndex, m_danmus.get_Item(itemIndex).m_danmakuEntry.Content, m_danmus.get_Item(itemIndex).m_turn);
				danmakuItemUIController.PlayTextTweenPos();
			}
		}
	}

	private void OnQuitButtonClickCallBack(UIControllerBase p1)
	{
		m_mainUIState.SetToUIStateExtra("Close");
	}
}
