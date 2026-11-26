using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleChangeBg : UIModule
{
	protected const string ANIM_PLAYER = "animPlayer";

	protected const string ANIM_ROOT = "animRoot";

	protected const string LIST_BG = "list_bg";

	protected LAnimationChainPlayer m_animPlayer;

	protected Animation m_animRoot;

	protected LList m_listBg;

	private TableComponent<CellChangeBg> m_cellComp;

	private List<int> m_BgList = new List<int>();

	private int m_SelectIndex;

	private ESystemOnshelveKey m_SystemOnShelveKey;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animPlayer = bind.GetComponent<LAnimationChainPlayer>("animPlayer");
		m_animRoot = bind.GetComponent<Animation>("animRoot");
		m_listBg = bind.GetComponent<LList>("list_bg");
	}

	public override void Created()
	{
		m_cellComp = AddComponent<TableComponent<CellChangeBg>>();
		m_listBg.transform.DestroyChildren();
		LList listBg = m_listBg;
		listBg.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listBg.onAddHandler, new Action<GameObject, int, bool>(OnAddHandler));
		LList listBg2 = m_listBg;
		listBg2.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listBg2.onAddHandler, new Action<GameObject, int, bool>(OnAddHandler));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SetUpList();
	}

	private void SetUpList()
	{
		m_BgList.Clear();
		if (m_SystemOnShelveKey != ESystemOnshelveKey.None)
		{
			foreach (TDClothingWardrobeScene item in TDClothingWardrobeSceneTable.GetFilteredListByOnShelveKey((int)m_SystemOnShelveKey))
			{
				m_BgList.Add(item.id);
			}
		}
		else
		{
			foreach (KeyValuePair<int, TDClothingWardrobeScene> item2 in TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance())
			{
				m_BgList.Add(item2.Key);
			}
		}
		if (m_SystemOnShelveKey == ESystemOnshelveKey.Wardrobe)
		{
			m_BgList.Sort((int a, int b) => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(a).wardrobeOrder - TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(b).wardrobeOrder);
		}
		else
		{
			m_BgList.Sort((int a, int b) => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(a).clothingOrder - TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(b).clothingOrder);
		}
		m_SelectIndex = 0;
		m_listBg.totalCount = m_BgList.Count;
		m_listBg.ReloadData();
	}

	private void OnAddHandler(GameObject go, int index, bool isAnim)
	{
		CellChangeBg cellChangeBg = m_cellComp.Spawn(go, index);
		cellChangeBg.SetClickCallback(OnItemClicked);
		cellChangeBg.SetData(index, m_BgList.get_Item(index));
		cellChangeBg.SetSelect(m_SelectIndex == index);
	}

	private int GetBgIndex(int bgId)
	{
		for (int i = 0; i < m_BgList.Count; i++)
		{
			if (m_BgList.get_Item(i) == bgId)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnItemClicked(int bgId)
	{
		UpdateSelectIndex(GetBgIndex(bgId));
		if (parent is PageHeroClothing pageHeroClothing)
		{
			pageHeroClothing.ChangeBg(bgId);
		}
		if (parent is PageCustomPlayer pageCustomPlayer)
		{
			pageCustomPlayer.ChangeBg(bgId);
		}
		if (parent is PageCustomClothes pageCustomClothes)
		{
			pageCustomClothes.ChangeBg(bgId);
		}
	}

	private void UpdateSelectIndex(int newIndex)
	{
		if (m_SelectIndex >= 0 && m_cellComp.TryGetCell(m_SelectIndex, out var cell))
		{
			cell.SetSelect(select: false);
		}
		m_SelectIndex = newIndex;
		if (m_cellComp.TryGetCell(newIndex, out var cell2))
		{
			cell2.SetSelect(select: true);
		}
	}

	public void SetSystemOnShelveKey(ESystemOnshelveKey key)
	{
		m_SystemOnShelveKey = key;
		SetUpList();
	}

	public void SetVisible(bool bVisble)
	{
		if (bVisble)
		{
			gameObject.SetActive(value: true);
			AnimPlay root = new AnimPlay(m_animRoot, "anim_modulechangebg_in", 0f, null);
			m_animPlayer.PlayAnimChain(root);
		}
		else
		{
			AnimPlay root2 = new AnimPlay(m_animRoot, "anim_modulechangebg_out", 0f, () =>
			{
				gameObject.SetActive(value: false);
			});
			m_animPlayer.PlayAnimChain(root2);
		}
	}
}
