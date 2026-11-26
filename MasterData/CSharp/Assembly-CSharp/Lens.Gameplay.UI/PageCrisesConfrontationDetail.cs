using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageCrisesConfrontationDetail")]
public class PageCrisesConfrontationDetail : Page, ICheckable, IEscSystem, IUISystem
{
	private PageCrisesConfrontationDetailUIOptions m_uiOptions;

	private const string MODULE_ENTRUST_INFO = "ModuleDungeonEntrustInfo";

	private const string MODULE_ENTRUST_SET_TROOP_SHOW = "ModuleDungeonEntrustSetTroopShow";

	private const string m_setTroopPageName = "PageDungeonEntrustSetTroop";

	private ModuleDungeonMaterialEntrustInfo m_moduleEntrustInfo;

	private DungeonEntrustSetTroopShow m_moduleDungeonEntrustSetTroopShow;

	private ModuleDoubleRewardTipItem m_moduleDoubleRewardTipItem;

	public override void Created()
	{
		m_moduleEntrustInfo = AddModule<ModuleDungeonMaterialEntrustInfo, GameObject>(this, bind.GetComponent<UIBinding>("ModuleDungeonEntrustInfo").gameObject);
		m_moduleDungeonEntrustSetTroopShow = AddModule<DungeonEntrustSetTroopShow, GameObject>(this, bind.GetComponent<UIBinding>("ModuleDungeonEntrustSetTroopShow").gameObject);
		DungeonEntrustSetTroopShow moduleDungeonEntrustSetTroopShow = m_moduleDungeonEntrustSetTroopShow;
		moduleDungeonEntrustSetTroopShow.OnOpenEditorPage = (Action<DungeonEntrustSetTroop.EEditType>)Delegate.Combine(moduleDungeonEntrustSetTroopShow.OnOpenEditorPage, new Action<DungeonEntrustSetTroop.EEditType>(OnEditorPageOpen));
		DungeonEntrustSetTroopShow moduleDungeonEntrustSetTroopShow2 = m_moduleDungeonEntrustSetTroopShow;
		moduleDungeonEntrustSetTroopShow2.OnEditorPageStateChanged = (Action<bool>)Delegate.Combine(moduleDungeonEntrustSetTroopShow2.OnEditorPageStateChanged, new Action<bool>(OnEditorPageOpen));
		UIManager.RegisterEvent(EUIStatus.Closed, _OnSetTroopPageClose);
	}

	public override void OnClose()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, _OnSetTroopPageClose);
		DungeonEntrustSetTroopShow moduleDungeonEntrustSetTroopShow = m_moduleDungeonEntrustSetTroopShow;
		moduleDungeonEntrustSetTroopShow.OnOpenEditorPage = (Action<DungeonEntrustSetTroop.EEditType>)Delegate.Remove(moduleDungeonEntrustSetTroopShow.OnOpenEditorPage, new Action<DungeonEntrustSetTroop.EEditType>(OnEditorPageOpen));
		DungeonEntrustSetTroopShow moduleDungeonEntrustSetTroopShow2 = m_moduleDungeonEntrustSetTroopShow;
		moduleDungeonEntrustSetTroopShow2.OnEditorPageStateChanged = (Action<bool>)Delegate.Remove(moduleDungeonEntrustSetTroopShow2.OnEditorPageStateChanged, new Action<bool>(OnEditorPageOpen));
		if (m_moduleDoubleRewardTipItem != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleDoubleRewardTipItem>(m_moduleDoubleRewardTipItem.gameObject);
		}
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_moduleDoubleRewardTipItem = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleDoubleRewardTipItem>(ModuleCommonTopBar.ModuleInsertPosition.First);
		_RefreshPanel();
	}

	private void _RefreshPanel()
	{
		if (options is PageCrisesConfrontationDetailUIOptions uiOptions)
		{
			m_uiOptions = uiOptions;
		}
		else
		{
			if (!(options is LuaUIOptions luaUIOptions))
			{
				return;
			}
			m_uiOptions = ClassManager.Get<PageCrisesConfrontationDetailUIOptions>();
			m_uiOptions.ConfigId = luaUIOptions.Get<int>("dungeonId");
		}
		TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_uiOptions.ConfigId);
		if (!(data == null))
		{
			m_moduleEntrustInfo?.SetData(data, null, single: true);
			m_moduleDungeonEntrustSetTroopShow?.EditMode(EnterDungeon, null, null, -1, 0uL);
			m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
		}
	}

	private void EnterDungeon()
	{
		if (m_uiOptions != null)
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_uiOptions.ConfigId);
			if (data != null)
			{
				PageCrisesConfrontationDetailUIOptions pageCrisesConfrontationDetailUIOptions = ClassManager.Get<PageCrisesConfrontationDetailUIOptions>();
				pageCrisesConfrontationDetailUIOptions.ConfigId = m_uiOptions.ConfigId;
				PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
				pageDungeonEntrustEntranceParam.OnReset();
				pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.CrisisCrusade;
				pageDungeonEntrustEntranceParam.jumpOptions = pageCrisesConfrontationDetailUIOptions;
				AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustEntrance", pageDungeonEntrustEntranceParam);
				MultiTeamManager.EnterDungeon(data.dungeonId);
			}
		}
	}

	public bool Check(UIOptions options)
	{
		if (options is PageCrisesConfrontationDetailUIOptions)
		{
			return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
		}
		if (options is LuaUIOptions luaUIOptions)
		{
			PageCrisesConfrontationDetailUIOptions pageCrisesConfrontationDetailUIOptions = ClassManager.Get<PageCrisesConfrontationDetailUIOptions>();
			pageCrisesConfrontationDetailUIOptions.ConfigId = luaUIOptions.Get<int>("dungeonId");
			return PageDungeonEntrustEntrance.DungeonEntrustCheck(pageCrisesConfrontationDetailUIOptions);
		}
		return false;
	}

	public void OnEsc()
	{
		m_moduleDungeonEntrustSetTroopShow.RequestClosePage(name);
	}

	public void OnEditorPageOpen(bool open)
	{
		_OnPageStateUpdate(open);
	}

	public void OnEditorPageOpen(DungeonEntrustSetTroop.EEditType editType)
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_moduleDoubleRewardTipItem != null)
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_uiOptions.ConfigId);
			if (!(data == null))
			{
				m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_moduleDoubleRewardTipItem != null)
		{
			m_moduleDoubleRewardTipItem.SetActive(isActive: false).Forget();
		}
	}

	private void _OnSetTroopPageOpen(EUIStatus id, VarList args)
	{
		_OnPageStateUpdate(forceHide: true);
	}

	private void _OnSetTroopPageClose(EUIStatus id, VarList args)
	{
	}

	private void _OnPageStateUpdate(bool forceHide = false)
	{
		if (forceHide)
		{
			m_moduleDoubleRewardTipItem.SetActive(isActive: false).Forget();
			m_moduleEntrustInfo.gameObject.SetActive(value: false);
			return;
		}
		m_moduleEntrustInfo.gameObject.SetActive(value: true);
		if (m_moduleDoubleRewardTipItem != null && m_uiOptions != null)
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_uiOptions.ConfigId);
			if (!(data == null))
			{
				m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
			}
		}
	}
}
