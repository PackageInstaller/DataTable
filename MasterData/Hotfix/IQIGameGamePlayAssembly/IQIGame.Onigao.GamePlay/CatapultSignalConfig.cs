using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class CatapultSignalConfig
{
	[InspectorName("弹射子弹")]
	public List<BulletSignalConfig> bullets = new List<BulletSignalConfig>();
}
