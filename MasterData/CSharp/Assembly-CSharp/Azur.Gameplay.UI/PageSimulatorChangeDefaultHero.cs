using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using TMPro;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageSimulatorChangeDefaultHero")]
public class PageSimulatorChangeDefaultHero : Page, IEscSystem, IUISystem
{
	private const string BTN_CLOSE = "btn_close";

	private const string List_scrollHero = "scrollHero";

	private const string INPUT_search = "search";

	public LList slotSelectList;

	private List<CellItemInfo> m_heroList;

	private LButton m_BtnClose;

	private TMP_InputField searchField;

	public override void Created()
	{
		BindComponents();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_heroList = battleTeam.GetHeroList(searchField.text);
		slotSelectList.totalCount = m_heroList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
	}

	private void OnChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_heroList = battleTeam.GetHeroList(arg0);
		slotSelectList.totalCount = m_heroList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	private void BindComponents()
	{
		m_BtnClose = bind.GetComponent<LButton>("btn_close");
		slotSelectList = bind.GetComponent<LList>("scrollHero");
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

	private void OutMount()
	{
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void OnAddHeroItem(GameObject arg1, int arg2, bool arg3)
	{
		CellHeroItem componentInChildren = arg1.GetComponentInChildren<CellHeroItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_heroList.get_Item(arg2).id, OnClickDown);
		}
	}

	private void OnClickDown(int id)
	{
		if (id == 0)
		{
			return;
		}
		if (AzurWorld.playerMgr?.myPlayerUnitAdapter != null)
		{
			if (AzurWorld.playerMgr.myPlayerData.isMountMainControl)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("residual_code_pagesimulatorchangedefaulthero_01"));
				UIManager.Close(name);
				return;
			}
			BattleSimulatorManager.instance.defaultHeroId = id;
			Vector3 pos = Vector3.zero;
			if (EntityManager.ControllingEntity != null)
			{
				pos = EntityManager.ControllingEntity.entity.data.transform.position;
			}
			AzurWorld.playerMgr.myPlayerUnitAdapter.RefreshFormation(() =>
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("residual_code_pagesimulatorchangedefaulthero_02"));
				if (EntityManager.ControllingEntity != null && pos != Vector3.zero)
				{
					EntityManager.ControllingEntity.entity.data.SetPosition(pos);
				}
			});
		}
		UIManager.Close(name);
	}
}
