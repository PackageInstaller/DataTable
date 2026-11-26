using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellItemAccess : UIModule
{
	private enum StyleType
	{
		Normal = 1,
		Roulette
	}

	private const string TXT_ACCESS = "txt_access";

	private const string ON_CLICK = "onClick";

	private const string ALPHA_CONTENT = "alpha_content";

	private const string ACTIVE_ARROW = "active_arrow";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ACTIVE_BG = "active_Bg";

	private const string COLOR_LOCATION = "color_location";

	private const string COLOR_TXT = "color_txt";

	private LTextMeshProUGUIBinderWrap<string> m_txtAccess;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private CanvasGroupBinderWrapFloat m_alphaContent;

	private GameObjectBinderWrapBool m_activeArrow;

	private GameObjectBinderWrapBool m_activeLock;

	private GameObjectBinderWrapBool m_activeBg;

	private LImageBinderWrapColor m_colorLocation;

	private LTextMeshProUGUIBinderWrapColor m_colorTxt;

	private int m_systemId;

	private string m_accessText = string.Empty;

	private int m_styleType = 1;

	private ulong m_itemId;

	private int m_itemType;

	private int m_itemNum;

	private int m_petId;

	private int m_parentId;

	private int m_fromBuildId;

	private string m_parentPageGuid;

	public Action onJump;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtAccess = new LTextMeshProUGUIBinderWrap<string>("txt_access", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_alphaContent = new CanvasGroupBinderWrapFloat("alpha_content", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeBg = new GameObjectBinderWrapBool("active_Bg", bind);
		m_colorLocation = new LImageBinderWrapColor("color_location", bind);
		m_colorTxt = new LTextMeshProUGUIBinderWrapColor("color_txt", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickAccess;
	}

	public void Refresh(int systemId, string desc, ulong itemId, int itemNum = 0, int itemType = 0, int petId = 0)
	{
		m_systemId = systemId;
		m_itemId = itemId;
		m_itemType = itemType;
		m_itemNum = itemNum;
		m_petId = petId;
		bool flag = CheckJumpFuncOpen(m_systemId);
		if (m_systemId == 0)
		{
			m_activeLock.Value = false;
			m_activeArrow.Value = false;
		}
		else
		{
			m_activeLock.Value = !flag;
			m_activeArrow.Value = flag;
		}
		string value = desc ?? string.Empty;
		if (string.IsNullOrEmpty(value))
		{
			TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(m_systemId, showErrorTips: false);
			if (data.id == m_systemId && data.type == 6)
			{
				List<string> param = data.param;
				string text = null;
				if (param != null && param.Count > 0)
				{
					text = ((param.Count >= 3 && !string.IsNullOrEmpty(param.get_Item(2))) ? param.get_Item(2) : param.get_Item(0));
				}
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
				{
					TDDungeonEntrust data2 = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(result, showErrorTips: false);
					if (data2.id == result)
					{
						value = TDWordsTable.Get("ui_commonjump_entrust", data2.name.value);
					}
				}
			}
			m_txtAccess.Value = value;
		}
		else
		{
			m_txtAccess.Value = value;
		}
		if (m_systemId != 0 && !flag)
		{
			m_colorLocation.Value = new Color(0.31f, 0.321f, 0.365f, 0.2f);
			m_colorTxt.Value = new Color(0.31f, 0.321f, 0.365f, 0.5f);
		}
		else
		{
			m_colorLocation.Value = new Color(0.31f, 0.321f, 0.365f, 0.5f);
			m_colorTxt.Value = new Color(0.31f, 0.321f, 0.365f, 1f);
		}
	}

	private static bool CheckJumpFuncOpen(int jumpId)
	{
		return AzurWorld.JumpMgr.CheckJumpFuncOpen(jumpId);
	}

	private void OnClickAccess()
	{
		if (m_systemId == 0)
		{
			return;
		}
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_common_cannot_trans"));
			return;
		}
		if (UIManager.GetPageStatus("pageNestcoopShop") == EUIStatus.Showed)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_common_cannot_trans"));
			return;
		}
		bool flag = AzurWorld.JumpMgr.CheckCanJump(m_systemId);
		if (flag)
		{
			UIManager.Close("PageTipElement");
			UIManager.Close("pageInfoTip");
			UIManager.Close("pageReward");
			UIManager.Close("pageExplore");
			UIManager.Close("pageHeroTalentInfo");
			UIManager.Close("pageRuneCompose");
			UIManager.Close("pageAccessoryInfoTip");
			UIManager.Close("pagePetCatalogReward");
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemId", m_itemId);
		if (m_itemType > 0)
		{
			luaTable.Set("itemType", m_itemType);
		}
		luaTable.Set("parentId", m_parentId);
		luaTable.Set("fromBuildId", m_fromBuildId);
		luaTable.Set("parentPageGuid", m_parentPageGuid);
		luaTable.Set("itemNum", m_itemNum);
		luaTable.Set("petId", m_petId);
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(m_systemId, showErrorTips: false);
		if (data.id == m_systemId && !string.IsNullOrEmpty(data.page))
		{
			AzurWorld.StatisticPointMgr.DispatchMainPage2(data.page, 4, $"{m_itemId},{m_systemId}");
		}
		AzurWorld.JumpMgr.JumpTo(m_systemId, luaTable, ignoreProxyType: false);
		if (flag)
		{
			onJump?.Invoke();
		}
	}
}
