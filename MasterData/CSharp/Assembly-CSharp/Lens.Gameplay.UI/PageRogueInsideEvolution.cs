using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideEvolution")]
public class PageRogueInsideEvolution : Page
{
	private const string BTN_CLOSE = "btn_close";

	private const string TXT_TITLE = "txt_title";

	private const string LAST_DRAGONITEM = "cellRogueInsideDragonItem_last";

	private const string LIST_DRAGON = "list_Dragon";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_Txt_title;

	private PageRogueInsideGetItems m_rogueItems;

	private CellRogueInsideDragonItem m_firstDragon;

	private LList m_listDragon;

	private TableComponent<CellRogueInsideDragonItem> m_tableDragon;

	private int m_dragonId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_Txt_title = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
	}

	public override void Created()
	{
		m_listDragon = bind.GetComponent<LList>("list_Dragon");
		m_tableDragon = AddComponent<TableComponent<CellRogueInsideDragonItem>>();
		m_firstDragon = AddModule<CellRogueInsideDragonItem, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueInsideDragonItem_last").gameObject);
		m_btnClose.Add = OnClickClose;
		LList listDragon = m_listDragon;
		listDragon.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDragon.onAddHandler, new Action<GameObject, int, bool>(AddNowDragon));
	}

	public override void OnPreOpen()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Evolve");
		m_Txt_title.Value = TDWordsTable.GetValue("ui_rogue_rankup_dragon");
		RefreshPage();
	}

	private void RefreshPage()
	{
		m_rogueItems = options as PageRogueInsideGetItems;
		if (m_rogueItems != null && m_rogueItems.m_idLst.Count != 0)
		{
			m_dragonId = m_rogueItems.m_idLst.get_Item(0);
			m_firstDragon.SetDragonID(m_dragonId);
			if (m_rogueItems.is_SelectFlag == 2)
			{
				m_firstDragon.SetDragonLastLevel();
			}
			else
			{
				m_firstDragon.SetDragonNextLevel();
			}
			m_listDragon.totalCount = 1;
			m_listDragon.ReloadData();
		}
	}

	public override void Destroy()
	{
		m_btnClose.Remove = OnClickClose;
		LList listDragon = m_listDragon;
		listDragon.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDragon.onAddHandler, new Action<GameObject, int, bool>(AddNowDragon));
		base.Destroy();
	}

	private void AddNowDragon(GameObject obj, int index, bool isAnim)
	{
		m_tableDragon.Spawn(obj, index).SetDragonID(m_dragonId);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
		AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RefreshPopupWindow);
	}
}
