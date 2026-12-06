using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class QuickDialogManager : IDisposable
{
	private static readonly int INITIAL_POS_X = -406;

	private UIComponent_quickDialog uiCom_dialog;

	private List<GameData_QuickDialog> _listDialog = new List<GameData_QuickDialog>();

	private GameObject uiObj_2D;

	private bool _isPlaying;

	private int _index;

	private bool _inScene;

	private bool _inited;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__PlayQuickDialog>(CallBack_PlayDialog);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__EndQuickDialog>(CallBack_EndDialog);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadBegin>(CallBack_WorldLoadBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(CallBack_WorldLoadEnd);
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			uiObj_2D = MonoSingleton<UIMgr>.Get().uiObj_2dUIFront;
			if (uiCom_dialog == null && uiObj_2D != null)
			{
				uiCom_dialog = GLMisc.GetUIComponent<UIComponent_quickDialog>(Name_UIComponent.UIComponent_quickDialog, uiObj_2D.transform);
			}
			if (uiCom_dialog != null)
			{
				VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
				Vector3 localPosition = uiCom_dialog.gameObject.transform.localPosition;
				localPosition.x = (float)INITIAL_POS_X + (GUIRoot.BASE_PIXEL_X - (float)screenSize.x) / 2f;
				uiCom_dialog.gameObject.transform.localPosition = localPosition;
			}
		}
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__PlayQuickDialog>(CallBack_PlayDialog);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__EndQuickDialog>(CallBack_EndDialog);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadBegin>(CallBack_WorldLoadBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(CallBack_WorldLoadEnd);
		_inited = false;
		_listDialog.Clear();
		_isPlaying = false;
		if (uiCom_dialog != null)
		{
			GLMisc.ReleaseUIComponent(uiCom_dialog);
		}
	}

	public void Update()
	{
		if (!_isPlaying && _inited && _listDialog != null && _listDialog.Count != 0)
		{
			if (_index < _listDialog.Count)
			{
				uiCom_dialog.BeginSpeak(_listDialog.get_Item(_index));
				_isPlaying = true;
			}
			else
			{
				_listDialog.Clear();
				_index = 0;
				uiCom_dialog.CompleteSpeak();
			}
		}
	}

	private void CallBack_PlayDialog(int dialogGroup, DialogType type)
	{
		if (!_inScene)
		{
			return;
		}
		_listDialog.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_QuickDialog> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).groupId == dialogGroup)
			{
				_listDialog.Add(dataList.get_Item(i));
			}
		}
		if (uiObj_2D != null)
		{
			switch (type)
			{
			case DialogType.UI:
				Misc.SetLayer(uiObj_2D, 8);
				break;
			case DialogType.NaniUI:
				Misc.SetLayer(uiObj_2D, 6);
				break;
			}
		}
		uiCom_dialog.SetType(type);
		if (_listDialog.Count == 0)
		{
			uiCom_dialog.CompleteSpeak();
		}
		_isPlaying = false;
		_index = 0;
	}

	private void CallBack_EndDialog()
	{
		_isPlaying = false;
		_index++;
	}

	private void CallBack_WorldLoadBegin(int id)
	{
		_inScene = false;
		_listDialog.Clear();
		_isPlaying = false;
		_index = 0;
		uiCom_dialog.Reset();
	}

	private void CallBack_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam param)
	{
		_inScene = true;
	}
}
