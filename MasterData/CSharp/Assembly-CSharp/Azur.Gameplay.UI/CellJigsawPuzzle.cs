using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellJigsawPuzzle : UIModule
{
	private const string IMG_BRICK = "img_brick";

	private const string PIPE_BLOCK_LIST = "PipeBlockList";

	private LImage m_imgBrick;

	private LList m_pipeBlockList;

	public JigsawPuzzle cellBlockData;

	private string m_TextureFormatString = "Assets/Arts/UI/Page/Pipepuzzle/tex_pipepuzzle_btn";

	private int posX = -1;

	private int posY = -1;

	private TableComponent<CellJigsawPuzzleBlock> m_TableJigsawBlock;

	private List<Vector2> posList = new List<Vector2>();

	private const float CELL_SIZE = 140f;

	private Vector2 m_centerOffset;

	private bool m_isSelected;

	private Vector2 m_cachedRotationCenter;

	private bool m_hasRotationCenterCache;

	private UnityAction m_SnapCheck;

	private UnityAction<CellJigsawPuzzle> m_OnDragEnd;

	private UnityAction<CellJigsawPuzzle> m_OnDragBegin;

	private UnityAction m_OnRotate;

	private bool m_isValid;

	private bool m_isPlaced;

	public bool isValid
	{
		get
		{
			return m_isValid;
		}
		set
		{
			m_isValid = value;
		}
	}

	public bool isPlaced
	{
		get
		{
			return m_isPlaced;
		}
		set
		{
			m_isPlaced = value;
			SetPlacedStatus();
		}
	}

	public bool IsSelected => m_isSelected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBrick = bind.GetComponent<LImage>("img_brick");
		m_pipeBlockList = bind.GetComponent<LList>("PipeBlockList");
	}

	private void SetPlacedStatus()
	{
		gameObject.GetComponent<RectTransform>().localScale = ((m_isSelected || m_isPlaced) ? 1f : 0.8f) * Vector3.one;
	}

	public override void Created()
	{
		LList pipeBlockList = m_pipeBlockList;
		pipeBlockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(pipeBlockList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddJigsawBlock));
		m_TableJigsawBlock = AddComponent<TableComponent<CellJigsawPuzzleBlock>>();
	}

	private void OnList_AddJigsawBlock(GameObject go, int index, bool isReload)
	{
		CellJigsawPuzzleBlock cellJigsawPuzzleBlock = m_TableJigsawBlock.Spawn(go, index);
		m_pipeBlockList.SetTableComponent(bAdd: true, index, cellJigsawPuzzleBlock);
		cellJigsawPuzzleBlock.InitData(cellBlockData, index, gameObject.transform, posList.get_Item(index) - m_centerOffset, m_OnRotate, m_SnapCheck);
		cellJigsawPuzzleBlock.SetOnDragBegin(OnDragBegin);
		cellJigsawPuzzleBlock.SetOnDragEnd(OnDragEnd);
	}

	private void OnDragBegin(Vector2 pos)
	{
		SetSelected(isSelected: true);
		m_OnDragBegin?.Invoke(this);
	}

	private void OnDragEnd(Vector2 pos)
	{
		SetSelected(isSelected: false);
		m_OnDragEnd?.Invoke(this);
	}

	public void InitData(JigsawPuzzle data, UnityAction snapCheck, UnityAction<CellJigsawPuzzle> onDragBegin, UnityAction<CellJigsawPuzzle> onDragEnd, UnityAction<CellJigsawPuzzle> onRotate)
	{
		cellBlockData = data;
		m_SnapCheck = snapCheck;
		m_OnDragBegin = onDragBegin;
		m_OnDragEnd = onDragEnd;
		m_OnRotate = () =>
		{
			onRotate(this);
		};
		Instantiate();
		SetSelected(isSelected: false);
	}

	private void Instantiate()
	{
		m_hasRotationCenterCache = false;
		gameObject.GetComponent<RectTransform>().anchoredPosition = cellBlockData.OriginPosition;
		posList = new List<Vector2>();
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if ((((int)cellBlockData.type >> 8 - i * 3 - j) & 1) == 1)
				{
					posList.Add(new Vector2(j, i));
				}
			}
		}
		ComputeCenterOffset();
		RefreshCells(posList.Count);
	}

	private void ComputeCenterOffset()
	{
		if (posList == null || posList.Count == 0)
		{
			m_centerOffset = Vector2.zero;
			return;
		}
		Vector2 zero = Vector2.zero;
		foreach (Vector2 pos in posList)
		{
			zero += pos;
		}
		m_centerOffset = zero / posList.Count;
	}

	private void RefreshCells(int count)
	{
		m_pipeBlockList.totalCount = count;
		m_pipeBlockList.ReloadData();
	}

	public IEnumerable<CellJigsawPuzzleBlock> GetPuzzleBlocks()
	{
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (item.Value is CellJigsawPuzzleBlock cellJigsawPuzzleBlock)
			{
				yield return cellJigsawPuzzleBlock;
			}
		}
	}

	public CellJigsawPuzzleBlock GetRotationCenterBlock()
	{
		Vector2 rotationCenterCell = GetRotationCenterCell();
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (item.Value is CellJigsawPuzzleBlock cellJigsawPuzzleBlock && posList.get_Item(cellJigsawPuzzleBlock.index) == rotationCenterCell)
			{
				return cellJigsawPuzzleBlock;
			}
		}
		return null;
	}

	public Vector2 GetBlockGridPos(CellJigsawPuzzleBlock block)
	{
		return posList.get_Item(block.index);
	}

	public void ResetToOriginPosition()
	{
		gameObject.GetComponent<RectTransform>().anchoredPosition = cellBlockData.OriginPosition;
		cellBlockData.CurrentPosition = cellBlockData.OriginPosition;
	}

	public void SnapRotationCenterToWorldPos(Vector3 targetWorldPos)
	{
		CellJigsawPuzzleBlock rotationCenterBlock = GetRotationCenterBlock();
		if (rotationCenterBlock != null)
		{
			RectTransform component = gameObject.GetComponent<RectTransform>();
			Vector3 vector = rotationCenterBlock.gameObject.GetComponent<RectTransform>().position - component.position;
			Vector3 position = targetWorldPos - vector;
			RectTransform rectTransform = component.parent as RectTransform;
			component.localPosition = rectTransform.InverseTransformPoint(position);
			cellBlockData.CurrentPosition = component.anchoredPosition;
		}
	}

	public void SetSelected(bool isSelected)
	{
		if (isSelected && m_isSelected != isSelected)
		{
			m_hasRotationCenterCache = false;
		}
		m_isSelected = isSelected;
		foreach (KeyValuePair<int, UIModule> item in m_pipeBlockList.tableComponent)
		{
			if (item.Value is CellJigsawPuzzleBlock cellJigsawPuzzleBlock)
			{
				cellJigsawPuzzleBlock.SetSelected(isSelected);
			}
		}
		gameObject.GetComponent<RectTransform>().localScale = ((m_isSelected || m_isPlaced) ? 1f : 0.8f) * Vector3.one;
		if (isSelected)
		{
			gameObject.transform.SetSiblingIndex(0);
		}
	}

	public Vector2 GetRotationCenterCell()
	{
		if (!m_hasRotationCenterCache)
		{
			m_cachedRotationCenter = CalculateRotationCenterCell();
			m_hasRotationCenterCache = true;
		}
		return m_cachedRotationCenter;
	}

	private Vector2 CalculateRotationCenterCell()
	{
		if (posList == null || posList.Count == 0)
		{
			return Vector2.zero;
		}
		float num = float.MaxValue;
		foreach (Vector2 pos in posList)
		{
			if (pos.y < num)
			{
				num = pos.y;
			}
		}
		float num2 = float.MaxValue;
		foreach (Vector2 pos2 in posList)
		{
			if (pos2.y == num && pos2.x < num2)
			{
				num2 = pos2.x;
			}
		}
		return new Vector2(num2, num);
	}

	public void RotateClockwise()
	{
		if (posList == null || posList.Count == 0)
		{
			return;
		}
		Vector2 rotationCenterCell = GetRotationCenterCell();
		float x = rotationCenterCell.x;
		float y = rotationCenterCell.y;
		List<Vector2> list = new List<Vector2>(posList.Count);
		foreach (Vector2 pos in posList)
		{
			list.Add(new Vector2(x - (pos.y - y), y + (pos.x - x)));
		}
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		foreach (Vector2 item in list)
		{
			if (item.x < num)
			{
				num = item.x;
			}
			if (item.y < num2)
			{
				num2 = item.y;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.set_Item(i, new Vector2(list.get_Item(i).x - num, list.get_Item(i).y - num2));
		}
		m_cachedRotationCenter = new Vector2(x - num, y - num2);
		Vector2 centerOffset = m_centerOffset;
		Vector2 zero = Vector2.zero;
		foreach (Vector2 item2 in list)
		{
			zero += item2;
		}
		Vector2 centerOffset2 = ((list.Count > 0) ? (zero / list.Count) : Vector2.zero);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(component.anchoredPosition.x + (num + centerOffset2.x - centerOffset.x) * 140f, component.anchoredPosition.y - (num2 + centerOffset2.y - centerOffset.y) * 140f);
		cellBlockData.CurrentPosition = component.anchoredPosition;
		posList = list;
		m_centerOffset = centerOffset2;
		m_pipeBlockList.ReloadData();
	}

	public void Reset()
	{
		Instantiate();
		cellBlockData.CurrentPosition = cellBlockData.OriginPosition;
		m_isValid = false;
		m_isPlaced = false;
		SetSelected(isSelected: false);
	}

	private string GetSpritePath()
	{
		string text = ((cellBlockData.type > (JigsawPuzzleType)0) ? "brick" : "darkbrick");
		return m_TextureFormatString + "_" + text + "_blank";
	}
}
