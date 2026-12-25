using BlackJack.ConfigData;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_LookAtBaoQingTianWayPoint)]
public class GuideActionLookAtBaoQingTianWayPoint : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		if (BaoQingTianMapTask.Instance() != null)
		{
			WorldMapWayPointBaseController wayPoint = BaoQingTianMapTask.Instance().GetWayPoint(param);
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
