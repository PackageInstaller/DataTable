using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class WeaponMuzzleFlashLight : MonoBehaviour
{
	[Header("枪口火焰光源")]
	public Light PointLight;

	[Header("生命周期时间")]
	public float LifeTime = 0.5f;

	[Header("颜色曲线列表（x轴代表时间, 最大值=100%生命周期时间）（alpha值会影响Intensity）（可以有多个，但别太多）")]
	public List<Gradient> LightGradients;

	[Header("光源的基础强度")]
	public float BaseIntensity = 1f;

	[Header("【调试用,不要改动】当前光源累计开启的时间")]
	public float CurrentElapsedTime;

	private void Awake()
	{
		if (PointLight == null)
		{
			PointLight = GetComponent<Light>();
		}
		PointLight.enabled = false;
		CurrentElapsedTime = 0f;
		if (LifeTime == 0f)
		{
			LifeTime = 0.2f;
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		if ((bool)PointLight && PointLight.enabled)
		{
			if (CurrentElapsedTime > LifeTime)
			{
				PointLight.enabled = false;
			}
			float time = CurrentElapsedTime / LifeTime;
			if (LightGradients != null && LightGradients.Count != 0)
			{
				int index = Random.Range(0, LightGradients.Count);
				PointLight.color = LightGradients.get_Item(index).Evaluate(time);
				PointLight.intensity = BaseIntensity * PointLight.color.a;
				CurrentElapsedTime += deltaTime;
			}
		}
	}

	public void PlayLightOnce()
	{
		if ((bool)PointLight)
		{
			PointLight.enabled = true;
			CurrentElapsedTime = 0f;
		}
	}
}
