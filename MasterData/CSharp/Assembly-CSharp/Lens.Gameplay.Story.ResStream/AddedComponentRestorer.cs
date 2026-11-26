using Azur.Gameplay.Log;
using Lens.Framework.Animancer;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public class AddedComponentRestorer
{
	public Animator Restore(GameObject node, in AddedComponentRecord rec)
	{
		if (rec.hasConfigAnimancerComponent)
		{
			AddOnce<ConfigAnimancerComponent>(node);
		}
		if (rec.hasStoryAnimancerControl)
		{
			AddOnce<StoryAnimancerControl>(node);
		}
		if (!rec.hasAnimator)
		{
			return null;
		}
		return AddOnce<Animator>(node);
	}

	public FollowTarget Restore(GameObject node, in AddedFollowTargetRecord rec)
	{
		FollowTarget followTarget = node.AddComponent<FollowTarget>();
		if (followTarget == null)
		{
			LogAddFailed("FollowTarget", node);
			return null;
		}
		followTarget.followMainCamera = rec.followMainCamera;
		followTarget.targetName = rec.targetName;
		followTarget.pathToTargetRoot = rec.pathToTargetRoot;
		followTarget.targetRootIdentify = rec.targetRootIdentify;
		followTarget.positionFollow = rec.positionFollow;
		followTarget.positionOffset = rec.positionOffset;
		followTarget.rotationFollow = rec.rotationFollow;
		followTarget.rotationOffset = rec.rotationOffset;
		followTarget.updateMode = (UpdateMethod)rec.updateMode;
		return followTarget;
	}

	public StoryActorFollowTarget Restore(GameObject node, in AddedStoryActorFollowTargetRecord rec)
	{
		StoryActorFollowTarget storyActorFollowTarget = node.AddComponent<StoryActorFollowTarget>();
		if (storyActorFollowTarget == null)
		{
			LogAddFailed("StoryActorFollowTarget", node);
			return null;
		}
		storyActorFollowTarget.TargetPath = rec.targetPath;
		storyActorFollowTarget.positionFollow = rec.positionFollow;
		storyActorFollowTarget.positionOffset = rec.positionOffset;
		storyActorFollowTarget.rotationFollow = rec.rotationFollow;
		storyActorFollowTarget.rotationOffset = rec.rotationOffset;
		storyActorFollowTarget.updateMode = (UpdateMethod)rec.updateMode;
		return storyActorFollowTarget;
	}

	public FollowTargetList Restore(GameObject node, in AddedFollowTargetListRecord rec)
	{
		FollowTargetList followTargetList = node.AddComponent<FollowTargetList>();
		if (followTargetList == null)
		{
			LogAddFailed("FollowTargetList", node);
			return null;
		}
		followTargetList.positionFollow = rec.positionFollow;
		followTargetList.xFollow = rec.xFollow;
		followTargetList.yFollow = rec.yFollow;
		followTargetList.zFollow = rec.zFollow;
		followTargetList.positionOffset = rec.positionOffset;
		followTargetList.rotationFollow = rec.rotationFollow;
		followTargetList.rotationOffset = rec.rotationOffset;
		followTargetList.index = rec.index;
		followTargetList.targets = new Transform[rec.targetCount];
		followTargetList.targetsPathToRoot = rec.targetsPathToRoot;
		followTargetList.targetsRootIdentify = rec.targetsRootIdentify;
		return followTargetList;
	}

	private static T AddOnce<T>(GameObject node) where T : Component
	{
		T component = node.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		T val = node.AddComponent<T>();
		if (val == null)
		{
			LogAddFailed(typeof(T).Name, node);
		}
		return val;
	}

	private static void LogAddFailed(string type, GameObject node)
	{
		MJLog.LogError("[StoryProject][f{0}]:【流式加载】AddComponent 失败 type={1} node={2}", Time.frameCount, type, node.name, ELogModule.Story);
	}
}
