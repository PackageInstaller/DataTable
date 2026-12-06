using Framework.Model;
using UnityEngine.Timeline;

namespace GF2.Timeline;

[MenuCategory("未分类")]
[TrackBindingType(typeof(ModelLgpBehaviour))]
[TrackClipType(typeof(LoadEffectClip))]
[TrackClipType(typeof(LoadMiscEffectClip))]
public class LoadEffectTrack : TrackAsset
{
}
