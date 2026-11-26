using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersInputManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(InputManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 17, 8, 6);
		Utils.RegisterFunc(L, -3, "HandleControlSchemeChanging", _m_HandleControlSchemeChanging);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "OnControlsChanged", _m_OnControlsChanged);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "GetGamepad", _m_GetGamepad);
		Utils.RegisterFunc(L, -3, "GetPlayerInput", _m_GetPlayerInput);
		Utils.RegisterFunc(L, -3, "GetMaps", _m_GetMaps);
		Utils.RegisterFunc(L, -3, "GetClickFullGameObjectPath", _m_GetClickFullGameObjectPath);
		Utils.RegisterFunc(L, -3, "SetFullGameObjectPath", _m_SetFullGameObjectPath);
		Utils.RegisterFunc(L, -3, "ForceCallMouse", _m_ForceCallMouse);
		Utils.RegisterFunc(L, -3, "InputUpdate", _m_InputUpdate);
		Utils.RegisterFunc(L, -3, "OnKeyEvent", _m_OnKeyEvent);
		Utils.RegisterFunc(L, -3, "OnAxisEvent", _m_OnAxisEvent);
		Utils.RegisterFunc(L, -3, "OnSingleAxisEvent", _m_OnSingleAxisEvent);
		Utils.RegisterFunc(L, -3, "OnLongKeyEvent", _m_OnLongKeyEvent);
		Utils.RegisterFunc(L, -3, "OnGamepadAnyKeyPressed", _e_OnGamepadAnyKeyPressed);
		Utils.RegisterFunc(L, -2, "UIMapEnabled", _g_get_UIMapEnabled);
		Utils.RegisterFunc(L, -2, "forceDisable", _g_get_forceDisable);
		Utils.RegisterFunc(L, -2, "VirtualMouseInput", _g_get_VirtualMouseInput);
		Utils.RegisterFunc(L, -2, "IsGamepadFocus", _g_get_IsGamepadFocus);
		Utils.RegisterFunc(L, -2, "InputKeyRecordActions", _g_get_InputKeyRecordActions);
		Utils.RegisterFunc(L, -2, "InputAxisRecordActions", _g_get_InputAxisRecordActions);
		Utils.RegisterFunc(L, -2, "InputSingleAxisRecordActions", _g_get_InputSingleAxisRecordActions);
		Utils.RegisterFunc(L, -2, "InputCameraPOVActions", _g_get_InputCameraPOVActions);
		Utils.RegisterFunc(L, -1, "UIMapEnabled", _s_set_UIMapEnabled);
		Utils.RegisterFunc(L, -1, "IsGamepadFocus", _s_set_IsGamepadFocus);
		Utils.RegisterFunc(L, -1, "InputKeyRecordActions", _s_set_InputKeyRecordActions);
		Utils.RegisterFunc(L, -1, "InputAxisRecordActions", _s_set_InputAxisRecordActions);
		Utils.RegisterFunc(L, -1, "InputSingleAxisRecordActions", _s_set_InputSingleAxisRecordActions);
		Utils.RegisterFunc(L, -1, "InputCameraPOVActions", _s_set_InputCameraPOVActions);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 148, 20, 10);
		Utils.RegisterFunc(L, -4, "InitializePCMode", _m_InitializePCMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "InitializeMobileMode", _m_InitializeMobileMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "InitializeCache", _m_InitializeCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIActionEnabled", _m_GetUIActionEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUIActionEnabled", _m_SetUIActionEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetForceDisable", _m_SetForceDisable_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSelfInstance", _m_GetSelfInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForbidPreInput", _m_ForbidPreInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "CanPreInput", _m_CanPreInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForbidInput", _m_ForbidInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForceCleanForbidInput", _m_ForceCleanForbidInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetForbidInput", _m_GetForbidInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForbidPlayerActions", _m_ForbidPlayerActions_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentInputMapName", _m_GetCurrentInputMapName_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInputSystemForbid", _m_IsInputSystemForbid_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsForbid", _m_IsForbid_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetForbidReason", _m_GetForbidReason_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentInputMapType", _m_GetCurrentInputMapType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCacheInputMapType", _m_GetCacheInputMapType_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsForceDisable", _m_IsForceDisable_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetInputmap", _m_SetInputmap_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCurrentInputMapHasAction", _m_CheckCurrentInputMapHasAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnableHighLevelControl", _m_EnableHighLevelControl_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnableHighLevelControlWithLimit", _m_EnableHighLevelControlWithLimit_xlua_st_);
		Utils.RegisterFunc(L, -4, "DisableHighLevelControl", _m_DisableHighLevelControl_xlua_st_);
		Utils.RegisterFunc(L, -4, "TrySetPlayerInput", _m_TrySetPlayerInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "ActivatePlayerInput", _m_ActivatePlayerInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "BlockKeyEventByInputField", _m_BlockKeyEventByInputField_xlua_st_);
		Utils.RegisterFunc(L, -4, "BlockKeyEventByGamepadFocus", _m_BlockKeyEventByGamepadFocus_xlua_st_);
		Utils.RegisterFunc(L, -4, "BlockAxisEventByGamepadFocus", _m_BlockAxisEventByGamepadFocus_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeactivatePlayerInput", _m_DeactivatePlayerInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAction", _m_GetAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetActions", _m_GetActions_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetActionName", _m_GetActionName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKeyDisplayName", _m_GetKeyDisplayName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKeyDesc", _m_GetKeyDesc_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKeyCache", _m_GetKeyCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKeyEffectiveName", _m_GetKeyEffectiveName_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveAsJson", _m_SaveAsJson_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadJson", _m_ReadJson_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentDevice", _m_GetCurrentDevice_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCameraFollowMouse", _m_SetCameraFollowMouse_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeBattleKey", _m_ChangeBattleKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartRebind", _m_StartRebind_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDisplayNameInControl", _m_GetDisplayNameInControl_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExchangeKey", _m_ExchangeKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnManualKeyEvent", _m_OnManualKeyEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirtualMouseClickGameObjects", _m_SetVirtualMouseClickGameObjects_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirtualMouseEnable", _m_SetVirtualMouseEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirtualCursorVisible", _m_SetVirtualCursorVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshVirtualMouse", _m_RefreshVirtualMouse_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetVirtualMouseButton", _m_GetVirtualMouseButton_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetVirtualMousePosition", _m_GetVirtualMousePosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirtualMousePosition", _m_SetVirtualMousePosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirtualMouseAutoAttach", _m_SetVirtualMouseAutoAttach_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSpecialGamepadKey", _m_IsSpecialGamepadKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKeyImagePath", _m_GetKeyImagePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetKeyImagePath", _m_TryGetKeyImagePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentPadDisplayImagePath", _m_GetCurrentPadDisplayImagePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRStickValue", _m_GetRStickValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsBindingMatchCurrentDevice", _m_IsBindingMatchCurrentDevice_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindBindingForDevice", _m_FindBindingForDevice_xlua_st_);
		Utils.RegisterFunc(L, -4, "IfRequireKeyIsPressed", _m_IfRequireKeyIsPressed_xlua_st_);
		Utils.RegisterFunc(L, -4, "IfRequireActionIsPressed", _m_IfRequireActionIsPressed_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBindingsForCurrentScheme", _m_GetBindingsForCurrentScheme_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPadDeadZoneValue", _m_SetPadDeadZoneValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExchangeKeyForCurrentDevice", _m_ExchangeKeyForCurrentDevice_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExchangeKeyForAllMaps", _m_ExchangeKeyForAllMaps_xlua_st_);
		Utils.RegisterFunc(L, -4, "ApplyBindingOverrideToActions", _m_ApplyBindingOverrideToActions_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasGamepadInputBinding", _m_HasGamepadInputBinding_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoesGamepadInputBindingIsHold", _m_DoesGamepadInputBindingIsHold_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReloadFrameDispatchRules", _m_ReloadFrameDispatchRules_xlua_st_);
		Utils.RegisterFunc(L, -4, "MarkShortcutSignCacheDirty", _m_MarkShortcutSignCacheDirty_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddUIInputEvent", _m_AddUIInputEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetActionName", _m_TryGetActionName_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetKeyType", _m_TryGetKeyType_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetAxisType", _m_TryGetAxisType_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetSingleAxisType", _m_TryGetSingleAxisType_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCurrentInputDevice", _m_IsCurrentInputDevice_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForbidInputActionsByGroup", _m_ForbidInputActionsByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForbidInputActionsById", _m_ForbidInputActionsById_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSwitchHeroInFobid", _m_IsSwitchHeroInFobid_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearGamepadUICache", _m_ClearGamepadUICache_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetForbidGamepadUI", _m_SetForbidGamepadUI_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGamepadUIInputMap", _m_SetGamepadUIInputMap_xlua_st_);
		Utils.RegisterFunc(L, -4, "InitializeVirtualCursor", _m_InitializeVirtualCursor_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLStickNavigationEnable", _m_SetLStickNavigationEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "InputLog", _m_InputLog_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllLogLines", _m_GetAllLogLines_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastMouseCallFalseStackTrack", _m_GetLastMouseCallFalseStackTrack_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateLastMouseCallFalseStackTrace", _m_UpdateLastMouseCallFalseStackTrace_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateGamePadUsingTime", _m_UpdateGamePadUsingTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateGamePadUsingSwitch", _m_UpdateGamePadUsingSwitch_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearPlayerMoveAxisInput", _m_ClearPlayerMoveAxisInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearPlayerMoveAxisInputForFocusLoss", _m_ClearPlayerMoveAxisInputForFocusLoss_xlua_st_);
		Utils.RegisterFunc(L, -4, "NotifyPlayerMoveInputRefocused", _m_NotifyPlayerMoveInputRefocused_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerMoveFocusGuardDiagnostic", _m_GetPlayerMoveFocusGuardDiagnostic_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLeftInsertKeyListener", _m_AddLeftInsertKeyListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLeftInsertKeyListener", _m_RemoveLeftInsertKeyListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddKeyListener", _m_AddKeyListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveKeyListener", _m_RemoveKeyListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddAxisListener", _m_AddAxisListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveAxisListener", _m_RemoveAxisListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddSingleAxisListener", _m_AddSingleAxisListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveSingleAxisListener", _m_RemoveSingleAxisListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLongPressedListener", _m_AddLongPressedListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLongPressedListener", _m_RemoveLongPressedListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnUITriggerKey", _m_OnUITriggerKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnUITriggerAxis", _m_OnUITriggerAxis_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnUITriggerSingleAxis", _m_OnUITriggerSingleAxis_xlua_st_);
		Utils.RegisterFunc(L, -4, "HookKey", _m_HookKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnhookKey", _m_UnhookKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFullStackTrace", _m_GetFullStackTrace_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterKeyInputRecord", _m_RegisterKeyInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterKeyInputRecord", _m_UnRegisterKeyInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterAxisInputRecord", _m_RegisterAxisInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterAxisInputRecord", _m_UnRegisterAxisInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterSingleAxisInputRecord", _m_RegisterSingleAxisInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterSingleAxisInputRecord", _m_UnRegisterSingleAxisInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterCameraInputRecord", _m_RegisterCameraInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterCameraInputRecord", _m_UnRegisterCameraInputRecord_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnVirtualMouseDragStart", _e_OnVirtualMouseDragStart);
		Utils.RegisterFunc(L, -4, "OnVirtualMouseDrag", _e_OnVirtualMouseDrag);
		Utils.RegisterFunc(L, -4, "OnVirtualMouseDragEnd", _e_OnVirtualMouseDragEnd);
		Utils.RegisterFunc(L, -4, "OnVirtualMouseClick", _e_OnVirtualMouseClick);
		Utils.RegisterFunc(L, -4, "On_VirtualCursorClick", _e_On_VirtualCursorClick);
		Utils.RegisterObject(L, translator, -4, "SCHEME_GAMEPAD", "Gamepad");
		Utils.RegisterObject(L, translator, -4, "SCHEME_KEYBOARD", "Keyboard&Mouse");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_FULL", "D-Pad");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_UP", "D-Pad/Up");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_DOWN", "D-Pad/Down");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_UP_DOWN", "D-Pad/UpDown");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_LEFT", "D-Pad/Left");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_RIGHT", "D-Pad/Right");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_DPAD_LEFT_RIGHT", "D-Pad/LeftRight");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_RS_UP_DOWN", "RS/UpDown");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_RS_LEFT_RIGHT", "RS/LeftRight");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_LS_UP_DOWN", "LS/UpDown");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_LS_LEFT_RIGHT", "LS/LeftRight");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_X", "X");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_Y", "Y");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_A", "A");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_B", "B");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_RB", "RB");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_RT", "RT");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_LB", "LB");
		Utils.RegisterObject(L, translator, -4, "KEYCODE_LT", "LT");
		Utils.RegisterFunc(L, -2, "PlayerInput", _g_get_PlayerInput);
		Utils.RegisterFunc(L, -2, "currentInputMapType", _g_get_currentInputMapType);
		Utils.RegisterFunc(L, -2, "IsGamepadActive", _g_get_IsGamepadActive);
		Utils.RegisterFunc(L, -2, "IsEnableVirtualMouse", _g_get_IsEnableVirtualMouse);
		Utils.RegisterFunc(L, -2, "IsEnableGamePad", _g_get_IsEnableGamePad);
		Utils.RegisterFunc(L, -2, "WasEnableGamePad", _g_get_WasEnableGamePad);
		Utils.RegisterFunc(L, -2, "CurrentControlScheme", _g_get_CurrentControlScheme);
		Utils.RegisterFunc(L, -2, "GamepadAssetsConfigInstance", _g_get_GamepadAssetsConfigInstance);
		Utils.RegisterFunc(L, -2, "IsGamepadUIForbid", _g_get_IsGamepadUIForbid);
		Utils.RegisterFunc(L, -2, "IsPlayerMoveFocusGuardActive", _g_get_IsPlayerMoveFocusGuardActive);
		Utils.RegisterFunc(L, -2, "InputDebugEnabled", _g_get_InputDebugEnabled);
		Utils.RegisterFunc(L, -2, "ignoreLock", _g_get_ignoreLock);
		Utils.RegisterFunc(L, -2, "UseActionMutexGroup", _g_get_UseActionMutexGroup);
		Utils.RegisterFunc(L, -2, "InputAxisKey2ActionMap", _g_get_InputAxisKey2ActionMap);
		Utils.RegisterFunc(L, -2, "Action2InputAxisMap", _g_get_Action2InputAxisMap);
		Utils.RegisterFunc(L, -2, "InputSingleAxisKey2ActionMap", _g_get_InputSingleAxisKey2ActionMap);
		Utils.RegisterFunc(L, -2, "Action2InputSingleAxisMap", _g_get_Action2InputSingleAxisMap);
		Utils.RegisterFunc(L, -2, "InputKey2ActionMap", _g_get_InputKey2ActionMap);
		Utils.RegisterFunc(L, -2, "Action2InputKeyMap", _g_get_Action2InputKeyMap);
		Utils.RegisterFunc(L, -2, "playbacking", _g_get_playbacking);
		Utils.RegisterFunc(L, -1, "InputDebugEnabled", _s_set_InputDebugEnabled);
		Utils.RegisterFunc(L, -1, "ignoreLock", _s_set_ignoreLock);
		Utils.RegisterFunc(L, -1, "UseActionMutexGroup", _s_set_UseActionMutexGroup);
		Utils.RegisterFunc(L, -1, "InputAxisKey2ActionMap", _s_set_InputAxisKey2ActionMap);
		Utils.RegisterFunc(L, -1, "Action2InputAxisMap", _s_set_Action2InputAxisMap);
		Utils.RegisterFunc(L, -1, "InputSingleAxisKey2ActionMap", _s_set_InputSingleAxisKey2ActionMap);
		Utils.RegisterFunc(L, -1, "Action2InputSingleAxisMap", _s_set_Action2InputSingleAxisMap);
		Utils.RegisterFunc(L, -1, "InputKey2ActionMap", _s_set_InputKey2ActionMap);
		Utils.RegisterFunc(L, -1, "Action2InputKeyMap", _s_set_Action2InputKeyMap);
		Utils.RegisterFunc(L, -1, "playbacking", _s_set_playbacking);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				InputManager o = new InputManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleControlSchemeChanging(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandleControlSchemeChanging();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializePCMode_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.InitializePCMode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeMobileMode_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.InitializeMobileMode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeCache_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.InitializeCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIActionEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			bool uIActionEnabled = InputManager.GetUIActionEnabled();
			LuaRef.lua_pushboolean(L, uIActionEnabled);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUIActionEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetUIActionEnabled(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceDisable_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetForceDisable(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelfInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager selfInstance = InputManager.GetSelfInstance();
			objectTranslator.Push(L, selfInstance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterGame(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForbidPreInput_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ForbidPreInput(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanPreInput_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.CanPreInput();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForbidInput_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<InputManager.EForbidInputReason>(L, 2) && objectTranslator.Assignable<EInputMapType>(L, 3))
			{
				bool fobid = LuaRef.lua_toboolean(L, 1);
				objectTranslator.Get(L, 2, out InputManager.EForbidInputReason v);
				objectTranslator.Get(L, 3, out EInputMapType v2);
				InputManager.ForbidInput(fobid, v, v2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<InputManager.EForbidInputReason>(L, 2))
			{
				bool fobid2 = LuaRef.lua_toboolean(L, 1);
				objectTranslator.Get(L, 2, out InputManager.EForbidInputReason v3);
				InputManager.ForbidInput(fobid2, v3);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				InputManager.ForbidInput(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.ForbidInput!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceCleanForbidInput_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<InputManager.EForbidInputReason>(L, 1))
			{
				objectTranslator.Get(L, 1, out InputManager.EForbidInputReason v);
				InputManager.ForceCleanForbidInput(v);
				return 0;
			}
			if (num == 0)
			{
				InputManager.ForceCleanForbidInput();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.ForceCleanForbidInput!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetForbidInput_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<InputManager.EForbidInputReason>(L, 1))
			{
				objectTranslator.Get(L, 1, out InputManager.EForbidInputReason v);
				bool forbidInput = InputManager.GetForbidInput(v);
				LuaRef.lua_pushboolean(L, forbidInput);
				return 1;
			}
			if (num == 0)
			{
				bool forbidInput2 = InputManager.GetForbidInput();
				LuaRef.lua_pushboolean(L, forbidInput2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.GetForbidInput!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForbidPlayerActions_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ForbidPlayerActions(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentInputMapName_xlua_st_(IntPtr L)
	{
		try
		{
			string currentInputMapName = InputManager.GetCurrentInputMapName();
			Lua.lua_pushstring(L, currentInputMapName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInputSystemForbid_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.IsInputSystemForbid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsForbid_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.IsForbid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetForbidReason_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HashSet<InputManager.EForbidInputReason> forbidReason = InputManager.GetForbidReason();
			objectTranslator.Push(L, forbidReason);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentInputMapType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EInputMapType currentInputMapType = InputManager.GetCurrentInputMapType();
			objectTranslator.Push(L, currentInputMapType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCacheInputMapType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EInputMapType cacheInputMapType = InputManager.GetCacheInputMapType();
			objectTranslator.Push(L, cacheInputMapType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsForceDisable_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.IsForceDisable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInputmap_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EInputMapType>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out EInputMapType v);
				bool enableUI = LuaRef.lua_toboolean(L, 2);
				InputManager.SetInputmap(v, enableUI);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EInputMapType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EInputMapType v2);
				InputManager.SetInputmap(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.SetInputmap!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCurrentInputMapHasAction_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.CheckCurrentInputMapHasAction(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableHighLevelControl_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				LuaTable enabledActions = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				string enabledActionMap = Lua.lua_tostring(L, 2);
				InputManager.EnableHighLevelControl(enabledActions, enabledActionMap);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<IEnumerable<string>>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				IEnumerable<string> enabledActions2 = (IEnumerable<string>)objectTranslator.GetObject(L, 1, typeof(IEnumerable<string>));
				string enabledActionMap2 = Lua.lua_tostring(L, 2);
				InputManager.EnableHighLevelControl(enabledActions2, enabledActionMap2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.EnableHighLevelControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableHighLevelControlWithLimit_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaRef.lua_type(L, 3) == LuaTypes.LUA_TNUMBER)
			{
				LuaTable enabledActions = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				string enabledActionMap = Lua.lua_tostring(L, 2);
				int inputLimit = LuaRef.xlua_tointeger(L, 3);
				InputManager.EnableHighLevelControlWithLimit(enabledActions, enabledActionMap, inputLimit);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.EnableHighLevelControlWithLimit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableHighLevelControl_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.DisableHighLevelControl();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetPlayerInput_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.TrySetPlayerInput(LuaRef.lua_toboolean(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActivatePlayerInput_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ActivatePlayerInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BlockKeyEventByInputField_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			bool value = InputManager.BlockKeyEventByInputField(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BlockKeyEventByGamepadFocus_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			bool value = InputManager.BlockKeyEventByGamepadFocus(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BlockAxisEventByGamepadFocus_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out InputManager.EInputAxisType v);
			bool value = InputManager.BlockAxisEventByGamepadFocus(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeactivatePlayerInput_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.DeactivatePlayerInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAction_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = InputManager.GetAction(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, action);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActions_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<InputAction> actions = InputManager.GetActions(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, actions);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActionName_xlua_st_(IntPtr L)
	{
		try
		{
			string actionName = InputManager.GetActionName((InputAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(InputAction)));
			Lua.lua_pushstring(L, actionName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKeyDisplayName_xlua_st_(IntPtr L)
	{
		try
		{
			InputAction action = (InputAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(InputAction));
			int index = LuaRef.xlua_tointeger(L, 2);
			string keyDisplayName = InputManager.GetKeyDisplayName(action, index);
			Lua.lua_pushstring(L, keyDisplayName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKeyDesc_xlua_st_(IntPtr L)
	{
		try
		{
			InputAction action = (InputAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(InputAction));
			int index = LuaRef.xlua_tointeger(L, 2);
			string keyDesc = InputManager.GetKeyDesc(action, index);
			Lua.lua_pushstring(L, keyDesc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKeyCache_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			bool keyCache = InputManager.GetKeyCache(v);
			LuaRef.lua_pushboolean(L, keyCache);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKeyEffectiveName_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string keyEffectiveName = InputManager.GetKeyEffectiveName(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, keyEffectiveName);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<InputAction>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				InputAction action = (InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction));
				int index = LuaRef.xlua_tointeger(L, 2);
				string keyEffectiveName2 = InputManager.GetKeyEffectiveName(action, index);
				Lua.lua_pushstring(L, keyEffectiveName2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.GetKeyEffectiveName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveAsJson_xlua_st_(IntPtr L)
	{
		try
		{
			string str = InputManager.SaveAsJson();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadJson_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ReadJson(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDevice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputDevice currentDevice = InputManager.GetCurrentDevice(LuaRef.lua_toboolean(L, 1));
			objectTranslator.Push(L, currentDevice);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraFollowMouse_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetCameraFollowMouse(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeBattleKey_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 1);
				string newKey = Lua.lua_tostring(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				InputManager.ChangeBattleKey(name, newKey, index);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 1);
				string newKey2 = Lua.lua_tostring(L, 2);
				InputManager.ChangeBattleKey(name2, newKey2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.ChangeBattleKey!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartRebind_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction));
			int bindingIndex = LuaRef.xlua_tointeger(L, 2);
			Action<int, InputActionRebindingExtensions.RebindingOperation> callback = objectTranslator.GetDelegate<Action<int, InputActionRebindingExtensions.RebindingOperation>>(L, 3);
			InputManager.StartRebind(action, bindingIndex, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDisplayNameInControl_xlua_st_(IntPtr L)
	{
		try
		{
			InputAction action = (InputAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(InputAction));
			int index = LuaRef.xlua_tointeger(L, 2);
			string displayNameInControl = InputManager.GetDisplayNameInControl(action, index);
			Lua.lua_pushstring(L, displayNameInControl);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExchangeKey_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction key = (InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction));
			InputAction key2 = (InputAction)objectTranslator.GetObject(L, 2, typeof(InputAction));
			int key1Index = LuaRef.xlua_tointeger(L, 3);
			int key2Index = LuaRef.xlua_tointeger(L, 4);
			InputManager.ExchangeKey(key, key2, key1Index, key2Index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnControlsChanged(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnControlsChanged();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnManualKeyEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			bool isPress = LuaRef.lua_toboolean(L, 2);
			InputManager.OnManualKeyEvent(v, isPress);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirtualMouseClickGameObjects_xlua_st_(IntPtr L)
	{
		try
		{
			GameObject go = (GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject));
			bool isAdd = LuaRef.lua_toboolean(L, 2);
			InputManager.SetVirtualMouseClickGameObjects(go, isAdd);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirtualMouseEnable_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetVirtualMouseEnable(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirtualCursorVisible_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetVirtualCursorVisible(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshVirtualMouse_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.RefreshVirtualMouse();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVirtualMouseButton_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MouseButton v);
			bool virtualMouseButton = InputManager.GetVirtualMouseButton(v);
			LuaRef.lua_pushboolean(L, virtualMouseButton);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVirtualMousePosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 virtualMousePosition = InputManager.GetVirtualMousePosition();
			objectTranslator.PushUnityEngineVector3(L, virtualMousePosition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirtualMousePosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector2 val);
				objectTranslator.Get(L, 2, out Vector2 val2);
				InputManager.SetVirtualMousePosition(val, val2);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Vector2>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector2 val3);
				InputManager.SetVirtualMousePosition(val3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.SetVirtualMousePosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirtualMouseAutoAttach_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetVirtualMouseAutoAttach(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSpecialGamepadKey_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.IsSpecialGamepadKey(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKeyImagePath_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				bool useFilled = LuaRef.lua_toboolean(L, 2);
				string keyImagePath = InputManager.GetKeyImagePath(key, useFilled);
				Lua.lua_pushstring(L, keyImagePath);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string keyImagePath2 = InputManager.GetKeyImagePath(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, keyImagePath2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.GetKeyImagePath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetKeyImagePath_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				bool useFilled = LuaRef.lua_toboolean(L, 2);
				bool value = InputManager.TryGetKeyImagePath(key, out var res, useFilled);
				LuaRef.lua_pushboolean(L, value);
				Lua.lua_pushstring(L, res);
				return 2;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				bool value2 = InputManager.TryGetKeyImagePath(Lua.lua_tostring(L, 1), out var res2);
				LuaRef.lua_pushboolean(L, value2);
				Lua.lua_pushstring(L, res2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.TryGetKeyImagePath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentPadDisplayImagePath_xlua_st_(IntPtr L)
	{
		try
		{
			string currentPadDisplayImagePath = InputManager.GetCurrentPadDisplayImagePath();
			Lua.lua_pushstring(L, currentPadDisplayImagePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRStickValue_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 rStickValue = InputManager.GetRStickValue();
			objectTranslator.PushUnityEngineVector2(L, rStickValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBindingMatchCurrentDevice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out InputBinding v);
			bool value = InputManager.IsBindingMatchCurrentDevice(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindBindingForDevice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction));
			InputDevice device = (InputDevice)objectTranslator.GetObject(L, 2, typeof(InputDevice));
			InputBinding? inputBinding = InputManager.FindBindingForDevice(action, device);
			objectTranslator.PushAny(L, inputBinding);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IfRequireKeyIsPressed_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			bool value = InputManager.IfRequireKeyIsPressed(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IfRequireActionIsPressed_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.IfRequireActionIsPressed(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindingsForCurrentScheme_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme((InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction)));
			objectTranslator.Push(L, bindingsForCurrentScheme);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPadDeadZoneValue_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetPadDeadZoneValue((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExchangeKeyForCurrentDevice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction));
			InputAction action2 = (InputAction)objectTranslator.GetObject(L, 2, typeof(InputAction));
			InputManager.ExchangeKeyForCurrentDevice(action, action2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExchangeKeyForAllMaps_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.GetObject(L, 1, typeof(InputAction));
			InputAction action2 = (InputAction)objectTranslator.GetObject(L, 2, typeof(InputAction));
			InputManager.ExchangeKeyForAllMaps(action, action2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyBindingOverrideToActions_xlua_st_(IntPtr L)
	{
		try
		{
			List<InputAction> actions = (List<InputAction>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<InputAction>));
			string targetPath = Lua.lua_tostring(L, 2);
			InputManager.ApplyBindingOverrideToActions(actions, targetPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasGamepadInputBinding_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.HasGamepadInputBinding((InputAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(InputAction)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoesGamepadInputBindingIsHold_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.DoesGamepadInputBindingIsHold((InputAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(InputAction)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGamepad(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gamepad gamepad = ((InputManager)objectTranslator.FastGetCSObj(L, 1)).GetGamepad();
			objectTranslator.Push(L, gamepad);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReloadFrameDispatchRules_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ReloadFrameDispatchRules();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkShortcutSignCacheDirty_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.MarkShortcutSignCacheDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddUIInputEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<UnityEvent2>(L, 1))
			{
				InputManager.AddUIInputEvent((UnityEvent2)objectTranslator.GetObject(L, 1, typeof(UnityEvent2)));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEvent2>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				UnityEvent2 unityEvent = (UnityEvent2)objectTranslator.GetObject(L, 1, typeof(UnityEvent2));
				bool isMutex = LuaRef.lua_toboolean(L, 2);
				InputManager.AddUIInputEvent(unityEvent, isMutex);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.AddUIInputEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetActionName_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<EInputKeyType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EInputKeyType v);
				bool value = InputManager.TryGetActionName(v, out var actionName);
				LuaRef.lua_pushboolean(L, value);
				Lua.lua_pushstring(L, actionName);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<InputManager.EInputAxisType>(L, 1))
			{
				objectTranslator.Get(L, 1, out InputManager.EInputAxisType v2);
				bool value2 = InputManager.TryGetActionName(v2, out var actionName2);
				LuaRef.lua_pushboolean(L, value2);
				Lua.lua_pushstring(L, actionName2);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<InputManager.EInputSingleAxisType>(L, 1))
			{
				objectTranslator.Get(L, 1, out InputManager.EInputSingleAxisType v3);
				bool value3 = InputManager.TryGetActionName(v3, out var actionName3);
				LuaRef.lua_pushboolean(L, value3);
				Lua.lua_pushstring(L, actionName3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.TryGetActionName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetKeyType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = InputManager.TryGetKeyType(Lua.lua_tostring(L, 1), out var keyType);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, keyType);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetAxisType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = InputManager.TryGetAxisType(Lua.lua_tostring(L, 1), out var keyType);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, keyType);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetSingleAxisType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = InputManager.TryGetSingleAxisType(Lua.lua_tostring(L, 1), out var keyType);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, keyType);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentInputDevice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out InputManager.EInputDeviceType v);
			bool value = InputManager.IsCurrentInputDevice(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForbidInputActionsByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			bool forbid = LuaRef.lua_toboolean(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			InputManager.ForbidInputActionsByGroup(forbid, groupId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForbidInputActionsById_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num >= 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3)))
			{
				bool forbid = LuaRef.lua_toboolean(L, 1);
				string noticeKey = Lua.lua_tostring(L, 2);
				int[] ids = objectTranslator.GetParams<int>(L, 3);
				InputManager.ForbidInputActionsById(forbid, noticeKey, ids);
				return 0;
			}
			if (num >= 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				bool forbid2 = LuaRef.lua_toboolean(L, 1);
				string noticeKey2 = Lua.lua_tostring(L, 2);
				InputManager.ForbidInputActionsById(forbid2, noticeKey2);
				return 0;
			}
			if (num >= 0 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				InputManager.ForbidInputActionsById(LuaRef.lua_toboolean(L, 1), null);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.ForbidInputActionsById!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSwitchHeroInFobid_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = InputManager.IsSwitchHeroInFobid(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearGamepadUICache_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ClearGamepadUICache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForbidGamepadUI_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetForbidGamepadUI(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGamepadUIInputMap_xlua_st_(IntPtr L)
	{
		try
		{
			string inputMapName = Lua.lua_tostring(L, 1);
			bool isEnable = LuaRef.lua_toboolean(L, 2);
			InputManager.SetGamepadUIInputMap(inputMapName, isEnable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeVirtualCursor_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.InitializeVirtualCursor();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLStickNavigationEnable_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.SetLStickNavigationEnable(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerInput playerInput = ((InputManager)objectTranslator.FastGetCSObj(L, 1)).GetPlayerInput();
			objectTranslator.Push(L, playerInput);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaps(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> maps = ((InputManager)objectTranslator.FastGetCSObj(L, 1)).GetMaps();
			objectTranslator.Push(L, maps);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClickFullGameObjectPath(IntPtr L)
	{
		try
		{
			string clickFullGameObjectPath = ((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetClickFullGameObjectPath();
			Lua.lua_pushstring(L, clickFullGameObjectPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFullGameObjectPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject fullGameObjectPath = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			inputManager.SetFullGameObjectPath(fullGameObjectPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InputLog_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string format = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out InputManager.InputLogType v);
			InputManager.InputLog(format, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllLogLines_xlua_st_(IntPtr L)
	{
		try
		{
			string allLogLines = InputManager.GetAllLogLines();
			Lua.lua_pushstring(L, allLogLines);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceCallMouse(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceCallMouse();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastMouseCallFalseStackTrack_xlua_st_(IntPtr L)
	{
		try
		{
			string lastMouseCallFalseStackTrack = InputManager.GetLastMouseCallFalseStackTrack();
			Lua.lua_pushstring(L, lastMouseCallFalseStackTrack);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateLastMouseCallFalseStackTrace_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.UpdateLastMouseCallFalseStackTrace();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateGamePadUsingTime_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.UpdateGamePadUsingTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateGamePadUsingSwitch_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				int type = LuaRef.xlua_tointeger(L, 1);
				string key = Lua.lua_tostring(L, 2);
				InputManager.UpdateGamePadUsingSwitch(type, key);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				InputManager.UpdateGamePadUsingSwitch(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.UpdateGamePadUsingSwitch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPlayerMoveAxisInput_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ClearPlayerMoveAxisInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPlayerMoveAxisInputForFocusLoss_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.ClearPlayerMoveAxisInputForFocusLoss();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotifyPlayerMoveInputRefocused_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.NotifyPlayerMoveInputRefocused();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerMoveFocusGuardDiagnostic_xlua_st_(IntPtr L)
	{
		try
		{
			string playerMoveFocusGuardDiagnostic = InputManager.GetPlayerMoveFocusGuardDiagnostic();
			Lua.lua_pushstring(L, playerMoveFocusGuardDiagnostic);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InputUpdate(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InputUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLeftInsertKeyListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			InputManager.KeyCallback callback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 2);
			InputManager.AddLeftInsertKeyListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLeftInsertKeyListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			InputManager.KeyCallback callback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 2);
			InputManager.RemoveLeftInsertKeyListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddKeyListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			InputManager.KeyCallback callback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 2);
			InputManager.AddKeyListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveKeyListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			InputManager.KeyCallback callback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 2);
			InputManager.RemoveKeyListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAxisListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out InputManager.EInputAxisType v);
			InputManager.AxisCallback callback = objectTranslator.GetDelegate<InputManager.AxisCallback>(L, 2);
			InputManager.AddAxisListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAxisListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out InputManager.EInputAxisType v);
			InputManager.AxisCallback callback = objectTranslator.GetDelegate<InputManager.AxisCallback>(L, 2);
			InputManager.RemoveAxisListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddSingleAxisListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out InputManager.EInputSingleAxisType v);
			InputManager.FloatCallback callback = objectTranslator.GetDelegate<InputManager.FloatCallback>(L, 2);
			InputManager.AddSingleAxisListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSingleAxisListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out InputManager.EInputSingleAxisType v);
			InputManager.FloatCallback callback = objectTranslator.GetDelegate<InputManager.FloatCallback>(L, 2);
			InputManager.RemoveSingleAxisListener(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLongPressedListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			List<EInputKeyType> interruptAction = (List<EInputKeyType>)objectTranslator.GetObject(L, 2, typeof(List<EInputKeyType>));
			float longClickBounaryTime = (float)LuaRef.lua_tonumber(L, 3);
			Func<bool> conditionCallBack = objectTranslator.GetDelegate<Func<bool>>(L, 4);
			Action<float> tickEffectCallBack = objectTranslator.GetDelegate<Action<float>>(L, 5);
			Action resultLongCallBack = objectTranslator.GetDelegate<Action>(L, 6);
			Action stopLongCallBack = objectTranslator.GetDelegate<Action>(L, 7);
			InputManager.AddLongPressedListener(v, interruptAction, longClickBounaryTime, conditionCallBack, tickEffectCallBack, resultLongCallBack, stopLongCallBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLongPressedListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			InputManager.RemoveLongPressedListener(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnKeyEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EInputKeyType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EInputKeyType v);
				bool isPress = LuaRef.lua_toboolean(L, 3);
				bool isUIOperation = LuaRef.lua_toboolean(L, 4);
				inputManager.OnKeyEvent(v, isPress, isUIOperation);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EInputKeyType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EInputKeyType v2);
				bool isPress2 = LuaRef.lua_toboolean(L, 3);
				inputManager.OnKeyEvent(v2, isPress2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnKeyEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAxisEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out InputManager.EInputAxisType v);
			objectTranslator.Get(L, 3, out Vector2 val);
			inputManager.OnAxisEvent(v, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSingleAxisEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out InputManager.EInputSingleAxisType v);
			float singleAxis = (float)LuaRef.lua_tonumber(L, 3);
			inputManager.OnSingleAxisEvent(v, singleAxis);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLongKeyEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EInputKeyType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EInputKeyType v);
				bool isPress = LuaRef.lua_toboolean(L, 3);
				bool isUIOperation = LuaRef.lua_toboolean(L, 4);
				inputManager.OnLongKeyEvent(v, isPress, isUIOperation);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EInputKeyType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EInputKeyType v2);
				bool isPress2 = LuaRef.lua_toboolean(L, 3);
				inputManager.OnLongKeyEvent(v2, isPress2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnLongKeyEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUITriggerKey_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInputKeyType v);
			bool isPress = LuaRef.lua_toboolean(L, 2);
			InputManager.OnUITriggerKey(v, isPress);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUITriggerAxis_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out InputManager.EInputAxisType v);
			objectTranslator.Get(L, 2, out Vector2 val);
			InputManager.OnUITriggerAxis(v, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUITriggerSingleAxis_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out InputManager.EInputSingleAxisType v);
			float singleAxis = (float)LuaRef.lua_tonumber(L, 2);
			InputManager.OnUITriggerSingleAxis(v, singleAxis);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HookKey_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			InputManager.KeyCallback callback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 2);
			InputManager.HookKey(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnhookKey_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EInputKeyType v);
			InputManager.KeyCallback callback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 2);
			InputManager.UnhookKey(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFullStackTrace_xlua_st_(IntPtr L)
	{
		try
		{
			string fullStackTrace = InputManager.GetFullStackTrace((Exception)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Exception)));
			Lua.lua_pushstring(L, fullStackTrace);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterKeyInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.RegisterKeyInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<EInputKeyType, bool>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterKeyInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.UnRegisterKeyInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<EInputKeyType, bool>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterAxisInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.RegisterAxisInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<InputManager.EInputAxisType, Vector2>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterAxisInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.UnRegisterAxisInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<InputManager.EInputAxisType, Vector2>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterSingleAxisInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.RegisterSingleAxisInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<InputManager.EInputSingleAxisType, float>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterSingleAxisInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.UnRegisterSingleAxisInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<InputManager.EInputSingleAxisType, float>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterCameraInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.RegisterCameraInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<Vector3>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterCameraInputRecord_xlua_st_(IntPtr L)
	{
		try
		{
			InputManager.UnRegisterCameraInputRecord(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<Vector3>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayerInput(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.PlayerInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentInputMapType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.currentInputMapType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UIMapEnabled(IntPtr L)
	{
		try
		{
			InputManager inputManager = (InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputManager.UIMapEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsGamepadActive(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.IsGamepadActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceDisable(IntPtr L)
	{
		try
		{
			InputManager inputManager = (InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputManager.forceDisable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEnableVirtualMouse(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.IsEnableVirtualMouse);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEnableGamePad(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.IsEnableGamePad);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WasEnableGamePad(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.WasEnableGamePad);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentControlScheme(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InputManager.CurrentControlScheme);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_VirtualMouseInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputManager.VirtualMouseInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GamepadAssetsConfigInstance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.GamepadAssetsConfigInstance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsGamepadUIForbid(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.IsGamepadUIForbid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPlayerMoveFocusGuardActive(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.IsPlayerMoveFocusGuardActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputDebugEnabled(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.InputDebugEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsGamepadFocus(IntPtr L)
	{
		try
		{
			InputManager inputManager = (InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputManager.IsGamepadFocus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreLock(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.ignoreLock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UseActionMutexGroup(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.UseActionMutexGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputAxisKey2ActionMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.InputAxisKey2ActionMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Action2InputAxisMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.Action2InputAxisMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputSingleAxisKey2ActionMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.InputSingleAxisKey2ActionMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Action2InputSingleAxisMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.Action2InputSingleAxisMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputKey2ActionMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.InputKey2ActionMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Action2InputKeyMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InputManager.Action2InputKeyMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playbacking(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InputManager.playbacking);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputKeyRecordActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputManager.InputKeyRecordActions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputAxisRecordActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputManager.InputAxisRecordActions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputSingleAxisRecordActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputManager.InputSingleAxisRecordActions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputCameraPOVActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputManager.InputCameraPOVActions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UIMapEnabled(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UIMapEnabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputDebugEnabled(IntPtr L)
	{
		try
		{
			InputManager.InputDebugEnabled = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsGamepadFocus(IntPtr L)
	{
		try
		{
			((InputManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsGamepadFocus = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreLock(IntPtr L)
	{
		try
		{
			InputManager.ignoreLock = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UseActionMutexGroup(IntPtr L)
	{
		try
		{
			InputManager.UseActionMutexGroup = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputAxisKey2ActionMap(IntPtr L)
	{
		try
		{
			InputManager.InputAxisKey2ActionMap = (Dictionary<InputManager.EInputAxisType, string>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<InputManager.EInputAxisType, string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Action2InputAxisMap(IntPtr L)
	{
		try
		{
			InputManager.Action2InputAxisMap = (Dictionary<string, InputManager.EInputAxisType>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<string, InputManager.EInputAxisType>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputSingleAxisKey2ActionMap(IntPtr L)
	{
		try
		{
			InputManager.InputSingleAxisKey2ActionMap = (Dictionary<InputManager.EInputSingleAxisType, string>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<InputManager.EInputSingleAxisType, string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Action2InputSingleAxisMap(IntPtr L)
	{
		try
		{
			InputManager.Action2InputSingleAxisMap = (Dictionary<string, InputManager.EInputSingleAxisType>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<string, InputManager.EInputSingleAxisType>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputKey2ActionMap(IntPtr L)
	{
		try
		{
			InputManager.InputKey2ActionMap = (Dictionary<EInputKeyType, string>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<EInputKeyType, string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Action2InputKeyMap(IntPtr L)
	{
		try
		{
			InputManager.Action2InputKeyMap = (Dictionary<string, EInputKeyType>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<string, EInputKeyType>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playbacking(IntPtr L)
	{
		try
		{
			InputManager.playbacking = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputKeyRecordActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((InputManager)objectTranslator.FastGetCSObj(L, 1)).InputKeyRecordActions = objectTranslator.GetDelegate<Action<EInputKeyType, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputAxisRecordActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((InputManager)objectTranslator.FastGetCSObj(L, 1)).InputAxisRecordActions = objectTranslator.GetDelegate<Action<InputManager.EInputAxisType, Vector2>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputSingleAxisRecordActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((InputManager)objectTranslator.FastGetCSObj(L, 1)).InputSingleAxisRecordActions = objectTranslator.GetDelegate<Action<InputManager.EInputSingleAxisType, float>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InputCameraPOVActions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((InputManager)objectTranslator.FastGetCSObj(L, 1)).InputCameraPOVActions = objectTranslator.GetDelegate<Action<Vector3>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnGamepadAnyKeyPressed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			InputManager inputManager = (InputManager)objectTranslator.FastGetCSObj(L, 1);
			Action<InputControl> action = objectTranslator.GetDelegate<Action<InputControl>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<UnityEngine.InputSystem.InputControl>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					inputManager.OnGamepadAnyKeyPressed += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					inputManager.OnGamepadAnyKeyPressed -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnGamepadAnyKeyPressed!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnVirtualMouseDragStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			Action<Vector2, Vector2> action = objectTranslator.GetDelegate<Action<Vector2, Vector2>>(L, 2);
			if (action == null)
			{
				return Lua.luaL_error(L, "#2 need System.Action<UnityEngine.Vector2, UnityEngine.Vector2>!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				InputManager.OnVirtualMouseDragStart += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				InputManager.OnVirtualMouseDragStart -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnVirtualMouseDragStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnVirtualMouseDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			Action<Vector2, Vector2> action = objectTranslator.GetDelegate<Action<Vector2, Vector2>>(L, 2);
			if (action == null)
			{
				return Lua.luaL_error(L, "#2 need System.Action<UnityEngine.Vector2, UnityEngine.Vector2>!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				InputManager.OnVirtualMouseDrag += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				InputManager.OnVirtualMouseDrag -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnVirtualMouseDrag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnVirtualMouseDragEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			Action<Vector2, Vector2> action = objectTranslator.GetDelegate<Action<Vector2, Vector2>>(L, 2);
			if (action == null)
			{
				return Lua.luaL_error(L, "#2 need System.Action<UnityEngine.Vector2, UnityEngine.Vector2>!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				InputManager.OnVirtualMouseDragEnd += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				InputManager.OnVirtualMouseDragEnd -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnVirtualMouseDragEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnVirtualMouseClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			Action<Vector2> action = objectTranslator.GetDelegate<Action<Vector2>>(L, 2);
			if (action == null)
			{
				return Lua.luaL_error(L, "#2 need System.Action<UnityEngine.Vector2>!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				InputManager.OnVirtualMouseClick += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				InputManager.OnVirtualMouseClick -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.OnVirtualMouseClick!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_VirtualCursorClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				InputManager.On_VirtualCursorClick += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				InputManager.On_VirtualCursorClick -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InputManager.On_VirtualCursorClick!");
	}
}
