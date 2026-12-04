#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CSnap.Core;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class DsaPingManager : IDisposable
{
	private class PingJob
	{
		public string ipAddress;

		public int areaId;

		public int pingResult;

		public PingJob(string ip, int areaid)
		{
			ipAddress = ip;
			areaId = areaid;
			pingResult = -2;
		}
	}

	private int _areaId = -1;

	private int _randomAreaId = -1;

	private bool _isChecking;

	private long _lastTime;

	private float CONST_TIME_INTERVAL = 30f;

	private float CONST_PING_TIMEOUT = 1f;

	private int CONST_PING_LIMIT_COUNT = 10;

	private readonly CancellationTokenSource _globalCts = new CancellationTokenSource();

	private bool _disposed;

	public int AreaId
	{
		get
		{
			if (_areaId <= -1)
			{
				return _randomAreaId;
			}
			return _areaId;
		}
	}

	public bool CanCheckPing => (float)(Util.GetServerTimeStamp() - _lastTime) > CONST_TIME_INTERVAL;

	public async void CheckPing(List<DsaServerList> dsaServerList)
	{
		if (_disposed)
		{
			CSnapLogInstance.Warning("[Ping] DsaPingManager已释放，忽略请求");
			return;
		}
		if (_isChecking)
		{
			CSnapLogInstance.Warning("[Ping] 检测已在进行中，忽略新请求");
			return;
		}
		List<int> list = dsaServerList.Select((DsaServerList s) => s.DsaAreaId).Distinct().ToList();
		if (list.Count > 0)
		{
			_randomAreaId = list.get_Item(UnityEngine.Random.Range(0, list.Count));
			_isChecking = true;
			try
			{
				_areaId = await GetBestAreaAsync(dsaServerList, _globalCts.Token);
				_lastTime = Util.GetServerTimeStamp();
				return;
			}
			catch (Exception ex)
			{
				CSnapLogInstance.Error("[Ping] 检测过程中发生错误: " + ex.Message);
				return;
			}
			finally
			{
				_isChecking = false;
			}
		}
		_randomAreaId = -1;
		CSnapLogInstance.Error("[Ping] DsaServerList 数据中 无有效AreaId！");
	}

	private async Task<int> GetBestAreaAsync(List<DsaServerList> serverList, CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		List<PingJob> allPingTasks = new List<PingJob>();
		Dictionary<int, List<PingJob>> areaToJobsDict = new Dictionary<int, List<PingJob>>();
		foreach (DsaServerList server in serverList)
		{
			if (server.Dsa == null)
			{
				continue;
			}
			foreach (DsaServerInfo item2 in server.Dsa)
			{
				if (!string.IsNullOrEmpty(item2.Ip))
				{
					PingJob item = new PingJob(item2.Ip, server.DsaAreaId);
					allPingTasks.Add(item);
					if (!areaToJobsDict.ContainsKey(server.DsaAreaId))
					{
						areaToJobsDict.set_Item(server.DsaAreaId, new List<PingJob>());
					}
					areaToJobsDict.get_Item(server.DsaAreaId).Add(item);
				}
			}
		}
		if (allPingTasks.Count == 0)
		{
			return -1;
		}
		int totalBatches = (int)System.Math.Ceiling((double)allPingTasks.Count / (double)CONST_PING_LIMIT_COUNT);
		for (int i = 0; i < totalBatches; i++)
		{
			ct.ThrowIfCancellationRequested();
			await System.Threading.Tasks.Task.WhenAll((from job in allPingTasks.Skip(i * CONST_PING_LIMIT_COUNT).Take(CONST_PING_LIMIT_COUNT).ToList()
				select SendPingAsync(job, ct)).ToArray());
			if (i < totalBatches - 1)
			{
				await System.Threading.Tasks.Task.Delay(10);
			}
		}
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (KeyValuePair<int, List<PingJob>> item3 in areaToJobsDict)
		{
			int key = item3.Key;
			List<PingJob> value = item3.Value;
			foreach (PingJob item4 in value)
			{
				Debug.Log($"[Ping] pingResult = {item4.pingResult}");
			}
			List<int> list = (from j in value
				where j.pingResult >= 0
				select j.pingResult).ToList();
			if (list.Count == 0)
			{
				dictionary.set_Item(key, 3.4028234663852886E+38);
			}
			else
			{
				dictionary.set_Item(key, list.Average());
			}
		}
		if (dictionary.Count == 0)
		{
			return -1;
		}
		KeyValuePair<int, double> keyValuePair = dictionary.OrderBy((KeyValuePair<int, double> pair) => pair.Value).First();
		return (keyValuePair.Value < 3.4028234663852886E+38) ? keyValuePair.Key : (-1);
	}

	private async System.Threading.Tasks.Task SendPingAsync(PingJob job, CancellationToken globalCt)
	{
		CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(globalCt, new CancellationTokenSource(TimeSpan.FromSeconds(CONST_PING_TIMEOUT)).Token);
		try
		{
			if (cts.Token.IsCancellationRequested)
			{
				return;
			}
			Ping ping = new Ping(job.ipAddress);
			float startTime = Time.realtimeSinceStartup;
			while (!ping.isDone)
			{
				if (cts.Token.IsCancellationRequested)
				{
					job.pingResult = -1;
					ping.DestroyPing();
					return;
				}
				if (Time.realtimeSinceStartup - startTime > CONST_PING_TIMEOUT)
				{
					job.pingResult = -1;
					ping.DestroyPing();
					return;
				}
				await System.Threading.Tasks.Task.Yield();
			}
			job.pingResult = ping.time;
			ping.DestroyPing();
		}
		catch (OperationCanceledException)
		{
			if (job.pingResult != -1)
			{
				job.pingResult = -1;
			}
		}
		catch (Exception ex2)
		{
			job.pingResult = -1;
			CSnapLogInstance.Warning("[Ping] " + job.ipAddress + " 错误: " + ex2.Message);
		}
		finally
		{
			cts.Dispose();
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_globalCts?.Cancel();
			_globalCts?.Dispose();
			_isChecking = false;
			_areaId = -1;
			_randomAreaId = -1;
			_disposed = true;
		}
	}
}
