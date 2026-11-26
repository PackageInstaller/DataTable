using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPSubGroupingParallelActionData : EEPSubGroupingActionData
{
	[Tooltip("注意不论标准，以这里的标准结束时此节点均为Success；有其他失败情况另论")]
	public EEPParallelStopMode stopMode;
}
