using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.EditorTool.StorySimulator;

public class LoadStorySectionProcess : BaseProcess
{
	private int m_StoryID;

	private AssetOperation m_StoryHandle;

	public static LoadStorySectionProcess GetProcess(int storyID = 0)
	{
		LoadStorySectionProcess loadStorySectionProcess = ClassManager.Get<LoadStorySectionProcess>();
		loadStorySectionProcess.m_StoryID = storyID;
		loadStorySectionProcess.Init();
		return loadStorySectionProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_StoryHandle.Dispose();
	}

	protected override void OnStart()
	{
		base.OnStart();
		string text = $"Config/Story/pre_story_{m_StoryID}.prefab";
		Debug.LogError("[StorySimulator] LoadStorySectionProcess Start " + text);
		AssetOperation storyHandle = AssetManager.Instance.LoadAssetAsync<GameObject>(text, EAssetOperationModule.Story, OnStoryHandleCompleted);
		m_StoryHandle = storyHandle;
	}

	private void OnStoryHandleCompleted(AssetOperation obj)
	{
		if (!obj.Success)
		{
			StoryLog.LogError($"剧情加载失败,status:{obj.Success}");
		}
		else
		{
			StorySection component = obj.GetAsset<GameObject>().GetComponent<StorySection>();
			if (!component)
			{
				StoryLog.LogError("加载出来的剧情没有Section类！" + obj.GetAsset<GameObject>());
			}
			else
			{
				Debug.LogError($"[StorySimulator] LoadStorySectionProcess Section SceneID {component.SceneId}");
				m_BlackBoard.SetValue("LoadSceneID", component.SceneId);
			}
		}
		End();
	}

	private void OnStoryHandleCompleted(AssetHandle obj)
	{
		Debug.LogError($"[StorySimulator] LoadStorySectionProcess Complete {obj.Status}");
		if (obj.Status == EOperationStatus.Failed || obj.Status == EOperationStatus.None)
		{
			StoryLog.LogError($"剧情加载失败,status:{obj.Status}");
		}
		else
		{
			StorySection component = obj.GetAssetObject<GameObject>().GetComponent<StorySection>();
			if (!component)
			{
				StoryLog.LogError("加载出来的剧情没有Section类！" + obj.AssetObject);
			}
			else
			{
				Debug.LogError($"[StorySimulator] LoadStorySectionProcess Section SceneID {component.SceneId}");
				m_BlackBoard.SetValue("LoadSceneID", component.SceneId);
			}
		}
		End();
	}
}
