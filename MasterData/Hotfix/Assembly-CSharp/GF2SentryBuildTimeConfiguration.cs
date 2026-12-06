using System;
using System.Collections.Generic;
using Sentry;
using Sentry.Unity;
using UnityEngine;

public class GF2SentryBuildTimeConfiguration : SentryBuildTimeOptionsConfiguration
{
	public override void Configure(SentryUnityOptions EGDBNFCGDDA, SentryCliOptions CGMBJNCKLCD)
	{
		Debug.Log("GF2SentryBuildTimeConfiguration::Configure() called");
		EGDBNFCGDDA.Enabled = true;
		EGDBNFCGDDA.CaptureInEditor = true;
		EGDBNFCGDDA.Environment = "GF2";
		EGDBNFCGDDA.Il2CppLineNumberSupportEnabled = false;
		EGDBNFCGDDA.AndroidNativeInitializationType = NativeInitializationType.Runtime;
		EGDBNFCGDDA.EnableLogDebouncing = true;
		EGDBNFCGDDA.DebounceTimeLog = TimeSpan.FromSeconds(1.0);
		EGDBNFCGDDA.DebounceTimeWarning = TimeSpan.FromSeconds(1.0);
		EGDBNFCGDDA.DebounceTimeError = TimeSpan.FromSeconds(1.0);
		EGDBNFCGDDA.Debug = false;
		EGDBNFCGDDA.DiagnosticLevel = SentryLevel.Warning;
		EGDBNFCGDDA.AddBreadcrumbsForLogType = new Dictionary<LogType, bool>
		{
			{
				LogType.Log,
				true
			},
			{
				LogType.Error,
				true
			},
			{
				LogType.Assert,
				true
			},
			{
				LogType.Warning,
				true
			},
			{
				LogType.Exception,
				true
			}
		};
		EGDBNFCGDDA.MaxBreadcrumbs = 25;
		EGDBNFCGDDA.AttachScreenshot = false;
		EGDBNFCGDDA.SampleRate = 0.9999f;
		EGDBNFCGDDA.TracesSampleRate = 0.0;
	}
}
