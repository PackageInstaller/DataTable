using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class CommonTimeManager : BasePlay<EPlayerEvent>
{
	private Dictionary<int, CommonTimeData> m_CommonTimeMap = new Dictionary<int, CommonTimeData>();

	protected override void OnDispose()
	{
		foreach (KeyValuePair<int, CommonTimeData> item in m_CommonTimeMap)
		{
			item.Value.OnReset();
		}
		m_CommonTimeMap.Clear();
	}

	public bool TryGetCommonTime(int timeId, ref CommonTimeData commonTimeData)
	{
		bool flag = m_CommonTimeMap.TryGetValue(timeId, out var value);
		if (flag)
		{
			commonTimeData.TimeId = value.TimeId;
			commonTimeData.StartTime = value.StartTime;
			commonTimeData.EndTime = value.EndTime;
		}
		return flag;
	}

	public bool TryGetStartTime(int timeId, out ulong startTime)
	{
		startTime = 0uL;
		bool flag = m_CommonTimeMap.TryGetValue(timeId, out var value);
		if (flag)
		{
			startTime = value.StartTime;
		}
		return flag;
	}

	public bool TryGetEndTime(int timeId, out ulong endTime)
	{
		endTime = 0uL;
		bool flag = m_CommonTimeMap.TryGetValue(timeId, out var value);
		if (flag)
		{
			endTime = value.EndTime;
		}
		return flag;
	}

	public void UpdateTime(CommonTimeConf sync)
	{
		if (sync == null)
		{
			MJLog.LogError("网络消息 CommonTimeConf 为空", ELogModule.CommonTime);
			return;
		}
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			foreach (CommonTimeId dataList in sync.dataLists)
			{
				UpdateSingleTime((int)dataList.timeId, dataList.startTime, dataList.endTime);
				value.Add((int)dataList.timeId);
			}
			List<int> value2;
			using (AzurCollectionPool<List<int>, int>.Get(out value2))
			{
				foreach (KeyValuePair<int, CommonTimeData> item in m_CommonTimeMap)
				{
					if (!value.Contains(item.Key))
					{
						value2.Add(item.Key);
					}
				}
				foreach (int item2 in value2)
				{
					CommonTimeData obj = m_CommonTimeMap.get_Item(item2);
					m_CommonTimeMap.Remove(item2);
					ClassManager.Free(obj);
				}
			}
		}
	}

	public bool IsTimeLimitOnline(int timeLimitId, double time)
	{
		CommonTimeData commonTimeData = ClassManager.Get<CommonTimeData>();
		TryGetCommonTime(timeLimitId, ref commonTimeData);
		bool result = time >= (double)commonTimeData.StartTime && time <= (double)commonTimeData.EndTime;
		ClassManager.Free(commonTimeData);
		return result;
	}

	private void UpdateSingleTime(int id, ulong startTime, ulong endTime)
	{
		if (m_CommonTimeMap.ContainsKey(id))
		{
			m_CommonTimeMap.get_Item(id).EndTime = endTime;
			m_CommonTimeMap.get_Item(id).StartTime = startTime;
			return;
		}
		CommonTimeData commonTimeData = ClassManager.Get<CommonTimeData>();
		commonTimeData.TimeId = id;
		commonTimeData.StartTime = startTime;
		commonTimeData.EndTime = endTime;
		m_CommonTimeMap.TryAdd(id, commonTimeData);
	}

	private void test(string conditionString)
	{
	}
}
