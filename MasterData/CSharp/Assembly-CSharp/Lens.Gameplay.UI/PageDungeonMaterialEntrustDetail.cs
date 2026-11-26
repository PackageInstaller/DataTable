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

[CSPage("pageDungeonMaterialDetail")]
public class PageDungeonMaterialEntrustDetail : Page, ICheckable, IEscSystem, IUISystem
{
	private const string MODULE_MATERIAL_INFO = "moduleMaterialInfo";

	private const string MODULE_ENTRUST_SET_TROOP_SHOW = "ModuleDungeonEntrustSetTroopShow";

	private const string m_setTroopPageName = "PageDungeonEntrustSetTroop";

	private const string OPEN_AUDIO_KEY = "Play_SFX_System_UI_Commission_Page_Open_L2";

	private ModuleDoubleRewardTipItem m_moduleDoubleRewardTipItem;

	private PageDungeonMaterialEntrustDetailUIOption m_uiOptions;

	private ModuleDungeonMaterialEntrustInfo m_moduleMaterialEntrustInfo;

	private DungeonEntrustSetTroopShow m_moduleDungeonEntrustSetTroopShow;

	public override void Created()
	{
		m_moduleMaterialEntrustInfo = AddModule<ModuleDungeonMaterialEntrustInfo, GameObject>(this, bind.GetComponent<UIBinding>("moduleMaterialInfo").gameObject);
		m_moduleDungeonEntrustSetTroopShow = AddModule<DungeonEntrustSetTroopShow, GameObject>(this, bind.GetComponent<UIBinding>("ModuleDungeonEntrustSetTroopShow").gameObject);
		DungeonEntrustSetTroopShow moduleDungeonEntrustSetTroopShow = m_moduleDungeonEntrustSetTroopShow;
		moduleDungeonEntrustSetTroopShow.OnOpenEditorPage = (Action<DungeonEntrustSetTroop.EEditType>)Delegate.Combine(moduleDungeonEntrustSetTroopShow.OnOpenEditorPage, new Action<DungeonEntrustSetTroop.EEditType>(OnEditorPageOpen));
		DungeonEntrustSetTroopShow moduleDungeonEntrustSetTroopShow2 = m_moduleDungeonEntrustSetTroopShow;
		moduleDungeonEntrustSetTroopShow2.OnEditorPageStateChanged = (Action<bool>)Delegate.Combine(moduleDungeonEntrustSetTroopShow2.OnEditorPageStateChanged, new Action<bool>(_OnPageStateUpdate));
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
		m_uiOptions = null;
		base.OnClose();
	}

	public bool Check(UIOptions options)
	{
		if (options is PageDungeonMaterialEntrustDetailUIOption)
		{
			return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
		}
		return false;
	}

	public void OnEsc()
	{
		m_moduleDungeonEntrustSetTroopShow.RequestClosePage(name);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_moduleDoubleRewardTipItem != null && m_uiOptions != null)
		{
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_uiOptions.DungeonMaterialEntrustId);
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
		if (options is PageDungeonMaterialEntrustDetailUIOption uiOptions)
		{
			m_uiOptions = uiOptions;
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_uiOptions.DungeonMaterialEntrustId);
			if (!(data == null))
			{
				m_moduleMaterialEntrustInfo?.SetData(data, _OnDifficultyChange, single: true);
				m_moduleDungeonEntrustSetTroopShow?.EditMode(_EnterDungeon, null, null, -1, 0uL);
				m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
			}
		}
	}

	private void _OnDifficultyChange(int index)
	{
		if (m_uiOptions != null)
		{
			m_uiOptions.OnDungeonMaterialChanged?.Invoke(index);
		}
	}

	private void _EnterDungeon()
	{
		if (m_moduleMaterialEntrustInfo != null && !m_moduleMaterialEntrustInfo.ConfigEmpty())
		{
			if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(m_moduleMaterialEntrustInfo.ConfigId, EDungeonMaterialConditionType.DiffUnlock))
			{
				AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.SingleMaterial, m_moduleMaterialEntrustInfo.ConfigId);
				PageDungeonMaterialParam pageDungeonMaterialParam = ClassManager.Get<PageDungeonMaterialParam>();
				pageDungeonMaterialParam.OnReset();
				pageDungeonMaterialParam.checkGuide = true;
				pageDungeonMaterialParam.dungeonMaterialId = m_moduleMaterialEntrustInfo.ConfigId;
				PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
				pageDungeonEntrustEntranceParam.OnReset();
				pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.DailyEntrust;
				pageDungeonEntrustEntranceParam.jumpOptions = pageDungeonMaterialParam;
				AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustEntrance", pageDungeonEntrustEntranceParam);
				AzurWorld.MultiTeamMgr.ReqEnterSingleMaterialDungeon(m_moduleMaterialEntrustInfo.DungeonId);
			}
			else
			{
				AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(m_moduleMaterialEntrustInfo.ConfigId, EDungeonMaterialConditionType.DiffUnlock);
			}
		}
	}

	private void OnCloseBtnClick()
	{
		UIManager.Close(name);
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
		if (forceHide)
		{
			m_moduleDoubleRewardTipItem.SetActive(isActive: false).Forget();
			m_moduleMaterialEntrustInfo.SetActive(isActive: false).Forget();
			return;
		}
		m_moduleMaterialEntrustInfo.SetActive(isActive: true).Forget();
		if (m_moduleDoubleRewardTipItem != null && m_uiOptions != null)
		{
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_uiOptions.DungeonMaterialEntrustId);
			if (!(data == null))
			{
				m_moduleDoubleRewardTipItem?.SetHideByDungeonId(data.dungeonId);
			}
		}
	}
}
