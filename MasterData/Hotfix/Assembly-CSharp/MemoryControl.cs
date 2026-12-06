using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "MemoryControl", menuName = "ScriptableObject/内存管理配置")]
public class MemoryControl : ScriptableObject
{
	[Serializable]
	public struct Config
	{
		public int Value;

		[Tooltip("当资源占用内存超过阈值时，将释放已闲置达到标记时间的资源")]
		public int PoolIdleTime;

		[Tooltip("当资源占用内存超过阈值时，将变更场景动态加载范围")]
		public int SceneLoadRange;

		[Tooltip("当资源占用内存超过阈值时，将释放超过等待时间的场景")]
		public int SceneUnloadTime;
	}

	[SerializeField]
	public int interval = 10;

	[Space]
	[SerializeField]
	public List<Config> levels;

	private void KFEPNBEHGIC()
	{
		levels = new List<Config>(4);
		Config item = new Config
		{
			Value = 1500,
			PoolIdleTime = 30,
			SceneLoadRange = 15,
			SceneUnloadTime = 30
		};
		levels.Add(item);
		Config item2 = new Config
		{
			Value = 1800,
			PoolIdleTime = 20,
			SceneLoadRange = 15,
			SceneUnloadTime = 20
		};
		levels.Add(item2);
		Config item3 = new Config
		{
			Value = 2000,
			PoolIdleTime = 15,
			SceneLoadRange = 10,
			SceneUnloadTime = 10
		};
		levels.Add(item3);
	}
}
