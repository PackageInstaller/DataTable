using System;
using UnityEngine;

namespace DarkSpace;

[Serializable]
public class DzCameraSettingData
{
	public bool IsEnable = true;

	public OGOEBMNDMNN FocusType = OGOEBMNDMNN.Max;

	public float Distance;

	public float Range;

	public Transform Follow;

	public float Damping;

	public string JAABDEMGHDG()
	{
		return $"DzCameraFogData数据详情 开启:[{IsEnable}] 聚焦:[{FocusType}] Distance:[{Distance}] Range:[{Range}]  Follow{Follow}";
	}
}
