using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianClueItemParam : MonoBehaviour
{
	[Header("该节点所属线索id（悬停查看更多说明）")]
	[Tooltip(" 当id对应配置未解锁时CommonUIStateController的State设为Lock，解锁后设为Show\n 当CommonUIStateController状态不全时会自动补齐 Show 和 Lock 状态(空状态)\nShow和Lock状态只做解锁未解锁之分，具体表现形式由CommonUIStateCtrl组件控制")]
	public int ClueConfigId;

	[Header("该节点所在的页数（从1开始，各案件页数单独计算）")]
	public int PageIndex = 1;
}
