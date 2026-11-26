using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.AssetLoadTest.LoadEntityTest;

public class LoadEntityInfoRecorder
{
	private List<LoadEntityTestInfo> m_Infos = new List<LoadEntityTestInfo>();

	public void Export2CSV()
	{
		string path = RuntimePath.PersistentPath + "/LoadEntityTest/MJRecord_LoadTest_" + DateTime.Now.ToString("yyyy_MMdd_HHmm_ss") + ".csv";
		string directoryName = Path.GetDirectoryName(path);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using (StreamWriter streamWriter = new StreamWriter(path))
		{
			streamWriter.WriteLine("类型,ID,耗时(单位:ms),加载队列");
			foreach (LoadEntityTestInfo info in m_Infos)
			{
				streamWriter.WriteLine($"{info.type},{info.configId},{info.costTime},{info.processInfo}");
			}
		}
		ClearAllLoadEntity();
	}

	public void ClearAllLoadEntity()
	{
		foreach (LoadEntityTestInfo info in m_Infos)
		{
			EntityManager.RemoveEntityWithEntityId(info.entityId);
		}
		m_Infos.Clear();
	}

	public void RecordLoadInfo(LoadEntityTestInfo info)
	{
		m_Infos.Add(info);
	}
}
