using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidDialogUIController : UIControllerBase
{
	public enum EState
	{
		Show,
		Close
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Box", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_boxStateCtrl;

	[AutoBind("./OptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemStateCtrl;

	[AutoBind("./Box/Text", AutoBindAttribute.InitState.NotInit, false)]
	private ActiveText m_text;

	[AutoBind("./OptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	public Action<int> actionOnSelectionClicked;

	public Action actionOnReturnBtnClicked;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnReturnBtnCliceked);
		m_itemPool.Init(OnItemInit);
	}

	public void UpdateView(CaveRaidEventNodeInfo p1, MountainEventInfo p2)
	{
		m_canClick = true;
		ConfigDataMountainDialogEventInfo configDataMountainDialogEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainDialogEventInfo(p2.EventId);
		if (string.IsNullOrEmpty(ConfigDataUtils._0024Shb(configDataMountainDialogEventInfo.TextStrKey)))
		{
			m_boxStateCtrl.SetActiveSafely(p2: false);
		}
		else
		{
			m_boxStateCtrl.SetActiveSafely(p2: true);
			m_boxStateCtrl.SetToUIStateExtra("Show");
			m_text.text = ConfigDataUtils._0024Shb(configDataMountainDialogEventInfo.TextStrKey);
		}
		m_itemStateCtrl.SetToUIStateExtra("Show");
		m_itemPool.ReleaseAll();
		List<ItemInfo> dialogRewardList = GetDialogRewardList(p1, p2);
		for (int i = 0; i < configDataMountainDialogEventInfo.Dialogs.Count; i++)
		{
			if (CheckItemShow(configDataMountainDialogEventInfo.Dialogs.get_Item(i)))
			{
				m_itemPool.FetchComponent<CaveRaidDialogSelectionUIController>().UpdateView(i, configDataMountainDialogEventInfo.Dialogs.get_Item(i), dialogRewardList.GetValueSafely(p2.DialogRewardIndexes.get_Item(i)));
			}
		}
		this.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_canClick = false;
		m_boxStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
		m_itemStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		CaveRaidDialogSelectionUIController caveRaidDialogSelectionUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidDialogSelectionUIController>(p1.obj);
		caveRaidDialogSelectionUIController.actionOnClicked = OnSelectionClicked;
		p1.AddComponent(caveRaidDialogSelectionUIController);
	}

	private void OnSelectionClicked(int p1)
	{
		if (m_canClick && actionOnSelectionClicked != null)
		{
			actionOnSelectionClicked(p1);
		}
	}

	private void OnReturnBtnCliceked()
	{
		if (m_canClick && actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private bool CheckItemShow(MountainDialogInfo p1)
	{
		if (p1.MountainItemId > 0)
		{
			return (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024liD<BagItem>(ItemType.ItemType_MountainArtifact, p1.MountainItemId) != null;
		}
		return true;
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Show => "Show", 
			EState.Close => "Close", 
			_ => string.Empty, 
		};
	}

	private List<ItemInfo> GetDialogRewardList(CaveRaidEventNodeInfo p1, MountainEventInfo p2)
	{
		return p2.EventType switch
		{
			MountainEventNodeType.MountainEventNodeType_Normal => (List<ItemInfo>)p1.config.NormalDialogRewards, 
			MountainEventNodeType.MountainEventNodeType_Better => p1.config.BetterDialogRewards, 
			MountainEventNodeType.MountainEventNodeType_Best => p1.config.BestDialogRewards, 
			_ => null, 
		};
	}
}
