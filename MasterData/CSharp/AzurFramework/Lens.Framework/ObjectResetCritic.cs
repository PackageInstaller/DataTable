using System;
using System.IO;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Framework;

public class ObjectResetCritic : MonoBehaviour
{
	public RefCritic.CriticType criticType = RefCritic.CriticType.FullRecord;

	public bool streamingLog = true;

	private static string snapshotPath => string.Format($"{AzurLogManager.PersistentPath}/Snapshot/Critic.{DateTime.Now:yyyy_MMdd_HHmm_ss}.json");

	private static string snapshotCSVPath => string.Format($"{AzurLogManager.PersistentPath}/Snapshot/Critic.{DateTime.Now:yyyy_MMdd_HHmm_ss}.csv");

	[ContextMenu("Snapshot")]
	public void Snapshot()
	{
		string text = ClassManager.s_critic?.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			string text2 = snapshotPath;
			string directoryName = Path.GetDirectoryName(text2);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(text2, text);
			Debug.LogFormat("write file success: {0}", text2);
			string text3 = snapshotCSVPath;
			string contents = ClassManager.s_critic?.ToCSV();
			File.WriteAllText(text3, contents);
			Debug.LogFormat("write CSV success: {0}", text3);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
	}

	private void Reset()
	{
		_SyncCriticType();
	}

	private void OnValidate()
	{
		_SyncCriticType();
	}

	private void _SyncCriticType()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (criticType == RefCritic.CriticType.None)
		{
			if (ClassManager.s_critic != null)
			{
				ClassManager.s_critic.criticType = RefCritic.CriticType.None;
			}
			return;
		}
		if (ClassManager.s_critic == null)
		{
			ClassManager.s_critic = new RefCritic();
		}
		ClassManager.s_critic.criticType = criticType;
		ClassManager.s_critic.streamingLog = streamingLog;
	}
}
