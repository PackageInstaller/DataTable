using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPParallelGroupActionData : EEPEntityGroupableActionData
{
	public List<EEPSubActionData> parallelGroups = new List<EEPSubActionData>();

	[Tooltip("注意不论标准，以这里的标准结束时此节点均为Success；有其他失败情况另论")]
	public EEPParallelStopMode stopMode;
}
