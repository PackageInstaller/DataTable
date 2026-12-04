using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ViewObjTriggerActionComponent : MonoBehaviour
{
	public enum ActionType
	{
		[InspectorName("无")]
		None = 0,
		[InspectorName("遮挡时高亮（宝箱）")]
		HilightOnCovered = 1,
		[InspectorName("播放默认行为")]
		PlayDefaultBehaviour = 2,
		[InspectorName("播报引导点被碰撞")]
		RepoGuidePointCollision = 4
	}

	public Bounds triggerRange;

	public ActionType actionType;

	public bool restoreOnFarAway;

	public string dynamicParam;
}
