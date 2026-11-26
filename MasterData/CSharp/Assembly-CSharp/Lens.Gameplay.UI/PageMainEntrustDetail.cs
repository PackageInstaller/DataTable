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

[CSPage("pageMainEntrustDetail")]
public class PageMainEntrustDetail : Page, ICheckable, IEscSystem, IUISystem
{
	private PageMainEntrustDetailUIOptions m_uiOptions;

	private const string MODULE_ENTRUST_INFO = "ModuleDungeonEntrustInfo";

	private const string MODULE_ENTRUST_SET_TROOP_SHOW = "ModuleDungeonEntrustSetTroopShow";

	private const string m_setTroopPageName = "PageDungeonEntrustSetTroop";

	private const string OPEN_AUDIO_KEY = "Play_SFX_System_UI_Commission_Page_Open_L2";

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
	}

	public override void OnClose()
	{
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

	public override void OnOpen()
	{
		base.OnOpen();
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

	private void _RefreshPanel()
	{
		if (options is PageMainEntrustDetailUIOptions uiOptions)
		{
			m_uiOptions = uiOptions;
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_uiOptions.MainEntrustId);
			if (!(data == null))
			{
				m_moduleEntrustInfo?.SetData(data, null, single: true);
				m_moduleDungeonEntrustSetTroopShow?.EditMode(EnterDungeon, null, null, -1, 0uL);
				m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
			}
		}
	}

	private void EnterDungeon()
	{
		if (m_uiOptions != null)
		{
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_uiOptions.MainEntrustId);
			if (data != null)
			{
				int mainEntrustId = m_uiOptions.MainEntrustId;
				AzurWorld.DungeonEntrustManager.store?.SetCurChallenge(EDungeonEntrustChallengeType.MainEntrust, mainEntrustId);
				AzurWorld.DungeonEntrustManager.store?.req_CSProtoEnterEntrust(mainEntrustId);
				PageMainEntrustParam pageMainEntrustParam = ClassManager.Get<PageMainEntrustParam>();
				pageMainEntrustParam.OnReset();
				pageMainEntrustParam.groupId = data.groupId;
				pageMainEntrustParam.dungeonEntrustId = mainEntrustId;
				pageMainEntrustParam.chekcGuid = true;
				pageMainEntrustParam.forbidOpen = true;
				PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
				pageDungeonEntrustEntranceParam.OnReset();
				pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.MainEntrust;
				pageDungeonEntrustEntranceParam.jumpOptions = pageMainEntrustParam;
				AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustEntrance", pageDungeonEntrustEntranceParam);
			}
		}
	}

	public bool Check(UIOptions options)
	{
		if (options is PageMainEntrustDetailUIOptions)
		{
			return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
		}
		return false;
	}

	public void OnEsc()
	{
		m_moduleDungeonEntrustSetTroopShow.RequestClosePage(name);
	}

	public void OnEditorPageOpen(bool open)
	{
		if (open)
		{
			_OnSetTroopPageOpen(EUIStatus.None, null);
		}
		else
		{
			_OnPageStateUpdate();
		}
	}

	public void OnEditorPageOpen(DungeonEntrustSetTroop.EEditType editType)
	{
		if (editType != DungeonEntrustSetTroop.EEditType.None && editType != DungeonEntrustSetTroop.EEditType.Team)
		{
			_OnSetTroopPageOpen(EUIStatus.None, null);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_moduleDoubleRewardTipItem != null)
		{
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_uiOptions.MainEntrustId);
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
		_OnPageStateUpdate();
	}

	private void _OnPageStateUpdate(bool forceHide = false)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus("PageDungeonEntrustSetTroop");
		if (UIManager.GetPageStatus(name) != EUIStatus.Showed)
		{
			return;
		}
		if ((pageStatus == EUIStatus.Showed) | forceHide)
		{
			m_moduleDoubleRewardTipItem.SetActive(isActive: false).Forget();
			m_moduleEntrustInfo.SetActive(isActive: false).Forget();
		}
		else
		{
			if (pageStatus != EUIStatus.None)
			{
				return;
			}
			m_moduleEntrustInfo.SetActive(isActive: true).Forget();
			if (m_moduleDoubleRewardTipItem != null && m_uiOptions != null)
			{
				TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_uiOptions.MainEntrustId);
				if (!(data == null))
				{
					m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
				}
			}
		}
	}
}
