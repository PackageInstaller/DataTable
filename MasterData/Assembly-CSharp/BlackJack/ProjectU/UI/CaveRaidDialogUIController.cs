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

	public void UpdateView(CaveRaidEventNodeInfo _1, MountainEventInfo _1)
	{
		m_canClick = true;
		ConfigDataMountainDialogEventInfo configDataMountainDialogEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainDialogEventInfo(_1.EventId);
		if (string.IsNullOrEmpty(ConfigDataUtils._0024MGb(configDataMountainDialogEventInfo.TextStrKey)))
		{
			m_boxStateCtrl.SetActiveSafely(_1: false);
		}
		else
		{
			m_boxStateCtrl.SetActiveSafely(_1: true);
			m_boxStateCtrl.SetToUIStateExtra("Show");
			m_text.text = ConfigDataUtils._0024MGb(configDataMountainDialogEventInfo.TextStrKey);
		}
		m_itemStateCtrl.SetToUIStateExtra("Show");
		m_itemPool.ReleaseAll();
		List<ItemInfo> dialogRewardList = GetDialogRewardList(_1, _1);
		for (int i = 0; i < configDataMountainDialogEventInfo.Dialogs.Count; i++)
		{
			if (CheckItemShow(configDataMountainDialogEventInfo.Dialogs.get_Item(i)))
			{
				m_itemPool.FetchComponent<CaveRaidDialogSelectionUIController>().UpdateView(i, configDataMountainDialogEventInfo.Dialogs.get_Item(i), dialogRewardList.GetValueSafely(_1.DialogRewardIndexes.get_Item(i)));
			}
		}
		this.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action _1)
	{
		m_canClick = false;
		m_boxStateCtrl.SetToUIStateExtra("Close", false, false);
		m_itemStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CaveRaidDialogSelectionUIController caveRaidDialogSelectionUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidDialogSelectionUIController>(_1.obj);
		caveRaidDialogSelectionUIController.actionOnClicked = OnSelectionClicked;
		_1.AddComponent(caveRaidDialogSelectionUIController);
	}

	private void OnSelectionClicked(int _1)
	{
		if (m_canClick && actionOnSelectionClicked != null)
		{
			actionOnSelectionClicked(_1);
		}
	}

	private void OnReturnBtnCliceked()
	{
		if (m_canClick && actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private bool CheckItemShow(MountainDialogInfo _1)
	{
		if (_1.MountainItemId > 0)
		{
			return (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024jhD<BagItem>(ItemType.ItemType_MountainArtifact, _1.MountainItemId) != null;
		}
		return true;
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Show => "Show", 
			EState.Close => "Close", 
			_ => string.Empty, 
		};
	}

	private List<ItemInfo> GetDialogRewardList(CaveRaidEventNodeInfo _1, MountainEventInfo _1)
	{
		return _1.EventType switch
		{
			MountainEventNodeType.MountainEventNodeType_Normal => (List<ItemInfo>)_1.config.NormalDialogRewards, 
			MountainEventNodeType.MountainEventNodeType_Better => _1.config.BetterDialogRewards, 
			MountainEventNodeType.MountainEventNodeType_Best => _1.config.BestDialogRewards, 
			_ => null, 
		};
	}
}
