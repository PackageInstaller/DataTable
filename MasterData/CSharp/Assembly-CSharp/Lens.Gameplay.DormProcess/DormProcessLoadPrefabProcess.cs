using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.DormProcess;

public class DormProcessLoadPrefabProcess : DormProcessProcess
{
	private AssetOperation m_PrefabHandle;

	public override void OnReset()
	{
		ReleaseHandle();
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		string address = $"Config/DormProcess/pre_dorm_process_{controller.storyId}.prefab";
		m_PrefabHandle = AssetManager.Instance.LoadAssetAsync<GameObject>(address, EAssetOperationModule.Story, StoryHandleOnCompleted, LoadPriority.Extra);
	}

	private void StoryHandleOnCompleted(AssetOperation handle)
	{
		if (!handle.Success)
		{
			DormProcessLog.LogError("剧情加载失败");
			controller.SetStoryState(EDormProcessState.LoadPrefabError);
			hasError = true;
			return;
		}
		controller.SetStoryState(EDormProcessState.LoadPrefabEnd);
		GameObject result = AzurAssets.Instantiate(handle.GetAsset<GameObject>(), isAsync: false, AzurWorld.DormProcessMgr.DormProcessRoot.transform).Result;
		string name = result.name;
		name = name.Replace("(Clone)", "");
		result.name = name;
		DormProcessSection component = result.GetComponent<DormProcessSection>();
		if (component == null)
		{
			DormProcessLog.LogError("加载出来的剧情没有Section类！" + result);
			controller.SetStoryState(EDormProcessState.LoadPrefabError);
			hasError = true;
			return;
		}
		if (!DormProcessManager.IsEditingMode && controller.storyType != component.StoryType)
		{
			DormProcessLog.LogError($"{controller.storyId} 剧情类型错了 表里 = {controller.storyType} Prefab里 = {component.StoryType}，呼叫策划~~~");
		}
		OnLoadComplete(component);
	}

	private void OnLoadComplete(DormProcessSection section)
	{
		controller.SetSection(section);
		section.Init(AzurWorld.DormProcessMgr.IsMale, () =>
		{
			state = EDormProcessProcessState.Ready;
		});
	}

	public void ReleaseHandle()
	{
		if (m_PrefabHandle.IsValid)
		{
			m_PrefabHandle.Dispose();
			state = EDormProcessProcessState.Complete;
		}
		m_PrefabHandle = default;
	}
}
