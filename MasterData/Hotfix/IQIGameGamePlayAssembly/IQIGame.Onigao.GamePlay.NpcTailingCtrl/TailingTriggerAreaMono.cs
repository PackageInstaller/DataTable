using System.Collections.Generic;
using IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingTriggerAreaMono : TailingAreaMono
{
	[Header("触发的target")]
	public List<Transform> triggerTarget;

	public override TailingAreaType? FixedAreaType => TailingAreaType.Trigger;
}
