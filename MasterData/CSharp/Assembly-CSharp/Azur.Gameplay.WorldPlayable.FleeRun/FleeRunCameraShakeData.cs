using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FleeRun;

public struct FleeRunCameraShakeData
{
	[Name("镜头震动延迟开始时间", 0)]
	public float delay;

	[Name("镜头震动持续时间", 0)]
	public float duration;

	[Name("镜头震动间歇时间", 0)]
	public float interval;

	[Name("镜头震动幅度", 0)]
	public float amplitude;

	[Name("镜头震动频率", 0)]
	public float frequency;

	[Name("镜头震动幅度 Position", 0)]
	public Vector3 positionAmplitude;

	[Name("镜头震动频率 Position", 0)]
	public Vector3 positionFrequency;

	[Name("镜头震动幅度 Rotation", 0)]
	public Vector3 rotationAmplitude;

	[Name("镜头震动频率 Rotation", 0)]
	public Vector3 rotationFrequency;

	[Name("镜头震动偏移", 0)]
	public Vector3 offset;

	[Name("镜头震动淡出时间", 0)]
	public float fadeOut;

	[Name("镜头震动随机", 0)]
	public bool isRandom;

	[Name("镜头震动衰减时间", 0)]
	public float dampingTime;

	[Name("镜头震动类型", 0)]
	public CameraShakeType type;
}
