using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAimColorConfig : UTCABaseConfig
{
	[Header("需要在准星瞄准敌人时修改颜色的部分")]
	public List<AimColorInfo> AimColorInfos = new List<AimColorInfo>();
}
