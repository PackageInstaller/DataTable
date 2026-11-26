using System;
using Lens.Gameplay.UI.BattlePass;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIBattlePassEBattlePassStoreEventWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EBattlePassStoreEvent), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EBattlePassStoreEvent), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EBattlePassStoreEvent), L, null, 10, 0, 0);
		Utils.RegisterObject(L, translator, -4, "FullInfoSync", EBattlePassStoreEvent.FullInfoSync);
		Utils.RegisterObject(L, translator, -4, "BattlePassClose", EBattlePassStoreEvent.BattlePassClose);
		Utils.RegisterObject(L, translator, -4, "DelayShowGetSoulEssence", EBattlePassStoreEvent.DelayShowGetSoulEssence);
		Utils.RegisterObject(L, translator, -4, "RewardsGainStateUpdate", EBattlePassStoreEvent.RewardsGainStateUpdate);
		Utils.RegisterObject(L, translator, -4, "ExpInfoUpdate", EBattlePassStoreEvent.ExpInfoUpdate);
		Utils.RegisterObject(L, translator, -4, "LevelUpdate", EBattlePassStoreEvent.LevelUpdate);
		Utils.RegisterObject(L, translator, -4, "TaskInfoUpdate", EBattlePassStoreEvent.TaskInfoUpdate);
		Utils.RegisterObject(L, translator, -4, "RefreshTasks", EBattlePassStoreEvent.RefreshTasks);
		Utils.RegisterObject(L, translator, -4, "PremiumStateUpdate", EBattlePassStoreEvent.PremiumStateUpdate);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EBattlePassStoreEvent), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, (EBattlePassStoreEvent)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "FullInfoSync"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.FullInfoSync);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "BattlePassClose"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.BattlePassClose);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "DelayShowGetSoulEssence"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.DelayShowGetSoulEssence);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "RewardsGainStateUpdate"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.RewardsGainStateUpdate);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ExpInfoUpdate"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.ExpInfoUpdate);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "LevelUpdate"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.LevelUpdate);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "TaskInfoUpdate"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.TaskInfoUpdate);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "RefreshTasks"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.RefreshTasks);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PremiumStateUpdate"))
			{
				objectTranslator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(L, EBattlePassStoreEvent.PremiumStateUpdate);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}
