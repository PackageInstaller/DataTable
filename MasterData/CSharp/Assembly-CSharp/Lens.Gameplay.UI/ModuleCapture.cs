using System.Collections.Generic;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCapture : UIModule, IUpdateSystem
{
	private const string HUD_LIST = "hudList";

	private const string LEFT_LIST = "leftList";

	private const string RIGHT_LIST = "rightList";

	private LList m_hudList;

	private LList m_leftList;

	private LList m_rightList;

	private CanvasGroup m_canvasGroupL;

	private CanvasGroup m_canvasGroupR;

	private TableComponent<CellCatchHud> m_hudTable;

	private TableComponent<CellCatchLeftRightHud> m_leftTable;

	private TableComponent<CellCatchRightHud> m_rightTable;

	private readonly List<EntityHandle> m_hudDataList = new List<EntityHandle>();

	private readonly List<EntityHandle> m_leftDataList = new List<EntityHandle>();

	private readonly List<EntityHandle> m_rightDataList = new List<EntityHandle>();

	private int m_hudLoadIndex;

	private bool m_hudLoadComplete;

	private Tween m_tweenLeft;

	private Tween m_tweenRight;

	public override void BindComponent()
	{
		base.BindComponent();
		m_hudList = bind.Get<LList>("hudList");
		m_leftList = bind.Get<LList>("leftList");
		m_rightList = bind.Get<LList>("rightList");
		m_canvasGroupL = bind.GetComponent<CanvasGroup>("canvasGroupL");
		m_canvasGroupR = bind.GetComponent<CanvasGroup>("canvasGroupR");
	}

	public override void Created()
	{
		m_hudTable = AddComponent<TableComponent<CellCatchHud>>();
		m_leftTable = AddComponent<TableComponent<CellCatchLeftRightHud>>();
		m_rightTable = AddComponent<TableComponent<CellCatchRightHud>>();
		if (m_hudList != null)
		{
			m_hudList.onAddHandler = OnAddHudCell;
			m_hudList.onDeleteHandler = OnDeleteHudCell;
		}
		if (m_leftList != null)
		{
			m_leftList.onAddHandler = OnAddLeftCell;
			m_leftList.onDeleteHandler = OnDeleteLeftCell;
		}
		if (m_rightList != null)
		{
			m_rightList.onAddHandler = OnAddRightCell;
			m_rightList.onDeleteHandler = OnDeleteRightCell;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_hudLoadIndex = 0;
		m_hudLoadComplete = false;
		ClearAllListData();
		if (CheckCanShowPetList())
		{
			GenerateCurPetsList();
			PrepareHudData();
		}
		else
		{
			m_hudLoadComplete = true;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		KillTweens();
	}

	public void PreOpenCatch()
	{
		KillTweens();
		if (m_canvasGroupL != null)
		{
			m_canvasGroupL.alpha = 0f;
			m_tweenLeft = m_canvasGroupL.DOFade(1f, 0.5f).OnComplete(() =>
			{
				m_tweenLeft = null;
			});
		}
		if (m_canvasGroupR != null)
		{
			m_canvasGroupR.alpha = 0f;
			m_tweenRight = m_canvasGroupR.DOFade(1f, 0.5f).OnComplete(() =>
			{
				m_tweenRight = null;
			});
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (CheckCanShowPetList())
		{
			RefreshChangePet();
		}
		if (m_hudLoadComplete)
		{
			return;
		}
		if (m_hudDataList.Count <= 0)
		{
			PrepareHudData();
			if (m_hudDataList.Count <= 0)
			{
				m_hudLoadComplete = true;
				return;
			}
		}
		if (m_hudLoadIndex < m_hudDataList.Count)
		{
			m_hudLoadIndex++;
			if (m_hudList != null)
			{
				m_hudList.totalCount = m_hudLoadIndex;
				m_hudList.ReloadData();
			}
		}
		else
		{
			m_hudLoadComplete = true;
		}
	}

	private bool CheckCanShowPetList()
	{
		if (parent is Page page)
		{
			return string.Equals(page.name, "pageBattlePetCatch");
		}
		return false;
	}

	private void GenerateCurPetsList()
	{
		List<EntityHandle> source = AzurWorld.PetCatchManagerMgr?.GetSelectMonsterList();
		CopyMonsters(source, m_leftDataList);
		CopyMonsters(source, m_rightDataList);
		if (m_leftList != null)
		{
			m_leftList.totalCount = m_leftDataList.Count;
			m_leftList.ReloadData();
		}
		if (m_rightList != null)
		{
			m_rightList.totalCount = m_rightDataList.Count;
			m_rightList.ReloadData();
		}
	}

	private void PrepareHudData()
	{
		m_hudDataList.Clear();
		List<EntityHandle> list = AzurWorld.PetCatchManagerMgr?.GetSelectMonsterList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				m_hudDataList.Add(list.get_Item(i));
			}
		}
	}

	private void RefreshChangePet()
	{
		AzurWorld.PetCatchManagerMgr?.SortLeftAndRight();
		List<EntityHandle> monsters = AzurWorld.PetCatchManagerMgr?.GetLeftMonsterList();
		List<EntityHandle> monsters2 = AzurWorld.PetCatchManagerMgr?.GetRightMonsterList();
		ProcessMonsterList(monsters, m_leftDataList, m_leftTable);
		ProcessRightMonsterList(monsters2, m_rightDataList, m_rightTable);
	}

	private void ProcessRightMonsterList(List<EntityHandle> monsters, List<EntityHandle> petList, TableComponent<CellCatchRightHud> table)
	{
		if (petList == null || table == null)
		{
			return;
		}
		for (int i = 0; i < petList.Count; i++)
		{
			if (table.TryGetCell(i, out var cell) && cell != null)
			{
				EntityHandle target = petList.get_Item(i);
				bool isInMonsters = ContainsMonster(monsters, target);
				cell.ProcessPresence(isInMonsters);
			}
		}
	}

	private void ProcessMonsterList(List<EntityHandle> monsters, List<EntityHandle> petList, TableComponent<CellCatchLeftRightHud> table)
	{
		if (petList == null || table == null)
		{
			return;
		}
		for (int i = 0; i < petList.Count; i++)
		{
			if (table.TryGetCell(i, out var cell) && cell != null)
			{
				EntityHandle target = petList.get_Item(i);
				bool isInMonsters = ContainsMonster(monsters, target);
				cell.ProcessPresence(isInMonsters);
			}
		}
	}

	private static bool ContainsMonster(List<EntityHandle> monsters, EntityHandle target)
	{
		if (monsters == null || target == null)
		{
			return false;
		}
		for (int i = 0; i < monsters.Count; i++)
		{
			if (monsters.get_Item(i) == target)
			{
				return true;
			}
		}
		return false;
	}

	private void CopyMonsters(List<EntityHandle> source, List<EntityHandle> target)
	{
		target.Clear();
		if (source != null)
		{
			for (int i = 0; i < source.Count; i++)
			{
				target.Add(source.get_Item(i));
			}
		}
	}

	private void OnAddHudCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_hudDataList.Count)
		{
			m_hudTable.Spawn(go, index)?.SetMonster(m_hudDataList.get_Item(index));
		}
	}

	private void OnDeleteHudCell(GameObject go, int index, bool isAnim)
	{
		m_hudTable.Despawn(index);
	}

	private void OnAddLeftCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_leftDataList.Count)
		{
			m_leftTable.Spawn(go, index)?.SetMonster(m_leftDataList.get_Item(index));
		}
	}

	private void OnDeleteLeftCell(GameObject go, int index, bool isAnim)
	{
		m_leftTable.Despawn(index);
	}

	private void OnAddRightCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_rightDataList.Count)
		{
			m_rightTable.Spawn(go, index)?.SetMonster(m_rightDataList.get_Item(index));
		}
	}

	private void OnDeleteRightCell(GameObject go, int index, bool isAnim)
	{
		m_rightTable.Despawn(index);
	}

	private void ClearAllListData()
	{
		m_hudDataList.Clear();
		m_leftDataList.Clear();
		m_rightDataList.Clear();
		if (m_hudList != null)
		{
			m_hudList.totalCount = 0;
			m_hudList.ReloadData();
		}
		if (m_leftList != null)
		{
			m_leftList.totalCount = 0;
			m_leftList.ReloadData();
		}
		if (m_rightList != null)
		{
			m_rightList.totalCount = 0;
			m_rightList.ReloadData();
		}
	}

	private void KillTweens()
	{
		if (m_tweenLeft != null)
		{
			m_tweenLeft.Kill();
			m_tweenLeft = null;
		}
		if (m_tweenRight != null)
		{
			m_tweenRight.Kill();
			m_tweenRight = null;
		}
	}
}
