using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class SignInDayData : IReusableClass
{
	public uint MaxStore => 35u;

	public CfgSignIn cfgSignIn { get; set; }

	public DateTime signInTime { get; set; }

	public List<int> birthdaySouls { get; set; }

	public bool hasSoulBirthday
	{
		get
		{
			if (birthdaySouls != null)
			{
				return birthdaySouls.Count > 0;
			}
			return false;
		}
	}

	public bool hasFestival
	{
		get
		{
			if (cfgSignIn != null)
			{
				return !string.IsNullOrEmpty(cfgSignIn.HolidayName);
			}
			return false;
		}
	}

	public bool isPlayerBirthday
	{
		get
		{
			if (IsEmptyStation())
			{
				return false;
			}
			int birthday = GameDataCenter.PlayerData.birthday;
			int num = birthday / 100 % 100;
			int num2 = birthday % 100;
			if (num == signInTime.Month)
			{
				return num2 == signInTime.Day;
			}
			return false;
		}
	}

	public bool isSignedIn => GameDataCenter.PlayerData.signIn.IsSignedIn(DayOfCurrentMonth());

	public DateTime curServerSignInTime => GameDataCenter.PlayerData.signIn.curServerSignInTime;

	public void Init(CfgSignIn cfg, DateTime signInTime)
	{
		cfgSignIn = cfg;
		this.signInTime = signInTime;
		if (!IsEmptyStation())
		{
			InitBirthdaySouls();
		}
	}

	private void InitBirthdaySouls()
	{
		birthdaySouls = new List<int>();
		foreach (CfgSoul data in TableCenter.soul.DataList)
		{
			if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(data.BirthDay, out var outTime) && outTime.Month == signInTime.Month && outTime.Day == signInTime.Day && !birthdaySouls.Contains(data.Id))
			{
				birthdaySouls.Add(data.Id);
			}
		}
	}

	public int DayOfCurrentMonth()
	{
		if (!IsEmptyStation())
		{
			return signInTime.Day;
		}
		return -1;
	}

	public bool IsEmptyStation()
	{
		return cfgSignIn == null;
	}

	public EnumSignInState GetSignInState()
	{
		if (isSignedIn)
		{
			return EnumSignInState.SignedIn;
		}
		int num = DateTime.Compare(signInTime.Date, curServerSignInTime.Date);
		if (num == 0)
		{
			return EnumSignInState.CanSignIn;
		}
		if (num < 0 && cfgSignIn.IsRetroactive)
		{
			return EnumSignInState.CanRetroactivelySigned;
		}
		return EnumSignInState.CanNotSignIn;
	}

	public bool IsFuturedate()
	{
		return DateTime.Compare(signInTime.Date, curServerSignInTime.Date) > 0;
	}

	public void OnReset()
	{
		cfgSignIn = null;
		signInTime = default;
		birthdaySouls = null;
	}
}
