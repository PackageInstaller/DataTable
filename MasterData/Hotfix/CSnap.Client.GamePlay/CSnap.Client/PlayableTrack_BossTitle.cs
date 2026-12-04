using System.ComponentModel;
using UnityEngine.Timeline;

namespace CSnap.Client;

[DisplayName("自定义轨道/UI_Boss信息")]
[TrackClipType(typeof(PlayableAsset_BossTitle))]
public class PlayableTrack_BossTitle : TrackAsset
{
}
