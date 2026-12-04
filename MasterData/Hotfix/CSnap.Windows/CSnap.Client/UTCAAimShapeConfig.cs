using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAimShapeConfig : UTCABaseConfig
{
	[Header("在瞄准敌人时需要改变形状的对象")]
	public List<AimShapeInfo> AimShapeInfos = new List<AimShapeInfo>();
}
