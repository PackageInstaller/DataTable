using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.AssetLoadTest.LoadEntityTest;

public class LoadEntityTestCore
{
	private LoadEntityInfoRecorder m_Recorder;

	private LoadEntityTestReader m_Reader;

	private BaseProcess m_LoadProcess;

	private bool m_OriginalLoadCollectEnabled;

	public void Update()
	{
		if (m_LoadProcess != null)
		{
			if (m_LoadProcess.State == EProcessState.Running)
			{
				m_LoadProcess.Update(Time.deltaTime);
			}
			if (m_LoadProcess.State == EProcessState.End)
			{
				End();
			}
		}
	}

	public void StartTest(string presetName)
	{
		m_Reader = new LoadEntityTestReader(presetName);
		m_Recorder = new LoadEntityInfoRecorder();
		m_LoadProcess = m_Reader.GenerateProcess(m_Recorder);
		m_LoadProcess.Start();
	}

	private void End()
	{
		if (m_LoadProcess != null)
		{
			ClassManager.Free(m_LoadProcess);
		}
		m_LoadProcess = null;
		m_Recorder?.Export2CSV();
	}
}
