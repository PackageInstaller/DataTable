using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using Newtonsoft.Json;
using UPRProfiler.Common;
using UnityEngine;

public class AssetChecker
{
	public abstract class BaseRule
	{
		public abstract string Name { get; }

		public abstract string Description { get; }

		public abstract void Check(out List<RuleResult> results);
	}

	public class AssetRuntimeCheckUploadPayload : ScriptableObject
	{
		public string AssetRuntimeCheckId { get; set; }

		public List<AssetRuntimeCheckResultRow> AssetRuntimeCheckResults { get; set; }

		public Dictionary<string, string> Properties { get; set; }
	}

	[Serializable]
	public class AssetRuntimeCheckResultRow
	{
		public string AssetPath;

		public int RuleInstanceId;

		public string RuleName;

		public string RuleDescription;

		public Dictionary<string, string> Properties;
	}

	public struct RuleResult
	{
		public string AssetPath;

		public Dictionary<string, string> Properties;
	}

	public static void Start()
	{
		string text = ParseCheckId();
		Console.WriteLine("Asset Runtime Check: " + text);
		List<AssetRuntimeCheckResultRow> list = new List<AssetRuntimeCheckResultRow>();
		int num = 0;
		foreach (Type allRule in GetAllRules())
		{
			BaseRule baseRule = (BaseRule)Activator.CreateInstance(allRule);
			baseRule.Check(out var results);
			foreach (RuleResult item in results)
			{
				list.Add(new AssetRuntimeCheckResultRow
				{
					AssetPath = item.AssetPath,
					RuleInstanceId = num,
					RuleName = baseRule.Name,
					RuleDescription = baseRule.Description,
					Properties = item.Properties
				});
			}
			num++;
		}
		AssetRuntimeCheckUploadPayload assetRuntimeCheckUploadPayload = ScriptableObject.CreateInstance<AssetRuntimeCheckUploadPayload>();
		assetRuntimeCheckUploadPayload.AssetRuntimeCheckResults = list;
		assetRuntimeCheckUploadPayload.AssetRuntimeCheckId = text;
		assetRuntimeCheckUploadPayload.Properties = new Dictionary<string, string> { 
		{
			"PackageVersion",
			Utils.PackageVersion
		} };
		string data = JsonConvert.SerializeObject(assetRuntimeCheckUploadPayload);
		string address = Utils.UploadHost + "/asset-runtime-check";
		WebClient webClient = new WebClient();
		webClient.Headers.set_Item(HttpRequestHeader.ContentType, "application/json");
		webClient.UploadString(address, data);
	}

	private static IEnumerable<Type> GetAllRules()
	{
		return from type in Assembly.GetAssembly(typeof(BaseRule)).GetTypes()
			where type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(BaseRule))
			select type;
	}

	private static string ParseCheckId()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		int i;
		for (i = 0; i < commandLineArgs.Length && !commandLineArgs[i].ToUpper().Contains("RUNTIMECHECKID"); i++)
		{
		}
		if (i + 1 >= commandLineArgs.Length)
		{
			return "";
		}
		return commandLineArgs[i + 1];
	}
}
