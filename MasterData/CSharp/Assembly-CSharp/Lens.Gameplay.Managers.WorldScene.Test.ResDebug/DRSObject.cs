using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSObject : DRSResCacheBase
{
	public GameObject Gobj;

	public static Dictionary<GameObject, DRSObject> PrefabMap = new Dictionary<GameObject, DRSObject>();

	public static DRSObject FromGameObject(GameObject gobj, Bounds worldBounds, ModuleFlag flag)
	{
		return new DRSObject
		{
			Gobj = gobj,
			Name = gobj.name,
			WorldBounds = worldBounds
		};
	}
}
