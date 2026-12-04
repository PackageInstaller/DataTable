using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LocalGUIDAllocator
{
	public class DBIDPreSecondCountLimitException : Exception
	{
		public DBIDPreSecondCountLimitException()
			: base("pre sec alloc id count limit")
		{
		}
	}

	private static LocalGUIDAllocator _instance;

	public static readonly long START_TIME = 1391650200000L;

	public static readonly int MAX_PRE_SECOND_CNT = 32;

	private readonly object _lock = new object();

	private long id;

	private readonly long serverId;

	private readonly long exTag;

	private int lastTimeSecond;

	private long currentSecondAllocIdCnt;

	private long maxPreSecondAllocIdCnt;

	private int clockMovedBackwards_lastTimeSecond;

	public static LocalGUIDAllocator Instance => _instance ?? (_instance = new LocalGUIDAllocator());

	private LocalGUIDAllocator()
	{
		serverId = 0L;
		exTag = GetExTag();
	}

	private static int GetExTag()
	{
		try
		{
			string text = Dns.GetHostAddresses(Dns.GetHostName()).First((IPAddress iPAddress) => iPAddress.AddressFamily == AddressFamily.InterNetwork).ToString();
			byte b = byte.Parse(text.Split(".")[2]);
			byte b2 = byte.Parse(text.Split(".")[3]);
			return b * 256 + b2;
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			return -1;
		}
	}

	public long AllocId()
	{
		return AllocId(wait: false);
	}

	public long AllocAndWaitId()
	{
		try
		{
			return AllocId(wait: true);
		}
		catch (DBIDPreSecondCountLimitException ex)
		{
			throw new Exception(ex.Message, ex);
		}
	}

	private long GetSystemTimeStamp()
	{
		return DateTimeOffset.Now.ToUnixTimeMilliseconds() - START_TIME;
	}

	private int GetNewSecondTimeStamp()
	{
		int num = (int)(GetSystemTimeStamp() / 1000);
		if (clockMovedBackwards_lastTimeSecond != 0)
		{
			if (num <= clockMovedBackwards_lastTimeSecond)
			{
				return clockMovedBackwards_lastTimeSecond;
			}
			clockMovedBackwards_lastTimeSecond = 0;
			return num;
		}
		return num;
	}

	public long GetAllocIdCount()
	{
		return id;
	}

	private long AllocId(bool wait)
	{
		if (exTag == 0L)
		{
			throw new Exception("not init");
		}
		lock (_lock)
		{
			int num = GetNewSecondTimeStamp();
			if (num == lastTimeSecond)
			{
				if (currentSecondAllocIdCnt > MAX_PRE_SECOND_CNT - 1)
				{
					if (clockMovedBackwards_lastTimeSecond != 0)
					{
						num = ++clockMovedBackwards_lastTimeSecond;
						ResetStatus(num);
					}
					else
					{
						if (!wait)
						{
							throw new DBIDPreSecondCountLimitException();
						}
						long num2 = 1000 - GetSystemTimeStamp() % 1000;
						LogGame.LogWarning("allocAndWaitId thread sleep " + num2);
						Thread.Sleep((int)num2);
						num++;
						ResetStatus(num);
					}
				}
			}
			else
			{
				if (num < lastTimeSecond)
				{
					clockMovedBackwards_lastTimeSecond = lastTimeSecond;
					return AllocId(wait);
				}
				ResetStatus(num);
			}
			currentSecondAllocIdCnt++;
			return (long)((ulong)(0 | ((serverId & 0x7FF) << 52)) | (((ulong)num & 0x7FFFFFFFuL) << 21) | (ulong)((exTag & 0xFFFF) << 5)) | (++id & 0x1F);
		}
	}

	private void ResetStatus(int newSecond)
	{
		if (currentSecondAllocIdCnt > maxPreSecondAllocIdCnt)
		{
			maxPreSecondAllocIdCnt = currentSecondAllocIdCnt;
		}
		currentSecondAllocIdCnt = 0L;
		lastTimeSecond = newSecond;
	}

	public static void Test()
	{
		int mAX_PRE_SECOND_CNT = MAX_PRE_SECOND_CNT;
		HashSet<long> hashSet = new HashSet<long>(mAX_PRE_SECOND_CNT);
		LocalGUIDAllocator localGUIDAllocator = new LocalGUIDAllocator();
		Debug.LogWarning("start test1");
		long num = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		int num2 = 0;
		for (int i = 0; i < mAX_PRE_SECOND_CNT; i++)
		{
			try
			{
				long num3 = localGUIDAllocator.AllocId();
				if (num3 != 0L && !hashSet.Add(num3))
				{
					Debug.LogWarning("dup :" + num3);
				}
			}
			catch (DBIDPreSecondCountLimitException)
			{
				num2++;
			}
		}
		Debug.LogWarning("如果testCnt>MAX_PRE_SECOND_CNT这里是正常的 errCnt:" + num2);
		Debug.LogWarning("time :" + (DateTimeOffset.Now.ToUnixTimeMilliseconds() - num));
		Debug.LogWarning("end test1");
		hashSet = new HashSet<long>(mAX_PRE_SECOND_CNT);
		Debug.LogWarning("start test2");
		num = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		for (int j = 0; j < mAX_PRE_SECOND_CNT; j++)
		{
			long num4 = localGUIDAllocator.AllocAndWaitId();
			if (num4 != 0L && !hashSet.Add(num4))
			{
				Debug.LogWarning("dup :" + num4);
			}
		}
		Debug.LogWarning("time :" + (DateTimeOffset.Now.ToUnixTimeMilliseconds() - num));
		Debug.LogWarning("end test2");
	}
}
