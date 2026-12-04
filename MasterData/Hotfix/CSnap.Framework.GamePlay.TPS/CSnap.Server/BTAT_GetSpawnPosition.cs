using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("获取出生点", 0)]
[Category("行为树/实用节点")]
public class BTAT_GetSpawnPosition : BT_ActionTask
{
	[Name("保存出生点位置", 0)]
	public BBParameter<Vector3> SpawnPosition;

	[Name("保存出生点旋转欧拉角", 0)]
	public BBParameter<Vector3> SpawnEuler;

	[Name("保存出生点旋转向量", 0)]
	public BBParameter<Vector3> SpawnDirection;

	protected override void OnExecute()
	{
		base.OnExecute();
		MonsterInfoComponent component = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (!component.HasInitialized)
		{
			EndAction(success: false);
		}
		SpawnPosition.value = component.SpawnInfo.SpawnPos.ToVector3();
		SpawnEuler.value = component.SpawnInfo.SpawnRot.ToVector3();
		SpawnDirection.value = Quaternion.Euler(SpawnEuler.value) * Vector3.forward;
		EndAction(success: true);
	}
}
