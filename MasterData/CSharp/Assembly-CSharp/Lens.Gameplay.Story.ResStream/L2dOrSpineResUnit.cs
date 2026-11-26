using Lens.Gameplay.Modules.Azur;
using Spine.Unity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public class L2dOrSpineResUnit : StoryResUnit
{
	protected override string LogTag => "【流式加载】2D演出";

	public L2dOrSpineResUnit(L2dOrSpineResEntry e)
		: base(e)
	{
		string realHeroPath = StoryRuntimeHelper.GetRealHeroPath(e.sourcePath, AzurWorld.StoryMgr.IsMale, out var _);
		realPath = realHeroPath.Replace("Assets/ResourcesAssets/", "");
	}

	protected override void OnMounted(Transform container)
	{
		SkeletonGraphic[] componentsInChildren = m_Instance.GetComponentsInChildren<SkeletonGraphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].PhysicsPositionInheritanceFactor = Vector2.zero;
		}
	}
}
