using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingNpcMono : MonoBehaviour
{
	[Header("移动速度")]
	public float defaultMeterSpeed = 1f;

	[Header("视野范围")]
	public int viewRange = 100;

	[Header("视野角度")]
	public int viewAngle = 180;

	[Header("路径组")]
	public Transform pathGroup;

	[Header("是否跟踪目标")]
	public bool isTrackingTarget;
}
