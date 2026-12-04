using System.ComponentModel;
using UnityEngine.Timeline;

namespace CSnap.Client;

[DisplayName("自定义轨道/Camera")]
[TrackClipType(typeof(PlayableAsset_Camera))]
public class PlayableTrack_Camera : TrackAsset
{
}
