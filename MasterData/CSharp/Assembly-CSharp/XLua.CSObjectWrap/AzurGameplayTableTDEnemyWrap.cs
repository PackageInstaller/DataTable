using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDEnemyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDEnemy);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 11, 36, 1);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetSkillList", _m_GetSkillList);
		Utils.RegisterFunc(L, -3, "GetHpIndex", _m_GetHpIndex);
		Utils.RegisterFunc(L, -3, "IsMultipleHp", _m_IsMultipleHp);
		Utils.RegisterFunc(L, -3, "GetChangeSkillListCache", _m_GetChangeSkillListCache);
		Utils.RegisterFunc(L, -3, "GetPassiveSkillList", _m_GetPassiveSkillList);
		Utils.RegisterFunc(L, -3, "GetPBackupSkillList", _m_GetPBackupSkillList);
		Utils.RegisterFunc(L, -3, "GetElement", _m_GetElement);
		Utils.RegisterFunc(L, -3, "GetSkillBytesPath", _m_GetSkillBytesPath);
		Utils.RegisterFunc(L, -3, "GetMoveType", _m_GetMoveType);
		Utils.RegisterFunc(L, -3, "GetKnisAttackDistance", _m_GetKnisAttackDistance);
		Utils.RegisterFunc(L, -3, "GetConfigGameplayTag", _m_GetConfigGameplayTag);
		Utils.RegisterFunc(L, -2, "isCanBreak", _g_get_isCanBreak);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "name", _g_get_name);
		Utils.RegisterFunc(L, -2, "desc", _g_get_desc);
		Utils.RegisterFunc(L, -2, "unitId", _g_get_unitId);
		Utils.RegisterFunc(L, -2, "attackSkill", _g_get_attackSkill);
		Utils.RegisterFunc(L, -2, "skillList", _g_get_skillList);
		Utils.RegisterFunc(L, -2, "passiveSkillList", _g_get_passiveSkillList);
		Utils.RegisterFunc(L, -2, "backupSkillList", _g_get_backupSkillList);
		Utils.RegisterFunc(L, -2, "skillBytesPath", _g_get_skillBytesPath);
		Utils.RegisterFunc(L, -2, "changeSkillList", _g_get_changeSkillList);
		Utils.RegisterFunc(L, -2, "enemyType", _g_get_enemyType);
		Utils.RegisterFunc(L, -2, "element", _g_get_element);
		Utils.RegisterFunc(L, -2, "hpBarType", _g_get_hpBarType);
		Utils.RegisterFunc(L, -2, "hpIndex", _g_get_hpIndex);
		Utils.RegisterFunc(L, -2, "hpBarWeakness", _g_get_hpBarWeakness);
		Utils.RegisterFunc(L, -2, "diminishingReturns", _g_get_diminishingReturns);
		Utils.RegisterFunc(L, -2, "knisAttackDistance", _g_get_knisAttackDistance);
		Utils.RegisterFunc(L, -2, "hpBarName", _g_get_hpBarName);
		Utils.RegisterFunc(L, -2, "bossItemNum", _g_get_bossItemNum);
		Utils.RegisterFunc(L, -2, "propertyId", _g_get_propertyId);
		Utils.RegisterFunc(L, -2, "isUsable", _g_get_isUsable);
		Utils.RegisterFunc(L, -2, "avatarTexture", _g_get_avatarTexture);
		Utils.RegisterFunc(L, -2, "collisionType", _g_get_collisionType);
		Utils.RegisterFunc(L, -2, "worldCollisionType", _g_get_worldCollisionType);
		Utils.RegisterFunc(L, -2, "petId", _g_get_petId);
		Utils.RegisterFunc(L, -2, "catchCameraParam", _g_get_catchCameraParam);
		Utils.RegisterFunc(L, -2, "worldPropertyId", _g_get_worldPropertyId);
		Utils.RegisterFunc(L, -2, "moveType", _g_get_moveType);
		Utils.RegisterFunc(L, -2, "defaultMoveType", _g_get_defaultMoveType);
		Utils.RegisterFunc(L, -2, "gameplayTag", _g_get_gameplayTag);
		Utils.RegisterFunc(L, -2, "gameplayTagVStr", _g_get_gameplayTagVStr);
		Utils.RegisterFunc(L, -2, "weaponOverride", _g_get_weaponOverride);
		Utils.RegisterFunc(L, -2, "weaponDefault", _g_get_weaponDefault);
		Utils.RegisterFunc(L, -2, "alertExpression", _g_get_alertExpression);
		Utils.RegisterFunc(L, -2, "rowOffset", _g_get_rowOffset);
		Utils.RegisterFunc(L, -1, "rowOffset", _s_set_rowOffset);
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
				objectTranslator.Push(L, default(TDEnemy));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDEnemy constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<TDEnemy>(L, 1) && objectTranslator.Assignable<TDEnemy>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDEnemy v);
				objectTranslator.Get(L, 2, out TDEnemy v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
			if (objectTranslator.Assignable<TDEnemy?>(L, 1) && objectTranslator.Assignable<TDEnemy?>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDEnemy? v3);
				objectTranslator.Get(L, 2, out TDEnemy? v4);
				LuaRef.lua_pushboolean(L, v3 == v4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Azur.Gameplay.Table.TDEnemy!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			Dictionary<int, int> skillList = v.GetSkillList();
			objectTranslator.Push(L, skillList);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHpIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<int> hpIndex = v.GetHpIndex();
			objectTranslator.Push(L, hpIndex);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMultipleHp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			bool value = v.IsMultipleHp();
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChangeSkillListCache(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			Dictionary<int, int> changeSkillListCache = v.GetChangeSkillListCache();
			objectTranslator.Push(L, changeSkillListCache);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPassiveSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<int> passiveSkillList = v.GetPassiveSkillList();
			objectTranslator.Push(L, passiveSkillList);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPBackupSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<int> pBackupSkillList = v.GetPBackupSkillList();
			objectTranslator.Push(L, pBackupSkillList);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<int> element = v.GetElement();
			objectTranslator.Push(L, element);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillBytesPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<List<string>> skillBytesPath = v.GetSkillBytesPath();
			objectTranslator.Push(L, skillBytesPath);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<int> moveType = v.GetMoveType();
			objectTranslator.Push(L, moveType);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKnisAttackDistance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			List<float> knisAttackDistance = v.GetKnisAttackDistance();
			objectTranslator.Push(L, knisAttackDistance);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetConfigGameplayTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			GameplayTag configGameplayTag = v.GetConfigGameplayTag();
			objectTranslator.Push(L, configGameplayTag);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isCanBreak(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.lua_pushboolean(L, v.isCanBreak);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_name(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_desc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.desc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitId(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.unitId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attackSkill(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.attackSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.skillList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_passiveSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.passiveSkillList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_backupSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.backupSkillList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillBytesPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.skillBytesPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_changeSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.changeSkillList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enemyType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.enemyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_element(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.element);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpBarType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.hpBarType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.hpIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpBarWeakness(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.hpBarWeakness);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_diminishingReturns(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.diminishingReturns);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_knisAttackDistance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.knisAttackDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpBarName(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.hpBarName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bossItemNum(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.bossItemNum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_propertyId(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.propertyId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isUsable(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.isUsable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.avatarTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collisionType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.collisionType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldCollisionType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.worldCollisionType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petId(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.petId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchCameraParam(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.catchCameraParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldPropertyId(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.worldPropertyId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.moveType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.defaultMoveType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gameplayTag(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			Lua.lua_pushstring(L, v.gameplayTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gameplayTagVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.gameplayTagVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weaponOverride(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.weaponOverride);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weaponDefault(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.weaponDefault);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_alertExpression(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			objectTranslator.Push(L, v.alertExpression);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDEnemy v);
			LuaRef.xlua_pushinteger(L, v.rowOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDEnemy v);
			v.rowOffset = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
