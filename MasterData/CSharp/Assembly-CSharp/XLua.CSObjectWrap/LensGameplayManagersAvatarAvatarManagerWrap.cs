using System;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersAvatarAvatarManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
		Utils.RegisterFunc(L, -4, "RefreshWardrobe", _m_RefreshWardrobe_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearWardrobe", _m_ClearWardrobe_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateAnimatorConfig", _m_CreateAnimatorConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveWardrobeAddListener", _m_RemoveWardrobeAddListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveWardrobeRemoveListener", _m_RemoveWardrobeRemoveListener_xlua_st_);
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
				AvatarManager o = new AvatarManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.Avatar.AvatarManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<AvatarManager>.Options>(L, 2))
			{
				Singleton<AvatarManager>.Options options = (Singleton<AvatarManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<AvatarManager>.Options));
				avatarManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				avatarManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.Avatar.AvatarManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshWardrobe_xlua_st_(IntPtr L)
	{
		try
		{
			DynamicCharacterAvatar avatar = (DynamicCharacterAvatar)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(DynamicCharacterAvatar));
			string oldWardrobeName = Lua.lua_tostring(L, 2);
			string newWardrobeName = Lua.lua_tostring(L, 3);
			AvatarManager.RefreshWardrobe(avatar, oldWardrobeName, newWardrobeName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearWardrobe_xlua_st_(IntPtr L)
	{
		try
		{
			AvatarManager.ClearWardrobe((DynamicCharacterAvatar)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(DynamicCharacterAvatar)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateAnimatorConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorConfig o = AvatarManager.CreateAnimatorConfig();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveWardrobeAddListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DynamicCharacterAvatar avatar = (DynamicCharacterAvatar)objectTranslator.GetObject(L, 1, typeof(DynamicCharacterAvatar));
			UnityAction<AvatarData, WardrobeRecipe> action = objectTranslator.GetDelegate<UnityAction<AvatarData, WardrobeRecipe>>(L, 2);
			AvatarManager.RemoveWardrobeAddListener(avatar, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveWardrobeRemoveListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DynamicCharacterAvatar avatar = (DynamicCharacterAvatar)objectTranslator.GetObject(L, 1, typeof(DynamicCharacterAvatar));
			UnityAction<AvatarData, WardrobeRecipe> action = objectTranslator.GetDelegate<UnityAction<AvatarData, WardrobeRecipe>>(L, 2);
			AvatarManager.RemoveWardrobeRemoveListener(avatar, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
