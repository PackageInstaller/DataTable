using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("校验目标位置", 0)]
[Category("行为树/目标")]
public class BTAT_FixTargetPosition : BT_ActionTask
{
	[Name("当前目标Id", 0)]
	public BBParameter<int> TargetID;

	[Name("保存世界坐标", 0)]
	public BBParameter<Vector3> SaveWorldPosition;

	[Name("保存距离目标距离", 0)]
	public BBParameter<float> SaveDis;

	private float ValidTargetDis = 999f;

	private Vector3 ValidTargetPos = new Vector3(999f, 999f, 999f);

	protected override void OnExecute()
	{
		if (TargetID == null || TargetID.value == 0)
		{
			SetValid();
			return;
		}
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)TargetID.value);
		if (entity == null || !PawnUtil.IsAlive(entity))
		{
			SetValid();
		}
		else
		{
			EndAction();
		}
	}

	private void SetValid()
	{
		if (SaveDis != null)
		{
			SaveDis.value = ValidTargetDis;
		}
		if (SaveWorldPosition != null)
		{
			SaveWorldPosition.value = ValidTargetPos;
		}
		EndAction();
	}
}
