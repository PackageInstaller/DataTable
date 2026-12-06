using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using Unity.Mathematics;
using UnityEngine;

public class UI_CircuitDungeon : UIBase
{
	public UILabel label_title;

	public UINode_CircuitCell[] circuitCells;

	public UIGrid grid_cells;

	private Ctrl_CircuitActivity ctrl_CircuitActivity;

	private GameData_CircuitDungeon _circuitDungeon;

	private UINode_CircuitCell _startCell;

	private UINode_CircuitCell _lastCell;

	private bool _startLink;

	private List<UINode_CircuitCell> _linkCellList = new List<UINode_CircuitCell>();

	private Dictionary<int, List<UINode_CircuitCell>> _dictSuccessCellList = new Dictionary<int, List<UINode_CircuitCell>>();

	private List<int> _linkTargetList = new List<int>();

	public override void Init()
	{
		base.Init();
		ctrl_CircuitActivity = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CircuitActivity>();
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(Callback_TouchBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchEnd>(Callback_TouchEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchMove>(Callback_TouchMove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitDungeon_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(Callback_TouchBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchEnd>(Callback_TouchEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchMove>(Callback_TouchMove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitDungeon_RefreshPanel>(CallBack_RefreshPanel);
	}

	private void CallBack_RefreshPanel(GameData_CircuitDungeon circuitDungeon)
	{
		_circuitDungeon = circuitDungeon;
		if (circuitDungeon == null)
		{
			return;
		}
		int dungeonIndex = GetDungeonIndex(circuitDungeon.ChapterId, circuitDungeon.ID);
		GLMisc.SetText(label_title, $"CHAPATER {circuitDungeon.ChapterId}-{dungeonIndex}");
		RefreshDungeon();
		int mapX = circuitDungeon.MapX;
		int mapY = circuitDungeon.MapY;
		int num = mapX * mapY;
		List<VecInt3> list = GLMisc.ParseMultiVec3FromStr_noCache(circuitDungeon.Spread);
		for (int i = 0; i < circuitCells.Length; i++)
		{
			if (i < num)
			{
				UINode_CircuitCell obj = circuitCells[i];
				VecInt2 cellPos = GetCellPos(i, mapY);
				int cellData = GetCellData(cellPos, list);
				AddLinkTarget(cellData);
				GLMisc.SetActive(obj, in_enable: true);
				obj.InitCell(cellPos, cellData);
			}
			else
			{
				GLMisc.SetActive(circuitCells[i], in_enable: false);
			}
		}
		grid_cells.Reposition();
		for (int j = 0; j < circuitCells.Length; j++)
		{
			circuitCells[j].UpdateScreenPosition();
		}
	}

	private void Callback_TouchBegin(Touch touch)
	{
		UINode_CircuitCell currTouchCell = GetCurrTouchCell(touch);
		if (currTouchCell == null || currTouchCell.IsWall())
		{
			return;
		}
		int linkId = currTouchCell.GetLinkId();
		if (linkId != 0)
		{
			if (_dictSuccessCellList.ContainsKey(linkId))
			{
				CanCelLink(linkId);
			}
			else if (!currTouchCell.IsLinkedOtherCell())
			{
				_startLink = true;
				_startCell = currTouchCell;
				_lastCell = currTouchCell;
				currTouchCell.RefreshSelect();
				currTouchCell.RefreshLinked(_startCell);
				_linkCellList.Add(currTouchCell);
			}
		}
	}

	private void Callback_TouchMove(Touch touch)
	{
		if (!_startLink)
		{
			return;
		}
		UINode_CircuitCell currTouchCell = GetCurrTouchCell(touch);
		if (!(currTouchCell == null) && !currTouchCell.IsWall())
		{
			if (currTouchCell.LinkCell != null && currTouchCell.LinkCell == _lastCell)
			{
				currTouchCell.LinkTargetCell(null);
				_linkCellList.Remove(_lastCell);
				_lastCell.ResetCell();
				_lastCell = currTouchCell;
			}
			else if (!currTouchCell.IsLinkedOtherCell() && !(_lastCell == currTouchCell))
			{
				CheckCanLink(_lastCell, currTouchCell);
			}
		}
	}

	private bool LinkTargetCell(UINode_CircuitCell cell)
	{
		if (_lastCell == null || _startCell == null)
		{
			return false;
		}
		int linkId = cell.GetLinkId();
		if (linkId == 0)
		{
			_lastCell.LinkTargetCell(cell);
			_lastCell = cell;
			_lastCell.RefreshLinked(_startCell);
			_linkCellList.Add(cell);
		}
		else
		{
			if (_startCell.GetLinkId() == linkId)
			{
				_lastCell.LinkTargetCell(cell);
				_lastCell = cell;
				_linkCellList.Add(cell);
				LinkSuccess();
				return true;
			}
			LinkFail();
		}
		return false;
	}

	private void Callback_TouchEnd(Touch touch)
	{
		LinkFail();
	}

	private void LinkSuccess()
	{
		if (_startCell == null)
		{
			return;
		}
		int linkId = _startCell.GetLinkId();
		List<UINode_CircuitCell> successList = new List<UINode_CircuitCell>(_linkCellList);
		Color color = _startCell.Color;
		for (int i = 0; i < successList.Count; i++)
		{
			int index = i;
			bool isEnd = i == successList.Count - 1;
			bool isStart = i == 0;
			DelayInvoke(0.05f * (float)index, () =>
			{
				successList.get_Item(index).RefreshLinkSuccess(color, isEnd | isStart);
			});
			if (isEnd)
			{
				DelayInvoke(0.5f + 0.05f * (float)index, CheckLinkEnd);
			}
		}
		_startLink = false;
		_startCell = null;
		_lastCell = null;
		_linkCellList.Clear();
		_dictSuccessCellList.Add(linkId, successList);
	}

	private void LinkFail()
	{
		_startLink = false;
		_startCell = null;
		_lastCell = null;
		for (int i = 0; i < _linkCellList.Count; i++)
		{
			_linkCellList.get_Item(i).ResetCell();
		}
		_linkCellList.Clear();
	}

	private void CanCelLink(int linkId)
	{
		List<UINode_CircuitCell> list = _dictSuccessCellList.get_Item(linkId);
		_startLink = false;
		_startCell = null;
		_lastCell = null;
		_linkCellList.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).ResetCell();
		}
		_dictSuccessCellList.Remove(linkId);
	}

	private void CheckLinkEnd()
	{
		if (_dictSuccessCellList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _linkTargetList.Count; i++)
		{
			if (!_dictSuccessCellList.ContainsKey(_linkTargetList.get_Item(i)))
			{
				return;
			}
		}
		ctrl_CircuitActivity.RP_LinkSuccess(_circuitDungeon, _dictSuccessCellList);
		_dictSuccessCellList.Clear();
	}

	public UINode_CircuitCell GetCurrTouchCell(Touch touch)
	{
		for (int i = 0; i < circuitCells.Length; i++)
		{
			if (circuitCells[i].CheckIsTouch(touch.position))
			{
				return circuitCells[i];
			}
		}
		return null;
	}

	public UINode_CircuitCell GetNodeCell(VecInt2 vec)
	{
		for (int i = 0; i < circuitCells.Length; i++)
		{
			if (circuitCells[i].Pos.x == vec.x && circuitCells[i].Pos.y == vec.y)
			{
				return circuitCells[i];
			}
		}
		return null;
	}

	public void CB_ClickRefresh()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_CircuitActivityText10"), null, RefreshDungeon);
	}

	private void RefreshDungeon()
	{
		_startLink = false;
		_startCell = null;
		_lastCell = null;
		_linkCellList.Clear();
		_dictSuccessCellList.Clear();
		for (int i = 0; i < circuitCells.Length; i++)
		{
			circuitCells[i].ResetCell();
		}
	}

	private void AddLinkTarget(int id)
	{
		if (!_linkTargetList.Contains(id))
		{
			GameData_CircuitItem data = Singleton<DataHub>.Get().GetData<GameData_CircuitItem>(id);
			if (data != null && data.Type != 2)
			{
				_linkTargetList.Add(id);
			}
		}
	}

	private VecInt2 GetCellPos(int index, int maxY)
	{
		return new VecInt2(index % 6, (int)((float)maxY - math.ceil((float)(index + 1) / 6f)));
	}

	private int GetCellData(VecInt2 pos, List<VecInt3> list)
	{
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).x == pos.x && list.get_Item(i).y == pos.y)
				{
					return list.get_Item(i).z;
				}
			}
		}
		return 0;
	}

	private bool CheckCanLink(UINode_CircuitCell start, UINode_CircuitCell target)
	{
		if (start == null || target == null)
		{
			return false;
		}
		if (start.Pos.x == target.Pos.x)
		{
			int num = target.Pos.y - start.Pos.y;
			if (num == 0)
			{
				return false;
			}
			int num2 = num / Math.Abs(num);
			int x = start.Pos.x;
			int y = start.Pos.y;
			UINode_CircuitCell uINode_CircuitCell = start;
			for (int i = 0; i < Math.Abs(num); i++)
			{
				UINode_CircuitCell nodeCell = GetNodeCell(new VecInt2(x, (i + 1) * num2 + y));
				if (nodeCell == null || nodeCell.IsWall() || nodeCell.IsLinkedOtherCell() || !nodeCell.CheckCanLinkLastCell(uINode_CircuitCell.Pos))
				{
					return false;
				}
				if (LinkTargetCell(nodeCell))
				{
					break;
				}
				uINode_CircuitCell = nodeCell;
			}
		}
		else if (start.Pos.y == target.Pos.y)
		{
			int num3 = target.Pos.x - start.Pos.x;
			if (num3 == 0)
			{
				return false;
			}
			int num4 = num3 / Math.Abs(num3);
			int x2 = start.Pos.x;
			int y2 = start.Pos.y;
			UINode_CircuitCell uINode_CircuitCell2 = start;
			for (int j = 0; j < Math.Abs(num3); j++)
			{
				UINode_CircuitCell nodeCell2 = GetNodeCell(new VecInt2((j + 1) * num4 + x2, y2));
				if (nodeCell2 == null || nodeCell2.IsWall() || nodeCell2.IsLinkedOtherCell() || !nodeCell2.CheckCanLinkLastCell(uINode_CircuitCell2.Pos))
				{
					return false;
				}
				if (LinkTargetCell(nodeCell2))
				{
					break;
				}
				uINode_CircuitCell2 = nodeCell2;
			}
		}
		return false;
	}

	private int GetDungeonIndex(int chapterId, int dungeonId)
	{
		int result = 1;
		List<GameData_CircuitDungeon> circuitDungeons = DataMisc.GetCircuitDungeons(chapterId);
		for (int i = 0; i < circuitDungeons.Count; i++)
		{
			if (circuitDungeons.get_Item(i).ID == dungeonId)
			{
				result = i + 1;
			}
		}
		return result;
	}

	public override void CB_BottomBack()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_CircuitActivityText11"), null, () =>
		{
			base.CB_BottomBack();
		});
	}

	public override void CB_BottomHome()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_CircuitActivityText11"), null, () =>
		{
			base.CB_BottomHome();
		});
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}
}
