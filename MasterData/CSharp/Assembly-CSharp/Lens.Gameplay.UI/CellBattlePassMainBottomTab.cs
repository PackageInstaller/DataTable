using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattlePassMainBottomTab : UIModule
{
	private const string TXT_SELECT_NAME = "txtSelectName";

	private const string TXT_UN_SELECT_NAME = "txtUnSelectName";

	private const string TAB_ID = "tabId";

	private const string IMG_ON = "imgOn";

	private const string IMG_OFF = "imgOff";

	private LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnSelectName;

	private LTabItemBinderWrapInt m_tabId;

	private LImageBinderWrap<string> m_imgOn;

	private LImageBinderWrap<string> m_imgOff;

	private const string REDDOT_NORMAL = "reddotNormal";

	private const string TAB_ITEM = "tabItem";

	private RectTransform m_reddotNormal;

	private LTabItem m_tabItem;

	private int m_cacheTabId;

	private string m_cacheRedDotStr;

	private static readonly Dictionary<BattlePassModuleType, string> TabIconOnMap = new Dictionary<BattlePassModuleType, string>
	{
		{
			BattlePassModuleType.rewardModule,
			"UI/Icon/BattlePass/tex_battlepass_icon_05_reward_selected.png"
		},
		{
			BattlePassModuleType.taskModule,
			"UI/Icon/BattlePass/tex_battlepass_icon_04_task_selected.png"
		},
		{
			BattlePassModuleType.previewModule,
			"UI/Icon/BattlePass/tex_battlepass_icon_03_preview_selected.png"
		}
	};

	private static readonly Dictionary<BattlePassModuleType, string> TabIconOffMap = new Dictionary<BattlePassModuleType, string>
	{
		{
			BattlePassModuleType.rewardModule,
			"UI/Icon/BattlePass/tex_battlepass_icon_08_reward_notselected.png"
		},
		{
			BattlePassModuleType.taskModule,
			"UI/Icon/BattlePass/tex_battlepass_icon_06_task_notselected.png"
		},
		{
			BattlePassModuleType.previewModule,
			"UI/Icon/BattlePass/tex_battlepass_icon_07_preview_notselected.png"
		}
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txtSelectName", bind);
		m_txtUnSelectName = new LTextMeshProUGUIBinderWrap<string>("txtUnSelectName", bind);
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_imgOn = new LImageBinderWrap<string>("imgOn", bind);
		m_imgOff = new LImageBinderWrap<string>("imgOff", bind);
	}

	public override void Created()
	{
	}

	public void InitData(int tabId)
	{
		m_cacheTabId = tabId;
		m_tabId.Value = tabId;
		string value = "";
		switch (tabId)
		{
		case 1:
			value = TDWordsTable.GetValue("ui_battlepass_tab_1");
			break;
		case 2:
			value = TDWordsTable.GetValue("ui_battlepass_tab_2");
			break;
		case 3:
			value = TDWordsTable.GetValue("ui_battlepass_tab_3");
			break;
		}
		m_txtSelectName.Value = value;
		m_txtUnSelectName.Value = value;
		m_imgOn.Value = (TabIconOnMap.TryGetValue((BattlePassModuleType)tabId, out var value2) ? value2 : null);
		m_imgOff.Value = (TabIconOffMap.TryGetValue((BattlePassModuleType)tabId, out var value3) ? value3 : null);
		RegisterRedDot();
	}

	public override void OnClose()
	{
		UnRegisterRedDot();
		base.OnClose();
	}

	public void RegisterRedDot()
	{
		if (m_cacheRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheRedDotStr);
		}
		BattlePassStore store = StoreManager.GetStore<BattlePassStore>();
		switch (m_cacheTabId)
		{
		case 1:
			m_cacheRedDotStr = store.GetRewardRootRedDotName();
			break;
		case 2:
			m_cacheRedDotStr = store.GetTaskRootRedDotName();
			break;
		case 3:
			m_cacheRedDotStr = store.GetPreviewRootRedDotName();
			break;
		}
		if (m_cacheRedDotStr != null)
		{
			m_reddotNormal.gameObject.SetActive(value: true);
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_cacheRedDotStr, m_reddotNormal.gameObject);
		}
		else
		{
			m_reddotNormal.gameObject.SetActive(value: false);
		}
	}

	public void UnRegisterRedDot()
	{
		if (m_cacheRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheRedDotStr);
			m_cacheRedDotStr = null;
		}
	}
}
