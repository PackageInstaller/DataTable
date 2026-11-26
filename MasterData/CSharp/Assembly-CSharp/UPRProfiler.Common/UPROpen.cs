using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

namespace UPRProfiler.Common;

public class UPROpen
{
	private static StringBuilder builder = new StringBuilder();

	private static readonly Guid MyProjectId = default;

	public static bool SendCustomizedData(string subjectName, string groupName, string chartType, Dictionary<string, string> data)
	{
		if (!NetworkServer.isConnected || data.Count == 0)
		{
			return false;
		}
		builder.Remove(0, builder.Length);
		chartType = ((chartType == "") ? "table" : chartType);
		builder.Append(subjectName);
		builder.Append("|");
		builder.Append(groupName);
		builder.Append("|");
		builder.Append(chartType);
		builder.Append("|");
		builder.Append("{");
		foreach (KeyValuePair<string, string> datum in data)
		{
			builder.AppendFormat(" \"{0}\":\"{1}\",", datum.Key, datum.Value);
		}
		builder.Remove(builder.Length - 1, 1);
		builder.Append("}");
		NetworkServer.SendMessage(new UPRMessage
		{
			rawBytes = Encoding.ASCII.GetBytes(builder.ToString()),
			type = 3
		});
		return true;
	}

	public static bool AddFrameTag(string tagName = "")
	{
		return sendCustomizedAction("tag", tagName);
	}

	public static bool CaptureObjectSnapshot()
	{
		return sendCustomizedAction("object");
	}

	public static bool CaptureMemorySnapshot()
	{
		return sendCustomizedAction("memory");
	}

	private static bool sendCustomizedAction(string action, string actionName = "")
	{
		if (!NetworkServer.isConnected)
		{
			return false;
		}
		int num = 0;
		if (Thread.CurrentThread.ManagedThreadId == InnerPackageS.mainThreadId)
		{
			num = Time.frameCount;
		}
		NetworkServer.SendMessage(new UPRMessage
		{
			rawBytes = Encoding.ASCII.GetBytes($"{{{action}|{actionName}|{num}}}"),
			type = 6
		});
		return true;
	}

	public static void onStartPackageProfiling()
	{
	}

	public static void onStopPackageProfiling()
	{
	}

	public static bool StopUPRProfiling()
	{
		return sendCustomizedAction("stop");
	}
}
