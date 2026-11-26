using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.StorySimulator;

public class LoadSceneProcess : BaseProcess
{
	public const string LOAD_SCENE_ID = "LoadSceneID";

	private int m_SceneID;

	public static LoadSceneProcess GetProcess(int sceneID = 0)
	{
		LoadSceneProcess loadSceneProcess = ClassManager.Get<LoadSceneProcess>();
		loadSceneProcess.m_SceneID = sceneID;
		loadSceneProcess.Init();
		return loadSceneProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		RemoveListener();
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (m_SceneID == 0)
		{
			m_SceneID = m_BlackBoard.GetValue<int>("LoadSceneID");
		}
		if (m_SceneID == 0)
		{
			m_SceneID = 996;
		}
		if (m_SceneID == AzurWorld.proxyCenter.curWorldId)
		{
			OnCutSceneComplete(EGameFlowEvent.CutWorldComplete);
			return;
		}
		AddListener();
		Debug.LogError($"[StorySimulator] LoadSceneProcess Start {m_SceneID}");
		AzurWorld.proxyCenter.ToSimulate(m_SceneID, ESimulateType.StorySimulate);
	}

	private void AddListener()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutSceneComplete);
	}

	private void RemoveListener()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutSceneComplete);
	}

	private void OnCutSceneComplete(EGameFlowEvent id, VarList args = null)
	{
		Debug.LogError($"[StorySimulator] LoadSceneProcess OnCutSceneComplete {m_SceneID}");
		RemoveListener();
		End();
	}
}
