using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace App.GameLogic.UI.UI_DungeonEntrance;

public class UICtrl_Chessman : MonoBehaviour
{
	public static readonly int PER_LINE_POS = 247;

	public Transform uiTrans_addTo;

	private List<UIComponent_Chessman> _listComponent = new List<UIComponent_Chessman>();

	private int[,] _arrChessBoard = new int[5, 4];

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<List<int>> listPosi, List<string> listIcon)
	{
		ClearComponent();
		updateUI(listPosi, listIcon);
		UpdateBoard();
	}

	private void updateUI(List<List<int>> listPosi, List<string> listIcon)
	{
		for (int i = 0; i < listPosi.Count; i++)
		{
			createComponent(listPosi.get_Item(i), listIcon.get_Item(i), i);
		}
	}

	private void UpdateBoard(int index = -1)
	{
		_arrChessBoard = new int[5, 4];
		for (int i = 0; i < _listComponent.Count; i++)
		{
			SetChessBoard(_listComponent.get_Item(i).PosiInfo, (i != index) ? 1 : 2);
		}
	}

	private void createComponent(List<int> posi, string icon, int index)
	{
		UIComponent_Chessman uIComponent = GLMisc.GetUIComponent<UIComponent_Chessman>(Name_UIComponent.UIComponent_Chessman, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_Chessman;
			_listComponent.Add(uIComponent);
			uIComponent.Init(posi, icon, index);
		}
	}

	public void MoveChessMan(int direction, List<int> posiAndType, int index)
	{
		UpdateBoard(index);
		List<int> list = new List<int>();
		list.Add(posiAndType.get_Item(0));
		list.Add(posiAndType.get_Item(1));
		int num = posiAndType.get_Item(2);
		bool flag = false;
		if (num switch
		{
			1 => JudgeCanMove(list.get_Item(1), list.get_Item(0), direction) && JudgeCanMove(list.get_Item(1), list.get_Item(0) + 1, direction) && JudgeCanMove(list.get_Item(1) + 1, list.get_Item(0), direction) && JudgeCanMove(list.get_Item(1) + 1, list.get_Item(0) + 1, direction), 
			2 => JudgeCanMove(list.get_Item(1), list.get_Item(0), direction) && JudgeCanMove(list.get_Item(1) + 1, list.get_Item(0), direction), 
			3 => JudgeCanMove(list.get_Item(1), list.get_Item(0), direction) && JudgeCanMove(list.get_Item(1), list.get_Item(0) + 1, direction), 
			_ => JudgeCanMove(list.get_Item(1), list.get_Item(0), direction), 
		})
		{
			DoMoveAndUpdateBoard(direction, index, num);
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Localization.Get("CS_AutoExportText97"),
			string.Empty
		});
	}

	private void DoMoveAndUpdateBoard(int direction, int index, int type)
	{
		int xAdd = ((direction >= 3) ? ((direction != 3) ? 1 : (-1)) : 0);
		int num = ((direction <= 2) ? ((direction == 1) ? 1 : (-1)) : 0);
		_listComponent.get_Item(index).RefreshPosi(xAdd, -num);
	}

	private bool JudgeCanMove(int xPos, int yPos, int direction)
	{
		switch (direction)
		{
		case 1:
			xPos--;
			break;
		case 2:
			xPos++;
			break;
		case 3:
			yPos--;
			break;
		default:
			yPos++;
			break;
		}
		if (xPos < 0 || yPos < 0 || xPos > 4 || yPos > 3)
		{
			return false;
		}
		if (_arrChessBoard[xPos, yPos] == 1)
		{
			return false;
		}
		return true;
	}

	private void SetChessBoard(List<int> posi, int signNum)
	{
		if (posi.get_Item(2) == 1)
		{
			_arrChessBoard[posi.get_Item(1), posi.get_Item(0)] = signNum;
			_arrChessBoard[posi.get_Item(1), posi.get_Item(0) + 1] = signNum;
			_arrChessBoard[posi.get_Item(1) + 1, posi.get_Item(0)] = signNum;
			_arrChessBoard[posi.get_Item(1) + 1, posi.get_Item(0) + 1] = signNum;
		}
		else if (posi.get_Item(2) == 2)
		{
			_arrChessBoard[posi.get_Item(1), posi.get_Item(0)] = signNum;
			_arrChessBoard[posi.get_Item(1) + 1, posi.get_Item(0)] = signNum;
		}
		else if (posi.get_Item(2) == 3)
		{
			_arrChessBoard[posi.get_Item(1), posi.get_Item(0)] = signNum;
			_arrChessBoard[posi.get_Item(1), posi.get_Item(0) + 1] = signNum;
		}
		else
		{
			_arrChessBoard[posi.get_Item(1), posi.get_Item(0)] = signNum;
		}
	}
}
