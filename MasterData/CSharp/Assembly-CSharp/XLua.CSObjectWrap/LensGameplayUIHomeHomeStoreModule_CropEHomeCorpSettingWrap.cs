using System;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSettingWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(HomeStoreModule_Crop.EHomeCorpSetting), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(HomeStoreModule_Crop.EHomeCorpSetting), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(HomeStoreModule_Crop.EHomeCorpSetting), L, null, 4, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", HomeStoreModule_Crop.EHomeCorpSetting.None);
		Utils.RegisterObject(L, translator, -4, "AUTO_HARVEST_SEED_TO_PLANT", HomeStoreModule_Crop.EHomeCorpSetting.AUTO_HARVEST_SEED_TO_PLANT);
		Utils.RegisterObject(L, translator, -4, "CHOOSE_MORE_STARS_SEED_TO_PLANT", HomeStoreModule_Crop.EHomeCorpSetting.CHOOSE_MORE_STARS_SEED_TO_PLANT);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(HomeStoreModule_Crop.EHomeCorpSetting), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting(L, (HomeStoreModule_Crop.EHomeCorpSetting)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting(L, HomeStoreModule_Crop.EHomeCorpSetting.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "AUTO_HARVEST_SEED_TO_PLANT"))
			{
				objectTranslator.PushLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting(L, HomeStoreModule_Crop.EHomeCorpSetting.AUTO_HARVEST_SEED_TO_PLANT);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "CHOOSE_MORE_STARS_SEED_TO_PLANT"))
			{
				objectTranslator.PushLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting(L, HomeStoreModule_Crop.EHomeCorpSetting.CHOOSE_MORE_STARS_SEED_TO_PLANT);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}
