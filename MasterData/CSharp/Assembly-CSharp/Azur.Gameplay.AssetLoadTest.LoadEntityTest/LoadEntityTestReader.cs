using System.IO;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.AssetLoadTest.LoadEntityTest;

public class LoadEntityTestReader
{
	private string m_PresetFilePath;

	public LoadEntityTestReader(string presetFileName)
	{
		m_PresetFilePath = FileHelper.GetRawFilePath("Program/GM/LoadTestPreset/" + presetFileName + ".bytes");
	}

	public BaseProcess GenerateProcess(LoadEntityInfoRecorder recorder)
	{
		if (string.IsNullOrEmpty(m_PresetFilePath))
		{
			return null;
		}
		SerialProcess process = SerialProcess.GetProcess(null);
		ParallelProcess parallelProcess = null;
		int num = 0;
		using StreamReader streamReader = new StreamReader(m_PresetFilePath);
		while (!streamReader.EndOfStream)
		{
			string text = streamReader.ReadLine();
			if (string.IsNullOrEmpty(text) || text.StartsWith("//"))
			{
				continue;
			}
			string[] array = text.Split('#');
			if (array.Length != 0 && array[0].Contains("EndParallel"))
			{
				parallelProcess = null;
			}
			if (array.Length < 3)
			{
				continue;
			}
			BaseLoadEntityTestProcess loadEntityProcess = GetLoadEntityProcess(recorder, array[1], array[2]);
			if (loadEntityProcess == null)
			{
				continue;
			}
			if (array[0] != "Serial")
			{
				if (parallelProcess == null)
				{
					parallelProcess = ParallelProcess.GetProcess(null);
					process.AddProcess(parallelProcess);
					num++;
				}
				loadEntityProcess.SetProcessInfo($"并行队列 {num - 1}");
				parallelProcess.AddProcess(loadEntityProcess);
			}
			else
			{
				parallelProcess = null;
				loadEntityProcess.SetProcessInfo($"串行队列 {process.GetProcessCount()}");
				process.AddProcess(loadEntityProcess);
			}
		}
		return process;
	}

	private BaseLoadEntityTestProcess GetLoadEntityProcess(LoadEntityInfoRecorder recorder, string entityType, string idStr)
	{
		if (!int.TryParse(idStr, out var result))
		{
			return null;
		}
		if (entityType == "Monster")
		{
			return LoadMonsterEntityTestProcess.GetProcess(result, recorder);
		}
		return LoadWorldEntityTestProcess.GetProcess(result, recorder);
	}
}
