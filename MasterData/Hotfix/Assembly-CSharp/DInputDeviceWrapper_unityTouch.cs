using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

public class DInputDeviceWrapper_unityTouch : DInputDeviceWrapper
{
	private static readonly int _MAX_MULTI_TOUCH_SUPPORT = 2;

	private List<DCombatInputWrapperTouchStatus> _listTouchStatusCache = new List<DCombatInputWrapperTouchStatus>
	{
		new DCombatInputWrapperTouchStatus(),
		new DCombatInputWrapperTouchStatus()
	};

	private List<DCombatInputWrapperTouchStatus> _listNowTouchStatus = new List<DCombatInputWrapperTouchStatus>();

	private bool _inputDisabled;

	private List<BoxCollider> _listUiCollider = new List<BoxCollider>();

	private float _screenWidth;

	private float _screenHeight;

	public static bool OnlyMove { get; private set; } = false;

	public DInputDeviceWrapper_unityTouch(int in_index)
		: base(in_index)
	{
		_screenWidth = Screen.width;
		_screenHeight = Screen.height;
		OnlyMove = false;
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__Enable>(sig_Input__Enable);
		Singleton<SignalManager>.Get().Subscribe<Signal_Explore__switchBattleUI>(sig_Input__Combat_Enable);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadAndUnloadUI>(sig_World__LoadAndUnloadUI);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__Enable>(sig_Input__Enable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Explore__switchBattleUI>(sig_Input__Combat_Enable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadAndUnloadUI>(sig_World__LoadAndUnloadUI);
	}

	public override Vector2 GetAxisDir()
	{
		for (int i = 0; i < _listNowTouchStatus.Count; i++)
		{
			if (_listNowTouchStatus.get_Item(i).Phase == EnumTouchPhase.JoyStickMove)
			{
				return _listNowTouchStatus.get_Item(i).GetAxisDir();
			}
		}
		return Vector2.zero;
	}

	public override void ForceRefreshStatus()
	{
		for (int i = 0; i < _listNowTouchStatus.Count; i++)
		{
			_listNowTouchStatus.get_Item(i).ForceRefreshStatus();
		}
	}

	public override void NowStatusInterrput()
	{
		for (int num = _listNowTouchStatus.Count - 1; num >= 0; num--)
		{
			interruptTouch(_listNowTouchStatus.get_Item(num));
			_listTouchStatusCache.Add(_listNowTouchStatus.get_Item(num));
			_listNowTouchStatus.RemoveAt(num);
		}
	}

	public override void UpdateMe()
	{
		if (Input.touchCount > 0)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Began)
				{
					callBack_onTouchPress(i, screenPos2LogicPos(touch.position), touch.position);
					Singleton<SignalManager>.Get().Find<Signal_UI__TouchBegin>()?.Invoke(touch);
				}
				else if (touch.phase == TouchPhase.Ended)
				{
					callBack_onTouchRelease(i, screenPos2LogicPos(touch.position), touch.position);
					Singleton<SignalManager>.Get().Find<Signal_UI__TouchEnd>()?.Invoke(touch);
				}
				else
				{
					callBack_onTouchUpdate(i, screenPos2LogicPos(touch.position), touch.position);
					Singleton<SignalManager>.Get().Find<Signal_UI__TouchMove>()?.Invoke(touch);
				}
			}
		}
		laterUpdate();
	}

	private void laterUpdate()
	{
		if (isInputDisabled())
		{
			return;
		}
		for (int num = _listNowTouchStatus.Count - 1; num >= 0; num--)
		{
			if ((isInputDisabled() || Input.touchCount <= num) && _listNowTouchStatus.get_Item(num).Phase != EnumTouchPhase.None)
			{
				interruptTouch(_listNowTouchStatus.get_Item(num));
				_listTouchStatusCache.Add(_listNowTouchStatus.get_Item(num));
				_listNowTouchStatus.RemoveAt(num);
			}
			else
			{
				_listNowTouchStatus.get_Item(num).callBack_updateMe(getAnotherTouchPhase(_listNowTouchStatus.get_Item(num)));
			}
		}
	}

	private void callBack_onTouchPress(int index, Vector2 pos, Vector2 posScreen)
	{
		if (!isInputDisabled())
		{
			DCombatInputWrapperTouchStatus status = getStatus(index);
			status?.callBack_onTouchPress(posScreen, pos, getAnotherTouchPhase(status), !isPointInButtonArea(posScreen));
		}
	}

	private void callBack_onTouchUpdate(int index, Vector2 pos, Vector2 posScreen)
	{
		if (!isInputDisabled())
		{
			DCombatInputWrapperTouchStatus status = getStatus(index);
			status?.callBack_onTouchUpdate(posScreen, pos, getAnotherTouchPhase(status));
		}
	}

	private void callBack_onTouchRelease(int index, Vector2 pos, Vector2 posScreen)
	{
		if (!isInputDisabled())
		{
			DCombatInputWrapperTouchStatus status = getStatus(index);
			if (status != null)
			{
				status.callBack_onTouchRelease(posScreen, pos, getAnotherTouchPhase(status));
				_listNowTouchStatus.Remove(status);
				_listTouchStatusCache.Add(status);
			}
		}
	}

	private DCombatInputWrapperTouchStatus getStatus(int index)
	{
		if (0 <= index && index < _MAX_MULTI_TOUCH_SUPPORT)
		{
			if (index < _listNowTouchStatus.Count)
			{
				return _listNowTouchStatus.get_Item(index);
			}
			if (_listTouchStatusCache.Count > 0)
			{
				_listNowTouchStatus.Add(_listTouchStatusCache.get_Item(0));
				_listTouchStatusCache.RemoveAt(0);
				return _listNowTouchStatus.get_Item(_listNowTouchStatus.Count - 1);
			}
		}
		return null;
	}

	private EnumTouchPhase getAnotherTouchPhase(DCombatInputWrapperTouchStatus in_me)
	{
		for (int i = 0; i < _listNowTouchStatus.Count; i++)
		{
			if (_listNowTouchStatus.get_Item(i) != in_me)
			{
				return _listNowTouchStatus.get_Item(i).Phase;
			}
		}
		return EnumTouchPhase.None;
	}

	private void interruptTouch(DCombatInputWrapperTouchStatus mo_status)
	{
		mo_status?.InterruptNowTouch();
	}

	private bool isInputDisabled()
	{
		if (_inputDisabled)
		{
			return true;
		}
		if ((!MonoSingleton<DCombatFramePlayer>.Valid() || MonoSingleton<DCombatFramePlayer>.Get().Paused) && !Singleton<TutorialManager>.Get().InBattleGuide() && MonoSingleton<UIMgr>.Valid() && !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonTutorial))
		{
			return true;
		}
		return false;
	}

	private bool isPointInButtonArea(Vector2 screenPos)
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			UI_LevelControl uI = MonoSingleton<UIMgr>.Get().GetUI<UI_LevelControl>(Name_UI.UI_LevelControl);
			if (uI != null && uI.arrScript_buttons != null)
			{
				for (int i = 0; i < uI.arrScript_buttons.Length; i++)
				{
					if (!(uI.arrScript_buttons[i] == null) && uI.arrScript_buttons[i].GetBoundary().Contains(screenPos))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private Vector2 screenPos2LogicPos(Vector2 in_screenPos)
	{
		float num = ((_screenWidth > 0f) ? _screenWidth : GUIRoot.BASE_PIXEL_X);
		float num2 = ((_screenHeight > 0f) ? _screenHeight : GUIRoot.BASE_PIXEL_Y_MAX);
		return new Vector2(in_screenPos.x / num, in_screenPos.y / num2);
	}

	private void sig_Input__Enable(bool enable)
	{
		_inputDisabled = !enable;
	}

	private void sig_Input__Combat_Enable(bool enable)
	{
		OnlyMove = !enable;
	}

	private void sig_World__LoadAndUnloadUI(string in_uiName, bool in_load)
	{
		if (!MonoSingleton<UIMgr>.Valid() || !(in_uiName == Name_UI.UI_Dungeon))
		{
			return;
		}
		if (in_load)
		{
			UI_Dungeon uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Dungeon>(Name_UI.UI_Dungeon);
			if (!(uI != null))
			{
				return;
			}
			BoxCollider[] componentsInChildren = uI.GetComponentsInChildren<BoxCollider>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.name == "btnAuto" || componentsInChildren[i].gameObject.name == "btnForceLock")
				{
					_listUiCollider.Add(componentsInChildren[i]);
				}
			}
			return;
		}
		for (int j = 0; j < _listUiCollider.Count; j++)
		{
			if (_listUiCollider.get_Item(j) != null && (_listUiCollider.get_Item(j).gameObject.name == "btnAuto" || _listUiCollider.get_Item(j).gameObject.name == "btnForceLock"))
			{
				_listUiCollider.RemoveAt(j);
			}
		}
	}
}
