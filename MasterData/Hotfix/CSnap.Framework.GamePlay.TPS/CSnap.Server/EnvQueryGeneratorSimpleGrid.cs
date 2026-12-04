using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryGeneratorSimpleGrid : EnvQueryGenerator
{
	[SerializeField]
	[BBParam("网格半径")]
	private float _radius;

	[SerializeField]
	[BBParam("每个点间距")]
	private float _spaceBetween;

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		_radius = EQSHelper.GetValueFromBBParam<float>("_radius", nameValueDic);
		_spaceBetween = EQSHelper.GetValueFromBBParam<float>("_spaceBetween", nameValueDic);
	}

	public EnvQueryGeneratorSimpleGrid()
	{
		_radius = 4f;
		_spaceBetween = 1f;
	}

	public EnvQueryGeneratorSimpleGrid(float radius, float spaceBetween)
	{
		_radius = radius;
		_spaceBetween = spaceBetween;
	}

	public override List<EnvQueryItem> GenerateItems(int numTests, EnvQuery inQuery)
	{
		List<EnvQueryItem> list = new List<EnvQueryItem>();
		Vector3 zero = Vector3.zero;
		list.Add(EnvQueryItem.Alloc(numTests, zero, inQuery));
		int num = (int)Mathf.Ceil(_radius / _spaceBetween);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				zero.x = (float)i * _spaceBetween + _spaceBetween / 2f;
				zero.y = 0f;
				zero.z = (float)j * _spaceBetween + _spaceBetween / 2f;
				list.Add(EnvQueryItem.Alloc(numTests, zero, inQuery));
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num; l++)
			{
				zero.x = 0f - ((float)k * _spaceBetween + _spaceBetween / 2f);
				zero.y = 0f;
				zero.z = (float)l * _spaceBetween + _spaceBetween / 2f;
				list.Add(EnvQueryItem.Alloc(numTests, zero, inQuery));
			}
		}
		for (int m = 0; m < num; m++)
		{
			for (int n = 0; n < num; n++)
			{
				zero.x = 0f - ((float)m * _spaceBetween + _spaceBetween / 2f);
				zero.y = 0f;
				zero.z = 0f - ((float)n * _spaceBetween + _spaceBetween / 2f);
				list.Add(EnvQueryItem.Alloc(numTests, zero, inQuery));
			}
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			for (int num3 = 0; num3 < num; num3++)
			{
				zero.x = (float)num2 * _spaceBetween + _spaceBetween / 2f;
				zero.y = 0f;
				zero.z = 0f - ((float)num3 * _spaceBetween + _spaceBetween / 2f);
				if (FilterItem(zero))
				{
					list.Add(EnvQueryItem.Alloc(numTests, zero, inQuery));
				}
			}
		}
		return list;
	}
}
