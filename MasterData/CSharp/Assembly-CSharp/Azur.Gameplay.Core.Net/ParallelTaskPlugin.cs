using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Core.Net;

public sealed class ParallelTaskPlugin : NetPluginBase
{
	private string m_PersistentPath = string.Empty;

	private System.Threading.Tasks.Task m_parallelTask;

	private CancellationTokenSource m_parallelTaskCancellationTokenSource;

	private CancellationToken m_parallelCancellationToken;

	public Action parallelThreadHandler;

	private string m_SavePath => $"{MPersistentPath}/MainThread_Logs/";

	private string MPersistentPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_PersistentPath))
			{
				m_PersistentPath = Path.Combine(Application.dataPath, "../PersistentDataPath");
				if (!Directory.Exists(m_PersistentPath))
				{
					Directory.CreateDirectory(m_PersistentPath);
				}
			}
			return m_PersistentPath;
		}
	}

	public override ENetPluginType PluginType => ENetPluginType.Parallel;

	public override void Initialize(IChannel channel)
	{
		base.Initialize(channel);
	}

	public override void Dispose()
	{
		base.Dispose();
		StopParallelThread();
		parallelThreadHandler = null;
	}

	public override void AfterCreateSocket()
	{
		base.AfterCreateSocket();
		try
		{
			StopParallelThread();
		}
		catch (Exception)
		{
		}
		m_parallelTaskCancellationTokenSource = new CancellationTokenSource();
		m_parallelCancellationToken = m_parallelTaskCancellationTokenSource.Token;
		m_parallelCancellationToken.Register(() =>
		{
		});
		_ = MPersistentPath;
		m_parallelTask = new System.Threading.Tasks.Task(ParallelThread, m_parallelCancellationToken, TaskCreationOptions.PreferFairness);
		m_parallelTask.Start();
	}

	public override void BeforeDisposeSocket()
	{
		base.BeforeDisposeSocket();
		StopParallelThread();
	}

	public void ParallelThread()
	{
		int num = 0;
		double num2 = 0.0;
		while (true)
		{
			try
			{
				m_parallelCancellationToken.ThrowIfCancellationRequested();
				Thread.Sleep(150);
				parallelThreadHandler?.Invoke();
			}
			catch (ThreadAbortException)
			{
				m_parallelTaskCancellationTokenSource.Cancel();
			}
			double num3 = MonotonicTime.NowSeconds();
			float num4 = 30f * (float)(num + 1);
			if (!(num2 > 0.0) || !(num3 < (double)num4 + num2))
			{
				if (CheckMainThreadBlock(num4))
				{
					num2 = num3;
					num++;
				}
				else
				{
					num2 = 0.0;
					num = 0;
				}
			}
		}
	}

	private bool CheckMainThreadBlock(float _overtime)
	{
		double num = MonotonicTime.NowSeconds();
		if (LogicUpdateCtrl.isPaused || LogicUpdateCtrl.isProfilerEnabled || LogicUpdateCtrl.isFrameDebuggerEnabled)
		{
			LogicUpdateCtrl.aliveTime = num;
			LogicUpdateCtrl.aliveCheckDelayFrame = 0;
			return false;
		}
		bool result = false;
		double aliveTime = LogicUpdateCtrl.aliveTime;
		if (num - aliveTime > (double)_overtime)
		{
			if (LogicUpdateCtrl.isPaused)
			{
				LogicUpdateCtrl.aliveTime = num;
				LogicUpdateCtrl.aliveCheckDelayFrame = 0;
				return false;
			}
			if (LogicUpdateCtrl.aliveCheckDelayFrame < 3)
			{
				LogicUpdateCtrl.aliveCheckDelayFrame++;
				return false;
			}
			int aliveCheckDelayFrame = LogicUpdateCtrl.aliveCheckDelayFrame;
			try
			{
				result = true;
				string text = "[主线程挂起警告]\n";
				text += $"挂起开始时间(本机时间): {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\n";
				text += $"当前时间(本机时间): {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\n";
				text += $"挂起时长: {num - aliveTime:F2} 秒 容忍:{aliveCheckDelayFrame}次\n";
				text += $"当前时间: {num:F2} 秒\n";
				text += $"记录时间: {aliveTime:F2} 秒\n";
				text += "可能原因: 资源加载耗时过长\n";
				text += "----------------------------------------\n";
				Directory.CreateDirectory(m_SavePath);
				string text2 = m_SavePath + "/MainThreadHangLog_AzurAssets_" + DateTime.Now.ToString("yyyy_MM_dd_HH") + ".txt";
				File.AppendAllText(text2, text);
				MJLog.LogError("主线程挂起超过{0}秒，已记录到日志文件: {1}", _overtime, text2, ELogModule.Net);
			}
			catch (Exception ex)
			{
				MJLog.LogError("记录主线程挂起信息时出错: {0}", ex.ToString(), ELogModule.Net);
			}
		}
		return result;
	}

	private void StopParallelThread()
	{
		try
		{
			if (m_parallelTask != null && m_parallelTaskCancellationTokenSource != null)
			{
				m_parallelTaskCancellationTokenSource.Cancel();
				m_parallelTaskCancellationTokenSource.Dispose();
				m_parallelTask = null;
			}
			Thread.MemoryBarrier();
		}
		catch (Exception ex)
		{
			MJLog.LogError("StopReceiveThread: {0}", ex.ToString(), ELogModule.Net);
		}
	}
}
