using BlackJack.ConfigData;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_LookAtWayPoint)]
public class GuideActionLookAtWayPoint : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		if (WorldMapTask.Instance() != null)
		{
			WorldMapWayPointBaseController wayPoint = WorldMapTask.Instance().GetWayPoint(param);
			if (wayPoint != null && wayPoint.GetComponentInChildren<Collider>() != null)
			{
				MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(wayPoint.transform.position, () =>
				{
					StartTimer(0f, End);
				});
				return;
			}
		}
		End();
	}
}
