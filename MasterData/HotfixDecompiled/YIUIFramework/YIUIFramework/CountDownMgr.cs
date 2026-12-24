namespace YIUIFramework
{
	public class CountDownMgr : MgrSingleton<CountDownMgr>, IManagerUpdate, IManager, ISingleton, IDisposer
	{
		public delegate void TimerCallback(double residueTime, double elapseTime, double totalTime);

		private class CountDownData : IRefPool
		{
			public int Guid;

			public double TotalTime;

			public double Interval;

			public double ElapseTime;

			public double StartTime;

			public double LastCallBackTime;

			public double EndTime;

			public bool Forver;

			public TimerCallback TimerCallback;

			public void Reset(double totalTime, double interval, TimerCallback timerCallback, bool forver = false)
			{
				if (WrappersManagerImpl.IsPatched(2115))
				{
					WrappersManagerImpl.GetPatch(2115).__Gen_Wrap_373(this, totalTime, interval, timerCallback, forver);
					return;
				}
				float time = GetTime();
				TotalTime = totalTime;
				Interval = interval;
				ElapseTime = 0.0;
				StartTime = time;
				LastCallBackTime = time;
				EndTime = (double)time + totalTime;
				Forver = forver;
				TimerCallback = timerCallback;
			}

			public void Recycle()
			{
				if (WrappersManagerImpl.IsPatched(2626))
				{
					WrappersManagerImpl.GetPatch(2626).__Gen_Wrap_11(this);
					return;
				}
				Guid = 0;
				TotalTime = 0.0;
				Interval = 0.0;
				ElapseTime = 0.0;
				StartTime = 0.0;
				LastCallBackTime = 0.0;
				EndTime = 0.0;
				Forver = false;
				TimerCallback = null;
			}
		}

		private Dictionary<int, CountDownData> m_AllCountDown = new Dictionary<int, CountDownData>();

		private Dictionary<int, CountDownData> m_ToAddCountDown = new Dictionary<int, CountDownData>();

		private Dictionary<TimerCallback, int> m_CallbackGuidDic = new Dictionary<TimerCallback, int>();

		private List<int> m_RemoveGuid = new List<int>();

		private int m_MaxCount = 1000;

		private int m_AtCount;

		protected override ETTask<bool> MgrAsyncInit()
		{
			if (WrappersManagerImpl.IsPatched(2602))
			{
				return WrappersManagerImpl.GetPatch(2602).__Gen_Wrap_331(this);
			}
			Initialize();
			return base.MgrAsyncInit();
		}

		private void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(2603))
			{
				WrappersManagerImpl.GetPatch(2603).__Gen_Wrap_11(this);
				return;
			}
			m_AllCountDown.Clear();
			m_RemoveGuid.Clear();
			m_ToAddCountDown.Clear();
			m_CallbackGuidDic.Clear();
			SetEnabled(value: true);
		}

		protected override void OnDispose()
		{
			if (WrappersManagerImpl.IsPatched(2604))
			{
				WrappersManagerImpl.GetPatch(2604).__Gen_Wrap_11(this);
			}
		}

		private static float GetTime()
		{
			if (WrappersManagerImpl.IsPatched(2116))
			{
				return WrappersManagerImpl.GetPatch(2116).__Gen_Wrap_19();
			}
			return Time.realtimeSinceStartup;
		}

		public void ManagerUpdate()
		{
			if (WrappersManagerImpl.IsPatched(2605))
			{
				WrappersManagerImpl.GetPatch(2605).__Gen_Wrap_11(this);
				return;
			}
			float time = GetTime();
			if (m_ToAddCountDown.Count >= 1)
			{
				foreach (CountDownData value in m_ToAddCountDown.Values)
				{
					ToAddCountDownTimer(value);
				}
				m_ToAddCountDown.Clear();
			}
			if (m_RemoveGuid.Count >= 1)
			{
				foreach (int item in m_RemoveGuid)
				{
					RemoveCountDownTimer(item);
				}
				m_RemoveGuid.Clear();
			}
			foreach (CountDownData value2 in m_AllCountDown.Values)
			{
				value2.ElapseTime = (double)time - value2.StartTime;
				if (value2.TotalTime != 0.0 && value2.ElapseTime >= value2.TotalTime)
				{
					value2.ElapseTime = value2.TotalTime;
					Callback(value2);
					if (value2.Forver)
					{
						Restart(value2);
					}
					else
					{
						m_RemoveGuid.Add(value2.Guid);
					}
				}
				else if ((double)time - value2.LastCallBackTime >= value2.Interval)
				{
					value2.LastCallBackTime += value2.Interval;
					Callback(value2);
				}
			}
		}

		private bool TryAdd()
		{
			if (WrappersManagerImpl.IsPatched(2114))
			{
				return WrappersManagerImpl.GetPatch(2114).__Gen_Wrap_21(this);
			}
			return m_AtCount < m_MaxCount;
		}

		private int GetGuid()
		{
			if (WrappersManagerImpl.IsPatched(2118))
			{
				return WrappersManagerImpl.GetPatch(2118).__Gen_Wrap_88(this);
			}
			return IDHelper.GetGuid();
		}

		private void ToAddCountDownTimer(CountDownData countDownData)
		{
			if (WrappersManagerImpl.IsPatched(2606))
			{
				WrappersManagerImpl.GetPatch(2606).__Gen_Wrap_12(this, countDownData);
				return;
			}
			if (m_AllCountDown.ContainsKey(countDownData.Guid))
			{
				Logger.LogError($"<color=red> 添加的这个已经存在 :{countDownData.Guid}</color>");
				return;
			}
			m_AllCountDown.Add(countDownData.Guid, countDownData);
			m_AtCount++;
		}

		private int AddCountDownTimer(CountDownData countDownData)
		{
			if (WrappersManagerImpl.IsPatched(2117))
			{
				return WrappersManagerImpl.GetPatch(2117).__Gen_Wrap_53(this, countDownData);
			}
			int num = (countDownData.Guid = GetGuid());
			m_ToAddCountDown.Add(num, countDownData);
			return num;
		}

		private bool RemoveCountDownTimer(int guid)
		{
			if (WrappersManagerImpl.IsPatched(2607))
			{
				return WrappersManagerImpl.GetPatch(2607).__Gen_Wrap_223(this, guid);
			}
			if (guid == 0)
			{
				return true;
			}
			if (!m_AllCountDown.ContainsKey(guid))
			{
				return false;
			}
			CountDownData iRef = m_AllCountDown[guid];
			m_AllCountDown.Remove(guid);
			RefPool.Put(iRef);
			m_AtCount--;
			return true;
		}

		[IDTag(0)]
		public bool Remove(int guid)
		{
			if (WrappersManagerImpl.IsPatched(2106))
			{
				return WrappersManagerImpl.GetPatch(2106).__Gen_Wrap_223(this, guid);
			}
			if (guid == 0)
			{
				return true;
			}
			if (m_ToAddCountDown.ContainsKey(guid))
			{
				m_RemoveGuid.Add(guid);
				return true;
			}
			if (m_AllCountDown.ContainsKey(guid))
			{
				m_RemoveGuid.Add(guid);
				return true;
			}
			return false;
		}

		[IDTag(0)]
		private bool Restart(CountDownData data)
		{
			if (WrappersManagerImpl.IsPatched(2608))
			{
				return WrappersManagerImpl.GetPatch(2608).__Gen_Wrap_226(this, data);
			}
			data.ElapseTime = 0.0;
			data.LastCallBackTime = GetTime();
			data.StartTime = data.LastCallBackTime;
			data.EndTime = data.LastCallBackTime + data.TotalTime;
			return true;
		}

		[IDTag(1)]
		private void Callback(int guid)
		{
			CountDownData value;
			if (WrappersManagerImpl.IsPatched(2609))
			{
				WrappersManagerImpl.GetPatch(2609).__Gen_Wrap_18(this, guid);
			}
			else if (m_AllCountDown.TryGetValue(guid, out value))
			{
				Callback(value);
			}
		}

		[IDTag(0)]
		private void Callback(CountDownData data)
		{
			if (WrappersManagerImpl.IsPatched(2119))
			{
				WrappersManagerImpl.GetPatch(2119).__Gen_Wrap_12(this, data);
			}
			else
			{
				data.TimerCallback?.Invoke(data.TotalTime - data.ElapseTime, data.ElapseTime, data.TotalTime);
			}
		}

		[IDTag(2)]
		private void Callback(CountDownData data, double elapseTime)
		{
			if (WrappersManagerImpl.IsPatched(2610))
			{
				WrappersManagerImpl.GetPatch(2610).__Gen_Wrap_516(this, data, elapseTime);
			}
			else
			{
				data.TimerCallback?.Invoke(data.TotalTime - elapseTime, elapseTime, data.TotalTime);
			}
		}

		[IDTag(1)]
		public bool Remove(ref int guid)
		{
			if (WrappersManagerImpl.IsPatched(2105))
			{
				return WrappersManagerImpl.GetPatch(2105).__Gen_Wrap_370(this, ref guid);
			}
			bool flag = Remove(guid);
			if (flag)
			{
				guid = 0;
			}
			return flag;
		}

		[IDTag(0)]
		public bool Add(ref int guid, double totalTime, double interval, TimerCallback timerCallback, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2113))
			{
				return WrappersManagerImpl.GetPatch(2113).__Gen_Wrap_374(this, ref guid, totalTime, interval, timerCallback, startCallback);
			}
			if (!TryAdd())
			{
				UnityEngine.Debug.LogError("已经达到可同时倒计时上限 请确认");
				guid = 0;
				return false;
			}
			CountDownData countDownData = RefPool.Get<CountDownData>();
			countDownData.Reset(totalTime, interval, timerCallback);
			guid = AddCountDownTimer(countDownData);
			if (startCallback)
			{
				Callback(countDownData);
			}
			return true;
		}

		[IDTag(3)]
		public bool Add(double totalTime, double interval, TimerCallback timerCallback, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2611))
			{
				return WrappersManagerImpl.GetPatch(2611).__Gen_Wrap_517(this, totalTime, interval, timerCallback, startCallback);
			}
			int guid = 0;
			return Add(ref guid, totalTime, interval, timerCallback, startCallback);
		}

		[IDTag(1)]
		public bool Add(ref int guid, double totalTime, TimerCallback timerCallback, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2112))
			{
				return WrappersManagerImpl.GetPatch(2112).__Gen_Wrap_375(this, ref guid, totalTime, timerCallback, startCallback);
			}
			return Add(ref guid, totalTime, totalTime, timerCallback, startCallback);
		}

		[IDTag(4)]
		public bool Add(double totalTime, TimerCallback timerCallback, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2612))
			{
				return WrappersManagerImpl.GetPatch(2612).__Gen_Wrap_518(this, totalTime, timerCallback, startCallback);
			}
			int guid = 0;
			return Add(ref guid, totalTime, totalTime, timerCallback, startCallback);
		}

		[IDTag(5)]
		public bool Add(ref int guid, double totalTime, double interval, TimerCallback timerCallback, bool forever, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2613))
			{
				return WrappersManagerImpl.GetPatch(2613).__Gen_Wrap_519(this, ref guid, totalTime, interval, timerCallback, forever, startCallback);
			}
			if (!TryAdd())
			{
				UnityEngine.Debug.LogError("已经达到可同时倒计时上限 请确认");
				guid = 0;
				return false;
			}
			CountDownData countDownData = RefPool.Get<CountDownData>();
			countDownData.Reset(totalTime, interval, timerCallback, forever);
			guid = AddCountDownTimer(countDownData);
			if (startCallback)
			{
				Callback(countDownData);
			}
			return true;
		}

		[IDTag(0)]
		public bool SetElapseTime(int guid, double elapseTime)
		{
			if (WrappersManagerImpl.IsPatched(2614))
			{
				return WrappersManagerImpl.GetPatch(2614).__Gen_Wrap_520(this, guid, elapseTime);
			}
			if (!m_AllCountDown.TryGetValue(guid, out var value))
			{
				return false;
			}
			value.ElapseTime = elapseTime;
			value.LastCallBackTime = GetTime();
			return true;
		}

		[IDTag(0)]
		public double GetRemainTime(int guid)
		{
			if (WrappersManagerImpl.IsPatched(2615))
			{
				return WrappersManagerImpl.GetPatch(2615).__Gen_Wrap_521(this, guid);
			}
			if (!m_AllCountDown.TryGetValue(guid, out var value))
			{
				return 0.0;
			}
			return value.TotalTime - value.ElapseTime;
		}

		[IDTag(0)]
		public bool ForceToEndTime(int guid)
		{
			if (WrappersManagerImpl.IsPatched(2616))
			{
				return WrappersManagerImpl.GetPatch(2616).__Gen_Wrap_223(this, guid);
			}
			if (!m_AllCountDown.TryGetValue(guid, out var value))
			{
				return false;
			}
			value.ElapseTime = value.TotalTime;
			Callback(value);
			return Remove(guid);
		}

		[IDTag(1)]
		public bool Restart(int guid)
		{
			if (WrappersManagerImpl.IsPatched(2617))
			{
				return WrappersManagerImpl.GetPatch(2617).__Gen_Wrap_223(this, guid);
			}
			if (!m_AllCountDown.TryGetValue(guid, out var value))
			{
				return false;
			}
			return Restart(value);
		}

		private bool TryAddCallback(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2589))
			{
				return WrappersManagerImpl.GetPatch(2589).__Gen_Wrap_226(this, timerCallback);
			}
			if (m_CallbackGuidDic.ContainsKey(timerCallback))
			{
				UnityEngine.Debug.LogError("当前回调已存在 不能重复添加 如果想重复添加请使用另外一个API 使用GUID");
				return false;
			}
			return true;
		}

		[IDTag(2)]
		public bool Remove(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2587))
			{
				return WrappersManagerImpl.GetPatch(2587).__Gen_Wrap_226(this, timerCallback);
			}
			if (!m_CallbackGuidDic.ContainsKey(timerCallback))
			{
				return false;
			}
			Remove(m_CallbackGuidDic[timerCallback]);
			m_CallbackGuidDic.Remove(timerCallback);
			return true;
		}

		[IDTag(6)]
		public bool Add(TimerCallback timerCallback, double totalTime, double interval, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2618))
			{
				return WrappersManagerImpl.GetPatch(2618).__Gen_Wrap_522(this, timerCallback, totalTime, interval, startCallback);
			}
			if (timerCallback == null)
			{
				Logger.LogError("<color=red> 必须有callback </color>");
				return false;
			}
			if (!TryAddCallback(timerCallback))
			{
				return false;
			}
			int guid = 0;
			bool flag = Add(ref guid, totalTime, interval, timerCallback, startCallback);
			if (flag)
			{
				m_CallbackGuidDic.Add(timerCallback, guid);
			}
			return flag;
		}

		[IDTag(2)]
		public bool Add(TimerCallback timerCallback, double totalTime, bool startCallback = false)
		{
			if (WrappersManagerImpl.IsPatched(2588))
			{
				return WrappersManagerImpl.GetPatch(2588).__Gen_Wrap_515(this, timerCallback, totalTime, startCallback);
			}
			if (timerCallback == null)
			{
				Logger.LogError("<color=red> 必须有callback </color>");
				return false;
			}
			if (!TryAddCallback(timerCallback))
			{
				return false;
			}
			int guid = 0;
			bool flag = Add(ref guid, totalTime, timerCallback, startCallback);
			if (flag)
			{
				m_CallbackGuidDic.Add(timerCallback, guid);
			}
			return flag;
		}

		[IDTag(7)]
		public bool Add(TimerCallback timerCallback, double totalTime, double interval, bool forever, bool startCallback)
		{
			if (WrappersManagerImpl.IsPatched(2619))
			{
				return WrappersManagerImpl.GetPatch(2619).__Gen_Wrap_523(this, timerCallback, totalTime, interval, forever, startCallback);
			}
			if (timerCallback == null)
			{
				Logger.LogError("<color=red> 必须有callback </color>");
				return false;
			}
			if (!TryAddCallback(timerCallback))
			{
				return false;
			}
			int guid = 0;
			bool flag = Add(ref guid, totalTime, interval, timerCallback, forever, startCallback);
			if (flag)
			{
				m_CallbackGuidDic.Add(timerCallback, guid);
			}
			return flag;
		}

		public bool ExistTimerCallback(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2620))
			{
				return WrappersManagerImpl.GetPatch(2620).__Gen_Wrap_226(this, timerCallback);
			}
			return m_CallbackGuidDic.ContainsKey(timerCallback);
		}

		public int GetTimerCallbackGuid(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2621))
			{
				return WrappersManagerImpl.GetPatch(2621).__Gen_Wrap_53(this, timerCallback);
			}
			if (!m_CallbackGuidDic.TryGetValue(timerCallback, out var value))
			{
				return 0;
			}
			return value;
		}

		[IDTag(1)]
		public bool SetElapseTime(TimerCallback timerCallback, double elapseTime)
		{
			if (WrappersManagerImpl.IsPatched(2622))
			{
				return WrappersManagerImpl.GetPatch(2622).__Gen_Wrap_524(this, timerCallback, elapseTime);
			}
			if (!m_CallbackGuidDic.TryGetValue(timerCallback, out var value))
			{
				return false;
			}
			return SetElapseTime(value, elapseTime);
		}

		[IDTag(1)]
		public double GetRemainTime(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2623))
			{
				return WrappersManagerImpl.GetPatch(2623).__Gen_Wrap_525(this, timerCallback);
			}
			if (!m_CallbackGuidDic.TryGetValue(timerCallback, out var value))
			{
				return 0.0;
			}
			return GetRemainTime(value);
		}

		[IDTag(1)]
		public bool ForceToEndTime(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2624))
			{
				return WrappersManagerImpl.GetPatch(2624).__Gen_Wrap_226(this, timerCallback);
			}
			if (!m_CallbackGuidDic.TryGetValue(timerCallback, out var value))
			{
				return false;
			}
			return ForceToEndTime(value);
		}

		[IDTag(2)]
		public bool Restart(TimerCallback timerCallback)
		{
			if (WrappersManagerImpl.IsPatched(2625))
			{
				return WrappersManagerImpl.GetPatch(2625).__Gen_Wrap_226(this, timerCallback);
			}
			if (!m_CallbackGuidDic.TryGetValue(timerCallback, out var value))
			{
				return false;
			}
			return Restart(value);
		}

		public ETTask<bool> <>iFixBaseProxy_MgrAsyncInit()
		{
			return MgrAsyncInit();
		}

		public void <>iFixBaseProxy_OnDispose()
		{
			OnDispose();
		}
	}
}
