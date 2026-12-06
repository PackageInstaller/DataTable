using Framework.Helper;
using Framework.Signal;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_CustomKey : UIController<CustomKeyModel>
{
	private Vector2 _coor = Vector2.zero;

	private bool _select;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_CustomKey_SelectKey>(CallBack_SelectKey);
		Singleton<SignalManager>.Get().Subscribe<Signal_CustomKey_SaveKey>(CallBack_SaveKey);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_CustomKey_SelectKey>(CallBack_SelectKey);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_CustomKey_SaveKey>(CallBack_SaveKey);
	}

	private void Update()
	{
		if (_select)
		{
			Vector2 vector = ((UICamera.currentTouch != null) ? UICamera.currentTouch.pos : UICamera.lastEventPosition);
			Vector2 coor = vector - _coor;
			_coor = vector;
			Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_RefreshMove>()?.Invoke(Model.Current, in coor, Model.Border);
			Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_CheckOverlap>()?.Invoke(Model.Current);
		}
	}

	public void RP_RequestData()
	{
		Model.ResetConfig();
		FlushData_SetHandMode();
		FlushData_InitKeyPos();
		FlushData_CheckOverlapAll();
	}

	public void RP_SetHandMode(HandMode mode)
	{
		Model.ResetDefault(mode);
		FlushData_SetHandMode();
		FlushData_InitKeyPos();
		FlushData_CheckOverlapAll();
	}

	public void RP_Reset()
	{
		Model.ResetConfig();
		FlushData_SetHandMode();
		FlushData_InitKeyPos();
		FlushData_CheckOverlapAll();
	}

	public void RP_Save()
	{
		FlushData_CheckOverlapAll();
		if (Model.Overlap)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_KeyOverlap"),
				string.Empty
			});
		}
		else
		{
			Model.SaveConfig();
			Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchHandMode>()?.Invoke((HandMode)Singleton<GameSettingManager>.Get().HandMode);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_KeySaveSuccess"),
				string.Empty
			});
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_CustomKey });
		}
	}

	public void RP_SetFinalState(bool overlap)
	{
		Model.Overlap = overlap;
	}

	private void CallBack_SelectKey(int index)
	{
		_ = Model.Current;
		Model.Current = index;
		if (Model.Current < 0)
		{
			FlushData_CheckOverlapAll();
			_select = false;
		}
		else
		{
			_coor = ((UICamera.currentTouch != null) ? UICamera.currentTouch.pos : UICamera.lastEventPosition);
			_select = true;
		}
	}

	private void CallBack_SaveKey(KeyPosType keyType, Vector2 coor)
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			Model.SetConfig(keyType, coor);
		}
	}

	private void FlushData_SetHandMode()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_RefreshHandMode>()?.Invoke(Model.Hand);
	}

	private void FlushData_InitKeyPos()
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			Vector2[] array = new Vector2[7];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Model.Config[i];
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_RefreshPos>()?.Invoke(Model.Hand, array);
		}
	}

	private void FlushData_CheckOverlapAll()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_CustomKey_CheckOverlapAll>()?.Invoke(Model.Current);
	}
}
