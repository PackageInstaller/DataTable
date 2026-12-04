using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

namespace IQIGame.Rendering;

internal sealed class AndroidBatterySampler : IDisposable
{
	private sealed class Snapshot
	{
		internal readonly double Time;

		internal readonly SmartBatterySignal Signal;

		internal Snapshot(double time, SmartBatterySignal signal)
		{
			Time = time;
			Signal = signal;
		}
	}

	private static int _activeWorkers;

	private readonly Func<BatteryReading> _reader;

	private readonly Func<double> _clock;

	private readonly SmartBatteryHistory _history = new SmartBatteryHistory();

	private readonly AutoResetEvent _wake;

	private Snapshot _latest;

	private volatile bool _stop;

	private volatile bool _closed;

	private int _busy;

	private double _requestedAt;

	public static int ActiveWorkers => Volatile.Read(ref _activeWorkers);

	public bool Closed => _closed;

	public bool Busy => Volatile.Read(ref _busy) != 0;

	public static AndroidBatterySampler TryCreate()
	{
		if (ActiveWorkers != 0)
		{
			return null;
		}
		return TryCreate(ReadAndroid, MonotonicSeconds);
	}

	internal static AndroidBatterySampler TryCreate(Func<BatteryReading> reader, Func<double> clock)
	{
		if (Interlocked.CompareExchange(ref _activeWorkers, 1, 0) != 0)
		{
			return null;
		}
		try
		{
			return new AndroidBatterySampler(reader, clock);
		}
		catch
		{
			Volatile.Write(ref _activeWorkers, 0);
			throw;
		}
	}

	private AndroidBatterySampler(Func<BatteryReading> reader, Func<double> clock)
	{
		_reader = reader;
		_clock = clock;
		_wake = new AutoResetEvent(initialState: false);
		try
		{
			Thread thread = new Thread(Run);
			thread.IsBackground = true;
			thread.Name = "IQIRender电池采样";
			thread.Start();
		}
		catch
		{
			_wake.Dispose();
			throw;
		}
	}

	private static double MonotonicSeconds()
	{
		return (double)Stopwatch.GetTimestamp() * 1.0 / (double)Stopwatch.Frequency;
	}

	public bool RequestSample()
	{
		if (_stop || _closed || Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
		{
			return false;
		}
		_requestedAt = _clock();
		Wake();
		return true;
	}

	public SmartBatterySignal Read()
	{
		Snapshot snapshot = Volatile.Read(ref _latest);
		double num = _clock();
		if (snapshot == null || num < snapshot.Time || num - snapshot.Time > 90.0)
		{
			return default;
		}
		return snapshot.Signal;
	}

	public void Dispose()
	{
		_stop = true;
		Wake();
	}

	private void Wake()
	{
		try
		{
			_wake.Set();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void Run()
	{
		try
		{
			try
			{
				Thread.CurrentThread.Priority = System.Threading.ThreadPriority.BelowNormal;
			}
			catch
			{
			}
			while (true)
			{
				_wake.WaitOne();
				if (_stop)
				{
					break;
				}
				if (Busy)
				{
					BatteryReading batteryReading;
					try
					{
						batteryReading = _reader();
					}
					catch
					{
						batteryReading = new BatteryReading
						{
							Temperature = float.NaN,
							Plugged = -1
						};
					}
					if (_stop)
					{
						break;
					}
					double num = _clock();
					if (num - _requestedAt > 10.0)
					{
						batteryReading.Temperature = float.NaN;
					}
					_history.Add(num, batteryReading.Temperature, batteryReading.Plugged);
					Volatile.Write(ref _latest, new Snapshot(num, _history.Read(num)));
					Volatile.Write(ref _busy, 0);
				}
			}
		}
		catch
		{
			Volatile.Write(ref _latest, null);
		}
		finally
		{
			_wake.Dispose();
			Volatile.Write(ref _busy, 0);
			Volatile.Write(ref _activeWorkers, 0);
			_closed = true;
		}
	}

	private static BatteryReading ReadAndroid()
	{
		BatteryReading result = new BatteryReading
		{
			Temperature = float.NaN,
			Plugged = -1
		};
		if (AndroidJNI.AttachCurrentThread() != 0)
		{
			return result;
		}
		try
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.content.IntentFilter", "android.intent.action.BATTERY_CHANGED");
			using AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("registerReceiver", new object[2] { null, androidJavaObject2 });
			if (androidJavaObject3 == null)
			{
				return result;
			}
			int num = androidJavaObject3.Call<int>("getIntExtra", new object[2] { "temperature", -9999 });
			result.Temperature = ((num == -9999) ? float.NaN : ((float)num / 10f));
			result.Plugged = androidJavaObject3.Call<int>("getIntExtra", new object[2] { "plugged", -1 });
			return result;
		}
		finally
		{
			AndroidJNI.DetachCurrentThread();
		}
	}
}
