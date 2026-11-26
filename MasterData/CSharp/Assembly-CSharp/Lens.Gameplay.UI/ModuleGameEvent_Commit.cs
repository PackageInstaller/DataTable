using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_Commit : ModuleGameEvent_LuaBase
{
	protected const string BG_N = "bgN";

	protected const string RED_POINT_NORMAL = "reddotNormal";

	protected const string RED_POINT_GO = "reddotGo";

	protected RectTransform m_bgN;

	protected RectTransform m_reddotNormal;

	protected RectTransform m_reddotGo;

	public override void Created()
	{
		base.Created();
		AzurWorld.SettingManager?.RegisterEvent(ESettingEvent.ResolutionChanged, OnResolutionChanged);
	}

	public override void Destroy()
	{
		AzurWorld.SettingManager?.UnregisterEvent(ESettingEvent.ResolutionChanged, OnResolutionChanged);
		base.Destroy();
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_bgN = bind.GetComponent<RectTransform>("bgN");
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_reddotGo = bind.GetComponent<RectTransform>("reddotGo");
		RefreshPanelView();
	}

	public void RefreshPanelView()
	{
		if (m_bgN == null)
		{
			return;
		}
		string parentPageName = GetParentPageName();
		string resourcePath = "UI/Texture/GameActBg/tex_game_events_subitem_bg_01_1.png";
		if (AppConfigManager.IsPcPlatformForUI && ResolutionUtility.CheckSuperWidthScreen())
		{
			Vector2 screenOffset = TDArtScreenOffsetTable.GetScreenOffset(resourcePath, parentPageName, 1);
			if ((float)Screen.width / ((float)Screen.height * 1f) < 3f)
			{
				screenOffset.x = 250f;
				screenOffset.y = -150f;
			}
			m_bgN.anchoredPosition = screenOffset;
		}
		else if (ResolutionUtility.CheckFoldScreen())
		{
			m_bgN.anchoredPosition = TDArtScreenOffsetTable.GetScreenOffset(resourcePath, parentPageName, 0);
		}
		else
		{
			m_bgN.anchoredPosition = Vector2.zero;
		}
	}

	public override void SetUiName()
	{
		uiName = "moduleActivityCommit";
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		base.SetActId(actId, isRefresh);
		RefreshRedDot(actId);
	}

	private void RefreshRedDot(int actId)
	{
		bool active = false;
		bool active2 = false;
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
		{
			active = gameEventData.GetRedState();
			if (gameEventData is GameEventData_Commit gameEventData_Commit)
			{
				active2 = gameEventData_Commit.GetGoRedDotState();
			}
		}
		m_reddotNormal?.gameObject.SetActive(active);
		m_reddotGo?.gameObject.SetActive(active2);
	}

	private void OnResolutionChanged(ESettingEvent eventType, VarList list)
	{
		RefreshPanelView();
	}
}
