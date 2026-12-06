using System.Collections.Generic;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class AircraftBindInfo : MonoBehaviour
{
	[Header("枪口挂点")]
	public List<Transform> shootPoints = new List<Transform>();

	[Header("道具获得特效挂点")]
	public Transform itemGetEffectPoint;

	public Transform BIBOEBOEBBG()
	{
		if (itemGetEffectPoint != null)
		{
			return itemGetEffectPoint;
		}
		return transform;
	}

	public Transform FHLPKCCNKJC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= shootPoints.Count)
		{
			return null;
		}
		return shootPoints.get_Item(JFDBEBMJNEE);
	}
}
