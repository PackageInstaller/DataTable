using System.ComponentModel;
using Lens.Gameplay.Tools;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCriManaClip))]
[TrackBindingType(typeof(StoryMovieController))]
[TrackColor(0.8f, 0.2f, 0.3f)]
[DisplayName("剧情编辑器/CriMana视频")]
public class StoryCriManaTrack : TrackAsset
{
}
