using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Story;

public class StoryLoadPrefabProcess : StoryProcess
{
	private AssetOperation m_PrefabHandle;

	public override void OnReset()
	{
		ReleaseHandle();
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		string address = $"Config/StoryProgram/pre_story_program_{controller.storyId}.prefab";
		m_PrefabHandle = AssetManager.Instance.LoadAssetAsync<GameObject>(address, EAssetOperationModule.Story, StoryHandleOnCompleted, LoadPriority.Extra);
	}

	private void StoryHandleOnCompleted(AssetOperation handle)
	{
		if (!handle.Success)
		{
			StoryLog.LogError("剧情加载失败");
			controller.SetStoryState(EStoryState.LoadPrefabError);
			hasError = true;
			return;
		}
		controller.SetStoryState(EStoryState.LoadPrefabEnd);
		GameObject result = AzurAssets.Instantiate(handle.GetAsset<GameObject>(), isAsync: false, AzurWorld.StoryMgr.StoryRoot.transform).Result;
		string name = result.name;
		name = name.Replace("(Clone)", "");
		result.name = name;
		StorySection component = result.GetComponent<StorySection>();
		if (component == null)
		{
			StoryLog.LogError("加载出来的剧情没有Section类！" + result);
			controller.SetStoryState(EStoryState.LoadPrefabError);
			hasError = true;
			return;
		}
		if (!StoryManager.IsEditingMode && controller.storyType != component.StoryType)
		{
			StoryLog.LogError($"{controller.storyId} 剧情类型错了 表里 = {controller.storyType} Prefab里 = {component.StoryType}，呼叫策划~~~");
		}
		if (component.StoryType == StoryType.TimelineStory)
		{
			component.PreloadBPlusPrefab(OnBPlusPrefabLoaded);
		}
		else
		{
			OnLoadComplete(component);
		}
	}

	private void OnBPlusPrefabLoaded(StorySection section, bool isOk)
	{
		if (!isOk)
		{
			StoryLog.LogError("剧情加载失败，A类剧情Timeline加载失败");
			controller.SetStoryState(EStoryState.LoadPrefabError);
			hasError = true;
		}
		else
		{
			OnLoadComplete(section);
		}
	}

	private void OnLoadComplete(StorySection section)
	{
		controller.SetSection(section);
		section.SetResStreamConfig((controller.dataConfig != null) ? controller.dataConfig.GetConfig<StoryResStreamConfigAsset>() : null);
		section.SetBeginCb(controller.playParam.sectionBeginCb);
		section.SetEndCb(controller.playParam.sectionEndCb);
		section.SetLoadCompletedCb(controller.playParam.loadCompleteCb);
		section.OnLoadCompletedCB();
		section.Init(AzurWorld.StoryMgr.IsMale, () =>
		{
			controller.audioState?.Init(section);
			state = EStoryProcessState.Ready;
		});
	}

	public void ReleaseHandle()
	{
		if (m_PrefabHandle.IsValid)
		{
			m_PrefabHandle.Dispose();
			state = EStoryProcessState.Complete;
		}
		m_PrefabHandle = default;
	}
}
