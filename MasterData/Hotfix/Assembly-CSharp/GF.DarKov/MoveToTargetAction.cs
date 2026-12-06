using System;
using BehaviorDesigner.Runtime.Tasks;
using LitJson;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
[TaskCategory("新暗区")]
public class MoveToTargetAction : DarKovEnemyBtActionBase
{
	internal const IHFNALJAHDK DefaultMoveRuler = IHFNALJAHDK.Straight;

	internal const float DefaultMinAngle = 30f;

	internal const float DefaultMaxAngle = 150f;

	internal const float DefaultMinDistance = 2f;

	internal const float DefaultMaxDistance = 5f;

	internal const float DefaultCoverRadius = 6f;

	internal const int DefaultMoveCdMs = 1000;

	internal const bool DefaultIsRandomOnce = true;

	[SerializeField]
	public EELNEFIPAOE DKGetPosType = EELNEFIPAOE.HitTarget;

	[SerializeField]
	public bool IsRun;

	[SerializeField]
	public IHFNALJAHDK MoveRuler;

	[SerializeField]
	public float MinAngle = 30f;

	[SerializeField]
	public float MaxAngle = 150f;

	[SerializeField]
	public float MinDistance = 2f;

	[SerializeField]
	public float MaxDistance = 5f;

	[SerializeField]
	public float CoverRadius = 6f;

	[SerializeField]
	public int MoveCdMs = 1000;

	[SerializeField]
	public bool IsRandomOnce = true;

	[SerializeField]
	private Vector3 TargetVector3;

	[SerializeField]
	private uint HitTargetUid;

	protected override string ActionType => "move_to_target_action";

	private int isStraight
	{
		get
		{
			if (MoveRuler != IHFNALJAHDK.Straight)
			{
				return 1;
			}
			return 0;
		}
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		JsonData jsonData2 = jsonData.get_Item("params");
		jsonData2.set_Item("DKGetPosType", (JsonData)(int)DKGetPosType);
		jsonData2.set_Item("IsRun", (JsonData)IsRun);
		jsonData2.set_Item("MoveRuler", (JsonData)(int)MoveRuler);
		jsonData2.set_Item("MinAngle", (JsonData)MinAngle);
		jsonData2.set_Item("MaxAngle", (JsonData)MaxAngle);
		jsonData2.set_Item("MinDistance", (JsonData)MinDistance);
		jsonData2.set_Item("MaxDistance", (JsonData)MaxDistance);
		jsonData2.set_Item("CoverRadius", (JsonData)CoverRadius);
		jsonData2.set_Item("MoveCdMs", (JsonData)MoveCdMs);
		jsonData2.set_Item("IsRandomOnce", (JsonData)IsRandomOnce);
		return jsonData;
	}
}
