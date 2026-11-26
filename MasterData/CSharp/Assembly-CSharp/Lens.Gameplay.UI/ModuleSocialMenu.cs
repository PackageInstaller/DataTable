using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSocialMenu : UIModule, IModuleEventSystem<ESocialRoulette>, IUISystem
{
	private const string LIST_CELL_TYPE = "List_cellType";

	private LList m_list_cellType;

	private TableComponent<CellSocialRouletteSwitchType> m_TableCellType;

	public List<int> listType;

	public List<string> listTypeName;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		listType = new List<int> { 0, 2, 1 };
		listTypeName = new List<string>
		{
			TDWordsTable.GetValue("ui_social_wheel_button_all"),
			TDWordsTable.GetValue("ui_social_wheel_button_action"),
			TDWordsTable.GetValue("ui_social_wheel_button_expression")
		};
		m_list_cellType = bind.Get<LList>("List_cellType");
		m_TableCellType = AddComponent<TableComponent<CellSocialRouletteSwitchType>>();
		LList list_cellType = m_list_cellType;
		list_cellType.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list_cellType.onAddHandler, new Action<GameObject, int, bool>(AddSocialType));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_list_cellType.totalCount = listTypeName.Count;
		m_list_cellType.ReloadData();
	}

	public override void OnClose()
	{
		LList list_cellType = m_list_cellType;
		list_cellType.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_cellType.onAddHandler, new Action<GameObject, int, bool>(AddSocialType));
	}

	public void OnModuleEvent(UIEntity sender, ESocialRoulette eve, BaseModuleEventArgs args)
	{
		if (eve == ESocialRoulette.ClickSwitchType)
		{
			Emit(ESocialRoulette.ClickSwitchType, args);
		}
	}

	public void AddSocialType(GameObject go, int index, bool isAnim)
	{
		m_TableCellType.Spawn(go, index).InitType(isInit: true, listType.get_Item(index), listTypeName.get_Item(index));
	}
}
