using System;
using System.Collections;
using System.Text;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using UnityEngine;

public class CommandLineModuleTime : CommandLineModule
{
	private void Start()
	{
		commands.Add("timescale", TimeScale);
		commands.Add("slowmo", SlowMo);
		commands.Add("slomo", SlowMo);
		commands.Add("slowmotion", SlowMo);
		commands.Add("devicetime", DeviceTime);
		commands.Add("currenttimescale", CurrentTimeScale);
		commands.Add("currentts", CurrentTimeScale);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("timescale float:amount\n");
		stringBuilder.Append("slowmo float:amount float:duration\n");
		stringBuilder.Append("devicetime\n");
		stringBuilder.Append("currenttimescale");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void TimeScale(string[] _1)
	{
		Time.timeScale = float.Parse(_1[2]);
		CommandLineCore.Print("TimeScale set to " + Time.timeScale);
	}

	private void SlowMo(string[] _1)
	{
		string s = _1[2];
		string s2 = _1[3];
		StartCoroutine(ActivateSlowMo(float.Parse(s), float.Parse(s2)));
	}

	private IEnumerator ActivateSlowMo(float _1, float _1)
	{
		Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.CommandLineModuleTime, _1);
		yield return new WaitForSecondsRealtime(_1);
		Singleton<TimeScaleManager>.Instance.ResetOverrideTimeScale(EOverrideTimeScaleStackId.CommandLineModuleTime);
	}

	private void DeviceTime(string[] _1)
	{
		CommandLineCore.Print(DateTime.Now.ToString());
	}

	private void CurrentTimeScale(string[] _1)
	{
		CommandLineCore.Print("Current TimeScale: " + Time.timeScale);
	}
}
