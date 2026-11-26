using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class UIParticleScaleUtility : MonoBehaviour
{
	private class ScaleData
	{
		public Transform transform;

		public Vector3 beginScale = Vector3.one;
	}

	private List<ScaleData> scaleDatas;

	private void Awake()
	{
		scaleDatas = new List<ScaleData>();
		ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			scaleDatas.Add(new ScaleData
			{
				transform = particleSystem.transform,
				beginScale = particleSystem.transform.localScale
			});
		}
	}

	private void Start()
	{
		float num = 640f;
		float num2 = 1136f / num;
		float num3 = (float)Screen.width / (float)Screen.height;
		if (scaleDatas == null)
		{
			return;
		}
		foreach (ScaleData scaleData in scaleDatas)
		{
			if (scaleData.transform != null)
			{
				if (num3 < num2)
				{
					float num4 = num3 / num2;
					scaleData.transform.localScale = scaleData.beginScale * num4;
				}
				else
				{
					scaleData.transform.localScale = scaleData.beginScale;
				}
			}
		}
	}
}
