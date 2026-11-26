using System;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayableAnimatorStateNotifyTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(StateNotifyType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(StateNotifyType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(StateNotifyType), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "PrepEnter", StateNotifyType.PrepEnter);
		Utils.RegisterObject(L, translator, -4, "Enter", StateNotifyType.Enter);
		Utils.RegisterObject(L, translator, -4, "PrepExit", StateNotifyType.PrepExit);
		Utils.RegisterObject(L, translator, -4, "Exit", StateNotifyType.Exit);
		Utils.RegisterObject(L, translator, -4, "Complete", StateNotifyType.Complete);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(StateNotifyType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(L, (StateNotifyType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "PrepEnter"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(L, StateNotifyType.PrepEnter);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Enter"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(L, StateNotifyType.Enter);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PrepExit"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(L, StateNotifyType.PrepExit);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Exit"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(L, StateNotifyType.Exit);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Complete"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(L, StateNotifyType.Complete);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}
