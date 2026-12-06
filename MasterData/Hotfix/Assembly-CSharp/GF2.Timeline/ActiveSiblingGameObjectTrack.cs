using UnityEngine.Timeline;

namespace GF2.Timeline;

[TrackBindingType(typeof(ActiveSiblingGameObjectBehaviour))]
[TrackClipType(typeof(ActiveSiblingGameObjectClip))]
[MenuCategory("未分类/激活Timeline同级节点")]
public class ActiveSiblingGameObjectTrack : TrackAsset
{
}
