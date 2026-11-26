using System;
using UnityEngine;

namespace Framework.Tools;

[Serializable]
public class AutoRobotConfig
{
	[Header("基础配置")]
	public int ID;

	[SerializeField]
	private string configName = "默认配置";

	[SerializeField]
	private string description = "自动机器人基础配置";

	[Header("移动参数")]
	[SerializeField]
	private float stepSize = 1f;

	[SerializeField]
	private float rotationStep = 15f;

	[SerializeField]
	private float waitTimeBetweenSteps = 0.5f;

	[SerializeField]
	private float sampleTime = 2f;

	[SerializeField]
	private bool useHeight;

	[SerializeField]
	private float heightRange = 10f;

	[SerializeField]
	private bool useCustomHeight;

	public string ConfigName => configName;

	public string Description => description;

	public float StepSize => stepSize;

	public float RotationStep => rotationStep;

	public float WaitTimeBetweenSteps => waitTimeBetweenSteps;

	public float SampleTime => sampleTime;

	public float HeightRange => heightRange;

	public bool UseCustomHeight => useCustomHeight;
}
