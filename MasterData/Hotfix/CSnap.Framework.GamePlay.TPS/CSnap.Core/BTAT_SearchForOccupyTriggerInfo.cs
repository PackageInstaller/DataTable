using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("获取占点触发器信息", 0)]
[Category("行为树/Bot")]
public class BTAT_SearchForOccupyTriggerInfo : BT_ActionTask
{
	[ParadoxNotion.Design.Header("中心坐标")]
	public BBParameter<Vector3> Position;

	[ParadoxNotion.Design.Header("方形长宽高")]
	public BBParameter<Vector3> Rect;

	[ParadoxNotion.Design.Header("方形朝向四元数")]
	public BBParameter<Quaternion> Quaternion;

	protected override void OnExecute()
	{
		Position.value = Vector3.zero;
		if (Context.OwnerEntity != null && BotUtility.SearchForOccupyTrigger(Context.AttachedEntityWorld, out var _, out var center, out var q, out var triggerRange))
		{
			Position.value = center.ToVector3();
			Rect.value = triggerRange.ToVector3();
			Quaternion = q.ToQuaternion();
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
