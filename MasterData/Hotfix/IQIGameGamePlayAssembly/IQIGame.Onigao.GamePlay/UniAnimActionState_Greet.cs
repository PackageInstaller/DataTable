using System;
using System.Collections.Generic;
using System.Globalization;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_Greet : UniAnimActionFsmBaseState
{
	public override EUniAnimActionState stateId => EUniAnimActionState.Greet;

	public UniAnimActionState_Greet(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		OnEnter().Forget();
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}

	private async UniTaskVoid OnEnter()
	{
		List<int> rList = ListPool<int>.Get();
		try
		{
			GetGreetTag(ref rList);
			await PlayAction(rList);
			ChangeState(EUniAnimActionState.Idle);
		}
		finally
		{
			ListPool<int>.Put(rList);
		}
	}

	private void GetGreetTag(ref List<int> tags)
	{
		if (tags == null)
		{
			return;
		}
		DateTime serverTime = Singleton<GameServerModule>.Instance.ServerTime;
		UniAnimGreetPlayerPrefs instance = UniAnimGreetPlayerPrefs.Instance;
		int soulId = TableCenter.skin.Get(curUniAnim.skinId).SoulId;
		if (IsPlayerBirthday(serverTime))
		{
			tags.Add(202);
			if (!instance.playerBirthday.Contains(soulId))
			{
				instance.playerBirthday.Add(soulId);
				instance.Save();
				return;
			}
		}
		if (IsSoulBirthday(serverTime, soulId))
		{
			if (!instance.soulBirthday.Contains(soulId))
			{
				instance.soulBirthday.Add(soulId);
				tags.Clear();
				tags.Add(203);
				instance.Save();
				return;
			}
			tags.Add(203);
		}
		if (IsHoliday(serverTime, out var holidayId, instance))
		{
			if (!instance.Holiday.Contains(soulId))
			{
				instance.Holiday.Add(holidayId);
				CfgHolidayTime cfgHolidayTime = TableCenter.holidayTime.Get(holidayId);
				tags.Clear();
				tags.Add(cfgHolidayTime.HolidayTag);
				instance.Save();
				return;
			}
			CfgHolidayTime cfgHolidayTime2 = TableCenter.holidayTime.Get(holidayId);
			tags.Add(cfgHolidayTime2.HolidayTag);
		}
		int num = LastLoginToToday(serverTime, instance);
		_ = 0;
		if (num >= 3)
		{
			tags.Clear();
			if (num >= 7)
			{
				tags.Add(207);
			}
			else
			{
				tags.Add(206);
			}
			instance.isFirstLogin = false;
			instance.Save();
		}
		else
		{
			if (IsWeekend(serverTime))
			{
				tags.Add(205);
			}
			else
			{
				tags.Add(204);
			}
			tags.Add(201);
		}
	}

	private bool IsSameDay(DateTime date1, DateTime date2)
	{
		if (date1.Month == date2.Month)
		{
			return date1.Day == date2.Day;
		}
		return false;
	}

	private bool IsPlayerBirthday(DateTime curTime)
	{
		int birthday = GameDataCenter.PlayerData.birthday;
		if (birthday != 0 && DateTime.TryParseExact(birthday.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return IsSameDay(curTime, result);
		}
		return false;
	}

	private bool IsSoulBirthday(DateTime curTime, int soulId)
	{
		CfgSoul cfgSoul = TableCenter.soul.Get(soulId);
		if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(cfgSoul.BirthDay, out var outTime))
		{
			return IsSameDay(curTime, outTime);
		}
		return false;
	}

	private int LastLoginToToday(DateTime curTime, UniAnimGreetPlayerPrefs prefs)
	{
		if (!prefs.isFirstLogin)
		{
			return -1;
		}
		DateTime lastLoginTime = GameDataCenter.PlayerData.lastLoginTime;
		return (curTime.Date - lastLoginTime.Date).Days;
	}

	private bool IsHoliday(DateTime curTime, out int holidayId, UniAnimGreetPlayerPrefs prefs)
	{
		holidayId = 0;
		IReadOnlyList<CfgHolidayTime> dataList = TableCenter.holidayTime.DataList;
		new Dictionary<int, (DateTime, DateTime)>();
		int count = dataList.Count;
		int num = -1;
		for (int i = 0; i < count; i++)
		{
			int num2 = count - i - 1;
			if (!prefs.Holiday.Contains(dataList.get_Item(num2).Id) && Singleton<GameServerModule>.Instance.TryParseServerDateStr(dataList.get_Item(num2).HolidayStartTime, out var outTime) && outTime <= curTime)
			{
				num = num2;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		CfgHolidayTime cfgHolidayTime = dataList.get_Item(num);
		if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(cfgHolidayTime.HolidayEndTime, out var outTime2) && outTime2 >= curTime)
		{
			holidayId = cfgHolidayTime.Id;
			return true;
		}
		if (num >= 1)
		{
			cfgHolidayTime = dataList.get_Item(num - 1);
			if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(cfgHolidayTime.HolidayEndTime, out outTime2) && outTime2 >= curTime && Singleton<GameServerModule>.Instance.TryParseServerDateStr(cfgHolidayTime.HolidayStartTime, out var outTime3) && outTime3 <= curTime)
			{
				holidayId = cfgHolidayTime.Id;
				return true;
			}
		}
		return false;
	}

	private bool IsWeekend(DateTime curTime)
	{
		if (curTime.DayOfWeek != DayOfWeek.Saturday)
		{
			return curTime.DayOfWeek == DayOfWeek.Sunday;
		}
		return true;
	}
}
