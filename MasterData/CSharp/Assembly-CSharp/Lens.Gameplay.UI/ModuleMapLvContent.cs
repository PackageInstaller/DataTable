using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMapLvContent : UIModule
{
	private struct MapLvFactorGeneCellData
	{
		public int GeneId;

		public bool IsRemoved;
	}

	private const string GO_ONECONTENT = "go_onecontent";

	private const string GO_TwoCONTENT = "go_twocontent";

	private const string ON_OneROW_ENEMY = "oneMapLvRow_Enemy";

	private const string ON_OneROW_POTENTIAL = "oneMapLvRow_Potential";

	private const string ON_ROW_ENEMY = "onMapLvRow_Enemy";

	private const string ON_ROW_POTENTIAL = "onMapLvRow_Potential";

	private const string ON_ROW_FACTOR = "onMapLvRow_Factor";

	private const string ON_ROW_ECOLOGY = "onMapLvRow_Ecology";

	private const string ON_ROW_GO_TYPEINFO = "go_typeInfo";

	private const string ON_ROW_GO_QUALITYLINFO = "go_QualityInfo";

	private const string SCROLL_CONTENT = "scrollContent";

	private GameObjectBinderWrapBool m_go_onecontent;

	private GameObjectBinderWrapBool m_go_twocontent;

	private GameObjectBinderWrapBool m_go_typeInfo;

	private GameObjectBinderWrapBool m_go_QualityInfo;

	private RectTransformBinderWrapVector2 m_scrollContent;

	private ModuleMapLvCompareRow m_rowOneEnemy;

	private ModuleMapLvCompareRow m_rowOnePotential;

	private ModuleMapLvCompareRow m_rowEnemy;

	private ModuleMapLvCompareRow m_rowPotential;

	private ModuleMapLvCompareRow m_rowFactor;

	private ModuleMapLvCompareRow m_rowEcology;

	private TableComponent<CellPetNewGene> m_tableFactor;

	private TableComponent<MapLvPetEcologyCell> m_tableEcologyPet;

	private readonly List<MapLvFactorGeneCellData> m_factorGeneData = new List<MapLvFactorGeneCellData>();

	private readonly List<MapLvPetEcologyCellData> m_ecologyPetData = new List<MapLvPetEcologyCellData>();

	private const string L_LIST_FACTOR = "lList_Factor";

	private const string L_LIST_ECOLOGY_PET = "lList_EcologyPet";

	private LList m_listFactor;

	private LList m_listEcologyPet;

	public override void BindComponent()
	{
		base.BindComponent();
		m_go_onecontent = new GameObjectBinderWrapBool("go_onecontent", bind);
		m_go_twocontent = new GameObjectBinderWrapBool("go_twocontent", bind);
		m_go_typeInfo = new GameObjectBinderWrapBool("go_typeInfo", bind);
		m_go_QualityInfo = new GameObjectBinderWrapBool("go_QualityInfo", bind);
		m_listFactor = bind.GetComponent<LList>("lList_Factor");
		m_listEcologyPet = bind.GetComponent<LList>("lList_EcologyPet");
		m_scrollContent = new RectTransformBinderWrapVector2("scrollContent", bind);
		m_tableFactor = AddComponent<TableComponent<CellPetNewGene>>();
		m_tableEcologyPet = AddComponent<TableComponent<MapLvPetEcologyCell>>();
		if (m_listFactor != null)
		{
			LList listFactor = m_listFactor;
			listFactor.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listFactor.onAddHandler, new Action<GameObject, int, bool>(OnAddFactorCell));
		}
		if (m_listEcologyPet != null)
		{
			LList listEcologyPet = m_listEcologyPet;
			listEcologyPet.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listEcologyPet.onAddHandler, new Action<GameObject, int, bool>(OnAddEcologyPetCell));
		}
		m_rowOneEnemy = AddCompareRow("oneMapLvRow_Enemy");
		m_rowOnePotential = AddCompareRow("oneMapLvRow_Potential");
		m_rowEnemy = AddCompareRow("onMapLvRow_Enemy");
		m_rowPotential = AddCompareRow("onMapLvRow_Potential");
		m_rowFactor = AddCompareRow("onMapLvRow_Factor");
		m_rowEcology = AddCompareRow("onMapLvRow_Ecology");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_listFactor != null)
		{
			LList listFactor = m_listFactor;
			listFactor.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listFactor.onAddHandler, new Action<GameObject, int, bool>(OnAddFactorCell));
		}
		if (m_listEcologyPet != null)
		{
			LList listEcologyPet = m_listEcologyPet;
			listEcologyPet.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listEcologyPet.onAddHandler, new Action<GameObject, int, bool>(OnAddEcologyPetCell));
		}
		RemoveCompareRow("oneMapLvRow_Enemy");
		RemoveCompareRow("oneMapLvRow_Potential");
		RemoveCompareRow("onMapLvRow_Enemy");
		RemoveCompareRow("onMapLvRow_Potential");
		RemoveCompareRow("onMapLvRow_Factor");
		RemoveCompareRow("onMapLvRow_Ecology");
	}

	private ModuleMapLvCompareRow AddCompareRow(string bindingKey)
	{
		GameObject gameObject = bind.Get<UIBinding>(bindingKey)?.gameObject;
		if (gameObject == null)
		{
			return null;
		}
		return AddModuleMulti<ModuleMapLvCompareRow, GameObject>(this, gameObject);
	}

	private void RemoveCompareRow(string bindingKey)
	{
		GameObject gameObject = bind.Get<UIBinding>(bindingKey)?.gameObject;
		if (gameObject != null)
		{
			RemoveModuleMulti<ModuleMapLvCompareRow>(gameObject);
		}
	}

	public override void Created()
	{
	}

	public void RefreshFromTables(int mapId, int difficultLv)
	{
		if (WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(mapId, difficultLv, out var row))
		{
			int minDifficultLv = WorldMapLvDifficultyContentUtil.GetMinDifficultLv(mapId);
			bool flag = difficultLv == minDifficultLv;
			m_go_onecontent.Value = flag;
			m_go_twocontent.Value = !flag;
			if (flag)
			{
				RefreshEnemyCompareRowOne(row);
				RefreshPotentialCompareRowOne(row);
			}
			else
			{
				bool hasPrev = WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(mapId, difficultLv - 1, out var row2);
				RefreshEnemyCompareRow(row, hasPrev, row2);
				RefreshPotentialCompareRow(row, hasPrev, row2);
				RefreshFactorSection(row, hasPrev, row2, difficultLv);
				RefreshEcologySection(row, hasPrev, row2, difficultLv);
			}
			ResetScrollContent();
		}
	}

	private void ResetScrollContent()
	{
		m_scrollContent.Value = Vector2.zero;
	}

	private void RefreshEnemyCompareRowOne(TDWorldDifficultyCity cur)
	{
		string valueText = cur.desc.value ?? string.Empty;
		ModuleMapLvCompareRow rowOneEnemy = m_rowOneEnemy;
		if (rowOneEnemy != null)
		{
			MapLvCompareRowViewData data = new MapLvCompareRowViewData
			{
				ValueText = valueText,
				IconPath = null,
				Arrow = MapLvCompareRowArrow.None
			};
			rowOneEnemy.SetData(in data);
		}
	}

	private void RefreshPotentialCompareRowOne(TDWorldDifficultyCity cur)
	{
		_ = cur.petAbilityTop[0];
		ModuleMapLvCompareRow rowOnePotential = m_rowOnePotential;
		if (rowOnePotential != null)
		{
			MapLvCompareRowViewData data = new MapLvCompareRowViewData
			{
				Title = TDWordsTable.Get("ui_notice_world_difficulty_change2"),
				ValueText = null,
				IconPath = null,
				Arrow = MapLvCompareRowArrow.Up
			};
			rowOnePotential.SetData(in data);
		}
	}

	private void RefreshEnemyCompareRow(TDWorldDifficultyCity cur, bool hasPrev, TDWorldDifficultyCity prev)
	{
		string text = cur.desc.value ?? string.Empty;
		string b = (hasPrev ? (prev.desc.value ?? string.Empty) : string.Empty);
		ModuleMapLvCompareRow rowEnemy = m_rowEnemy;
		if (rowEnemy != null)
		{
			MapLvCompareRowViewData data = new MapLvCompareRowViewData
			{
				ValueText = text,
				IconPath = null,
				Arrow = ((hasPrev && !string.Equals(text, b, StringComparison.Ordinal)) ? MapLvCompareRowArrow.Up : MapLvCompareRowArrow.None)
			};
			rowEnemy.SetData(in data);
		}
	}

	private void RefreshPotentialCompareRow(TDWorldDifficultyCity cur, bool hasPrev, TDWorldDifficultyCity prev)
	{
		ModuleMapLvCompareRow rowPotential = m_rowPotential;
		if (rowPotential != null)
		{
			MapLvCompareRowViewData data = new MapLvCompareRowViewData
			{
				Title = TDWordsTable.Get("ui_notice_world_difficulty_change2"),
				ValueText = null,
				IconPath = null,
				Arrow = MapLvCompareRowArrow.Up
			};
			rowPotential.SetData(in data);
		}
	}

	private void RefreshFactorSection(TDWorldDifficultyCity cur, bool hasPrev, TDWorldDifficultyCity prev, int difficultLv)
	{
		HashSet<int> hashSet = WorldMapLvDifficultyContentUtil.CollectGeneIdsFromDnaPoolList(cur.dnaPoolList);
		HashSet<int> hashSet2 = (hasPrev ? WorldMapLvDifficultyContentUtil.CollectGeneIdsFromDnaPoolList(prev.dnaPoolList) : new HashSet<int>());
		List<int> list = new List<int>();
		foreach (int item in hashSet)
		{
			if (!hashSet2.Contains(item))
			{
				list.Add(item);
			}
		}
		list.Sort();
		List<int> list2 = new List<int>();
		foreach (int item2 in hashSet2)
		{
			if (!hashSet.Contains(item2))
			{
				list2.Add(item2);
			}
		}
		list2.Sort();
		MapLvTabDataBuilder.RomanNumeralForDifficultLv(difficultLv);
		ModuleMapLvCompareRow rowFactor = m_rowFactor;
		if (rowFactor != null)
		{
			MapLvCompareRowViewData data = new MapLvCompareRowViewData
			{
				Title = TDWordsTable.Get("ui_notice_world_difficulty_change3"),
				ValueText = "",
				IconPath = null,
				Arrow = ((list.Count > 0) ? MapLvCompareRowArrow.Up : ((list2.Count > 0) ? MapLvCompareRowArrow.Down : MapLvCompareRowArrow.None))
			};
			rowFactor.SetData(in data);
		}
		m_factorGeneData.Clear();
		foreach (int item3 in list)
		{
			m_factorGeneData.Add(new MapLvFactorGeneCellData
			{
				GeneId = item3,
				IsRemoved = false
			});
		}
		foreach (int item4 in list2)
		{
			m_factorGeneData.Add(new MapLvFactorGeneCellData
			{
				GeneId = item4,
				IsRemoved = true
			});
		}
		m_go_QualityInfo.Value = m_factorGeneData.Count > 0;
		ReloadFactorList(m_listFactor, m_factorGeneData.Count);
	}

	private void RefreshEcologySection(TDWorldDifficultyCity cur, bool hasPrev, TDWorldDifficultyCity prev, int difficultLv)
	{
		List<int> list = WorldMapLvDifficultyContentUtil.ReadAddPetIds(cur);
		List<int> list2 = (hasPrev ? WorldMapLvDifficultyContentUtil.ReadAddPetIds(prev) : new List<int>());
		HashSet<int> hashSet = new HashSet<int>(list2);
		HashSet<int> hashSet2 = new HashSet<int>(list);
		List<int> list3 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			if (!hashSet.Contains(list.get_Item(i)))
			{
				list3.Add(list.get_Item(i));
			}
		}
		list3.Sort();
		List<int> list4 = new List<int>();
		for (int j = 0; j < list2.Count; j++)
		{
			if (!hashSet2.Contains(list2.get_Item(j)))
			{
				list4.Add(list2.get_Item(j));
			}
		}
		list4.Sort();
		bool flag = list3.Count > 0;
		bool flag2 = list4.Count > 0;
		string arg = MapLvTabDataBuilder.RomanNumeralForDifficultLv(difficultLv);
		ModuleMapLvCompareRow rowEcology = m_rowEcology;
		if (rowEcology != null)
		{
			MapLvCompareRowViewData data = new MapLvCompareRowViewData
			{
				Title = TDWordsTable.Get("ui_notice_world_difficulty_change4"),
				ValueText = TDWordsTable.Get("maplv_difficulty_kibo_change", arg),
				IconPath = null,
				Arrow = (flag ? MapLvCompareRowArrow.Up : (flag2 ? MapLvCompareRowArrow.Down : MapLvCompareRowArrow.None))
			};
			rowEcology.SetData(in data);
		}
		m_ecologyPetData.Clear();
		foreach (int item in list3)
		{
			AppendEcologyPetCellData(item);
		}
		foreach (int item2 in list4)
		{
			AppendEcologyPetCellData(item2);
		}
		m_go_typeInfo.Value = m_ecologyPetData.Count > 0;
		ReloadPetList();
	}

	private void AppendEcologyPetCellData(int petId)
	{
		string petSmallIconPath = WorldMapLvDifficultyContentUtil.GetPetSmallIconPath(petId);
		bool flag = LuaShitManager.L_CatalogStore.DoFunc<int, bool>("isGetPet", petId);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId, showErrorTips: false);
		string petName = ((data.rowOffset != 0 && data.name != null) ? data.name.value : string.Empty);
		m_ecologyPetData.Add(new MapLvPetEcologyCellData
		{
			IconPath = (petSmallIconPath ?? string.Empty),
			PetName = petName,
			ShowLocked = !flag
		});
	}

	private static void ReloadFactorList(LList list, int count)
	{
		if (!(list == null))
		{
			list.totalCount = count;
			list.ReloadData(isReload: true);
		}
	}

	private void ReloadPetList()
	{
		if (!(m_listEcologyPet == null))
		{
			m_listEcologyPet.totalCount = m_ecologyPetData.Count;
			m_listEcologyPet.ReloadData();
		}
	}

	private void OnAddFactorCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_factorGeneData.Count)
		{
			CellPetNewGene cellPetNewGene = m_tableFactor.Spawn(go, index);
			MapLvFactorGeneCellData mapLvFactorGeneCellData = m_factorGeneData.get_Item(index);
			cellPetNewGene.RefreshDataWithSkillId(mapLvFactorGeneCellData.GeneId, mapLvFactorGeneCellData.IsRemoved);
		}
	}

	private void OnAddEcologyPetCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_ecologyPetData.Count)
		{
			m_tableEcologyPet.Spawn(go, index).SetData(m_ecologyPetData.get_Item(index));
		}
	}
}
