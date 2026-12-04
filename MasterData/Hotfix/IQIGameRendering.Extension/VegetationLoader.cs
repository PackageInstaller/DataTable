using System.Collections.Generic;
using IQIGame.Extension;
using IQIGame.Rendering;
using UnityEngine;

[ExecuteAlways]
public class VegetationLoader : MonoBehaviour
{
	public VegetationBlock[] vegetaion;

	private Queue<VegetationBlock> loadBlockQueue = new Queue<VegetationBlock>();

	private void Awake()
	{
		WaitLoadBlocks();
	}

	private void OnEnable()
	{
		GameRenderLOD.Instance.LODLevelChanged += WaitLoadBlocks;
	}

	private void WaitLoadBlocks()
	{
		loadBlockQueue.Clear();
		if (vegetaion == null)
		{
			return;
		}
		for (int i = 0; i < vegetaion.Length; i++)
		{
			if (!(vegetaion[i] == null))
			{
				loadBlockQueue.Enqueue(vegetaion[i]);
			}
		}
	}

	private void LateUpdate()
	{
		if (loadBlockQueue != null && loadBlockQueue.Count >= 1)
		{
			while (loadBlockQueue.Count > 0)
			{
				VegetationBlock vegetation = loadBlockQueue.Dequeue();
				Vegetation.Instance.LoadVegetation(vegetation);
			}
		}
	}

	private void OnDisable()
	{
		GameRenderLOD.Instance.LODLevelChanged -= WaitLoadBlocks;
		if (vegetaion == null)
		{
			return;
		}
		for (int i = 0; i < vegetaion.Length; i++)
		{
			if (!(vegetaion[i] == null))
			{
				Vegetation.Instance.RemoveVegetation(vegetaion[i]);
			}
		}
		WaitLoadBlocks();
	}
}
