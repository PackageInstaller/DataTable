using System.ComponentModel;
using UnityEngine.Timeline;

namespace Lobby.World.Timeline.ControllerSwitch;

[DisplayName("切换指挥官控制")]
[TrackBindingType(typeof(HOMNJAJONMC))]
[TrackClipType(typeof(ControllerSwitchAsset))]
[MenuCategory("大休息室/交互轨道")]
public class ControllerSwitchTrack : TrackAsset
{
}
