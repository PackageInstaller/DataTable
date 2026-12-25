using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelWayPointViewBillboardSetting : MonoBehaviour
{
	[Header("标题牌子的位置")]
	public eTravelWayPointViewBillboardPos m_posType;

	[Header("定位在焦点哪侧（Auto为自动）")]
	public TravelDispatchDetailUIController.DetailLocation m_loc;

	[Header("详情界面距离焦点的水平偏移量（ShowRight时>=0，ShowLeft时<=0）")]
	[Range(-1000f, 1000f)]
	public float m_anchoredOffsetX = 190f;

	[Header("详情界面第二页展开时整体水平动画移动量")]
	[Range(-1000f, 1000f)]
	public float m_openDetailPageIIMovingX;

	[Header("BlackCover's Android Back Click Position")]
	public Vector2 m_suitableClickPosition = Vector2.zero;
}
