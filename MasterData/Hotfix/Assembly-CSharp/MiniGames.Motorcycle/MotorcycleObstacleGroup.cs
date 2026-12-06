using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleObstacleGroup : MotorcycleObstacleBase
{
	public List<MotorcycleObstacle> obstacles = new List<MotorcycleObstacle>();

	private List<Vector3> BHMJJCKDMDC = new List<Vector3>();

	private List<Quaternion> LLAANKDJEMJ = new List<Quaternion>();

	public void Reset()
	{
		for (int i = 0; i < obstacles.Count; i++)
		{
			MotorcycleObstacle motorcycleObstacle = obstacles.get_Item(i);
			motorcycleObstacle.transform.localPosition = BHMJJCKDMDC.get_Item(i);
			motorcycleObstacle.transform.localRotation = LLAANKDJEMJ.get_Item(i);
			motorcycleObstacle.Reset();
		}
	}

	public void LPGHBBNLIFA(uint LHEJKNAMILE)
	{
		resourceId = LHEJKNAMILE;
	}

	private void Awake()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			BHMJJCKDMDC.Add(child.localPosition);
			LLAANKDJEMJ.Add(child.localRotation);
			uint lHEJKNAMILE = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.ENFOHBCDFIB(child.name);
			MotorcycleObstacle motorcycleObstacle = child.gameObject.GetComponent<MotorcycleObstacle>() ?? child.gameObject.AddComponent<MotorcycleObstacle>();
			motorcycleObstacle.LPGHBBNLIFA(lHEJKNAMILE, KPBMICCMNIM: true);
			obstacles.Add(motorcycleObstacle);
		}
	}
}
