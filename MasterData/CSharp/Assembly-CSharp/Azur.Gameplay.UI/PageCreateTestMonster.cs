using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using TMPro;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageCreateTestMonster")]
public class PageCreateTestMonster : Page, IEscSystem, IUISystem
{
	public class SimulatorMonsterInfo
	{
		public int id;

		public string name;
	}

	private const string BTN_CLOSE = "btn_close";

	private const string Scroll_PET = "scrollMonster";

	private const string INPUT_search = "search";

	private const string INPUT_lv = "inputLv";

	public LList slotSelectList;

	private List<SimulatorMonsterInfo> m_monsterList;

	private LButton m_BtnClose;

	private TMP_InputField searchField;

	private TMP_InputField lvField;

	public override void Created()
	{
		BindComponents();
		m_monsterList = new List<SimulatorMonsterInfo>();
		GetPetList(searchField.text, m_monsterList);
		slotSelectList.totalCount = m_monsterList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddMonsterItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
	}

	public void GetPetList(string searchText, List<SimulatorMonsterInfo> results)
	{
		if (results == null)
		{
			return;
		}
		results.Clear();
		results.Add(new SimulatorMonsterInfo
		{
			id = 0,
			name = "空"
		});
		bool flag = false;
		foreach (KeyValuePair<int, TDEnemy> item in TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance())
		{
			TDEnemy value = item.Value;
			string value2 = value.name.value;
			if (string.IsNullOrEmpty(searchText) || value2.Contains(searchText) || value.id.ToString().Contains(searchText))
			{
				results.Add(new SimulatorMonsterInfo
				{
					id = value.id,
					name = value2
				});
			}
		}
	}

	private void OnChange(string arg0)
	{
		GetPetList(arg0, m_monsterList);
		slotSelectList.totalCount = m_monsterList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	private void BindComponents()
	{
		m_BtnClose = bind.GetComponent<LButton>("btn_close");
		slotSelectList = bind.GetComponent<LList>("scrollMonster");
		searchField = bind.GetComponent<TMP_InputField>("search");
		lvField = bind.GetComponent<TMP_InputField>("inputLv");
		m_BtnClose?.onClick.AddListener(OnEsc);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		m_BtnClose?.onClick.RemoveListener(OnEsc);
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void OnAddMonsterItem(GameObject arg1, int arg2, bool arg3)
	{
		CellBaseItem componentInChildren = arg1.GetComponentInChildren<CellBaseItem>();
		if (!(componentInChildren == null))
		{
			int mountId = m_monsterList.get_Item(arg2).id;
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnClickDown(mountId);
			});
			componentInChildren.txt_name.text = m_monsterList.get_Item(arg2).name;
		}
	}

	private void OnClickDown(int id)
	{
		if (id != 0)
		{
			SimulatorPlayerUnitAdapter obj = AzurWorld.playerMgr.myPlayerUnitAdapter as SimulatorPlayerUnitAdapter;
			obj.RefreshKiBoTransformData(1uL, id, string.IsNullOrEmpty(lvField.text) ? 1 : int.Parse(lvField.text));
			obj.SwitchToKiBoTransformMainControl();
			UIManager.Close(name);
		}
	}
}
