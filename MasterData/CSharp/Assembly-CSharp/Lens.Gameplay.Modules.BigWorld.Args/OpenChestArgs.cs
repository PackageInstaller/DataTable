using System;
using System.Collections.Generic;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class OpenChestArgs : IFsmArgs
{
	public Transform targetTrans;

	public List<CommonItem> reward = new List<CommonItem>();

	public List<CommonItem> extraReward = new List<CommonItem>();

	public bool isSkipDispatchSettleEvents;

	public Action onExperienceBarCancelled;

	public void SetData(OpenChestArgs args)
	{
		targetTrans = args.targetTrans;
	}

	public override void OnReset()
	{
		targetTrans = null;
		reward.Clear();
		extraReward.Clear();
		isSkipDispatchSettleEvents = false;
		onExperienceBarCancelled = null;
	}
}
