using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldPlayable.FleeRun;

public struct FleeRunCameraAnimData
{
	[Name("目标对象的tag", 0)]
	public string targetTag;

	[Name("相机配置ID world_camera", 0)]
	public int cameraCfgId;

	[Name("相机动画播放时间", 0)]
	public float inTime;

	[Name("相机动画退出时间", 0)]
	public float outTime;
}
