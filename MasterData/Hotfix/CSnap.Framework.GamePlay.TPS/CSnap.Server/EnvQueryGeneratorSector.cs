using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryGeneratorSector : EnvQueryGeneratorOnCircle
{
	[SerializeField]
	[BBParam("扇形前向Transform")]
	private Transform forwardTransform;

	[SerializeField]
	[BBParam("扇形方向")]
	private Vector3 forwardVector;

	[SerializeField]
	[BBParam("扇形偏移角度（顺时针）")]
	private float forwardOffsetDegree;

	[SerializeField]
	[BBParam("扇形角度")]
	private float sectorDegree = 45f;

	[SerializeField]
	[BBParam("开启镜像扇形")]
	private bool enableDoubleSector;

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		base.InjectBBParam(nameValueDic);
		forwardTransform = EQSHelper.GetValueFromBBParam<Transform>("forwardTransform", nameValueDic);
		forwardVector = EQSHelper.GetValueFromBBParam<Vector3>("forwardVector", nameValueDic);
		forwardOffsetDegree = EQSHelper.GetValueFromBBParam<float>("forwardOffsetDegree", nameValueDic);
		sectorDegree = EQSHelper.GetValueFromBBParam<float>("sectorDegree", nameValueDic);
		enableDoubleSector = EQSHelper.GetValueFromBBParam<bool>("enableDoubleSector", nameValueDic);
	}

	public override bool FilterItem(Vector3 relativeLocation)
	{
		forwardOffsetDegree %= 360f;
		Vector3 vector = forwardVector;
		float f = Vector3.Dot(vector.normalized, relativeLocation.normalized);
		float f2 = Mathf.Abs(f);
		float num = Mathf.Acos(f) * 57.29578f;
		float num2 = Mathf.Acos(f2) * 57.29578f;
		if (enableDoubleSector)
		{
			if (num2 <= sectorDegree + 0.05f)
			{
				return true;
			}
			return false;
		}
		if (num >= 0f && num <= sectorDegree + 0.05f)
		{
			return true;
		}
		return false;
	}

	public override List<EnvQueryItem> GenerateItems(int numTests, EnvQuery inQuery)
	{
		forwardVector = ((forwardTransform == null) ? forwardVector : forwardTransform.forward);
		return base.GenerateItems(numTests, inQuery);
	}
}
