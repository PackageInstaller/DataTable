using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("获取Bot上次出生点", 0)]
[Category("行为树/Bot")]
public class BTAT_GetBotSpawnPosition : BT_ActionTask
{
	[Name("保存出生点位置", 0)]
	public BBParameter<Vector3> SpawnPosition;

	[Name("出生点朝向", 0)]
	public BBParameter<Vector3> SpawnRotation;

	protected override void OnExecute()
	{
		base.OnExecute();
		SpawnPosition.value = RoleUtil.GetRoleSpawnPoint(Context.OwnerEntity).ToVector3();
		SpawnRotation.value = RoleUtil.GetRoleSpawnRotation(Context.OwnerEntity).ToVector3();
		EndAction(success: true);
	}
}
