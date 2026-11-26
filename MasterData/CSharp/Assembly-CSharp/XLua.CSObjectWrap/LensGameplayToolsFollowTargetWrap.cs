using System;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsFollowTargetWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FollowTarget);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 14, 13);
		Utils.RegisterFunc(L, -3, "ReTarget", _m_ReTarget);
		Utils.RegisterFunc(L, -3, "GetCharacterRoot", _m_GetCharacterRoot);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "UnInit", _m_UnInit);
		Utils.RegisterFunc(L, -3, "CharacterUpdated", _m_CharacterUpdated);
		Utils.RegisterFunc(L, -2, "IsTimelineMainCharacter", _g_get_IsTimelineMainCharacter);
		Utils.RegisterFunc(L, -2, "characterRoot", _g_get_characterRoot);
		Utils.RegisterFunc(L, -2, "followMainCamera", _g_get_followMainCamera);
		Utils.RegisterFunc(L, -2, "target", _g_get_target);
		Utils.RegisterFunc(L, -2, "targetName", _g_get_targetName);
		Utils.RegisterFunc(L, -2, "dynamicAvatar", _g_get_dynamicAvatar);
		Utils.RegisterFunc(L, -2, "model", _g_get_model);
		Utils.RegisterFunc(L, -2, "pathToTargetRoot", _g_get_pathToTargetRoot);
		Utils.RegisterFunc(L, -2, "targetRootIdentify", _g_get_targetRootIdentify);
		Utils.RegisterFunc(L, -2, "positionFollow", _g_get_positionFollow);
		Utils.RegisterFunc(L, -2, "positionOffset", _g_get_positionOffset);
		Utils.RegisterFunc(L, -2, "rotationFollow", _g_get_rotationFollow);
		Utils.RegisterFunc(L, -2, "rotationOffset", _g_get_rotationOffset);
		Utils.RegisterFunc(L, -2, "updateMode", _g_get_updateMode);
		Utils.RegisterFunc(L, -1, "characterRoot", _s_set_characterRoot);
		Utils.RegisterFunc(L, -1, "followMainCamera", _s_set_followMainCamera);
		Utils.RegisterFunc(L, -1, "target", _s_set_target);
		Utils.RegisterFunc(L, -1, "targetName", _s_set_targetName);
		Utils.RegisterFunc(L, -1, "dynamicAvatar", _s_set_dynamicAvatar);
		Utils.RegisterFunc(L, -1, "model", _s_set_model);
		Utils.RegisterFunc(L, -1, "pathToTargetRoot", _s_set_pathToTargetRoot);
		Utils.RegisterFunc(L, -1, "targetRootIdentify", _s_set_targetRootIdentify);
		Utils.RegisterFunc(L, -1, "positionFollow", _s_set_positionFollow);
		Utils.RegisterFunc(L, -1, "positionOffset", _s_set_positionOffset);
		Utils.RegisterFunc(L, -1, "rotationFollow", _s_set_rotationFollow);
		Utils.RegisterFunc(L, -1, "rotationOffset", _s_set_rotationOffset);
		Utils.RegisterFunc(L, -1, "updateMode", _s_set_updateMode);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				FollowTarget o = new FollowTarget();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.FollowTarget constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			GameObject newTarget = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			followTarget.ReTarget(newTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject characterRoot = ((FollowTarget)objectTranslator.FastGetCSObj(L, 1)).GetCharacterRoot();
			objectTranslator.Push(L, characterRoot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnInit(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnInit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CharacterUpdated(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			AvatarData data = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
			followTarget.CharacterUpdated(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsTimelineMainCharacter(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTarget.IsTimelineMainCharacter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTarget.characterRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followMainCamera(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTarget.followMainCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTarget.target);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetName(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, followTarget.targetName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dynamicAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTarget.dynamicAvatar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_model(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTarget.model);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pathToTargetRoot(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, followTarget.pathToTargetRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetRootIdentify(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, followTarget.targetRootIdentify);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_positionFollow(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTarget.positionFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_positionOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, followTarget.positionOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationFollow(IntPtr L)
	{
		try
		{
			FollowTarget followTarget = (FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTarget.rotationFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, followTarget.rotationOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_updateMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTarget.updateMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTarget)objectTranslator.FastGetCSObj(L, 1)).characterRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followMainCamera(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).followMainCamera = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTarget)objectTranslator.FastGetCSObj(L, 1)).target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetName(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dynamicAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTarget)objectTranslator.FastGetCSObj(L, 1)).dynamicAvatar = (DynamicCharacterAvatar)objectTranslator.GetObject(L, 2, typeof(DynamicCharacterAvatar));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_model(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTarget)objectTranslator.FastGetCSObj(L, 1)).model = (ModelControl)objectTranslator.GetObject(L, 2, typeof(ModelControl));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pathToTargetRoot(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pathToTargetRoot = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetRootIdentify(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetRootIdentify = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_positionFollow(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).positionFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_positionOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			followTarget.positionOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotationFollow(IntPtr L)
	{
		try
		{
			((FollowTarget)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rotationFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotationOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			followTarget.rotationOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_updateMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTarget followTarget = (FollowTarget)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out UpdateMethod v);
			followTarget.updateMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
