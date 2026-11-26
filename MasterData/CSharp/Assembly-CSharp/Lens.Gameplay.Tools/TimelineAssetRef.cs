using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[CreateAssetMenu(fileName = "TimelineAssetRef", menuName = "CreateCustomAsset/Timeline Asset Ref", order = 0)]
public class TimelineAssetRef : ScriptableObject
{
	public TimelineAsset timeline;
}
