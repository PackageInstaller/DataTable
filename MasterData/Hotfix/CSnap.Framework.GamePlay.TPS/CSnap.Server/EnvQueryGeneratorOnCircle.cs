using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryGeneratorOnCircle : EnvQueryGenerator
{
	[SerializeField]
	[BBParam("内圈半径")]
	private float _innerRadius;

	[SerializeField]
	[BBParam("外圈半径")]
	private float _radius;

	[SerializeField]
	[BBParam("每个点间距")]
	private float _spaceBetween;

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		_innerRadius = EQSHelper.GetValueFromBBParam<float>("_innerRadius", nameValueDic);
		_radius = EQSHelper.GetValueFromBBParam<float>("_radius", nameValueDic);
		_spaceBetween = EQSHelper.GetValueFromBBParam<float>("_spaceBetween", nameValueDic);
	}

	public EnvQueryGeneratorOnCircle()
	{
		_radius = 4f;
		_spaceBetween = 1f;
	}

	public EnvQueryGeneratorOnCircle(float radius, float spaceBetween)
	{
		_radius = radius;
		_spaceBetween = spaceBetween;
	}

	public override List<EnvQueryItem> GenerateItems(int numTests, EnvQuery inQuery)
	{
		List<EnvQueryItem> list = new List<EnvQueryItem>();
		Vector3 zero = Vector3.zero;
		int num = (int)Mathf.Ceil(_radius / _spaceBetween);
		for (int i = (int)Mathf.Floor(_innerRadius / _spaceBetween) + 1; i <= num; i++)
		{
			for (int j = 0; j < i * 8; j++)
			{
				float f = 1f / (float)i * (float)j * MathF.PI / 4f;
				zero.x = (float)i * _spaceBetween * Mathf.Sin(f);
				zero.y = 0f;
				zero.z = (float)i * _spaceBetween * Mathf.Cos(f);
				if (FilterItem(zero))
				{
					list.Add(EnvQueryItem.Alloc(numTests, zero, inQuery));
				}
			}
		}
		return list;
	}
}
