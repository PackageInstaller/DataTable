using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class MonsterAimSupportLogicSocket : MonsterBaseLogicSocket
{
	public List<Collider> AimSupportColliders = new List<Collider>();

	public void DeActiveAimSupportCollider()
	{
		foreach (Collider aimSupportCollider in AimSupportColliders)
		{
			if ((bool)aimSupportCollider)
			{
				aimSupportCollider.enabled = false;
			}
		}
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		DeActiveAimSupportCollider();
	}

	protected override void OnInit()
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnShutDown()
	{
		DeActiveAimSupportCollider();
	}
}
