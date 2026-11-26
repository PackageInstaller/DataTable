using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleRogueLevelDetail : UIModule
{
	private LTextMeshProUGUI txtName;

	private LTextMeshProUGUI txtBuff;

	private LButton btnBuffHelp;

	private LList listCurrency;

	private LList listReward;

	private LList listEnemy;

	private RectTransform rectVerticalLayout;

	private RectTransform rectContentReward;

	private TableComponent<CellRogueCommonTxtImg> tableCellCurrency;

	private TableComponent<CellRogueEnemyItem> tableCellEnemyItem;

	private TableComponent<CellIconBag> tableCellIconBag;

	private TDRogueActivity tableData;

	public override void Created()
	{
		txtName = bind.GetComponent<LTextMeshProUGUI>("txtName");
		txtBuff = bind.GetComponent<LTextMeshProUGUI>("txtBuff");
		btnBuffHelp = bind.GetComponent<LButton>("btnBuffHelp");
		listCurrency = bind.GetComponent<LList>("listCurrency");
		listReward = bind.GetComponent<LList>("listReward");
		listEnemy = bind.GetComponent<LList>("listEnemy");
		rectVerticalLayout = bind.GetComponent<RectTransform>("contentLevelDetail");
		rectContentReward = bind.GetComponent<RectTransform>("contentReward");
		tableCellCurrency = AddComponent<TableComponent<CellRogueCommonTxtImg>>();
		tableCellEnemyItem = AddComponent<TableComponent<CellRogueEnemyItem>>();
		tableCellIconBag = AddComponent<TableComponent<CellIconBag>>();
		btnBuffHelp.onClick.AddListener(OnClick_BuffHelp);
		LList lList = listCurrency;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddCurrency));
		LList lList2 = listReward;
		lList2.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onAddHandler, new Action<GameObject, int, bool>(OnAddRewardItem));
		LList lList3 = listEnemy;
		lList3.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList3.onAddHandler, new Action<GameObject, int, bool>(OnAddEnemyItem));
	}

	public override void Destroy()
	{
		base.Destroy();
		btnBuffHelp.onClick.RemoveAllListeners();
		LList lList = listCurrency;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddCurrency));
		LList lList2 = listReward;
		lList2.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList2.onAddHandler, new Action<GameObject, int, bool>(OnAddRewardItem));
		LList lList3 = listEnemy;
		lList3.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList3.onAddHandler, new Action<GameObject, int, bool>(OnAddEnemyItem));
	}

	private void OnClick_BuffHelp()
	{
	}

	private void OnAddCurrency(GameObject obj, int index, bool isAnim)
	{
		if (index >= 0 && index < tableData.rewardDisplayList.Count && tableData.rewardDisplayList.get_Item(index).Count == 3)
		{
			CellRogueCommonTxtImg cellRogueCommonTxtImg = tableCellCurrency.Spawn(obj, index);
			string value = TDWordsTable.GetData("rogue_getCurrencyText").words.value;
			int key = tableData.rewardDisplayList.get_Item(index).get_Item(1);
			int num = tableData.rewardDisplayList.get_Item(index).get_Item(2);
			cellRogueCommonTxtImg.SetContent(image: TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(key).icon[0] ?? string.Empty, content: num.ToString(), label: value);
		}
	}

	private void OnAddRewardItem(GameObject obj, int index, bool isAnim)
	{
		if (index >= 0 && index < tableData.firstPassRewardList.Count)
		{
			CellIconBag cellIconBag = tableCellIconBag.Spawn(obj, index);
			int t = tableData.firstPassRewardList.get_Item(index).get_Item(0);
			int t2 = tableData.firstPassRewardList.get_Item(index).get_Item(1);
			int value = tableData.firstPassRewardList.get_Item(index).get_Item(2);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", value);
			cellIconBag.scriptObject.DoAction("setGeneralContent", t, t2, luaTable);
			luaTable.Dispose();
		}
	}

	private void OnAddEnemyItem(GameObject obj, int index, bool isAnim)
	{
		if (index >= 0 && index < tableData.enemyList.Count)
		{
			CellRogueEnemyItem cellRogueEnemyItem = tableCellEnemyItem.Spawn(obj, index);
			cellRogueEnemyItem.SetEnemy(tableData.enemyList.get_Item(index), 10);
			cellRogueEnemyItem.OnClickCallback = OnClickEnemy;
		}
	}

	private void OnClickEnemy(CellRogueEnemyItem enemyItem)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("dungeonId", tableData.id);
		luaOptions.table.Set("entrustType", 6);
		luaOptions.table.Set("selectIndex", tableCellEnemyItem.IndexOf(enemyItem) + 1);
		UIManager.Open("pageEntrustEnemyDetail", luaOptions);
	}

	public void SetTableData(TDRogueActivity data)
	{
		tableData = data;
		listCurrency.totalCount = data.rewardDisplayList.Count;
		listCurrency.ReloadData();
		if (data.firstPassRewardList.Count > 0)
		{
			rectContentReward.gameObject.SetActive(value: true);
			listReward.totalCount = data.firstPassRewardList.Count;
			listReward.ReloadData();
		}
		else
		{
			rectContentReward.gameObject.SetActive(value: false);
		}
		listEnemy.totalCount = data.enemyList.Count;
		listEnemy.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectVerticalLayout);
	}
}
