using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LogStack : HotBehaviour
{
	[SerializeField]
	private string _tag = string.Empty;

	public List<string> stateLogs = new List<string>();

	private List<string> logStacks = new List<string>();

	public int showStackIndex = -1;

	public List<string> LogStacks
	{
		[CompilerGenerated]
		get
		{
			return logStacks;
		}
	}

	public static LogStack Create(GameObject go, string tag)
	{
		if (!HotApp.inst.IsEditor)
		{
			return null;
		}
		LogStack logStack = go.AddHotComponent<LogStack>();
		logStack.Init(tag);
		return logStack;
	}

	private void Init(string tag)
	{
		_tag = tag;
	}

	public void Log(string log)
	{
		if (stateLogs.Count >= 150)
		{
			stateLogs.RemoveAt(0);
			logStacks.RemoveAt(0);
		}
		stateLogs.Add(WMUtils.Tick + " " + log);
		StackFrame[] frames = new StackTrace(0, fNeedFileInfo: true).GetFrames();
		string text = string.Empty;
		for (int i = 0; i < frames.Length; i++)
		{
			string text2 = text;
			text = text2 + frames[i].GetFileName() + ":" + frames[i].GetFileLineNumber() + " (" + frames[i].GetMethod().Name + ")\n";
		}
		logStacks.Add(text);
	}

	public override void Update()
	{
		if (showStackIndex != -1)
		{
			UnityEngine.Debug.LogError(logStacks.get_Item(showStackIndex));
			showStackIndex = -1;
		}
	}
}
