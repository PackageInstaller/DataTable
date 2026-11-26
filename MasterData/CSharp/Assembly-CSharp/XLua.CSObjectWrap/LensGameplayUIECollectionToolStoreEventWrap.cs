using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIECollectionToolStoreEventWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ECollectionToolStoreEvent), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ECollectionToolStoreEvent), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ECollectionToolStoreEvent), L, null, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "DataUpdate", ECollectionToolStoreEvent.DataUpdate);
		Utils.RegisterObject(L, translator, -4, "TriggerCollect", ECollectionToolStoreEvent.TriggerCollect);
		Utils.RegisterObject(L, translator, -4, "CollectStatusChange", ECollectionToolStoreEvent.CollectStatusChange);
		Utils.RegisterObject(L, translator, -4, "CollectTriggerBtnChange", ECollectionToolStoreEvent.CollectTriggerBtnChange);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ECollectionToolStoreEvent), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayUIECollectionToolStoreEvent(L, (ECollectionToolStoreEvent)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "DataUpdate"))
			{
				objectTranslator.PushLensGameplayUIECollectionToolStoreEvent(L, ECollectionToolStoreEvent.DataUpdate);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TriggerCollect"))
			{
				objectTranslator.PushLensGameplayUIECollectionToolStoreEvent(L, ECollectionToolStoreEvent.TriggerCollect);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "CollectStatusChange"))
			{
				objectTranslator.PushLensGameplayUIECollectionToolStoreEvent(L, ECollectionToolStoreEvent.CollectStatusChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "CollectTriggerBtnChange"))
			{
				objectTranslator.PushLensGameplayUIECollectionToolStoreEvent(L, ECollectionToolStoreEvent.CollectTriggerBtnChange);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.UI.ECollectionToolStoreEvent!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.UI.ECollectionToolStoreEvent! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}
