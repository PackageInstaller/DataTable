using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using UPRProfiler.Common;
using UnityEngine;

namespace UPRProfiler;

[Serializable]
[ExecuteAlways]
public class ProfileResults
{
	public ProfileResultsObject m_ResultsObj;

	private static string m_PersistencePath;

	private static ProfileResults m_Instance;

	public static ProfileResults GetInstance(string persistencePath)
	{
		if (m_Instance != null && persistencePath == m_PersistencePath)
		{
			return m_Instance;
		}
		return new ProfileResults(persistencePath);
	}

	private ProfileResults(string persistencePath)
	{
		m_PersistencePath = persistencePath;
		m_ResultsObj = ScriptableObject.CreateInstance<ProfileResultsObject>();
		Load();
	}

	public void Save()
	{
		string contents = JsonUtility.ToJson(m_ResultsObj);
		File.WriteAllText(m_PersistencePath, contents);
	}

	private void Load()
	{
		if (File.Exists(m_PersistencePath))
		{
			JsonUtility.FromJsonOverwrite(File.ReadAllText(m_PersistencePath), m_ResultsObj);
		}
		if (m_ResultsObj.ParticleSystemCheckResults == null)
		{
			m_ResultsObj.ParticleSystemCheckResults = new List<ParticleSystemCheckResult>();
		}
	}

	public void UpdateIndex(int playIndex)
	{
		m_ResultsObj.PlayIndex = playIndex;
	}

	public int GetIndex()
	{
		return m_ResultsObj.PlayIndex;
	}

	public void Append(ParticleSystemCheckResult item)
	{
		try
		{
			Summarize(item);
			m_ResultsObj.ParticleSystemCheckResults.Add(item);
		}
		catch (Exception ex)
		{
			Debug.Log("Catch exception when summarizing result: " + ex.Message);
		}
	}

	private static void Summarize(ParticleSystemCheckResult item)
	{
		item.Summary = new Summary();
		item.Summary.PrefabName = item.ParticleSystemPath;
		item.Summary.DrawCallAvg = item.DrawCalls.Average();
		item.Summary.DrawCallMax = item.DrawCalls.Max();
		item.Summary.FrameTimeAvg = item.FrameTimes.Average();
		item.Summary.FrameTimeMax = item.FrameTimes.Max();
		item.Summary.MemoryUsageAvg = item.MemoryUsages.Average();
		item.Summary.MemoryUsageMax = item.MemoryUsages.Max();
		item.Summary.ParticleCountAvg = item.ParticleCounts.Average();
		item.Summary.ParticleCountMax = item.ParticleCounts.Max();
		item.Summary.ParticleCountSum = item.ParticleCounts.Sum();
	}

	public List<ParticleSystemCheckResult> GetResults()
	{
		return m_ResultsObj.ParticleSystemCheckResults;
	}

	public void UploadResults()
	{
		m_ResultsObj.ProjectId = UPRToolSetting.Instance.projectId;
		m_ResultsObj.Properties = new ProfileResultsObject.PropertiesField(Utils.PackageVersion);
		string data = JsonUtility.ToJson(m_ResultsObj);
		string address = Utils.UploadHost + "/particle-system-check";
		ResultUploadResp resultUploadResp = JsonUtility.FromJson<ResultUploadResp>(new WebClient
		{
			Headers = { [HttpRequestHeader.ContentType] = "application/json" }
		}.UploadString(address, data));
		Debug.Log("Browse profile result via UPR Web: " + Utils.BrowserHost + "/particle-system-check/" + resultUploadResp.ParticleSystemCheckId);
	}
}
