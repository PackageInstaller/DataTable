using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("获取作战点（如果无，返回失败）", 0)]
[Category("行为树/实用节点")]
public class BTAT_GetCombatDestination : BT_ActionTask
{
	[Name("保存作战点", 0)]
	public BBParameter<Vector3> CombatDestination;

	[Name("保存出战点旋转欧拉角", 0)]
	public BBParameter<Vector3> CombatEuler;

	[Name("保存出战点旋转方向", 0)]
	public BBParameter<Vector3> CombatDirection;

	protected override void OnExecute()
	{
		if (CombatDestination != null)
		{
			MonsterInfoComponent component = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
			if (!component.HasInitialized)
			{
				EndAction(success: false);
			}
			CombatDestination.value = component.SpawnInfo.CombatDestination.ToVector3();
			CombatEuler.value = component.SpawnInfo.CombatDestinationEuler.ToVector3();
			CombatDirection.value = Quaternion.Euler(CombatEuler.value) * Vector3.forward;
		}
		EndAction(success: true);
	}
}
