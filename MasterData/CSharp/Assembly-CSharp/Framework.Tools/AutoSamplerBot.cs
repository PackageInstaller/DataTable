using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools;

public class AutoSamplerBot : MonoBehaviour
{
	public AutoRobotRuntimeConfig RuntimeConfig;

	public AutoRobotConfig robotConfig;

	private List<ISampler> samplers = new List<ISampler>();

	private float customHeight;

	public float CurrentY;

	private bool isRunning;

	private bool isPaused;

	private int currentStep;

	private int totalSteps;

	private Transform botTransform;

	private Coroutine samplingCoroutine;

	public event Action OnSamplingFinished;

	public void Init(GameObject botGo, AutoRobotRuntimeConfig config)
	{
		RuntimeConfig = config;
		robotConfig = RuntimeConfig.robotConfig;
		botTransform = botGo.transform;
		botTransform.position = RuntimeConfig.mapConfigData.startPoint;
		botTransform.rotation = Quaternion.identity;
		CalculateTotalSteps();
		customHeight = RuntimeConfig.mapConfigData.CustomHeight;
	}

	public void StartTest()
	{
		StartSampling();
	}

	private void Update()
	{
		if (isRunning)
		{
			_ = isPaused;
		}
		HandleInput();
	}

	public void RegisterSampler(ISampler sampler)
	{
		if (!samplers.Contains(sampler))
		{
			samplers.Add(sampler);
		}
	}

	public void UnregisterSampler(ISampler sampler)
	{
		samplers.Remove(sampler);
	}

	public void StartSampling()
	{
		if (!isRunning)
		{
			isRunning = true;
			isPaused = false;
			currentStep = 0;
			samplingCoroutine = StartCoroutine(UpdateSampling1());
		}
	}

	public void StopSampling()
	{
		isRunning = false;
		isPaused = false;
		if (samplingCoroutine != null)
		{
			StopCoroutine(samplingCoroutine);
		}
		OnSamplingFinished?.Invoke();
	}

	public void PauseSampling()
	{
		isPaused = true;
	}

	public void ResumeSampling()
	{
		isPaused = false;
	}

	private IEnumerator UpdateSampling1()
	{
		float currentPitch = 0f;
		float stepSize = robotConfig.StepSize;
		Vector3 startPosition = RuntimeConfig.mapConfigData.startPoint;
		Vector3 endPoint = RuntimeConfig.mapConfigData.endPoint;
		Vector3 range = endPoint - startPosition;
		int xSteps = Mathf.CeilToInt(Mathf.Abs(range.x) / stepSize);
		int zSteps = Mathf.CeilToInt(Mathf.Abs(range.z) / stepSize);
		int ySteps = (robotConfig.UseCustomHeight ? 1 : Mathf.CeilToInt(robotConfig.HeightRange / stepSize));
		int rotationSteps = Mathf.CeilToInt(180f / robotConfig.RotationStep);
		totalSteps = xSteps * zSteps * ySteps * rotationSteps;
		for (int yIndex = 0; yIndex < ySteps; yIndex++)
		{
			CurrentY = (robotConfig.UseCustomHeight ? customHeight : (startPosition.y + (float)yIndex * stepSize));
			for (int zIndex = 0; zIndex < zSteps; zIndex++)
			{
				float currentZ = startPosition.z + (float)zIndex * stepSize * Mathf.Sign(range.z);
				for (int xIndex = 0; xIndex < xSteps; xIndex++)
				{
					float x = startPosition.x + (float)xIndex * stepSize * Mathf.Sign(range.x);
					Vector3 currentPos = new Vector3(x, CurrentY, currentZ);
					botTransform.position = currentPos;
					for (int rotIndex = 0; rotIndex < rotationSteps; rotIndex++)
					{
						if (!isRunning || isPaused)
						{
							yield return null;
							continue;
						}
						float y = (float)rotIndex * robotConfig.RotationStep;
						botTransform.rotation = Quaternion.Euler(currentPitch, y, 0f);
						yield return new WaitForSeconds(robotConfig.WaitTimeBetweenSteps);
						foreach (ISampler sampler in samplers)
						{
							sampler.Sample(currentPos, botTransform.rotation.eulerAngles);
						}
						currentStep++;
					}
				}
			}
		}
		foreach (ISampler sampler2 in samplers)
		{
			sampler2.Stop();
		}
		isRunning = false;
		OnSamplingFinished?.Invoke();
		Debug.LogError("跑图机器人采样完成");
	}

	private void CalculateTotalSteps()
	{
		Vector3 vector = RuntimeConfig.mapConfigData.endPoint - RuntimeConfig.mapConfigData.startPoint;
		int num = Mathf.CeilToInt(Mathf.Abs(vector.x) / robotConfig.StepSize);
		int num2 = Mathf.CeilToInt(Mathf.Abs(vector.z) / robotConfig.StepSize);
		int num3 = (robotConfig.UseCustomHeight ? 1 : Mathf.CeilToInt(robotConfig.HeightRange / robotConfig.StepSize));
		int num4 = Mathf.CeilToInt(180f / robotConfig.RotationStep);
		int num5 = num * num2 * num3 * num4;
		Debug.Log($"AutoRobot: 总步数计算完成 - X:{num}, Z:{num2}, Y:{num3}, 旋转:{num4}, 总计:{num5}");
	}

	private void HandleInput()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			if (!isRunning)
			{
				StartSampling();
			}
			else
			{
				isPaused = !isPaused;
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			StopSampling();
		}
	}

	public void OnDestroy()
	{
		StopSampling();
	}
}
