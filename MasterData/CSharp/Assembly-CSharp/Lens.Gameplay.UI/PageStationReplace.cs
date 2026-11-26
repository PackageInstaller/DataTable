using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageStationReplace")]
public class PageStationReplace : Page
{
	private LTextMeshProUGUI m_curStationPetNumText;

	private LTextMeshProUGUI m_maxStationPetNumText;

	private LGridView m_homeHubCellPixelPetGridView;

	private TableComponent<CellPixelPet> m_homeHubCellPixelPetGridViewTableComponent;

	private RectTransform m_replaceStationCellPixelPetRectTrans;

	private RectTransform m_beReplacedStationCellPixelPetRectTrans;

	private LButton m_closeBtn;

	private LButton m_confirmBtn;

	private ulong m_replaceStationPetGuid;

	private ulong m_beReplacedStationPetGuid;

	private CellPixelPet m_replaceCellPixelPet;

	private CellPixelPet m_beReplacedCellPixelPet;

	private LuaFunction m_callbackLuaFunction;

	private Dictionary<int, CellPixelPet> m_index2cellPixelPetDic;

	public override void Created()
	{
		m_curStationPetNumText = bind.GetComponent<LTextMeshProUGUI>("curStationPetNumText");
		m_maxStationPetNumText = bind.GetComponent<LTextMeshProUGUI>("maxStationPetNumText");
		m_homeHubCellPixelPetGridView = bind.GetComponent<LGridView>("homeHubCellPixelPetGridView");
		m_homeHubCellPixelPetGridView.cellOnUseDelegate = OnGridViewAddCell;
		m_homeHubCellPixelPetGridViewTableComponent = AddComponent<TableComponent<CellPixelPet>>();
		m_replaceStationCellPixelPetRectTrans = bind.GetComponent<RectTransform>("replaceStationCellPixelPetRectTrans");
		m_beReplacedStationCellPixelPetRectTrans = bind.GetComponent<RectTransform>("beReplacedStationCellPixelPetRectTrans");
		m_closeBtn = bind.GetComponent<LButton>("closeBtn");
		m_closeBtn.onClick.AddListener(OnClickCloseBtn);
		m_confirmBtn = bind.GetComponent<LButton>("confirmBtn");
		m_confirmBtn.onClick.AddListener(OnClickConfirmBtn);
		m_replaceStationPetGuid = 0uL;
		m_beReplacedStationPetGuid = 0uL;
		m_replaceCellPixelPet = UIEntityRegistry.CreateAndAddEntity<CellPixelPet, GameObject>(m_replaceStationCellPixelPetRectTrans.gameObject, this);
		m_beReplacedCellPixelPet = UIEntityRegistry.CreateAndAddEntity<CellPixelPet, GameObject>(m_beReplacedStationCellPixelPetRectTrans.gameObject, this);
		m_callbackLuaFunction = null;
		m_index2cellPixelPetDic = new Dictionary<int, CellPixelPet>();
	}

	public override void OnClose()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_replaceCellPixelPet);
		m_replaceCellPixelPet = null;
		UIEntityRegistry.ReleaseAndRemoveEntity(m_beReplacedCellPixelPet);
		m_beReplacedCellPixelPet = null;
		m_callbackLuaFunction = null;
		m_index2cellPixelPetDic.Clear();
		m_index2cellPixelPetDic = null;
		m_curStationPetNumText.text = null;
		m_curStationPetNumText = null;
		m_maxStationPetNumText.text = null;
		m_maxStationPetNumText = null;
		m_homeHubCellPixelPetGridView = null;
		m_homeHubCellPixelPetGridViewTableComponent.Clear();
		m_homeHubCellPixelPetGridViewTableComponent = null;
		m_replaceStationCellPixelPetRectTrans = null;
		m_beReplacedStationCellPixelPetRectTrans = null;
		m_closeBtn.onClick.RemoveAllListeners();
		m_closeBtn = null;
		m_confirmBtn.onClick.RemoveAllListeners();
		m_confirmBtn = null;
	}

	public override void OnPreOpen()
	{
		if (options is LuaUIOptions luaUIOptions)
		{
			m_replaceStationPetGuid = luaUIOptions.Get<ulong>("replaceStationPetGuid");
			m_callbackLuaFunction = luaUIOptions.Get<LuaFunction>("confirmCallback");
		}
		if (m_replaceStationPetGuid == 0L)
		{
			MJLog.LogError("家园中枢快速替换界面参数异常");
			UIManager.Close(name);
			return;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("filterType", 4);
		m_replaceCellPixelPet.SetPetDataContent(m_replaceStationPetGuid, luaTable);
		m_beReplacedStationCellPixelPetRectTrans.gameObject.SetActive(value: false);
		m_homeHubCellPixelPetGridView.totalCount = StoreManager.GetStore<HomeStore>().HomeHubStationedPetGuidReadOnlyList.Count;
		m_homeHubCellPixelPetGridView.ReloadData();
		m_curStationPetNumText.text = StoreManager.GetStore<HomeStore>().HomeHubStationedPetGuidReadOnlyList.Count.ToString();
		m_maxStationPetNumText.text = StoreManager.GetStore<HomeStore>().HomeHubStationedPetGuidReadOnlyList.Count.ToString();
	}

	public override void OnOpen()
	{
	}

	private void OnClickGridViewCellPixelPet(ulong selectCellPetGuid, int selectCellIndex)
	{
		m_beReplacedStationCellPixelPetRectTrans.gameObject.SetActive(value: true);
		foreach (KeyValuePair<int, CellPixelPet> item in m_index2cellPixelPetDic)
		{
			int key = item.Key;
			item.Value.SetGifPlay(key == selectCellIndex);
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("filterType", 4);
		m_beReplacedCellPixelPet.SetPetDataContent(selectCellPetGuid, luaTable);
		m_beReplacedCellPixelPet.SetGifPlay(isPlay: true);
		m_beReplacedStationPetGuid = selectCellPetGuid;
	}

	private void OnClickCloseBtn()
	{
		UIManager.Close(name);
	}

	private void OnClickConfirmBtn()
	{
		if (m_beReplacedStationPetGuid != 0L)
		{
			m_callbackLuaFunction?.Action(m_beReplacedStationPetGuid);
			UIManager.Close(name);
		}
	}

	private void OnGridViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int index = cell.id;
		CellPixelPet cellPixelPet = m_homeHubCellPixelPetGridViewTableComponent.Spawn(cell.gameObject, index);
		ulong petGuid = StoreManager.GetStore<HomeStore>().HomeHubStationedPetGuidReadOnlyList.get_Item(index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("filterType", 4);
		luaTable.Set<string, Action>("callback", () =>
		{
			OnClickGridViewCellPixelPet(petGuid, index);
		});
		cellPixelPet.SetPetDataContent(petGuid, luaTable);
		m_index2cellPixelPetDic.set_Item(index, cellPixelPet);
		if (index == StoreManager.GetStore<HomeStore>().HomeHubStationedPetGuidReadOnlyList.Count - 1)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_homeHubCellPixelPetGridView.transform.GetComponent<RectTransform>());
		}
	}
}
