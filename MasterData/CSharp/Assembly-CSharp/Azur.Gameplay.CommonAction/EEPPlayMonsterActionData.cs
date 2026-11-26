using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPPlayMonsterActionData : EEPEntityGroupActionData
{
	[Tooltip("TDWorldMonsterActionMap表中的stateEnum字段")]
	public string actionName;

	[Tooltip("动作播放的最大等待时间（秒），0表示等待动作完成")]
	public float waitTime;

	[Tooltip("是否在等待时间后自动停止动作")]
	public bool needAutoStop = true;
}
