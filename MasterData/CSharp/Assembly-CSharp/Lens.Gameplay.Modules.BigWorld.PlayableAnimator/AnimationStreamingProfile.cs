using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[CreateAssetMenu(menuName = "Test", fileName = "ast_animationProfile")]
public class AnimationStreamingProfile : ScriptableObject
{
	[Tooltip("导出时分组容量(兆)")]
	public int maxClipsPreGroup = 10;

	[Tooltip("不同优先级,最大加载分组数")]
	public List<int> maxLoadGroupCount = new List<int>(5);

	[Tooltip("是否使用分针加载,true分帧,false,完全按需加载")]
	public bool useFrameLoad;

	[Tooltip("是否使用异步加载")]
	public bool useAsyncLoad;

	[Tooltip("是否使用全量加载")]
	public bool useAllLoad;

	[Tooltip("优先级0是否立刻同步加载")]
	public bool priority0Immediate;
}
