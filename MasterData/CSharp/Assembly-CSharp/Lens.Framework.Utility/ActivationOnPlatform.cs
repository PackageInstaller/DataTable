using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Utility;

public class ActivationOnPlatform : MonoBehaviour
{
	[Flags]
	public enum Platform
	{
		None = 0,
		Standalone = 1,
		Android = 2,
		iOS = 4,
		PS5 = 8
	}

	[Tooltip("如果勾选，当前平台符合Platforms配置时，对物体执行的是SetActive(false)")]
	public bool deactivate;

	[Tooltip("配置平台（可多选）")]
	public Platform platforms;

	[Tooltip("此脚本所在物体自身是否受控")]
	public bool affectSelf;

	[Tooltip("配置受控物体")]
	public List<GameObject> affectedObjects = new List<GameObject>();

	public void Execute()
	{
		bool flag = false;
		flag = (platforms & Platform.Standalone) != 0;
		if (deactivate)
		{
			flag = !flag;
		}
		if (affectSelf)
		{
			gameObject.SetActive(flag);
		}
		foreach (GameObject affectedObject in affectedObjects)
		{
			if ((bool)affectedObject)
			{
				affectedObject.SetActive(flag);
			}
		}
	}

	private void OnEnable()
	{
		Execute();
	}
}
