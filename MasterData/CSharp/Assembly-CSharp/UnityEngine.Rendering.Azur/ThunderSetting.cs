using System;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ThunderSetting : FunctionSetting
{
	public bool debug;

	[FormerlySerializedAs("spawHeight")]
	[Header("Spawn")]
	[Tooltip("产生雷的高度")]
	public float spawnHeight = 500f;

	[FormerlySerializedAs("spawRadius")]
	[Tooltip("产生雷的范围半径")]
	[Min(0f)]
	public float spawnRadius = 500f;

	[FormerlySerializedAs("spawRows")]
	[Tooltip("产生雷的层数")]
	[Range(0f, 8f)]
	public int spawnRows = 3;

	[FormerlySerializedAs("spawRayCount")]
	[Tooltip("每层的分段数")]
	[Range(0f, 8f)]
	public int spawnRayCount = 5;

	[Tooltip("使用稀疏布局")]
	public bool spawnOffset;

	[Tooltip("雷的尺寸缩放")]
	public Vector2 spawnScale = new Vector2(1f, 2f);

	[Header("Anim")]
	[Space(8f)]
	[Tooltip("闪电的速度变化曲线，横轴为生命周期")]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve animCurve = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		}
	};

	[Tooltip("闪电的强度变化曲线，横轴为生命周期")]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve powerCurve = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	[Tooltip("闪电存在的时间,在两数值间随机")]
	public Vector2 duration = new Vector2(1.5f, 2f);

	[Tooltip("两次闪电的间隔时间,在两数值间随机")]
	public Vector2 waitTime = new Vector2(2f, 10f);

	[Space(8f)]
	[Tooltip("闪光的强度")]
	[SerializeField]
	[Min(0f)]
	public float lightIntensity = 4f;

	[SerializeField]
	[Tooltip("闪光的强度变化曲线，横轴为生命周期")]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve lightCurve = new AnimationCurve
	{
		keys = new Keyframe[4]
		{
			new Keyframe(0f, 0f),
			new Keyframe(0.3f, 1f),
			new Keyframe(0.3f, 1f),
			new Keyframe(1f, 0f)
		}
	};

	[SerializeField]
	[GradientUsage(true)]
	[Tooltip("闪电核心的颜色,每个闪电从轴上随机取一个颜色")]
	public Gradient coreColor = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color32(byte.MaxValue, 214, 127, 0), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 242, 127, 0), 0.5f),
			new GradientColorKey(new Color32(byte.MaxValue, 214, 127, 0), 1f)
		}
	};

	[SerializeField]
	[GradientUsage(true)]
	[Tooltip("闪电边缘的颜色,每个闪电从轴上随机取一个颜色")]
	public Gradient glowColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color32(64, 92, 128, 0), 0f),
			new GradientColorKey(new Color32(64, 92, 128, 0), 1f)
		}
	};

	public ThunderHub thunderHub;

	public override void Update(GameObject controller, WeatherTimes weatherTimes)
	{
		thunderHub.debug = debug;
		thunderHub.spawnHeight = spawnHeight;
		thunderHub.spawnRadius = spawnRadius;
		thunderHub.spawnRows = spawnRows;
		thunderHub.spawnRayCount = spawnRayCount;
		thunderHub.spawnOffset = spawnOffset;
		thunderHub.spawnScale = spawnScale;
		thunderHub.animCurve = animCurve;
		thunderHub.powerCurve = powerCurve;
		thunderHub.duration = duration;
		thunderHub.waitTime = waitTime;
		thunderHub.lightCurve = lightCurve;
		thunderHub.coreColor = coreColor;
		thunderHub.glowColor = glowColor;
	}
}
