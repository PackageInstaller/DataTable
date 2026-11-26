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

[CSPage("PageTestCreatePet")]
public class PageTestCreatePet : Page, IEscSystem, IUISystem
{
	public class SimulatorPetInfo
	{
		public int id;

		public string name;
	}

	private const string BTN_CLOSE = "btn_close";

	private const string Scroll_PET = "scrollPet";

	private const string INPUT_search = "search";

	public LList slotSelectList;

	private List<SimulatorPetInfo> m_petList;

	private LButton m_BtnClose;

	private TMP_InputField searchField;

	public override void Created()
	{
		BindComponents();
		m_petList = new List<SimulatorPetInfo>();
		GetPetList(searchField.text, m_petList);
		slotSelectList.totalCount = m_petList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPetItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
	}

	public void GetPetList(string searchText, List<SimulatorPetInfo> results)
	{
		if (results == null)
		{
			return;
		}
		results.Clear();
		results.Add(new SimulatorPetInfo
		{
			id = 0,
			name = "空"
		});
		bool flag = false;
		foreach (KeyValuePair<int, TDPet> item in TDBaseTable<TDPetTable, TDPet, int>.GetInstance())
		{
			TDPet value = item.Value;
			string value2 = value.name.value;
			if (string.IsNullOrEmpty(searchText) || value2.Contains(searchText) || value.id.ToString().Contains(searchText))
			{
				results.Add(new SimulatorPetInfo
				{
					id = value.id,
					name = value2
				});
			}
		}
	}

	private void OnChange(string arg0)
	{
		GetPetList(arg0, m_petList);
		slotSelectList.totalCount = m_petList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	private void BindComponents()
	{
		m_BtnClose = bind.GetComponent<LButton>("btn_close");
		slotSelectList = bind.GetComponent<LList>("scrollPet");
		searchField = bind.GetComponent<TMP_InputField>("search");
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

	private void OnAddPetItem(GameObject arg1, int arg2, bool arg3)
	{
		CellBaseItem componentInChildren = arg1.GetComponentInChildren<CellBaseItem>();
		if (!(componentInChildren == null))
		{
			int mountId = m_petList.get_Item(arg2).id;
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnClickDown(mountId);
			});
			componentInChildren.txt_name.text = m_petList.get_Item(arg2).name;
		}
	}

	private void OnClickDown(int id)
	{
		if (id != 0)
		{
			(AzurWorld.playerMgr.myPlayerUnitAdapter as SimulatorPlayerUnitAdapter).SwitchToKiBoMainControl(id);
			UIManager.Close(name);
		}
	}
}
