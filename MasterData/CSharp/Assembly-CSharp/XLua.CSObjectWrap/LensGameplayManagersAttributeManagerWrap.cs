using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersAttributeManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AttributeManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 0, 0);
		Utils.RegisterFunc(L, -3, "GetMergeHeroAtt", _m_GetMergeHeroAtt);
		Utils.RegisterFunc(L, -3, "GetMergeHeroAttByHero", _m_GetMergeHeroAttByHero);
		Utils.RegisterFunc(L, -3, "GetHeroAttValue", _m_GetHeroAttValue);
		Utils.RegisterFunc(L, -3, "GetAttributeValueInFormation", _m_GetAttributeValueInFormation);
		Utils.RegisterFunc(L, -3, "GetHeroAttSplitValue", _m_GetHeroAttSplitValue);
		Utils.RegisterFunc(L, -3, "GetAttValueByHeroGuid", _m_GetAttValueByHeroGuid);
		Utils.RegisterFunc(L, -3, "GetBaseValueDic", _m_GetBaseValueDic);
		Utils.RegisterFunc(L, -3, "GetAccessoryAttByHero", _m_GetAccessoryAttByHero);
		Utils.RegisterFunc(L, -3, "ParseHeroConfigAtt", _m_ParseHeroConfigAtt);
		Utils.RegisterFunc(L, -3, "ParseHeroConfigAttByHero", _m_ParseHeroConfigAttByHero);
		Utils.RegisterFunc(L, -3, "ParseWeaponAtt", _m_ParseWeaponAtt);
		Utils.RegisterFunc(L, -3, "ParseWeaponAttByHero", _m_ParseWeaponAttByHero);
		Utils.RegisterFunc(L, -3, "ParseWorldBuffAttr", _m_ParseWorldBuffAttr);
		Utils.RegisterFunc(L, -3, "ParseFavorabilityAttByHero", _m_ParseFavorabilityAttByHero);
		Utils.RegisterFunc(L, -3, "ParseStarAttByHero", _m_ParseStarAttByHero);
		Utils.RegisterFunc(L, -3, "ParseAccessoryAtt", _m_ParseAccessoryAtt);
		Utils.RegisterFunc(L, -3, "ParseAccessoryAttByHero", _m_ParseAccessoryAttByHero);
		Utils.RegisterFunc(L, -3, "ParseHeroStarGiftsAtt", _m_ParseHeroStarGiftsAtt);
		Utils.RegisterFunc(L, -3, "ParseHeroStarGiftsAttByHero", _m_ParseHeroStarGiftsAttByHero);
		Utils.RegisterFunc(L, -3, "CalcAttributeScore", _m_CalcAttributeScore);
		Utils.RegisterFunc(L, -3, "MergeAttDic", _m_MergeAttDic);
		Utils.RegisterFunc(L, -3, "GetPropertiesForDisplay", _m_GetPropertiesForDisplay);
		Utils.RegisterFunc(L, -3, "IsSkillLocked", _m_IsSkillLocked);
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
				AttributeManager o = new AttributeManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMergeHeroAtt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<List<AttributeManager.AttModule>>(L, 3))
			{
				ulong heroId = LuaRef.lua_touint64(L, 2);
				List<AttributeManager.AttModule> attModuleList = (List<AttributeManager.AttModule>)objectTranslator.GetObject(L, 3, typeof(List<AttributeManager.AttModule>));
				AttributeManager.MergeHeroAttResult mergeHeroAtt = attributeManager.GetMergeHeroAtt(heroId, attModuleList);
				objectTranslator.Push(L, mergeHeroAtt);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong heroId2 = LuaRef.lua_touint64(L, 2);
				AttributeManager.MergeHeroAttResult mergeHeroAtt2 = attributeManager.GetMergeHeroAtt(heroId2);
				objectTranslator.Push(L, mergeHeroAtt2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.GetMergeHeroAtt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMergeHeroAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<HeroData>(L, 2) && objectTranslator.Assignable<List<AttributeManager.AttModule>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				HeroData hero = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
				List<AttributeManager.AttModule> attModuleList = (List<AttributeManager.AttModule>)objectTranslator.GetObject(L, 3, typeof(List<AttributeManager.AttModule>));
				bool debug = LuaRef.lua_toboolean(L, 4);
				AttributeManager.MergeHeroAttResult mergeHeroAttByHero = attributeManager.GetMergeHeroAttByHero(hero, attModuleList, debug);
				objectTranslator.Push(L, mergeHeroAttByHero);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HeroData>(L, 2) && objectTranslator.Assignable<List<AttributeManager.AttModule>>(L, 3))
			{
				HeroData hero2 = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
				List<AttributeManager.AttModule> attModuleList2 = (List<AttributeManager.AttModule>)objectTranslator.GetObject(L, 3, typeof(List<AttributeManager.AttModule>));
				AttributeManager.MergeHeroAttResult mergeHeroAttByHero2 = attributeManager.GetMergeHeroAttByHero(hero2, attModuleList2);
				objectTranslator.Push(L, mergeHeroAttByHero2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<HeroData>(L, 2))
			{
				HeroData hero3 = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
				AttributeManager.MergeHeroAttResult mergeHeroAttByHero3 = attributeManager.GetMergeHeroAttByHero(hero3);
				objectTranslator.Push(L, mergeHeroAttByHero3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.GetMergeHeroAttByHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroAttValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, string>>(L, 4) && objectTranslator.Assignable<ulong?>(L, 5))
			{
				Dictionary<int, float> attDic = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, string> debugDesc = (Dictionary<int, string>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, string>));
				objectTranslator.Get(L, 5, out ulong? v);
				AttributeManager.HeroAttValueResult heroAttValue = attributeManager.GetHeroAttValue(attDic, attId, debugDesc, v);
				objectTranslator.Push(L, heroAttValue);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, string>>(L, 4))
			{
				Dictionary<int, float> attDic2 = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId2 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, string> debugDesc2 = (Dictionary<int, string>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, string>));
				AttributeManager.HeroAttValueResult heroAttValue2 = attributeManager.GetHeroAttValue(attDic2, attId2, debugDesc2);
				objectTranslator.Push(L, heroAttValue2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Dictionary<int, float> attDic3 = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId3 = LuaRef.xlua_tointeger(L, 3);
				AttributeManager.HeroAttValueResult heroAttValue3 = attributeManager.GetHeroAttValue(attDic3, attId3);
				objectTranslator.Push(L, heroAttValue3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.GetHeroAttValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttributeValueInFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			int attrId = LuaRef.xlua_tointeger(L, 3);
			float? attributeValueInFormation = attributeManager.GetAttributeValueInFormation(heroGuid, attrId);
			objectTranslator.PushAny(L, attributeValueInFormation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroAttSplitValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ulong?>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				Dictionary<int, float> attDic = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ulong? v);
				bool bUseTotalBaseValue = LuaRef.lua_toboolean(L, 5);
				bool ignoreGroup = LuaRef.lua_toboolean(L, 6);
				AttributeManager.HeroAttSplitValueResult heroAttSplitValue = attributeManager.GetHeroAttSplitValue(attDic, attId, v, bUseTotalBaseValue, ignoreGroup);
				objectTranslator.Push(L, heroAttSplitValue);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ulong?>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				Dictionary<int, float> attDic2 = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId2 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ulong? v2);
				bool bUseTotalBaseValue2 = LuaRef.lua_toboolean(L, 5);
				AttributeManager.HeroAttSplitValueResult heroAttSplitValue2 = attributeManager.GetHeroAttSplitValue(attDic2, attId2, v2, bUseTotalBaseValue2);
				objectTranslator.Push(L, heroAttSplitValue2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ulong?>(L, 4))
			{
				Dictionary<int, float> attDic3 = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId3 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ulong? v3);
				AttributeManager.HeroAttSplitValueResult heroAttSplitValue3 = attributeManager.GetHeroAttSplitValue(attDic3, attId3, v3);
				objectTranslator.Push(L, heroAttSplitValue3);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Dictionary<int, float>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Dictionary<int, float> attDic4 = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
				int attId4 = LuaRef.xlua_tointeger(L, 3);
				AttributeManager.HeroAttSplitValueResult heroAttSplitValue4 = attributeManager.GetHeroAttSplitValue(attDic4, attId4);
				objectTranslator.Push(L, heroAttSplitValue4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.GetHeroAttSplitValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttValueByHeroGuid(IntPtr L)
	{
		try
		{
			AttributeManager attributeManager = (AttributeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			int attId = LuaRef.xlua_tointeger(L, 3);
			float attValueByHeroGuid = attributeManager.GetAttValueByHeroGuid(heroGuid, attId);
			LuaRef.lua_pushnumber(L, attValueByHeroGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBaseValueDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> baseValueDic = attributeManager.GetBaseValueDic(heroData);
			objectTranslator.Push(L, baseValueDic);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAccessoryAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData hero = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> accessoryAttByHero = attributeManager.GetAccessoryAttByHero(hero);
			objectTranslator.Push(L, accessoryAttByHero);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseHeroConfigAtt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				ulong heroId = LuaRef.lua_touint64(L, 2);
				int heroLevel = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, float> o = attributeManager.ParseHeroConfigAtt(heroId, heroLevel);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong heroId2 = LuaRef.lua_touint64(L, 2);
				Dictionary<int, float> o2 = attributeManager.ParseHeroConfigAtt(heroId2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.ParseHeroConfigAtt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseHeroConfigAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<HeroData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				HeroData hero = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
				int heroLevel = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, float> o = attributeManager.ParseHeroConfigAttByHero(hero, heroLevel);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<HeroData>(L, 2))
			{
				HeroData hero2 = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
				Dictionary<int, float> o2 = attributeManager.ParseHeroConfigAttByHero(hero2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.ParseHeroConfigAttByHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseWeaponAtt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroId = LuaRef.lua_touint64(L, 2);
			Dictionary<int, float> o = attributeManager.ParseWeaponAtt(heroId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseWeaponAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> o = attributeManager.ParseWeaponAttByHero(heroData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseWorldBuffAttr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> o = attributeManager.ParseWorldBuffAttr(heroData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseFavorabilityAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> o = attributeManager.ParseFavorabilityAttByHero(heroData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseStarAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> o = attributeManager.ParseStarAttByHero(heroData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseAccessoryAtt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroId = LuaRef.lua_touint64(L, 2);
			Dictionary<int, float> o = attributeManager.ParseAccessoryAtt(heroId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseAccessoryAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> o = attributeManager.ParseAccessoryAttByHero(heroData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseHeroStarGiftsAtt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroId = LuaRef.lua_touint64(L, 2);
			Dictionary<int, float> o = attributeManager.ParseHeroStarGiftsAtt(heroId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseHeroStarGiftsAttByHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData heroData = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			Dictionary<int, float> o = attributeManager.ParseHeroStarGiftsAttByHero(heroData);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalcAttributeScore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, float> property = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
			int value = attributeManager.CalcAttributeScore(property);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MergeAttDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, float> dicA = (Dictionary<int, float>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, float>));
			Dictionary<int, float> dicB = (Dictionary<int, float>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, float>));
			Dictionary<int, float> o = attributeManager.MergeAttDic(dicA, dicB);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPropertiesForDisplay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<DataConst.RoleType>(L, 2) && objectTranslator.Assignable<Dictionary<int, float>>(L, 3) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) || LuaRef.lua_isuint64(L, 4)))
			{
				objectTranslator.Get(L, 2, out DataConst.RoleType v);
				Dictionary<int, float> attDic = (Dictionary<int, float>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, float>));
				ulong guid = LuaRef.lua_touint64(L, 4);
				List<AttributeManager.PropertyGroupInfo> propertiesForDisplay = attributeManager.GetPropertiesForDisplay(v, attDic, guid);
				objectTranslator.Push(L, propertiesForDisplay);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<DataConst.RoleType>(L, 2) && objectTranslator.Assignable<Dictionary<int, float>>(L, 3))
			{
				objectTranslator.Get(L, 2, out DataConst.RoleType v2);
				Dictionary<int, float> attDic2 = (Dictionary<int, float>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, float>));
				List<AttributeManager.PropertyGroupInfo> propertiesForDisplay2 = attributeManager.GetPropertiesForDisplay(v2, attDic2, 0uL);
				objectTranslator.Push(L, propertiesForDisplay2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AttributeManager.GetPropertiesForDisplay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSkillLocked(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeManager attributeManager = (AttributeManager)objectTranslator.FastGetCSObj(L, 1);
			HeroData hero = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
			int skillId = LuaRef.xlua_tointeger(L, 3);
			bool value = attributeManager.IsSkillLocked(hero, skillId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
