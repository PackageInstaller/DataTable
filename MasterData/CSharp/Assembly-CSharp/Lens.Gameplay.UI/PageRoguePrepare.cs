using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageRoguePrepare")]
public class PageRoguePrepare : Page
{
	protected class Const
	{
		public const string btnStart = "btnStart";

		public const string listHero = "listHero";

		public const string listLevel = "listLevel";

		public const string moduleCommonTop = "moduleCommonTop";

		public const string moduleCommonTopAnimation = "moduleCommonTopAnimation";
	}

	private TableComponent<CellRogueHeroItem> tableCellHeroItem;

	private TableComponent<CellRogueLevelItem> tableCellLevelItem;

	private ModuleCommonTop moduleCommonTop;

	private ModuleRogueLevelDetail moduleRogueLevelDetail;

	private LButton btnStart;

	private LList listHero;

	private LList listLevel;

	private List<TDRogueActivity> tableData;

	public override void Created()
	{
		btnStart = bind.GetComponent<LButton>("btnStart");
		listHero = bind.GetComponent<LList>("listHero");
		listLevel = bind.GetComponent<LList>("listLevel");
		tableData = new List<TDRogueActivity>();
		tableCellHeroItem = AddComponent<TableComponent<CellRogueHeroItem>>();
		tableCellLevelItem = AddComponent<TableComponent<CellRogueLevelItem>>();
		moduleCommonTop = AddModule<ModuleCommonTop, GameObject>(this, bind.GetComponent<RectTransform>("moduleCommonTop").gameObject);
		moduleRogueLevelDetail = AddModule<ModuleRogueLevelDetail, GameObject>(this, bind.GetComponent<RectTransform>("detailLevel").gameObject);
		btnStart.onClick.AddListener(OnClick_Start);
		LList lList = listHero;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroItem));
		LList lList2 = listLevel;
		lList2.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onAddHandler, new Action<GameObject, int, bool>(OnAddLevelItem));
		AzurWorld.formationMgr.RegisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
	}

	public override void OnShow()
	{
		base.OnShow();
		moduleCommonTop.SetClosePageName(name);
		moduleCommonTop.ShowAnimation();
		listHero.totalCount = 3;
		RefreshTableData();
		RefreshPage();
	}

	public override void Destroy()
	{
		base.Destroy();
		btnStart.onClick.RemoveAllListeners();
		AzurWorld.formationMgr.UnregisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	private void OnSyncFormationServerData(EFormationEvent id, VarList args)
	{
		listHero.ReloadData();
	}

	private void RefreshTableData()
	{
		tableData.Clear();
		int num = (options as PageRoguePrepareParam)?.modeRogue ?? 1;
		foreach (KeyValuePair<int, TDRogueActivity> item in TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance())
		{
			TDRogueActivity value = item.Value;
			if (num == value.mode)
			{
				tableData.Add(value);
			}
		}
	}

	private void RefreshPage()
	{
		listLevel.totalCount = tableData.Count;
		listHero.ReloadData();
		listLevel.ReloadData();
	}

	private void OnClick_Start()
	{
	}

	private void OnAddHeroItem(GameObject obj, int index, bool isAnim)
	{
		tableCellHeroItem.Spawn(obj, index).SetHeroGUID(AzurWorld.formationMgr.GetFormation(3u, 1u).posData.get_Item(index));
	}

	private void OnAddLevelItem(GameObject obj, int index, bool isAnim)
	{
		if (index >= 0 && index < tableData.Count)
		{
			CellRogueLevelItem cellRogueLevelItem = tableCellLevelItem.Spawn(obj, index);
			TDRogueActivity tDRogueActivity = tableData.get_Item(index);
			cellRogueLevelItem.TableID = tDRogueActivity.id;
			cellRogueLevelItem.StateLock = false;
			cellRogueLevelItem.StateSelect = index == 0;
			cellRogueLevelItem.TextLevel = tDRogueActivity.difficulty.ToString();
			cellRogueLevelItem.OnClickItem = OnClickLevelItem;
		}
	}

	private void OnClickLevelItem(CellRogueLevelItem cell)
	{
		foreach (KeyValuePair<GameObject, CellRogueLevelItem> cell2 in tableCellLevelItem.GetCells())
		{
			cell2.Value.StateSelect = cell2.Value == cell;
		}
		moduleRogueLevelDetail.SetTableData(TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetData(cell.TableID));
	}
}
