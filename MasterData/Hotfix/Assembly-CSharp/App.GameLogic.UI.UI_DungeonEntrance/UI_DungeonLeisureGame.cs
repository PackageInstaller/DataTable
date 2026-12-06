using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace App.GameLogic.UI.UI_DungeonEntrance;

public class UI_DungeonLeisureGame : UIBase
{
	private static readonly string ANIM_VIEWSHOW = "ViewShow";

	private static readonly string ANIMLAYER_VIEWSHOW_VIEW = "UI_DungeonLeisureGame";

	[Header("华容道小游戏")]
	public UILabel uiLabel_nowStepValue;

	public UILabel uiLabel_goalStepValue;

	public UICtrl_Chessman UICtrlChessman;

	[Header("胜利弹窗")]
	public GameObject uiObj_winTip;

	public GameObject uiObj_inWinNode;

	private List<List<int>> _posiList = new List<List<int>>();

	private List<string> _iconList = new List<string>();

	private int _moveCount;

	private int _dungeonId;

	private bool _isWin = true;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LeisureGame_Klotski_InitData>(RefreshChessBoard);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LeisureGame_Klotski_MoveChessMan>(CallBack_MoveChessMan);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LeisureGame_Klotski_Win>(CallBack_KlotskiWin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LeisureGame_Klotski_MoveAdd>(CallBack_KlotskiMoveAdd);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LeisureGame_Klotski_InitData>(RefreshChessBoard);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LeisureGame_Klotski_MoveChessMan>(CallBack_MoveChessMan);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LeisureGame_Klotski_Win>(CallBack_KlotskiWin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LeisureGame_Klotski_MoveAdd>(CallBack_KlotskiMoveAdd);
	}

	public override void OpenAnimStart()
	{
		base.OpenAnimStart();
		Invoke("Delay_ScreenShot", 0.1f);
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		PlayAnim(ANIM_VIEWSHOW, ANIMLAYER_VIEWSHOW_VIEW);
		if (MonoSingleton<UIMgr>.Get().GetUI<UI_Loading>(Name_UI.UI_Loading) != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Loading });
		}
	}

	public override void CloseAnimCompleted()
	{
		base.CloseAnimCompleted();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_CommonEndDungeon>()?.Invoke(skipLoading: false, null, _isWin);
	}

	private void Delay_ScreenShot()
	{
	}

	private void CallBack_KlotskiMoveAdd()
	{
		_moveCount++;
		uiLabel_nowStepValue.text = _moveCount.ToString();
	}

	public void CB_Pause()
	{
		CommonUI.OpenPauseUI(() =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_LeisureGame_Klotski_SetEvent>()?.Invoke(CB_Restart, PauseBack);
		});
	}

	public void CB_Restart()
	{
		RefreshChessBoard(_dungeonId);
	}

	private void CallBack_KlotskiWin()
	{
		CB_BottomBack();
	}

	private void PauseBack()
	{
		GLMisc.SetActive(uiObj_inWinNode, in_enable: false);
		uiObj_winTip.GetComponent<UIPanel>().alpha = 0f;
		_isWin = false;
		CB_BottomBack();
	}

	private void CallBack_MoveChessMan(int direction, List<int> posi, int index)
	{
		UICtrlChessman.MoveChessMan(direction, posi, index);
	}

	private void RefreshChessBoard(int dungeonId)
	{
		_moveCount = 0;
		_dungeonId = dungeonId;
		GameData_LeisureGameKlotski leisureGameKlotski = DataMisc.GetLeisureGameKlotski(dungeonId);
		if (leisureGameKlotski != null)
		{
			uiLabel_goalStepValue.text = leisureGameKlotski.targetStep.ToString();
			uiLabel_nowStepValue.text = 0.ToString();
			_iconList = new List<string>();
			string[] iconArr = leisureGameKlotski.chessman1Icon.Split('|');
			string[] iconArr2 = leisureGameKlotski.chessman2Icon.Split('|');
			string[] iconArr3 = leisureGameKlotski.chessman3Icon.Split('|');
			string[] iconArr4 = leisureGameKlotski.chessman4Icon.Split('|');
			DealIconString(iconArr);
			DealIconString(iconArr2);
			DealIconString(iconArr3);
			DealIconString(iconArr4);
			_posiList = new List<List<int>>();
			string[] posiArr = leisureGameKlotski.chessman1Pos.Split('|');
			string[] posiArr2 = leisureGameKlotski.chessman2Pos.Split('|');
			string[] posiArr3 = leisureGameKlotski.chessman3Pos.Split('|');
			string[] posiArr4 = leisureGameKlotski.chessman4Pos.Split('|');
			DealPosiString(posiArr, 1);
			DealPosiString(posiArr2, 2);
			DealPosiString(posiArr3, 3);
			DealPosiString(posiArr4, 4);
			UICtrlChessman.RefreshData(_posiList, _iconList);
		}
	}

	private void DealIconString(string[] iconArr)
	{
		for (int i = 0; i < iconArr.Length; i++)
		{
			if (!(iconArr[i] == ""))
			{
				_iconList.Add(iconArr[i]);
			}
		}
	}

	private void DealPosiString(string[] posiArr, int type)
	{
		for (int i = 0; i < posiArr.Length; i++)
		{
			if (posiArr[i] == "")
			{
				continue;
			}
			List<int> list = new List<int>();
			string[] array = posiArr[i].Split(';');
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] != null)
				{
					list.Add(Convert.ToInt32(array[j]));
				}
			}
			list.Add(type);
			_posiList.Add(list);
		}
	}
}
