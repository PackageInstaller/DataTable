using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;
using UnityEngine;

namespace Azur.Gameplay.UI;

public abstract class PageControllerRouletteBase : Page, IUpdateSystem
{
	public enum ELocationType
	{
		Main = 1,
		Dpad,
		FaceBtn
	}

	protected LRoulette m_moduleRoulette;

	protected TableComponent<CellControllerRoulette> m_TableActionAndAnimMain;

	protected Dictionary<uint, CellControllerRoulette> m_CacheTableActionAndAnimMain;

	protected int m_rouletteType = 1;

	private bool m_isPause;

	private bool m_hasSelected;

	private Vector2 m_lastStickValue = new Vector2(0f, 0f);

	protected const string ANI_SHOW = "anim_mountwheel_in";

	protected const string IMG_RS_KEY = "RS";

	protected const string GUIDE_SELECT_NOTICE = "ui_gamepad_guide_roulette_select_notice";

	protected int m_guideIndex = -1;

	protected int m_guideId = -1;

	protected bool m_guideUseId;

	private bool m_isGuide;

	private bool m_guideHasKey;

	private bool m_isPageOpened;

	public override void Created()
	{
		m_TableActionAndAnimMain = AddComponent<TableComponent<CellControllerRoulette>>();
		m_CacheTableActionAndAnimMain = new Dictionary<uint, CellControllerRoulette>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_isPause = false;
		InitData();
		AzurWorld.Instance.PauseWorld();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_guideIndex = -1;
		m_guideId = -1;
		LuaShitManager.GuideManager.DoAction("setRStickRouletteIndex", m_guideIndex);
		m_moduleRoulette = null;
		AzurWorld.Instance.ResumeWorld();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		OnCloseCallback();
	}

	public void OnUpdate(float time)
	{
		if (m_moduleRoulette != null && !m_isPause)
		{
			m_moduleRoulette.CallUpdateRouletteEffect();
			HandleSelectRoulette();
		}
	}

	protected virtual void InitData()
	{
		LoadDefault();
		if (options is CommonUIOptions<int, bool, int, UIOptions> commonUIOptions)
		{
			m_rouletteType = commonUIOptions.value1;
			m_guideUseId = commonUIOptions.value2;
			if (m_guideUseId)
			{
				m_guideId = commonUIOptions.value3;
				ParseGuideIdHasKey();
			}
			else
			{
				m_guideIndex = commonUIOptions.value3;
			}
			m_isGuide = m_guideIndex > 0 || m_guideUseId;
		}
		if ((bool)m_moduleRoulette)
		{
			m_moduleRoulette.InitMountList(ECommonRouletteType.QuickRoulette, AddActionAndAnimMain);
		}
		m_hasSelected = false;
		UpdateTitleText("ui_controller_roulette_title_select");
	}

	protected void OnClickBack()
	{
		UIManager.Close(name);
	}

	protected virtual void LoadDefault()
	{
	}

	private void AddActionAndAnimMain(GameObject go, int index, bool isAnim)
	{
		CellControllerRoulette cellControllerRoulette = m_TableActionAndAnimMain.Spawn(go, index);
		if (m_rouletteType == 1)
		{
			cellControllerRoulette.SetData(GetCellId(index + 1), index);
		}
		else
		{
			cellControllerRoulette.InitCell(isInit: true, index, 1, m_rouletteType);
		}
		index++;
		m_CacheTableActionAndAnimMain.Add((uint)index, cellControllerRoulette);
	}

	protected string GetText(string textKey)
	{
		TDWords data = TDWordsTable.GetData(textKey);
		if (!(data != null))
		{
			return textKey;
		}
		return data.words?.value;
	}

	protected virtual int GetCellId(int pos)
	{
		return pos;
	}

	protected virtual void UpdateTitleText(string key)
	{
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args)
	{
		OnClickBack();
	}

	protected void ProcessRouletteTarget(Dictionary<uint, CellControllerRoulette> targetDict, uint targetIdx)
	{
		if (m_isGuide)
		{
			if (targetIdx != m_guideIndex)
			{
				WorldAdapter.ShowFlyMsg("ui_gamepad_guide_roulette_select_notice", isWordsKey: true);
				m_hasSelected = false;
				m_moduleRoulette.ResetLastSelectIndex();
				return;
			}
			ExternalManager.DispatchEvent(EExternalEventType.GuideGamepadRouletteSelect);
		}
		if (targetDict == null)
		{
			return;
		}
		bool flag = true;
		if (targetDict.TryGetValue(targetIdx, out var value))
		{
			TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData((int)value.ID);
			if (data != null && (data.system_enum <= 0 || AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(data.system_enum)))
			{
				if (!string.IsNullOrEmpty(data.shortcut_key))
				{
					if (Enum.TryParse<EInputKeyType>(data.shortcut_key, out var result))
					{
						InputManager.OnManualKeyEvent(result, isPress: true);
					}
				}
				else if (!string.IsNullOrEmpty(data.target_page))
				{
					OnPreOpenPage(data.system_enum);
					flag = false;
					if (!TryOpenSpecialPage(data.system_enum))
					{
						m_isPageOpened = true;
						UIManager.Open(data.target_page, null, OnOpenCallback);
					}
				}
			}
		}
		if (flag)
		{
			OnClickBack();
		}
	}

	private void OnOpenCallback(bool result)
	{
		OnClickBack();
	}

	protected virtual void OnPreOpenPage(int systemId)
	{
		if (systemId == 95)
		{
			AzurWorld.Instance.ResumeWorld();
		}
	}

	protected virtual bool TryOpenSpecialPage(int systemId)
	{
		if (systemId == 4411)
		{
			ShopStore store = StoreManager.GetStore<ShopStore>();
			if (store != null)
			{
				store.ReqGetPurchaseShopGoodsList(701, () =>
				{
					LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
					luaOptions.Set("shopID", 701);
					UIManager.Open<PageHomeFurnitureShop>(luaOptions, OnOpenCallback);
				});
				return true;
			}
		}
		return false;
	}

	private void HandleSelectRoulette()
	{
		if (!m_isPageOpened && !(m_moduleRoulette == null) && !m_hasSelected)
		{
			if (m_moduleRoulette.IsSelecting)
			{
				UpdateTitleText("ui_controller_roulette_title_confirm");
			}
			else if (m_moduleRoulette.HasSelected)
			{
				UpdateTitleText("ui_controller_roulette_title_select");
				m_hasSelected = true;
				DetermineRouletteTarget((uint)m_moduleRoulette.GetLastSelectIndex());
			}
		}
	}

	private void DetermineRouletteTarget(uint targetIdx)
	{
		if (m_moduleRoulette != null && !m_isPause)
		{
			ProcessRouletteTarget(m_CacheTableActionAndAnimMain, targetIdx);
		}
	}

	protected virtual void ParseGuideIdHasKey()
	{
	}
}
