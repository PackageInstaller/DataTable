using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageDungeonEntrustWeeklyBossSingle")]
public class PageDungeonEntrustWeeklyBossSingle : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string IMG_BG = "img_bg";

	protected const string ACTIVE_LEFT = "active_left";

	protected LImageBinderWrap<string> m_imgBg;

	protected GameObjectBinderWrapBool m_activeLeft;

	protected const string MODULE_TROOP = "module_troop";

	protected const string MODULE_DETAIL = "module_detail";

	private int _dungeonGroupId;

	private int _curDifficultyId;

	private int _dungeonId;

	private Action _onClickStart;

	private Dictionary<int, List<int>> m_weeklyDatas = new Dictionary<int, List<int>>();

	private PageDungeonEntrustWeeklyBossSingleParam m_param;

	private DungeonEntrustSetTroopShow setTroop;

	private ModuleWeeklyBossCountLimit m_moduleCountLimit;

	private ModuleDungeonMaterialEntrustInfo m_moduleDetail;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_activeLeft = new GameObjectBinderWrapBool("active_left", bind);
	}

	public override void Created()
	{
		setTroop = AddModule<DungeonEntrustSetTroopShow, GameObject>(this, bind.GetComponent<UIBinding>("module_troop").gameObject);
		setTroop.EditMode(_OnStartFight, null, null, -1, 0uL);
		DungeonEntrustSetTroopShow dungeonEntrustSetTroopShow = setTroop;
		dungeonEntrustSetTroopShow.OnEditorPageStateChanged = (Action<bool>)Delegate.Combine(dungeonEntrustSetTroopShow.OnEditorPageStateChanged, new Action<bool>(_OnTroopStateUpdate));
		m_moduleDetail = AddModule<ModuleDungeonMaterialEntrustInfo, GameObject>(this, bind.GetComponent<UIBinding>("module_detail").gameObject);
		m_param = (PageDungeonEntrustWeeklyBossSingleParam)options;
		if (m_param != null)
		{
			_dungeonGroupId = m_param.dungeonGroupId;
			_curDifficultyId = m_param.curDifficultyId;
			_onClickStart = m_param.onClickStart;
		}
	}

	public override void OnPreOpen()
	{
		_RefreshPage();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			m_param = (PageDungeonEntrustWeeklyBossSingleParam)options;
			if (m_param != null)
			{
				_dungeonGroupId = m_param.dungeonGroupId;
				_curDifficultyId = m_param.curDifficultyId;
				_RefreshPage();
			}
		}
	}

	public override void OnShow()
	{
	}

	public override void OnHide()
	{
	}

	public override void OnClose()
	{
		DungeonEntrustSetTroopShow dungeonEntrustSetTroopShow = setTroop;
		dungeonEntrustSetTroopShow.OnEditorPageStateChanged = (Action<bool>)Delegate.Remove(dungeonEntrustSetTroopShow.OnEditorPageStateChanged, new Action<bool>(_OnTroopStateUpdate));
		base.OnClose();
	}

	public override void OnTopChange()
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null && status == EUIStatus.Showed && string.Equals(topPage.name, "PageDungeonEntrustSetTroop", StringComparison.OrdinalIgnoreCase))
		{
			UIInputActionBinding component = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
			if (component != null)
			{
				component.inputEnabled = true;
			}
		}
		base.OnTopChange();
	}

	public bool Check(UIOptions options)
	{
		if (options is PageWeeklyBossEntrustParam)
		{
			if (UIManager.GetTopPage(EUIGroup.Stack).name != "pageMainCity")
			{
				return false;
			}
			if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
			{
				return false;
			}
		}
		return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
	}

	private void _RefreshPage()
	{
		m_weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
		_OnSelectDifficultyTab();
	}

	private void _OnSelectDifficultyTab()
	{
		TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_weeklyDatas.get_Item(_dungeonGroupId).get_Item(_curDifficultyId));
		m_moduleDetail?.SetData(data, _OnDifficultyClicked, single: true);
		_dungeonId = data.dungeonId;
	}

	private void _RefreshModuleCount(bool isShow)
	{
		if (isShow && m_moduleCountLimit == null)
		{
			m_moduleCountLimit = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleWeeklyBossCountLimit>(ModuleCommonTopBar.ModuleInsertPosition.First);
		}
		else if (!isShow && m_moduleCountLimit != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleWeeklyBossCountLimit>(m_moduleCountLimit.gameObject);
			m_moduleCountLimit = null;
		}
	}

	private void _OnDifficultyClicked(int difficultyId)
	{
		_curDifficultyId = difficultyId;
		_dungeonId = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_weeklyDatas.get_Item(_dungeonGroupId).get_Item(_curDifficultyId)).dungeonId;
		_RefreshSelectRedDot();
		AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyDifficultyId(_dungeonGroupId, _curDifficultyId);
	}

	private void _RefreshSelectRedDot()
	{
		if (m_weeklyDatas.ContainsKey(_dungeonGroupId) && _curDifficultyId >= 0 && _curDifficultyId < m_weeklyDatas.get_Item(_dungeonGroupId).Count)
		{
			int tabId = m_weeklyDatas.get_Item(_dungeonGroupId).get_Item(_curDifficultyId);
			string weeklyRedDotName = AzurWorld.DungeonEntrustManager.GetWeeklyRedDotName(tabId);
			if (!AzurWorld.RedDotMgr.HaveNew(weeklyRedDotName))
			{
				AzurWorld.RedDotMgr.MarkNew(weeklyRedDotName);
				AzurWorld.RedDotMgr.RefreshRedDot(weeklyRedDotName);
			}
		}
	}

	private void _OnStartFight()
	{
		AzurWorld.DungeonEntrustManager._OnStartPreCheck(m_weeklyDatas.get_Item(_dungeonGroupId).get_Item(_curDifficultyId), () =>
		{
			AzurWorld.DungeonEntrustManager.store?.SetCurChallenge(EDungeonEntrustChallengeType.SingleWeeklyBoss, m_weeklyDatas.get_Item(_dungeonGroupId).get_Item(_curDifficultyId));
			_onClickStart?.Invoke();
			StoreManager.GetStore<MultiTeamStore>().ReqEnterLevel(_dungeonId);
		}, () =>
		{
			setTroop.ResetHasStartClicked();
		});
	}

	private void _OnTroopStateUpdate(bool isOpen)
	{
		m_activeLeft.Value = !isOpen;
	}

	public void OnEsc()
	{
		setTroop.RequestClosePage(name);
	}
}
