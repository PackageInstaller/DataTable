using System;
using Azur.Gameplay.Core.Misc;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreMiscTimeUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimeUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 33, 26, 3);
		Utils.RegisterFunc(L, -4, "SyncServerTime", _m_SyncServerTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampToDateTime", _m_TimestampToDateTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampToLocalDateTime", _m_TimestampToLocalDateTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampMSToDateTime", _m_TimestampMSToDateTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampToDateTimeUtc", _m_TimestampToDateTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "DateTimeToTimestamp", _m_DateTimeToTimestamp_xlua_st_);
		Utils.RegisterFunc(L, -4, "DateTimeToTimestampMs", _m_DateTimeToTimestampMs_xlua_st_);
		Utils.RegisterFunc(L, -4, "DateTimeUtcToTimestamp", _m_DateTimeUtcToTimestamp_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTimeStringWithFormat", _m_GetTimeStringWithFormat_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimeStringToDateTime", _m_TimeStringToDateTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimeStringToTimestamp", _m_TimeStringToTimestamp_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSameDay", _m_IsSameDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSameBusinessDay", _m_IsSameBusinessDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCrossDay", _m_IsCrossDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateCrossDay", _m_UpdateCrossDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "DateTimeOfDate", _m_DateTimeOfDate_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampOfDate", _m_TimestampOfDate_xlua_st_);
		Utils.RegisterFunc(L, -4, "DateTimeOfToday", _m_DateTimeOfToday_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampOfToday", _m_TimestampOfToday_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampOfGameDatetime", _m_TimestampOfGameDatetime_xlua_st_);
		Utils.RegisterFunc(L, -4, "TimestampOfNDaysGameDatetime", _m_TimestampOfNDaysGameDatetime_xlua_st_);
		Utils.RegisterFunc(L, -4, "LeftCountdownShow", _m_LeftCountdownShow_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSecondInfo", _m_GetSecondInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "SecondToString", _m_SecondToString_xlua_st_);
		Utils.RegisterFunc(L, -4, "SecondToLangString", _m_SecondToLangString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLeftDayAndHour", _m_GetLeftDayAndHour_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLeftTimeString2", _m_GetLeftTimeString2_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDeadlineLeftTimeString", _m_GetDeadlineLeftTimeString_xlua_st_);
		Utils.RegisterFunc(L, -4, "SecondsToReadable", _m_SecondsToReadable_xlua_st_);
		Utils.RegisterFunc(L, -4, "MillisecondsToReadable", _m_MillisecondsToReadable_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTempTime", _m_SetTempTime_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "BaseDateTimeUtc", TimeUtility.BaseDateTimeUtc);
		Utils.RegisterFunc(L, -2, "TimeZoneInfo", _g_get_TimeZoneInfo);
		Utils.RegisterFunc(L, -2, "TimeZoneId", _g_get_TimeZoneId);
		Utils.RegisterFunc(L, -2, "ClientTimeZoneId", _g_get_ClientTimeZoneId);
		Utils.RegisterFunc(L, -2, "NowClient", _g_get_NowClient);
		Utils.RegisterFunc(L, -2, "NowServer", _g_get_NowServer);
		Utils.RegisterFunc(L, -2, "Now", _g_get_Now);
		Utils.RegisterFunc(L, -2, "NowMillisecond", _g_get_NowMillisecond);
		Utils.RegisterFunc(L, -2, "TodayDateTime", _g_get_TodayDateTime);
		Utils.RegisterFunc(L, -2, "Today", _g_get_Today);
		Utils.RegisterFunc(L, -2, "TomorrowDateTime", _g_get_TomorrowDateTime);
		Utils.RegisterFunc(L, -2, "Tomorrow", _g_get_Tomorrow);
		Utils.RegisterFunc(L, -2, "NowMS", _g_get_NowMS);
		Utils.RegisterFunc(L, -2, "TempTimestamp", _g_get_TempTimestamp);
		Utils.RegisterFunc(L, -2, "TempDateTime", _g_get_TempDateTime);
		Utils.RegisterFunc(L, -2, "TempYear", _g_get_TempYear);
		Utils.RegisterFunc(L, -2, "TempMonth", _g_get_TempMonth);
		Utils.RegisterFunc(L, -2, "TempDay", _g_get_TempDay);
		Utils.RegisterFunc(L, -2, "TempHour", _g_get_TempHour);
		Utils.RegisterFunc(L, -2, "TempMinute", _g_get_TempMinute);
		Utils.RegisterFunc(L, -2, "TempSecond", _g_get_TempSecond);
		Utils.RegisterFunc(L, -2, "TempMillisecond", _g_get_TempMillisecond);
		Utils.RegisterFunc(L, -2, "TempTicks", _g_get_TempTicks);
		Utils.RegisterFunc(L, -2, "TempDayOfYear", _g_get_TempDayOfYear);
		Utils.RegisterFunc(L, -2, "TempDayOfWeek", _g_get_TempDayOfWeek);
		Utils.RegisterFunc(L, -2, "TempDayOfWeekInt", _g_get_TempDayOfWeekInt);
		Utils.RegisterFunc(L, -2, "BusinessHour", _g_get_BusinessHour);
		Utils.RegisterFunc(L, -1, "TempTimestamp", _s_set_TempTimestamp);
		Utils.RegisterFunc(L, -1, "TempDateTime", _s_set_TempDateTime);
		Utils.RegisterFunc(L, -1, "BusinessHour", _s_set_BusinessHour);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.Core.Misc.TimeUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncServerTime_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint timestampSecPart = LuaRef.xlua_touint(L, 1);
				uint timestampMsPart = LuaRef.xlua_touint(L, 2);
				int timeZone = LuaRef.xlua_tointeger(L, 3);
				TimeUtility.SyncServerTime(timestampSecPart, timestampMsPart, timeZone);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint timestampSecPart2 = LuaRef.xlua_touint(L, 1);
				uint timestampMsPart2 = LuaRef.xlua_touint(L, 2);
				TimeUtility.SyncServerTime(timestampSecPart2, timestampMsPart2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				double timestamp = LuaRef.lua_tonumber(L, 1);
				int timeZoneId = LuaRef.xlua_tointeger(L, 2);
				double timeMS = LuaRef.lua_tonumber(L, 3);
				TimeUtility.SyncServerTime(timestamp, timeZoneId, timeMS);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				double timestamp2 = LuaRef.lua_tonumber(L, 1);
				int timeZoneId2 = LuaRef.xlua_tointeger(L, 2);
				TimeUtility.SyncServerTime(timestamp2, timeZoneId2);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				TimeUtility.SyncServerTime(LuaRef.lua_tonumber(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.SyncServerTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampToDateTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime dateTime = TimeUtility.TimestampToDateTime(LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, dateTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampToLocalDateTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime dateTime = TimeUtility.TimestampToLocalDateTime(LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, dateTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampMSToDateTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime dateTime = TimeUtility.TimestampMSToDateTime(LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, dateTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampToDateTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime dateTime = TimeUtility.TimestampToDateTimeUtc(LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, dateTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DateTimeToTimestamp_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out DateTime v);
			double number = TimeUtility.DateTimeToTimestamp(v);
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DateTimeToTimestampMs_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out DateTime v);
			double number = TimeUtility.DateTimeToTimestampMs(v);
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DateTimeUtcToTimestamp_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out DateTime v);
			double number = TimeUtility.DateTimeUtcToTimestamp(v);
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimeStringWithFormat_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				double timeStamp = LuaRef.lua_tonumber(L, 1);
				string format = Lua.lua_tostring(L, 2);
				string timeStringWithFormat = TimeUtility.GetTimeStringWithFormat(timeStamp, format);
				Lua.lua_pushstring(L, timeStringWithFormat);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				string timeStringWithFormat2 = TimeUtility.GetTimeStringWithFormat(LuaRef.lua_tonumber(L, 1));
				Lua.lua_pushstring(L, timeStringWithFormat2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.GetTimeStringWithFormat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimeStringToDateTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string timeStr = Lua.lua_tostring(L, 1);
				string format = Lua.lua_tostring(L, 2);
				DateTime dateTime = TimeUtility.TimeStringToDateTime(timeStr, format);
				objectTranslator.Push(L, dateTime);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				DateTime dateTime2 = TimeUtility.TimeStringToDateTime(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, dateTime2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.TimeStringToDateTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimeStringToTimestamp_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string timeStr = Lua.lua_tostring(L, 1);
				string format = Lua.lua_tostring(L, 2);
				double number = TimeUtility.TimeStringToTimestamp(timeStr, format);
				LuaRef.lua_pushnumber(L, number);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				double number2 = TimeUtility.TimeStringToTimestamp(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushnumber(L, number2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.TimeStringToTimestamp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSameDay_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				double timestamp = LuaRef.lua_tonumber(L, 1);
				double timestamp2 = LuaRef.lua_tonumber(L, 2);
				bool value = TimeUtility.IsSameDay(timestamp, timestamp2);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<DateTime>(L, 1) && objectTranslator.Assignable<DateTime>(L, 2))
			{
				objectTranslator.Get(L, 1, out DateTime v);
				objectTranslator.Get(L, 2, out DateTime v2);
				bool value2 = TimeUtility.IsSameDay(v, v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.IsSameDay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSameBusinessDay_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DateTime v);
			objectTranslator.Get(L, 2, out DateTime v2);
			bool value = TimeUtility.IsSameBusinessDay(v, v2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCrossDay_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = TimeUtility.IsCrossDay(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCrossDay_xlua_st_(IntPtr L)
	{
		try
		{
			TimeUtility.UpdateCrossDay(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DateTimeOfDate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime dateTime = TimeUtility.DateTimeOfDate(LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, dateTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampOfDate_xlua_st_(IntPtr L)
	{
		try
		{
			double number = TimeUtility.TimestampOfDate(LuaRef.lua_tonumber(L, 1));
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DateTimeOfToday_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime dateTime = TimeUtility.DateTimeOfToday();
			objectTranslator.Push(L, dateTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampOfToday_xlua_st_(IntPtr L)
	{
		try
		{
			double number = TimeUtility.TimestampOfToday();
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampOfGameDatetime_xlua_st_(IntPtr L)
	{
		try
		{
			double number = TimeUtility.TimestampOfGameDatetime();
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TimestampOfNDaysGameDatetime_xlua_st_(IntPtr L)
	{
		try
		{
			double number = TimeUtility.TimestampOfNDaysGameDatetime((float)LuaRef.lua_tonumber(L, 1));
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LeftCountdownShow_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<TimeUtility.LeftCountdownShowType>(L, 2))
			{
				double endTime = LuaRef.lua_tonumber(L, 1);
				objectTranslator.Get(L, 2, out TimeUtility.LeftCountdownShowType v);
				string str = TimeUtility.LeftCountdownShow(endTime, v);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				string str2 = TimeUtility.LeftCountdownShow(LuaRef.lua_tonumber(L, 1));
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.LeftCountdownShow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSecondInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimeUtility.TimeInfo secondInfo = TimeUtility.GetSecondInfo((float)LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, secondInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SecondToString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<TimeUtility.LeftCountdownShowType>(L, 2))
			{
				float second = (float)LuaRef.lua_tonumber(L, 1);
				objectTranslator.Get(L, 2, out TimeUtility.LeftCountdownShowType v);
				string str = TimeUtility.SecondToString(second, v);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				string str2 = TimeUtility.SecondToString((float)LuaRef.lua_tonumber(L, 1));
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.SecondToString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SecondToLangString_xlua_st_(IntPtr L)
	{
		try
		{
			string str = TimeUtility.SecondToLangString((float)LuaRef.lua_tonumber(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLeftDayAndHour_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			(bool, int, float) leftDayAndHour = TimeUtility.GetLeftDayAndHour(LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, leftDayAndHour);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLeftTimeString2_xlua_st_(IntPtr L)
	{
		try
		{
			string leftTimeString = TimeUtility.GetLeftTimeString2(LuaRef.lua_tonumber(L, 1));
			Lua.lua_pushstring(L, leftTimeString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDeadlineLeftTimeString_xlua_st_(IntPtr L)
	{
		try
		{
			string deadlineLeftTimeString = TimeUtility.GetDeadlineLeftTimeString(LuaRef.lua_tonumber(L, 1));
			Lua.lua_pushstring(L, deadlineLeftTimeString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SecondsToReadable_xlua_st_(IntPtr L)
	{
		try
		{
			string str = TimeUtility.SecondsToReadable(LuaRef.xlua_tointeger(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MillisecondsToReadable_xlua_st_(IntPtr L)
	{
		try
		{
			string str = TimeUtility.MillisecondsToReadable(LuaRef.lua_toint64(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTempTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				TimeUtility.SetTempTime(LuaRef.lua_tonumber(L, 1));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<DateTime>(L, 1))
			{
				objectTranslator.Get(L, 1, out DateTime v);
				TimeUtility.SetTempTime(v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Misc.TimeUtility.SetTempTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TimeZoneInfo(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, TimeUtility.TimeZoneInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TimeZoneId(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TimeZoneId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ClientTimeZoneId(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.ClientTimeZoneId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NowClient(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.NowClient);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NowServer(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.NowServer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Now(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.Now);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NowMillisecond(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.NowMillisecond);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TodayDateTime(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, TimeUtility.TodayDateTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Today(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.Today);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TomorrowDateTime(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, TimeUtility.TomorrowDateTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Tomorrow(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.Tomorrow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NowMS(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.NowMS);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempTimestamp(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeUtility.TempTimestamp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempDateTime(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, TimeUtility.TempDateTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempYear(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempYear);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempMonth(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempMonth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempDay(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempDay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempHour(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempHour);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempMinute(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempMinute);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempSecond(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempSecond);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempMillisecond(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempMillisecond);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempTicks(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushint64(L, TimeUtility.TempTicks);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempDayOfYear(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempDayOfYear);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempDayOfWeek(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, TimeUtility.TempDayOfWeek);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TempDayOfWeekInt(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.TempDayOfWeekInt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BusinessHour(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeUtility.BusinessHour);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TempTimestamp(IntPtr L)
	{
		try
		{
			TimeUtility.TempTimestamp = LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TempDateTime(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out DateTime v);
			TimeUtility.TempDateTime = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BusinessHour(IntPtr L)
	{
		try
		{
			TimeUtility.BusinessHour = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
