using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class SignInModuleData
{
	public List<SignInDayData> signInDataOfMonth = new List<SignInDayData>();

	private int _signInfo { get; set; }

	private int _signInTotalCount { get; set; }

	public int totalDaysInMonth { get; set; }

	public DateTime curServerSignInTime { get; set; }

	public static SignInModuleData Create(int signInfo, int signInTotalCount)
	{
		SignInModuleData signInModuleData = new SignInModuleData();
		signInModuleData.Init(signInfo, signInTotalCount);
		return signInModuleData;
	}

	private void Init(int signInfo, int signInTotalCount)
	{
		_signInfo = signInfo;
		_signInTotalCount = signInTotalCount;
		CreateSignInData();
	}

	public void UpdateSignInfo(int signInInfo, bool isRefreshSignInData)
	{
		_signInfo = signInInfo;
		if (isRefreshSignInData)
		{
			CreateSignInData();
		}
	}

	public void UpdateSignInTotalCount(int signInTotalCount)
	{
		_signInTotalCount = signInTotalCount;
	}

	public int GetTotalSignInDays()
	{
		return _signInTotalCount;
	}

	public void RefreshSignInDataByServerTime()
	{
		DateTime currentSignInTime = GetCurrentSignInTime();
		if (!(currentSignInTime.Date == curServerSignInTime.Date))
		{
			bool num = currentSignInTime.Year != curServerSignInTime.Year || currentSignInTime.Month != curServerSignInTime.Month;
			curServerSignInTime = currentSignInTime;
			if (num)
			{
				_signInfo = 0;
				CreateSignInData(currentSignInTime);
			}
		}
	}

	private void CreateSignInData()
	{
		CreateSignInData(GetCurrentSignInTime());
	}

	private void CreateSignInData(DateTime currentSignInTime)
	{
		totalDaysInMonth = 0;
		ReleaseSignInData();
		curServerSignInTime = currentSignInTime;
		DateTime dateTime = new DateTime(curServerSignInTime.Year, curServerSignInTime.Month, 1);
		DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
		int dayOfWeek = (int)dateTime.DayOfWeek;
		int num = ((dayOfWeek == 0) ? 6 : (dayOfWeek - 1));
		for (int i = 0; i < num; i++)
		{
			DateTime signInTime = dateTime.AddDays(-(num - i));
			SignInDayData signInDayData = ClassPool<SignInDayData>.Get();
			signInDayData.Init(null, signInTime);
			signInDataOfMonth.Add(signInDayData);
		}
		int day = dateTime2.Day;
		int num2 = 0;
		foreach (CfgSignIn data in TableCenter.signIn.DataList)
		{
			if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(data.Date, out var outTime) && outTime >= dateTime && outTime <= dateTime2)
			{
				SignInDayData signInDayData2 = ClassPool<SignInDayData>.Get();
				signInDayData2.Init(data, outTime);
				signInDataOfMonth.Add(signInDayData2);
				totalDaysInMonth++;
				num2++;
			}
		}
		if (num2 < day)
		{
			LogGame.LogError(string.Format("签到配置错误 {0}，本月有{1}天， 只配置了{2}天", string.Format(curServerSignInTime.ToString("yyyy/MM")), day, num2));
		}
		signInDataOfMonth.Sort((SignInDayData x, SignInDayData y) => x.signInTime.CompareTo(y.signInTime));
	}

	private DateTime GetCurrentSignInTime()
	{
		long serverTimeMillis = Singleton<GameServerModule>.Instance.ServerTimeMillis;
		DateTime result = Singleton<GameServerModule>.Instance.GetDateTime(serverTimeMillis);
		if (result.Hour < 4)
		{
			result = result.AddDays(-1.0);
		}
		return result;
	}

	public bool TryGetSignInData(DateTime signInTime, out SignInDayData signInDayData)
	{
		signInDayData = null;
		foreach (SignInDayData item in signInDataOfMonth)
		{
			if (DateTime.Compare(item.signInTime.Date, signInTime.Date) == 0)
			{
				signInDayData = item;
				return true;
			}
		}
		return false;
	}

	public bool IsSignedIn(int dayOfMonth)
	{
		if (dayOfMonth < 1 || dayOfMonth > 31)
		{
			LogGame.LogError("日期必须介于1和31之间");
		}
		return (_signInfo & (1 << dayOfMonth - 1)) != 0;
	}

	public void Clear()
	{
		ReleaseSignInData();
	}

	private void ReleaseSignInData()
	{
		foreach (SignInDayData item in signInDataOfMonth)
		{
			ClassPool<SignInDayData>.Put(item);
		}
		signInDataOfMonth.Clear();
	}
}
